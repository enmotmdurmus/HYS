import { useCallback, useEffect, useMemo, useRef, useState } from 'react';
import { apiFetch, localizeApiMessage } from '../apiClient';
import ColumnGroupingBar from '../components/ColumnGroupingBar';
import ColumnVisibilityMenu from '../components/ColumnVisibilityMenu';
import ListToolbarCount from '../components/ListToolbarCount';
import ExcelExportButton from '../components/ExcelExportButton';
import GroupedTableRows from '../components/GroupedTableRows';
import PaginationBar, { SortableTh } from '../components/PaginationBar';
import { hasPermission } from '../auth/permissionAccess';
import useColumnLayout from '../hooks/useColumnLayout';
import useTableGrouping from '../hooks/useTableGrouping';
import useTablePreferences from '../hooks/useTablePreferences';
import { paginateRows, sortRows, toggleSort } from '../utils/tableUtils';
import ActionButton from '../components/ActionButton';
import PageFilterView from '../components/PageFilterView';
import PageViewTabs from '../components/PageViewTabs';
import EntityAttachments from '../components/EntityAttachments';

const API_URL = 'https://localhost:7027/api/currents';
const DEFINITIONS_URL = 'https://localhost:7027/api/current-definitions';
const fields = [
    { key: 'code', label: 'Cari Kodu', value: (row) => row.code },
    { key: 'name', label: 'Cari Adı', value: (row) => row.name },
    { key: 'typeName', label: 'Cari Tipi', value: (row) => row.type?.name || '-' },
    { key: 'categoryName', label: 'Kategori', value: (row) => row.category?.name || '-' },
    { key: 'phone1', label: 'Telefon', value: (row) => row.phone1 || '-' },
    { key: 'email', label: 'E-posta', value: (row) => row.email || '-' },
    { key: 'responsibleName', label: 'Sorumlu', value: (row) => row.responsibleName || '-' },
    { key: 'section', label: 'Kısım', value: (row) => row.section || '-' },
    { key: 'isActive', label: 'Aktif', value: (row) => row.isActive ? 'Aktif' : 'Pasif' },
];
const FIELD_KEYS = fields.map((field) => field.key);
const DEFAULT_WIDTHS = {
    code: 130, name: 200, typeName: 150, categoryName: 150, phone1: 140,
    email: 200, responsibleName: 150, section: 110, isActive: 100,
};
const emptyForm = {
    code: '', name: '', typeId: '', categoryId: '', paymentMethodId: '', paymentTermId: '',
    taxNumber: '', taxOffice: '', phone1: '', phone2: '', faxNumber: '', email: '',
    address: '', country: '', city: '', district: '', responsibleName: '', section: '', isActive: true,
};
const inputStyle = {
    display: 'block', width: '100%', boxSizing: 'border-box', marginTop: '5px', padding: '8px',
    border: '1px solid #cbd5e1', borderRadius: '6px', background: '#fff', color: '#1e293b', font: 'inherit',
};

async function errorMessage(response, fallback) {
    const body = await response.text();
    if (!body) return fallback;
    try {
        const parsed = JSON.parse(body);
        const raw = typeof parsed === 'string' ? parsed : parsed.message || parsed.detail || parsed.title || body;
        return localizeApiMessage(raw, fallback);
    } catch {
        return localizeApiMessage(body, fallback);
    }
}

