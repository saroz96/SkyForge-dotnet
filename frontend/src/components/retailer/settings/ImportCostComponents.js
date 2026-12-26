import React, { useEffect, useMemo, useState } from 'react';
import { useNavigate } from 'react-router-dom';

import Header from '../Header';
import NotificationToast from '../../NotificationToast';
import api from '../../services/api';

import './ImportCostComponents.css';

const EMPTY_FORM = {
    name: '',
    code: '',
    componentType: 'Expense',
    isVatApplicable: false,
    isCapitalizable: true,
    includeInCifValue: false,
    isActive: true,
    sortOrder: 0,
    defaultAccountId: ''
};

const TYPE_OPTIONS = [
    'Expense',
    'Capitalized',
    'VAT',
    'Duty',
    'CIF',
    'Other'
];

const ImportCostComponents = () => {
    const navigate = useNavigate();

    const [components, setComponents] = useState([]);
    const [accounts, setAccounts] = useState([]);
    const [form, setForm] = useState(EMPTY_FORM);
    const [editingId, setEditingId] = useState(null);
    const [search, setSearch] = useState('');
    const [includeInactive, setIncludeInactive] = useState(true);
    const [loading, setLoading] = useState(true);
    const [saving, setSaving] = useState(false);
    const [seeding, setSeeding] = useState(false);
    const [notification, setNotification] = useState({
        show: false,
        message: '',
        type: 'success'
    });

    const showNotification = (message, type = 'success') => {
        setNotification({ show: true, message, type });
    };

    const fetchComponents = async () => {
        try {
            setLoading(true);
            const response = await api.get('/api/retailer/import-cost-components', {
                params: { includeInactive }
            });

            if (response.data?.success) {
                setComponents(response.data.data || []);
            } else {
                showNotification(
                    response.data?.error || 'Could not load import cost components.',
                    'error'
                );
            }
        } catch (error) {
            console.error('Error loading import cost components:', error);
            showNotification(
                error.response?.data?.error || 'Could not load import cost components.',
                'error'
            );
        } finally {
            setLoading(false);
        }
    };

    const fetchAccounts = async () => {
        try {
            const response = await api.get('/api/retailer/all/accounts/search', {
                params: {
                    search: '',
                    page: 1,
                    limit: 200
                }
            });

            if (response.data?.success) {
                setAccounts(response.data.accounts || []);
            }
        } catch (error) {
            console.error('Error loading accounts:', error);
        }
    };

    useEffect(() => {
        fetchComponents();
        fetchAccounts();
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, [includeInactive]);

    const filteredComponents = useMemo(() => {
        const term = search.trim().toLowerCase();
        if (!term) return components;

        return components.filter((component) =>
            [component.name, component.code, component.componentType]
                .filter(Boolean)
                .some((value) => String(value).toLowerCase().includes(term))
        );
    }, [components, search]);

    const updateForm = (field, value) => {
        setForm((previous) => ({ ...previous, [field]: value }));
    };

    const resetForm = () => {
        setForm(EMPTY_FORM);
        setEditingId(null);
    };

    const handleSubmit = async (event) => {
        event.preventDefault();

        if (!form.name.trim()) {
            showNotification('Component name is required.', 'error');
            return;
        }

        const payload = {
            name: form.name.trim(),
            code: form.code ? form.code.trim() : null,
            componentType: form.componentType || 'Expense',
            isVatApplicable: Boolean(form.isVatApplicable),
            isCapitalizable: Boolean(form.isCapitalizable),
            includeInCifValue: Boolean(form.includeInCifValue),
            isActive: Boolean(form.isActive),
            sortOrder: Number(form.sortOrder) || 0,
            defaultAccountId: form.defaultAccountId || null
        };

        try {
            setSaving(true);

            const response = editingId
                ? await api.put(`/api/retailer/import-cost-components/${editingId}`, payload)
                : await api.post('/api/retailer/import-cost-components', payload);

            if (response.data?.success) {
                showNotification(
                    editingId
                        ? 'Import cost component updated.'
                        : 'Import cost component created.'
                );
                resetForm();
                await fetchComponents();
            } else {
                showNotification(
                    response.data?.error || 'Could not save the component.',
                    'error'
                );
            }
        } catch (error) {
            console.error('Error saving import cost component:', error);
            showNotification(
                error.response?.data?.error || 'Could not save the component.',
                'error'
            );
        } finally {
            setSaving(false);
        }
    };

    const handleEdit = (component) => {
        setEditingId(component.id);
        setForm({
            name: component.name || '',
            code: component.code || '',
            componentType: component.componentType || 'Expense',
            isVatApplicable: Boolean(component.isVatApplicable),
            isCapitalizable: Boolean(component.isCapitalizable),
            includeInCifValue: Boolean(component.includeInCifValue),
            isActive: component.isActive !== false,
            sortOrder: component.sortOrder || 0,
            defaultAccountId: component.defaultAccountId || ''
        });
        window.scrollTo({ top: 0, behavior: 'smooth' });
    };

    const handleDelete = async (component) => {
        if (component.isSystem) {
            showNotification('System components cannot be deleted.', 'error');
            return;
        }

        if (!window.confirm(`Deactivate "${component.name}"?`)) return;

        try {
            const response = await api.delete(
                `/api/retailer/import-cost-components/${component.id}`
            );

            if (response.data?.success) {
                showNotification('Import cost component deactivated.');
                await fetchComponents();
            } else {
                showNotification(
                    response.data?.error || 'Could not deactivate the component.',
                    'error'
                );
            }
        } catch (error) {
            console.error('Error deactivating component:', error);
            showNotification(
                error.response?.data?.error || 'Could not deactivate the component.',
                'error'
            );
        }
    };

    const handleSeedDefaults = async () => {
        try {
            setSeeding(true);
            const response = await api.post(
                '/api/retailer/import-cost-components/seed-defaults'
            );

            if (response.data?.success) {
                const created = response.data.data?.createdCount || 0;
                showNotification(
                    created > 0
                        ? `${created} default import component(s) created.`
                        : 'Default import components are already configured.'
                );
                await fetchComponents();
            } else {
                showNotification(
                    response.data?.error || 'Could not create default components.',
                    'error'
                );
            }
        } catch (error) {
            console.error('Error seeding default components:', error);
            showNotification(
                error.response?.data?.error || 'Could not create default components.',
                'error'
            );
        } finally {
            setSeeding(false);
        }
    };

    return (
        <div className="import-components-page">
            <Header />

            <div className="container-fluid py-3">
                <div className="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3">
                    <div>
                        <h4 className="mb-1">
                            <i className="bi bi-globe2 me-2"></i>
                            Import Cost Components
                        </h4>
                        <div className="text-muted small">
                            Configure freight, duty, VAT and other costs used by Import Purchase bills.
                        </div>
                    </div>

                    <div className="d-flex flex-wrap gap-2">
                        <button
                            type="button"
                            className="btn btn-sm btn-outline-secondary"
                            onClick={() => navigate(-1)}
                        >
                            <i className="bi bi-arrow-left me-1"></i>
                            Back to Purchase
                        </button>
                        <button
                            type="button"
                            className="btn btn-sm btn-outline-primary"
                            onClick={handleSeedDefaults}
                            disabled={seeding}
                        >
                            <i className="bi bi-magic me-1"></i>
                            {seeding ? 'Creating...' : 'Create Default Components'}
                        </button>
                    </div>
                </div>

                <div className="row g-3">
                    <div className="col-12 col-lg-4">
                        <div className="card import-component-form-card">
                            <div className="card-header py-2">
                                <strong>
                                    {editingId ? 'Edit Component' : 'New Component'}
                                </strong>
                            </div>
                            <div className="card-body p-3">
                                <form onSubmit={handleSubmit}>
                                    <div className="mb-2">
                                        <label className="form-label small mb-1">
                                            Name <span className="text-danger">*</span>
                                        </label>
                                        <input
                                            type="text"
                                            className="form-control form-control-sm"
                                            value={form.name}
                                            onChange={(e) => updateForm('name', e.target.value)}
                                            placeholder="e.g. Customs Duty"
                                            maxLength={100}
                                            required
                                        />
                                    </div>

                                    <div className="row g-2 mb-2">
                                        <div className="col-6">
                                            <label className="form-label small mb-1">Code</label>
                                            <input
                                                type="text"
                                                className="form-control form-control-sm"
                                                value={form.code}
                                                onChange={(e) => updateForm('code', e.target.value)}
                                                placeholder="e.g. CD"
                                                maxLength={50}
                                            />
                                        </div>
                                        <div className="col-6">
                                            <label className="form-label small mb-1">Sort Order</label>
                                            <input
                                                type="number"
                                                className="form-control form-control-sm"
                                                value={form.sortOrder}
                                                onChange={(e) => updateForm('sortOrder', e.target.value)}
                                                min="0"
                                            />
                                        </div>
                                    </div>

                                    <div className="mb-2">
                                        <label className="form-label small mb-1">Component Type</label>
                                        <select
                                            className="form-select form-select-sm"
                                            value={form.componentType}
                                            onChange={(e) => updateForm('componentType', e.target.value)}
                                        >
                                            {TYPE_OPTIONS.map((type) => (
                                                <option key={type} value={type}>{type}</option>
                                            ))}
                                        </select>
                                    </div>

                                    <div className="mb-2">
                                        <label className="form-label small mb-1">
                                            Default Account
                                        </label>
                                        <select
                                            className="form-select form-select-sm"
                                            value={form.defaultAccountId}
                                            onChange={(e) => updateForm('defaultAccountId', e.target.value)}
                                        >
                                            <option value="">-- Select account --</option>
                                            {accounts.map((account) => (
                                                <option key={account.id} value={account.id}>
                                                    {account.name}
                                                </option>
                                            ))}
                                        </select>
                                        <div className="form-text small">
                                            Used for posting capitalizable components during purchase save.
                                        </div>
                                    </div>

                                    <div className="import-component-checks mb-3">
                                        <div className="form-check form-check-sm">
                                            <input
                                                className="form-check-input"
                                                type="checkbox"
                                                id="isCapitalizable"
                                                checked={form.isCapitalizable}
                                                onChange={(e) => updateForm('isCapitalizable', e.target.checked)}
                                            />
                                            <label className="form-check-label small" htmlFor="isCapitalizable">
                                                Add to landed cost (capitalizable)
                                            </label>
                                        </div>
                                        <div className="form-check form-check-sm">
                                            <input
                                                className="form-check-input"
                                                type="checkbox"
                                                id="isVatApplicable"
                                                checked={form.isVatApplicable}
                                                onChange={(e) => updateForm('isVatApplicable', e.target.checked)}
                                            />
                                            <label className="form-check-label small" htmlFor="isVatApplicable">
                                                Import VAT (non-capitalizable VAT)
                                            </label>
                                        </div>
                                        <div className="form-check form-check-sm">
                                            <input
                                                className="form-check-input"
                                                type="checkbox"
                                                id="includeInCifValue"
                                                checked={form.includeInCifValue}
                                                onChange={(e) => updateForm('includeInCifValue', e.target.checked)}
                                            />
                                            <label className="form-check-label small" htmlFor="includeInCifValue">
                                                Already included in CIF value
                                            </label>
                                        </div>
                                        <div className="form-check form-check-sm">
                                            <input
                                                className="form-check-input"
                                                type="checkbox"
                                                id="isActive"
                                                checked={form.isActive}
                                                onChange={(e) => updateForm('isActive', e.target.checked)}
                                            />
                                            <label className="form-check-label small" htmlFor="isActive">
                                                Active
                                            </label>
                                        </div>
                                    </div>

                                    <div className="d-flex gap-2">
                                        <button
                                            type="submit"
                                            className="btn btn-primary btn-sm"
                                            disabled={saving}
                                        >
                                            <i className="bi bi-save me-1"></i>
                                            {saving
                                                ? 'Saving...'
                                                : (editingId ? 'Update' : 'Create')}
                                        </button>
                                        {(editingId || form.name) && (
                                            <button
                                                type="button"
                                                className="btn btn-outline-secondary btn-sm"
                                                onClick={resetForm}
                                            >
                                                Clear
                                            </button>
                                        )}
                                    </div>
                                </form>
                            </div>
                        </div>
                    </div>

                    <div className="col-12 col-lg-8">
                        <div className="card">
                            <div className="card-header py-2 d-flex flex-wrap justify-content-between align-items-center gap-2">
                                <strong>Configured Components</strong>
                                <div className="d-flex flex-wrap gap-2">
                                    <input
                                        type="search"
                                        className="form-control form-control-sm import-component-search"
                                        placeholder="Search name / code / type"
                                        value={search}
                                        onChange={(e) => setSearch(e.target.value)}
                                    />
                                    <div className="form-check form-switch small">
                                        <input
                                            className="form-check-input"
                                            type="checkbox"
                                            id="includeInactive"
                                            checked={includeInactive}
                                            onChange={(e) => setIncludeInactive(e.target.checked)}
                                        />
                                        <label className="form-check-label" htmlFor="includeInactive">
                                            Show inactive
                                        </label>
                                    </div>
                                </div>
                            </div>

                            <div className="card-body p-0">
                                {loading ? (
                                    <div className="p-4 text-center text-muted small">
                                        Loading components...
                                    </div>
                                ) : filteredComponents.length === 0 ? (
                                    <div className="p-4 text-center text-muted small">
                                        No components found. Click{' '}
                                        <strong>Create Default Components</strong> to start, or add one manually.
                                    </div>
                                ) : (
                                    <div className="table-responsive">
                                        <table className="table table-sm table-bordered table-hover mb-0 import-component-table">
                                            <thead className="table-light">
                                                <tr>
                                                    <th style={{ width: '50px' }}>#</th>
                                                    <th>Name</th>
                                                    <th style={{ width: '80px' }}>Code</th>
                                                    <th style={{ width: '100px' }}>Type</th>
                                                    <th>Behaviour</th>
                                                    <th>Default Account</th>
                                                    <th style={{ width: '80px' }}>Status</th>
                                                    <th style={{ width: '120px' }}>Action</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                {filteredComponents.map((component, index) => (
                                                    <tr key={component.id}>
                                                        <td>{component.sortOrder || index + 1}</td>
                                                        <td>
                                                            <strong>{component.name}</strong>
                                                            {component.isSystem && (
                                                                <span className="badge bg-secondary ms-1 import-component-badge">
                                                                    system
                                                                </span>
                                                            )}
                                                        </td>
                                                        <td>{component.code || '-'}</td>
                                                        <td>{component.componentType || 'Expense'}</td>
                                                        <td>
                                                            <div className="d-flex flex-wrap gap-1">
                                                                {component.isCapitalizable && (
                                                                    <span className="badge bg-primary import-component-badge">
                                                                        capitalized
                                                                    </span>
                                                                )}
                                                                {component.isVatApplicable && (
                                                                    <span className="badge bg-warning text-dark import-component-badge">
                                                                        vat
                                                                    </span>
                                                                )}
                                                                {component.includeInCifValue && (
                                                                    <span className="badge bg-info text-dark import-component-badge">
                                                                        in CIF
                                                                    </span>
                                                                )}
                                                                {!component.isCapitalizable &&
                                                                    !component.isVatApplicable && (
                                                                        <span className="badge bg-light text-dark border import-component-badge">
                                                                            expense
                                                                        </span>
                                                                    )}
                                                            </div>
                                                        </td>
                                                        <td>{component.defaultAccountName || '-'}</td>
                                                        <td>
                                                            <span
                                                                className={`badge ${
                                                                    component.isActive
                                                                        ? 'bg-success'
                                                                        : 'bg-secondary'
                                                                } import-component-badge`}
                                                            >
                                                                {component.isActive ? 'active' : 'inactive'}
                                                            </span>
                                                        </td>
                                                        <td>
                                                            <button
                                                                type="button"
                                                                className="btn btn-sm btn-outline-primary py-0 px-1 me-1"
                                                                onClick={() => handleEdit(component)}
                                                            >
                                                                <i className="bi bi-pencil"></i>
                                                            </button>
                                                            {!component.isSystem && (
                                                                <button
                                                                    type="button"
                                                                    className="btn btn-sm btn-outline-danger py-0 px-1"
                                                                    onClick={() => handleDelete(component)}
                                                                >
                                                                    <i className="bi bi-trash"></i>
                                                                </button>
                                                            )}
                                                        </td>
                                                    </tr>
                                                ))}
                                            </tbody>
                                        </table>
                                    </div>
                                )}
                            </div>
                        </div>

                        <div className="alert alert-light border small mt-3 mb-0">
                            <strong>How it works:</strong> set <em>Capitalized</em> for costs that increase
                            item landed cost (duty, freight, insurance). Set <em>Import VAT</em> for VAT
                            that should be tracked separately. Use <em>Already included in CIF</em> when the
                            amount is part of the CIF value and must not be added again.
                        </div>
                    </div>
                </div>
            </div>

            <NotificationToast
                show={notification.show}
                message={notification.message}
                type={notification.type}
                onClose={() => setNotification({ ...notification, show: false })}
            />
        </div>
    );
};

export default ImportCostComponents;
