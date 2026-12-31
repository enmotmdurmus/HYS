import test from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';

const readSource = (fileName) => fs.readFileSync(new URL(fileName, import.meta.url), 'utf8');

test('Asset cards expose the screenshot fields and use definition catalogs', () => {
    const source = readSource('./FixedAssetsPage.jsx');

    for (const label of [
        'Varlık Kodu',
        'Varlık Tanımı',
        'Varlık Durumu',
        'Varlık Türü',
        'Sarf Yeri',
        'Bağlı Olduğu Varlık Kodu',
        'Cari Hesap Kartı',
        'Gider Merkezi',
        'Barkod Kodu',
        'Kayıt Kullanımda',
    ]) {
        assert.ok(source.includes(label), `${label} should be available on the asset form`);
    }
    assert.match(source, /api\/fixed-asset-definitions/);
    assert.match(source, /definitions\.filter\(\(definition\) => definition\.kind === kind\)/);
});

test('Custody workflows select personnel, transfer between people, and return to a location', () => {
    const source = readSource('./AssetCustodiesPage.jsx');

    assert.match(source, /Teslim alan personel<select required/);
    assert.match(source, /\/transfer/);
    assert.match(source, /warehouseId:/);
    assert.match(source, /<option value="department">Departman<\/option>/);
    assert.match(source, /İade hedefi<select required/);
});
