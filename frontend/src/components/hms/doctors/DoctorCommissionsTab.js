import React, { useEffect, useState } from 'react';
import { FaPlus, FaTrash } from 'react-icons/fa';
import api from '../../../components/services/api'; // ✅ Direct API import

// Local enum to remove dependency on doctorService.js
const CommissionType = { 
  Percentage: 'Percentage', 
  FixedPerVisit: 'FixedPerVisit', 
  FixedMonthly: 'FixedMonthly', 
  PerService: 'PerService' 
};

const emptyRule = () => ({
  type: 'Percentage', value: 0,
  departmentId: '', serviceId: '',
  effectiveFrom: '', effectiveTo: '',
});

const DoctorCommissionsTab = ({ doctor, onChanged }) => {
  const [rules, setRules]     = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError]     = useState('');
  const [modal, setModal]     = useState(null);

  const load = async () => {
    setLoading(true);
    try {
      // ✅ Direct API call
      const res = await api.get(`/api/hms/doctors/${doctor.id}/commission-rules`);
      setRules(res.data || []);
    } catch (e) {
      setError(e?.response?.data?.error || 'Failed to load commission rules');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { load(); /* eslint-disable-next-line */ }, [doctor.id]);

  const submit = async () => {
    setError('');
    try {
      // ✅ Direct API call
      await api.post(`/api/hms/doctors/${doctor.id}/commission-rules`, {
        type: modal.data.type,
        value: Number(modal.data.value) || 0,
        departmentId: modal.data.departmentId ? Number(modal.data.departmentId) : null,
        serviceId: modal.data.serviceId ? Number(modal.data.serviceId) : null,
        effectiveFrom: modal.data.effectiveFrom || null,
        effectiveTo: modal.data.effectiveTo || null,
      });
      setModal(null);
      await load();
      onChanged?.();
    } catch (e) {
      setError(e?.response?.data?.error || 'Save failed');
    }
  };

  const remove = async (rule) => {
    if (!window.confirm('Delete this commission rule?')) return;
    try {
      // ✅ Direct API call
      await api.delete(`/api/hms/doctors/${doctor.id}/commission-rules/${rule.id}`);
      await load();
      onChanged?.();
    } catch (e) {
      alert(e?.response?.data?.error || 'Delete failed');
    }
  };

  const formatRule = (r) => {
    if (r.type === 'Percentage')      return `${r.value}% of bill`;
    if (r.type === 'FixedPerVisit')   return `Rs ${r.value} per visit`;
    if (r.type === 'FixedMonthly')    return `Rs ${r.value} / month`;
    if (r.type === 'PerService')      return `Rs ${r.value} per service`;
    return `${r.value}`;
  };

  return (
    <div>
      {/* Bank details summary */}
      <div className="hms-detail-section">
        <div className="hms-detail-section-title">Bank Account (for payouts)</div>
        {doctor.bankName ? (
          <div className="hms-detail-grid">
            <div>
              <div className="hms-detail-item-label">Bank</div>
              <div className="hms-detail-item-value">{doctor.bankName}</div>
            </div>
            <div>
              <div className="hms-detail-item-label">Account</div>
              <div className="hms-detail-item-value">{doctor.bankAccountNumber || '—'}</div>
            </div>
          </div>
        ) : (
          <div className="hms-empty">
            No bank details on file. Update the doctor's profile to add them.
          </div>
        )}
      </div>

      {/* Commission rules */}
      <div className="hms-detail-section">
        <div className="hms-detail-section-title" style={{ display: 'flex', justifyContent: 'space-between' }}>
          <span>Commission Rules</span>
          <button className="hms-btn hms-btn-primary hms-btn-sm" onClick={() => setModal({ data: emptyRule() })}>
            <FaPlus /> Add Rule
          </button>
        </div>
      </div>

      {error && <div className="hms-alert hms-alert-error">{error}</div>}
      {loading && <div className="hms-empty">Loading...</div>}
      {!loading && rules.length === 0 && (
        <div className="hms-empty">No commission rules yet. Default commission is {doctor.defaultCommissionPercent}%.</div>
      )}

      {rules.length > 0 && (
        <div className="hms-table-responsive">
          <table className="hms-table hms-table--compact">
            <thead>
              <tr>
                <th>Scope</th>
                <th>Type</th>
                <th>Value</th>
                <th>Effective</th>
                <th>Status</th>
                <th style={{ textAlign: 'right' }}>Actions</th>
              </tr>
            </thead>
            <tbody>
              {rules.map(r => (
                <tr key={r.id}>
                  <td>
                    {r.departmentName
                      ? <span className="hms-dept-pill">{r.departmentName}</span>
                      : r.serviceName
                        ? <span className="hms-tag">{r.serviceName}</span>
                        : <span className="hms-tag hms-tag-ok">All services</span>}
                  </td>
                  <td>{r.type}</td>
                  <td>{formatRule(r)}</td>
                  <td>
                    {r.effectiveFrom ? new Date(r.effectiveFrom).toLocaleDateString() : '—'}
                    {' → '}
                    {r.effectiveTo ? new Date(r.effectiveTo).toLocaleDateString() : 'Ongoing'}
                  </td>
                  <td>
                    <span className={r.isActive ? 'hms-tag hms-tag-ok' : 'hms-tag'}>
                      {r.isActive ? 'Active' : 'Inactive'}
                    </span>
                  </td>
                  <td style={{ textAlign: 'right' }}>
                    <button className="hms-btn hms-btn-danger hms-btn-sm" onClick={() => remove(r)}>
                      <FaTrash />
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {/* Modal */}
      {modal && (
        <div className="hms-modal-backdrop" onClick={() => setModal(null)}>
          <div className="hms-modal" onClick={(e) => e.stopPropagation()}>
            <h3 className="hms-modal-title">Add Commission Rule</h3>
            <div className="hms-form-row">
              <div className="hms-form-group">
                <label className="hms-label">Type</label>
                <select className="hms-select" value={modal.data.type}
                        onChange={(e) => setModal({ ...modal, data: { ...modal.data, type: e.target.value } })}>
                  {Object.keys(CommissionType).map(k => <option key={k} value={k}>{k}</option>)}
                </select>
              </div>
              <div className="hms-form-group">
                <label className="hms-label">Value</label>
                <input type="number" className="hms-input" value={modal.data.value}
                       onChange={(e) => setModal({ ...modal, data: { ...modal.data, value: e.target.value } })} />
              </div>
              <div className="hms-form-group">
                <label className="hms-label">Effective From</label>
                <input type="date" className="hms-input" value={modal.data.effectiveFrom}
                       onChange={(e) => setModal({ ...modal, data: { ...modal.data, effectiveFrom: e.target.value } })} />
              </div>
              <div className="hms-form-group">
                <label className="hms-label">Effective To</label>
                <input type="date" className="hms-input" value={modal.data.effectiveTo}
                       onChange={(e) => setModal({ ...modal, data: { ...modal.data, effectiveTo: e.target.value } })} />
              </div>
            </div>
            <div className="hms-modal-actions">
              <button className="hms-btn hms-btn-secondary" onClick={() => setModal(null)}>Cancel</button>
              <button className="hms-btn hms-btn-primary" onClick={submit}>Save Rule</button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default DoctorCommissionsTab;