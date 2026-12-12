import React, { useEffect, useState } from 'react';
import { FaPlus, FaCheck, FaBan } from 'react-icons/fa';
import api from '../../../components/services/api'; // ✅ Direct API import

// Local enums to remove dependency on doctorService.js
const LeaveType = { 
  Casual: 'Casual', 
  Sick: 'Sick', 
  Vacation: 'Vacation', 
  Conference: 'Conference', 
  Emergency: 'Emergency', 
  Other: 'Other' 
};

const emptyLeave = () => ({
  startDate: '', endDate: '', isHalfDay: false,
  halfDayStart: '', halfDayEnd: '',
  leaveType: 'Casual', reason: '',
});

const statusClass = (s) => `hms-leave-status hms-leave-${(s || 'pending').toLowerCase()}`;

const DoctorLeavesTab = ({ doctor, onChanged }) => {
  const [leaves, setLeaves]   = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError]     = useState('');
  const [modal, setModal]     = useState(null);   // null | { data }

  const load = async () => {
    setLoading(true);
    try {
      // ✅ Direct API call
      const res = await api.get(`/api/hms/doctors/${doctor.id}/leaves`);
      setLeaves(res.data || []);
    } catch (e) {
      setError(e?.response?.data?.error || 'Failed to load leaves');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { load(); /* eslint-disable-next-line */ }, [doctor.id]);

  const submit = async () => {
    setError('');
    try {
      // ✅ Direct API call
      await api.post(`/api/hms/doctors/${doctor.id}/leaves`, {
        startDate: modal.data.startDate,
        endDate: modal.data.endDate,
        isHalfDay: modal.data.isHalfDay,
        halfDayStart: modal.data.isHalfDay && modal.data.halfDayStart ? modal.data.halfDayStart + ':00' : null,
        halfDayEnd: modal.data.isHalfDay && modal.data.halfDayEnd ? modal.data.halfDayEnd + ':00' : null,
        leaveType: modal.data.leaveType,
        reason: modal.data.reason || null,
      });
      setModal(null);
      await load();
      onChanged?.();
    } catch (e) {
      setError(e?.response?.data?.error || 'Failed to submit leave request');
    }
  };

  const decide = async (leave, approve) => {
    const reason = approve ? null : window.prompt('Reason for rejection?') || 'Rejected';
    try {
      // ✅ Direct API call
      await api.post(`/api/hms/doctors/leaves/${leave.id}/decision`, { 
        approve, 
        rejectionReason: reason 
      });
      await load();
      onChanged?.();
    } catch (e) {
      alert(e?.response?.data?.error || 'Decision failed');
    }
  };

  return (
    <div>
      <div className="hms-detail-section">
        <div className="hms-detail-section-title" style={{ display: 'flex', justifyContent: 'space-between' }}>
          <span>Leave Requests</span>
          <button className="hms-btn hms-btn-primary hms-btn-sm" onClick={() => setModal({ data: emptyLeave() })}>
            <FaPlus /> Request Leave
          </button>
        </div>
      </div>

      {error && <div className="hms-alert hms-alert-error">{error}</div>}
      {loading && <div className="hms-empty">Loading...</div>}

      {!loading && leaves.length === 0 && (
        <div className="hms-empty">No leave records yet.</div>
      )}

      {leaves.length > 0 && (
        <div className="hms-table-responsive">
          <table className="hms-table hms-table--compact">
            <thead>
              <tr>
                <th>Type</th>
                <th>From</th>
                <th>To</th>
                <th>Days</th>
                <th>Reason</th>
                <th>Status</th>
                <th style={{ textAlign: 'right' }}>Actions</th>
              </tr>
            </thead>
            <tbody>
              {leaves.map(l => {
                const from = new Date(l.startDate);
                const to   = new Date(l.endDate);
                const days = Math.round((to - from) / (1000 * 60 * 60 * 24)) + 1;
                return (
                  <tr key={l.id}>
                    <td>{l.leaveType}</td>
                    <td>{from.toLocaleDateString()}</td>
                    <td>{to.toLocaleDateString()}</td>
                    <td>{days}{l.isHalfDay ? ' (half)' : ''}</td>
                    <td style={{ maxWidth: 240, overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' }}>
                      {l.reason || '—'}
                    </td>
                    <td><span className={statusClass(l.status)}>{l.status}</span></td>
                    <td style={{ textAlign: 'right', whiteSpace: 'nowrap' }}>
                      {l.status === 'Pending' && (
                        <>
                          <button className="hms-btn hms-btn-primary hms-btn-sm" style={{ marginRight: 4 }} onClick={() => decide(l, true)}>
                            <FaCheck />
                          </button>
                          <button className="hms-btn hms-btn-danger hms-btn-sm" onClick={() => decide(l, false)}>
                            <FaBan />
                          </button>
                        </>
                      )}
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>
      )}

      {/* Modal */}
      {modal && (
        <div className="hms-modal-backdrop" onClick={() => setModal(null)}>
          <div className="hms-modal" onClick={(e) => e.stopPropagation()}>
            <h3 className="hms-modal-title">Request Leave</h3>
            <div className="hms-form-row">
              <div className="hms-form-group">
                <label className="hms-label">Leave Type</label>
                <select className="hms-select" value={modal.data.leaveType}
                        onChange={(e) => setModal({ ...modal, data: { ...modal.data, leaveType: e.target.value } })}>
                  {Object.keys(LeaveType).map(k => <option key={k} value={k}>{k}</option>)}
                </select>
              </div>
              <div className="hms-form-group">
                <label className="hms-label">From</label>
                <input type="date" className="hms-input" value={modal.data.startDate}
                       onChange={(e) => setModal({ ...modal, data: { ...modal.data, startDate: e.target.value } })} />
              </div>
              <div className="hms-form-group">
                <label className="hms-label">To</label>
                <input type="date" className="hms-input" value={modal.data.endDate}
                       onChange={(e) => setModal({ ...modal, data: { ...modal.data, endDate: e.target.value } })} />
              </div>
              <div className="hms-form-group">
                <label className="hms-label">Half Day</label>
                <label style={{ display: 'flex', alignItems: 'center', gap: 6, fontSize: 13 }}>
                  <input type="checkbox" checked={modal.data.isHalfDay}
                         onChange={(e) => setModal({ ...modal, data: { ...modal.data, isHalfDay: e.target.checked } })} />
                  Half day leave
                </label>
              </div>
              {modal.data.isHalfDay && (
                <>
                  <div className="hms-form-group">
                    <label className="hms-label">Half Day From</label>
                    <input type="time" className="hms-input" value={modal.data.halfDayStart}
                           onChange={(e) => setModal({ ...modal, data: { ...modal.data, halfDayStart: e.target.value } })} />
                  </div>
                  <div className="hms-form-group">
                    <label className="hms-label">Half Day To</label>
                    <input type="time" className="hms-input" value={modal.data.halfDayEnd}
                           onChange={(e) => setModal({ ...modal, data: { ...modal.data, halfDayEnd: e.target.value } })} />
                  </div>
                </>
              )}
            </div>
            <div className="hms-form-group" style={{ marginTop: 10 }}>
              <label className="hms-label">Reason</label>
              <textarea className="hms-textarea" rows={2} value={modal.data.reason}
                        onChange={(e) => setModal({ ...modal, data: { ...modal.data, reason: e.target.value } })} />
            </div>
            <div className="hms-modal-actions">
              <button className="hms-btn hms-btn-secondary" onClick={() => setModal(null)}>Cancel</button>
              <button className="hms-btn hms-btn-primary" onClick={submit}
                      disabled={!modal.data.startDate || !modal.data.endDate}>
                Submit Request
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default DoctorLeavesTab;