function CurrentsPage({ shortcutMap = { NEW_RECORD: 'Ctrl+N', EDIT_RECORD: 'Ctrl+D' } }) {
    const [currents, setCurrents] = useState([]);
    const [definitions, setDefinitions] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState('');
    const [filter, setFilter] = useState('');
    const [selectedId, setSelectedId] = useState(null);
    const [editingId, setEditingId] = useState(null);
    const [form, setForm] = useState(emptyForm);
    const [modalOpen, setModalOpen] = useState(false);
    const [isFilterView, setIsFilterView] = useState(false);
    const [page, setPage] = useState(1);
    const [pageSize, setPageSize] = useState(10);
    const [sortConfig, setSortConfig] = useState({ key: 'code', direction: 'asc' });
    const [columnWidths, setColumnWidths] = useTablePreferences('currents', DEFAULT_WIDTHS);
    const attachmentSaveRef = useRef(null);
    const columnLayout = useColumnLayout('currents', FIELD_KEYS);
    const grouping = useTableGrouping('currents', FIELD_KEYS);

    const load = useCallback(async () => {
        setLoading(true);
        setError('');
        try {
            const [currentsResponse, definitionsResponse] = await Promise.all([
                apiFetch(API_URL),
                apiFetch(DEFINITIONS_URL),
            ]);
            if (!currentsResponse.ok) throw new Error(await errorMessage(currentsResponse, 'Cari listesi yüklenemedi.'));
            if (!definitionsResponse.ok) throw new Error(await errorMessage(definitionsResponse, 'Cari tanımları yüklenemedi.'));
            const [currentData, definitionData] = await Promise.all([currentsResponse.json(), definitionsResponse.json()]);
            setCurrents(currentData);
            setDefinitions(definitionData);
        } catch (loadError) {
            setError(loadError.message || 'Cari kayıtları yüklenemedi.');
        } finally {
            setLoading(false);
        }
    }, []);

    useEffect(() => {
        const timer = window.setTimeout(load, 0);
        return () => window.clearTimeout(timer);
    }, [load]);

    const filteredRows = useMemo(() => {
        const needle = filter.trim().toLocaleLowerCase('tr-TR');
        return currents.filter((current) => !needle || [
            current.code, current.name, current.type?.name, current.category?.name,
            current.phone1, current.email, current.responsibleName, current.section,
        ].some((value) => String(value || '').toLocaleLowerCase('tr-TR').includes(needle)));
    }, [currents, filter]);
    const sortedRows = useMemo(() => sortRows(filteredRows, sortConfig, (row, key) => {
        const field = fields.find((item) => item.key === key);
        return field ? field.value(row) : row[key];
    }), [filteredRows, sortConfig]);
    const pagination = paginateRows(sortedRows, page, pageSize);
    const selected = currents.find((current) => current.id === selectedId);
    const orderedFields = columnLayout.columnOrder
        .map((key) => fields.find((field) => field.key === key))
        .filter(Boolean);
    const visibleFields = orderedFields.filter((field) => !columnLayout.hiddenColumns.includes(field.key));
    const totalColumnWidth = visibleFields.reduce((total, field) => total + (columnWidths[field.key] ?? 120), 0);
    const grouped = hasPermission('currents.report') && grouping.groupKeys.length > 0;
    const tableRows = grouped ? sortedRows : pagination.pagedRows;

    const resizeColumn = (event, key) => {
        event.preventDefault();
        const startX = event.clientX;
        const startWidth = columnWidths[key] ?? 120;
        const handleMove = (moveEvent) => setColumnWidths((current) => ({
            ...current,
            [key]: Math.max(70, startWidth + moveEvent.clientX - startX),
        }));
        const handleUp = () => {
            window.removeEventListener('mousemove', handleMove);
            window.removeEventListener('mouseup', handleUp);
        };
        window.addEventListener('mousemove', handleMove);
        window.addEventListener('mouseup', handleUp);
    };

    const openNew = () => {
        if (!hasPermission('currents.create')) return;
        setError('');
        setEditingId(null);
        const defaultFor = (kind) => definitions.find((definition) => definition.kind === kind && definition.isActive && definition.isDefault);
        setForm({
            ...emptyForm,
            typeId: defaultFor('type') ? String(defaultFor('type').id) : '',
            categoryId: defaultFor('category') ? String(defaultFor('category').id) : '',
            paymentMethodId: defaultFor('payment-method') ? String(defaultFor('payment-method').id) : '',
            paymentTermId: defaultFor('payment-term') ? String(defaultFor('payment-term').id) : '',
        });
        setModalOpen(true);
    };

    const openEdit = (current) => {
        if (!current || !hasPermission('currents.update')) return;
        setError('');
        setEditingId(current.id);
        setForm({
            ...emptyForm,
            ...current,
            typeId: current.typeId ? String(current.typeId) : '',
            categoryId: current.categoryId ? String(current.categoryId) : '',
            paymentMethodId: current.paymentMethodId ? String(current.paymentMethodId) : '',
            paymentTermId: current.paymentTermId ? String(current.paymentTermId) : '',
        });
        setModalOpen(true);
    };

    const save = async (event) => {
        event.preventDefault();
        if (editingId ? !hasPermission('currents.update') : !hasPermission('currents.create')) {
            setError('Bu işlem için yetkiniz bulunmuyor.');
            return;
        }
        setError('');
        const payload = {
            ...form,
            typeId: form.typeId ? Number(form.typeId) : null,
            categoryId: form.categoryId ? Number(form.categoryId) : null,
            paymentMethodId: form.paymentMethodId ? Number(form.paymentMethodId) : null,
            paymentTermId: form.paymentTermId ? Number(form.paymentTermId) : null,
        };
        try {
            const response = await apiFetch(editingId ? `${API_URL}/${editingId}` : API_URL, {
                method: editingId ? 'PUT' : 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload),
            });
            if (!response.ok) throw new Error(await errorMessage(response, 'Cari kaydedilemedi.'));
            const saved = await response.json();
            if (editingId !== null) await attachmentSaveRef.current?.();
            setCurrents((items) => editingId
                ? items.map((item) => item.id === saved.id ? saved : item)
                : [...items, saved]);
            setSelectedId(saved.id);
            if (!editingId) await load();
            setModalOpen(false);
        } catch (saveError) {
            setError(saveError.message || 'Cari kaydedilemedi.');
        }
    };

    const updateForm = (key, value) => setForm((current) => ({ ...current, [key]: value }));
    const optionsFor = (kind) => definitions.filter((definition) => definition.kind === kind && definition.isActive);
    const setSelect = (key, label, kind) => (
        <label key={key} style={{ fontSize: '13px', fontWeight: 600, color: '#334155' }}>
            {label}
            <select value={form[key]} onChange={(event) => updateForm(key, event.target.value)} style={inputStyle}>
                <option value="">Seçilmedi</option>
                {optionsFor(kind).map((definition) => <option key={definition.id} value={definition.id}>{definition.code} - {definition.name}</option>)}
            </select>
        </label>
    );
    const setInput = (key, label, maxLength, type = 'text') => (
        <label key={key} style={{ fontSize: '13px', fontWeight: 600, color: '#334155' }}>
            {label}
            <input type={type} maxLength={maxLength} value={form[key] || ''} onChange={(event) => updateForm(key, event.target.value)} style={inputStyle} />
        </label>
    );

    if (isFilterView) {
        return (
            <PageFilterView
                title="Cari Kartları"
                onApply={() => setIsFilterView(false)}
                onClear={() => { setFilter(''); setPage(1); }}
            >
                <label className="hys-page-filter-field">
                    Cari kodu, adı, tipi, kategori, telefon, e-posta, sorumlu veya kısım
                    <input type="search" value={filter} onChange={(event) => { setFilter(event.target.value); setPage(1); }} />
                </label>
            </PageFilterView>
        );
    }

    return (
        <div style={{ padding: '24px 32px', minHeight: 'calc(100vh - 58px)', background: '#fff', color: '#1e293b', textAlign: 'left' }}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: '12px', flexWrap: 'wrap', borderBottom: '2px solid #e2e8f0', paddingBottom: '12px', marginBottom: '16px' }}>
                <h2 style={{ margin: 0, fontSize: '20px' }}>Cari Kartları</h2>
                <PageViewTabs activeView="list" onChange={(view) => setIsFilterView(view === 'filters')} />
                <ExcelExportButton
                    permissionModule="currents"
                    rows={sortedRows}
                    fileName="Cari_Listesi"
                    sheetName="Cari Kartları"
                    columns={visibleFields.map((field) => ({ key: field.key, header: field.label, value: field.value }))}
                />
                <ColumnVisibilityMenu
                    columns={fields}
                    hiddenColumns={columnLayout.hiddenColumns}
                    setHiddenColumns={columnLayout.setHiddenColumns}
                    draggedColumn={columnLayout.draggedColumn}
                    setDraggedColumn={columnLayout.setDraggedColumn}
                />
            </div>
            {error && <div role="alert" style={{ padding: '12px', marginBottom: '12px', background: '#fee2e2', color: '#991b1b', borderRadius: '6px' }}>{error}</div>}
            <div className="hys-table-actions" role="toolbar" aria-label="Cari tablosu işlemleri">
                <ActionButton action="add" onClick={openNew} disabled={!hasPermission('currents.create')}>Yeni Cari ({shortcutMap.NEW_RECORD})</ActionButton>
                <ActionButton action="edit" variant="edit" onClick={() => openEdit(selected)} disabled={!selected || !hasPermission('currents.update')}>Düzenle ({shortcutMap.EDIT_RECORD})</ActionButton>
                <EntityAttachments entityType="currents" entityId={selected?.id} permissionModule="currents" />
                <ListToolbarCount>Filtrelenen: <strong>{pagination.totalCount}</strong> / Toplam: <strong>{currents.length}</strong></ListToolbarCount>
            </div>
            <ColumnGroupingBar columns={fields} groupKeys={grouping.groupKeys} setGroupKeys={grouping.setGroupKeys} permissionModule="currents" />
            <div style={{ overflowX: 'auto', border: '1px solid #cbd5e1', borderRadius: '8px' }}>
                <table style={{ width: `${totalColumnWidth}px`, minWidth: '100%', tableLayout: 'fixed', borderCollapse: 'collapse', fontSize: '14px' }}>
                    <colgroup>{visibleFields.map((field) => <col key={field.key} style={{ width: `${columnWidths[field.key] ?? 120}px` }} />)}</colgroup>
                    <thead>
                        <tr style={{ background: '#f1f5f9', borderBottom: '1px solid #cbd5e1' }}>
                            {visibleFields.map((field) => <SortableTh key={field.key} label={field.label} sortKey={field.key} sortConfig={sortConfig} onSort={(key, event) => setSortConfig((current) => toggleSort(current, key, event.shiftKey))} onResizeStart={(event) => resizeColumn(event, field.key)} onColumnDragStart={columnLayout.setDraggedColumn} onColumnDrop={columnLayout.moveColumn} style={{ width: `${columnWidths[field.key] ?? 120}px` }} />)}
                        </tr>
                    </thead>
                    <tbody>
                        {loading ? <tr><td colSpan={visibleFields.length} style={{ padding: '24px', color: '#64748b' }}>Cari kayıtları yükleniyor...</td></tr>
                            : tableRows.length === 0 ? <tr><td colSpan={visibleFields.length} style={{ padding: '24px', textAlign: 'center', color: '#64748b' }}>{currents.length ? 'Arama kriterine uygun cari bulunamadı.' : 'Henüz cari kaydı yok.'}</td></tr>
                                : <GroupedTableRows
                                    rows={tableRows}
                                    groupKeys={grouped ? grouping.groupKeys : []}
                                    columns={fields}
                                    getGroupValue={(row, key) => fields.find((field) => field.key === key)?.value(row)}
                                    colSpan={visibleFields.length}
                                    renderRow={(current) => (
                                        <tr key={current.id} onClick={() => setSelectedId(current.id)} onDoubleClick={() => openEdit(current)} style={{ borderBottom: '1px solid #e2e8f0', background: selectedId === current.id ? '#dbeafe' : '#fff', cursor: 'pointer' }}>
                                            {visibleFields.map((field) => <td key={field.key} style={{ padding: '10px' }}>{field.key === 'isActive'
                                                ? <span style={{ padding: '2px 8px', borderRadius: '999px', background: current.isActive ? '#dcfce7' : '#fee2e2', color: current.isActive ? '#166534' : '#991b1b', fontSize: '12px' }}>{field.value(current)}</span>
                                                : field.value(current)}</td>)}
                                        </tr>
                                    )}
                                />}
                    </tbody>
                </table>
            </div>
            {!grouped && <PaginationBar page={pagination.safePage} totalPages={pagination.totalPages} totalCount={pagination.totalCount} pageSize={pagination.safeSize} onPageChange={setPage} onPageSizeChange={(size) => { setPageSize(size); setPage(1); }} />}

            {modalOpen && (
                <div className="hys-full-page-editor" role="presentation">
                    <form onSubmit={save} style={{ width: 'min(900px, 96vw)', maxHeight: '94vh', overflowY: 'auto', padding: '22px', borderRadius: '10px', background: '#fff', boxShadow: '0 12px 40px #0003' }}>
                        <h2 style={{ margin: '0 0 16px', fontSize: '19px' }}>{editingId ? 'Cari Kartını Düzenle' : 'Yeni Cari Kartı'}</h2>
                        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(210px, 1fr))', gap: '12px' }}>
                            {setInput('code', 'Cari Kodu *', 40)}
                            {setInput('name', 'Cari Adı *', 150)}
                            {setSelect('typeId', 'Cari Tipi', 'type')}
                            {setSelect('categoryId', 'Kategori', 'category')}
                            {setSelect('paymentMethodId', 'Ödeme Şekli', 'payment-method')}
                            {setSelect('paymentTermId', 'Ödeme Vadesi', 'payment-term')}
                            {setInput('taxNumber', 'Vergi / T.C. No', 30)}
                            {setInput('taxOffice', 'Vergi Dairesi', 100)}
                            {setInput('phone1', 'Telefon 1', 40, 'tel')}
                            {setInput('phone2', 'Telefon 2', 40, 'tel')}
                            {setInput('faxNumber', 'Faks', 40, 'tel')}
                            {setInput('email', 'E-posta', 254, 'email')}
                            {setInput('responsibleName', 'Sorumlu', 150)}
                            {setInput('section', 'Kısım', 100)}
                            {setInput('country', 'Ülke', 100)}
                            {setInput('city', 'Şehir', 100)}
                            {setInput('district', 'İlçe', 100)}
                            <label style={{ gridColumn: '1 / -1', fontSize: '13px', fontWeight: 600, color: '#334155' }}>
                                Adres
                                <textarea maxLength={500} rows={3} value={form.address || ''} onChange={(event) => updateForm('address', event.target.value)} style={{ ...inputStyle, resize: 'vertical' }} />
                            </label>
                        </div>
                        <label style={{ display: 'flex', alignItems: 'center', gap: '8px', margin: '14px 0' }}><input type="checkbox" checked={!!form.isActive} onChange={(event) => updateForm('isActive', event.target.checked)} /> Aktif</label>
                        {editingId && <EntityAttachments entityType="currents" entityId={editingId} permissionModule="currents" embedded onSaveRef={attachmentSaveRef} />}
                        {error && <div role="alert" style={{ marginBottom: '12px', color: '#b91c1c' }}>{error}</div>}
                        <div style={{ display: 'flex', justifyContent: 'flex-end', gap: '8px', borderTop: '1px solid #e2e8f0', paddingTop: '14px' }}>
                            <ActionButton action="cancel" variant="secondary" onClick={() => setModalOpen(false)}>İptal</ActionButton>
                            <button type="submit" style={{ padding: '8px 16px', border: 0, borderRadius: '6px', background: '#2563eb', color: '#fff', fontWeight: 600 }}>Kaydet</button>
                        </div>
                    </form>
                </div>
            )}
        </div>
    );
}

export default CurrentsPage;
