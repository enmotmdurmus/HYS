import assert from 'node:assert/strict';
import { readFile } from 'node:fs/promises';
import test from 'node:test';

test('item form loads and persists material classifications with dependent selections', async () => {
    const page = await readFile(new URL('./ItemsPage.jsx', import.meta.url), 'utf8');
    const controller = await readFile(new URL('../../../HYS/Controllers/ItemsController.cs', import.meta.url), 'utf8');

    for (const [field, constant, path, label] of [
        ['materialScopeId', 'MATERIAL_SCOPES_URL', 'material-scopes', 'Kapsam'],
        ['materialGroupId', 'MATERIAL_GROUPS_URL', 'material-groups', 'Grup'],
        ['materialSubgroupId', 'MATERIAL_SUBGROUPS_URL', 'material-subgroups', 'Alt Grup'],
        ['materialSpecialCodeId', 'MATERIAL_SPECIAL_CODES_URL', 'material-special-codes', 'Özel Kod'],
        ['materialCategoryId', 'MATERIAL_CATEGORIES_URL', 'material-categories', 'Kategori'],
    ]) {
        assert.match(page, new RegExp(`const ${constant} = 'https:\\/\\/localhost:7027\\/api\\/${path}'`));
        assert.match(page, new RegExp(`${field}: Number\\(formData\\.${field}\\) \\|\\| null`));
        assert.match(page, new RegExp(`${field}: item\\.${field} \\? String\\(item\\.${field}\\) : ''`));
        if (field === 'materialSpecialCodeId') {
            assert.match(page, /Özel Kod\s+<select value=\{formData\.materialSpecialCodeId\}/);
        } else {
            assert.ok(page.includes(`>${label}</label>`), `${label} selection is rendered`);
        }
        assert.ok(page.includes(path));
        assert.match(page, new RegExp(`'${field.replace('Id', '')}'`));
    }

    assert.match(page, /group\.materialScopeId === Number\(formData\.materialScopeId\)/);
    assert.match(page, /subgroup\.materialGroupId === Number\(formData\.materialGroupId\)/);
    assert.match(page, /materialGroupId: '',\s+materialSubgroupId: '',/);
    assert.match(page, /materialSubgroupId: '',/);

    for (const [field, key, label] of [
        ['MaterialScope', 'materialScope', 'Kapsam'],
        ['MaterialGroup', 'materialGroup', 'Grup'],
        ['MaterialSubgroup', 'materialSubgroup', 'Alt Grup'],
        ['MaterialSpecialCode', 'materialSpecialCode', 'Özel Kod'],
    ]) {
        assert.match(controller, new RegExp(`${field} = item\\.${field} is null`));
        assert.match(page, new RegExp(`${key}: '${label}'`));
    }

    assert.match(page, /label: 'Üretici Kodu'/);
    assert.match(page, /Array\.from\(\{ length: 10 \}/);
    assert.match(page, /label: `Özel Kod \$\{index \+ 1\}`/);
    assert.match(page, /category: 'Tür'/);
    assert.match(page, /materialCategory: 'Kategori'/);
    const formFieldOrder = [
        '>Tür</label>',
        '>Kategori</label>',
        '>Kapsam</label>',
        '>Grup</label>',
        '>Alt Grup</label>',
        '>Kritik Stok Sınırı</label>',
        '>Özel Kodlar</strong>',
        'value={formData.materialSpecialCodeId}',
    ].map((label) => page.indexOf(label));
    assert.ok(formFieldOrder.every((position) => position >= 0));
    assert.deepEqual(formFieldOrder, [...formFieldOrder].sort((a, b) => a - b));
    const specialCodesSection = page.slice(page.indexOf('>Özel Kodlar</strong>'), page.indexOf('>Veri Kaynağı (Parametrik)</label>'));
    assert.ok(specialCodesSection.indexOf('value={formData.materialSpecialCodeId}') < specialCodesSection.indexOf('SPECIAL_CODE_FIELDS.slice(0, 1)'));
    assert.ok(specialCodesSection.indexOf('SPECIAL_CODE_FIELDS.slice(0, 1)') < specialCodesSection.indexOf('SPECIAL_CODE_FIELDS.slice(1)'));
    assert.match(page, /maxLength=\{100\}/);
    assert.match(page, />Malzeme Kodu \*<\/label>[\s\S]*>Üretici Kodu<\/label>[\s\S]*>Malzeme Adı \*<\/label>[\s\S]*>Birim \*<\/label>/);
    assert.match(page, /\.\.\.CUSTOM_ITEM_CODE_FIELDS\.map\(\(\{ key \}\) => key\)/);
    for (const field of ['ManufacturerCode', ...Array.from({ length: 10 }, (_, index) => `SpecialCode${index + 1}`)]) {
        assert.match(controller, new RegExp(`item\\.${field}`));
        assert.match(controller, new RegExp(`existing\\.${field} = updatedItem\\.${field}`));
    }
});
