import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { FaCheck, FaBan, FaEye } from 'react-icons/fa';
import api from '../../../components/services/api'; // ✅ Direct API import
import HmsSidebar from '../dashboard/hmsSidebar';
import { useAuth } from '../../../context/AuthContext';
import '../patients/patientStyles.css';
import './doctorStyles.css';

const statusClass = (s) => `hms-leave-status hms-leave-${(s || 'pending').toLowerCase()}`;

const DoctorLeaveListPage = () => {
  const navigate = useNavigate();
  const { currentUser } = useAuth();
  const [rows, setRows]       = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError]     = useState('');
  const [filterStatus, setFilterStatus] = useState('');

  const load = async () => {
    setLoading(true);
    try {
      // ✅ Direct API call to get doctors
      const docsRes = await api.post('/api/hms/doctors/search', { page: 1, pageSize: 200 });
      const docs = docsRes.data.items || [];
      
      const all = [];
      for (const d of docs) {
        // ✅ Direct API call to get leaves for each doctor
        const leavesRes = await api.get(`/api/hms/doctors/${d.id}/leaves`);
        for (const l of (leavesRes.data || [])) {
          all.push({ doctor: d, leave: l });
        }
      }
      all.sort((a, b) => new Date(b.leave.startDate) - new Date(a.leave.startDate));
      setRows(all);
    } catch (e) {
      setError(e?.response?.data?.error || 'Failed to load leaves');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { load(); }, []);

  const decide = async (leave, approve) => {
    const reason = approve ? null : window.prompt('Reason for rejection?') || 'Rejected';
    try {
      // ✅ Direct API call
      await api.post(`/api/hms/doctors/leaves/${leave.id}/decision`, { 
        approve, 
        rejectionReason: reason 
      });
      await load();
    } catch (e) {
      alert(e?.response?.data?.error || 'Decision failed');
    }
  };

  const filtered = filterStatus === ''
    ? rows
    : rows.filter(r => r.leave.status === filterStatus);

  return (
    <div style={{ display: 'flex', minHeight: '100vh', background: '#f8fafc' }}>
      <HmsSidebar currentUser={currentUser} />
      <div style={{ flex: 1, minWidth: 0, overflow: 'auto' }}>
        <div className="hms-patient-page">
          <div className="hms-page-header">
            <div>
              <h2 className="hms-page-title">Doctor Leave Requests</h2>
              <p className="hms-page-subtitle">{rows.length} total record{rows.length === 1 ? '' : 's'}</p>
            </div>
          </div>

          {error && <div className="hms-alert hms-alert-error">{error}</div>}

          <div className="hms-card">
            <div className="hms-search-bar" style={{ marginBottom: 12 }}>
              <select className="hms-select" value={filterStatus} onChange={(e) => setFilterStatus(e.target.value)}>
                <option value="">All Status</option>
                <option value="Pending">Pending</option>
                <option value="Approved">Approved</option>
                <option value="Rejected">Rejected</option>
                <option value="Cancelled">Cancelled</option>
              </select>
            </div>

            {loading ? (
              <div className="hms-empty">Loading leaves...</div>
            ) : filtered.length === 0 ? (
              <div className="hms-empty">No leave records.</div>
            ) : (
              <div className="hms-table-responsive">
                <table className="hms-table hms-table--compact">
                  <thead>
                    <tr>
                      <th>Doctor</th>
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
                    {filtered.map(({ doctor, leave }, i) => {
                      const from = new Date(leave.startDate);
                      const to   = new Date(leave.endDate);
                      const days = Math.round((to - from) / 86400000) + 1;
                      return (
                        <tr key={`${doctor.id}-${leave.id}-${i}`}>
                          <td>
                            <div className="hms-doctor-row-name">{doctor.fullName}</div>
                            <div className="hms-doctor-row-sub">{doctor.specialization || '—'}</div>
                          </td>
                          <td>{leave.leaveType}</td>
                          <td>{from.toLocaleDateString()}</td>
                          <td>{to.toLocaleDateString()}</td>
                          <td>{days}{leave.isHalfDay ? ' (half)' : ''}</td>
                          <td style={{ maxWidth: 200, overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' }}>
                            {leave.reason || '—'}
                          </td>
                          <td><span className={statusClass(leave.status)}>{leave.status}</span></td>
                          <td style={{ textAlign: 'right', whiteSpace: 'nowrap' }}>
                            {leave.status === 'Pending' ? (
                              <>
                                <button className="hms-btn hms-btn-primary hms-btn-sm" style={{ marginRight: 4 }}
                                        onClick={() => decide(leave, true)}>
                                  <FaCheck />
                                </button>
                                <button className="hms-btn hms-btn-danger hms-btn-sm"
                                        onClick={() => decide(leave, false)}>
                                  <FaBan />
                                </button>
                              </>
                            ) : (
                              <button className="hms-btn hms-btn-secondary hms-btn-sm"
                                      onClick={() => navigate(`/hms/doctors/${doctor.id}`)}>
                                <FaEye />
                              </button>
                            )}
                          </td>
                        </tr>
                      );
                    })}
                  </tbody>
                </table>
              </div>
            )}
          </div>
        </div>
      </div>
    </div>
  );
};

export default DoctorLeaveListPage;