const PERMISSION_GROUP_ORDER = [
    'Malzeme',
    'Stok',
    'Demirbaş & Zimmet',
    'Varlık Yönetimi',
    'Finans Yönetimi',
    'Bakım Yönetimi',
    'Personel',
    'Satış & Hakediş',
    'Yönetim',
    'Aktarım',
    'Yapay Zekâ',
    'Sistem',
];

export function sortPermissionGroups(groups) {
    return [...groups]
        .map((group) => ({
            ...group,
            permissions: [...(group.permissions || [])].sort((left, right) => {
                const leftIsMenu = left.code.endsWith('.menu');
                const rightIsMenu = right.code.endsWith('.menu');
                if (leftIsMenu !== rightIsMenu) return leftIsMenu ? -1 : 1;
                return left.name.localeCompare(right.name, 'tr-TR') || left.code.localeCompare(right.code);
            }),
        }))
        .sort((left, right) => {
            const leftIndex = PERMISSION_GROUP_ORDER.indexOf(left.group);
            const rightIndex = PERMISSION_GROUP_ORDER.indexOf(right.group);
            const normalizedLeftIndex = leftIndex === -1 ? PERMISSION_GROUP_ORDER.length : leftIndex;
            const normalizedRightIndex = rightIndex === -1 ? PERMISSION_GROUP_ORDER.length : rightIndex;
            return normalizedLeftIndex - normalizedRightIndex ||
                left.group.localeCompare(right.group, 'tr-TR');
        });
}

export function filterPermissionGroups(groups, search) {
    const query = search.trim().toLocaleLowerCase('tr-TR');
    if (!query) return groups;

    return groups
        .map((group) => ({
            ...group,
            permissions: group.permissions.filter((permission) =>
                `${permission.name} ${permission.code} ${group.group}`.toLocaleLowerCase('tr-TR').includes(query)),
        }))
        .filter((group) => group.permissions.length > 0);
}
