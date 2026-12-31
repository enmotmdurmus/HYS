import test from 'node:test';
import assert from 'node:assert/strict';
import { filterPermissionGroups, sortPermissionGroups } from './permissionGroupUtils.js';

test('permission groups follow main module order and put each menu permission first', () => {
    const groups = sortPermissionGroups([
        {
            group: 'Varlık Yönetimi',
            permissions: [{ code: 'currents.menu', name: 'Cari kartları menüsü' }],
        },
        {
            group: 'Yönetim',
            permissions: [{ code: 'users.manage', name: 'Kullanıcı yönetimi' }],
        },
        {
            group: 'Personel',
            permissions: [
                { code: 'personnel.read', name: 'Personel bilgilerini görüntüle' },
                { code: 'personnel.menu', name: 'Personel menüsünü görüntüle' },
            ],
        },
        {
            group: 'Bakım Yönetimi',
            permissions: [{ code: 'work-orders.menu', name: 'İş emirleri menüsü' }],
        },
        {
            group: 'Aktarım',
            permissions: [{ code: 'data-import.read', name: 'Aktarım şablonu ve önizleme' }],
        },
    ]);

    assert.deepEqual(groups.map((group) => group.group), ['Varlık Yönetimi', 'Bakım Yönetimi', 'Personel', 'Yönetim', 'Aktarım']);
    assert.equal(groups[2].permissions[0].code, 'personnel.menu');
});

test('permission search filters by permission name, code, and module', () => {
    const groups = sortPermissionGroups([
        {
            group: 'Personel',
            permissions: [
                { code: 'personnel.read', name: 'Personel bilgilerini görüntüle' },
                { code: 'personnel.menu', name: 'Personel menüsünü görüntüle' },
            ],
        },
        {
            group: 'Bakım Yönetimi',
            permissions: [{ code: 'work-orders.menu', name: 'İş emirleri menüsü' }],
        },
    ]);

    assert.deepEqual(filterPermissionGroups(groups, 'personnel.menu')[0].permissions.map((item) => item.code), ['personnel.menu']);
    assert.deepEqual(filterPermissionGroups(groups, 'BAKIM YÖNETİMİ').map((group) => group.group), ['Bakım Yönetimi']);
});
