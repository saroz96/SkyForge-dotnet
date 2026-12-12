import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import {
  FaEye, FaEdit, FaPlus, FaToggleOn, FaToggleOff,
} from 'react-icons/fa';
import api from '../../../components/services/api'; // ✅ Direct API import
import DoctorSearchBar from './DoctorSearchBar';
import HmsSidebar from '../dashboard/hmsSidebar';
import { useAuth } from '../../../context/AuthContext';
import '../patients/patientStyles.css';
import './doctorStyles.css';

const PAGE_SIZE = 20;

const avatarInitials = (fullName) =>
  (fullName || '')
    .split(' ')
    .filter(Boolean)
    .slice(0, 2)
    .map(s => s[0]?.toUpperCase())
    .join('');

const typeClass = (t) => `hms-type-pill hms-type-${(t || 'fulltime').toLowerCase()}`;

const DoctorList = () => {
  const navigate = useNavigate();
  const { currentUser } = useAuth();

  const [items, setItems]       = useState([]);
  const [total, setTotal]       = useState(0);
  const [page, setPage]         = useState(1);
  const [loading, setLoading]   = useState(false);
  const [error, setError]       = useState('');
  const [departments]           = useState([]);  // could be fetched from /api/hms/departments

  const load = async (req) => {
    setLoading(true);
    setError('');
    try {
      const request = { page: req?.page ?? page, pageSize: PAGE_SIZE, ...req };
      
      // ✅ Direct API call
      const res = await api.post('/api/hms/doctors/search', request);
      
      setItems(res.data.items || []);
      setTotal(res.data.total || 0);
      setPage(res.data.page || 1);
    } catch (e) {
      setError(e?.response?.data?.error || e.message || 'Failed to load doctors');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { load({ page: 1 }); /* eslint-disable-next-line */ }, []);

  const toggleActive = async (doctor) => {
    const next = !doctor.isActive;
    const reason = next ? null : window.prompt('Reason for deactivation?') || 'Deactivated';
    try {
      // ✅ Direct API call
      await api.patch(`/api/hms/doctors/${doctor.id}/active`, { active: next, reason });
      load();
    } catch (e) {
      alert(e?.response?.data?.error || 'Failed to update status');
    }
  };

  const totalPages = Math.max(1, Math.ceil(total / PAGE_SIZE));

  return (
    <div style={{ display: 'flex', minHeight: '100vh', background: '#f8fafc' }}>
      <HmsSidebar currentUser={currentUser} />
      <div style={{ flex: 1, minWidth: 0, overflow: 'auto' }}>
        <div className="hms-patient-page">

          <div className="hms-page-header">
            <div>
              <h2 className="hms-page-title">Doctors</h2>
              <p className="hms-page-subtitle">
                {total} doctor{total === 1 ? '' : 's'} in your hospital
              </p>
            </div>
            <button
              className="hms-btn hms-btn-primary"
              onClick={() => navigate('/hms/doctors/new')}
            >
              <FaPlus /> Add Doctor
            </button>
          </div>

          <div className="hms-card">
            <DoctorSearchBar onSearch={(req) => load(req)} loading={loading} departments={departments} />

            {error && <div className="hms-alert hms-alert-error">{error}</div>}

            {loading ? (
              <div className="hms-empty">Loading doctors...</div>
            ) : items.length === 0 ? (
              <div className="hms-empty">No doctors found. Click "Add Doctor" to create one.</div>
            ) : (
              <>
                <div className="hms-table-responsive">
                  <table className="hms-table">
                    <thead>
                      <tr>
                        <th>Doctor</th>
                        <th>Department</th>
                        <th>Type</th>
                        <th>Contact</th>
                        <th>Fee</th>
                        <th>Status</th>
                        <th style={{ textAlign: 'right' }}>Actions</th>
                      </tr>
                    </thead>
                    <tbody>
                      {items.map((d) => (
                        <tr key={d.id}>
                          <td>
                            <div className="hms-doctor-row">
                              <div className="hms-doctor-avatar">
                                {d.photoUrl
                                  ? <img src={d.photoUrl} alt="" />
                                  : avatarInitials(d.fullName)}
                              </div>
                              <div>
                                <div className="hms-doctor-row-name">{d.fullName}</div>
                                <div className="hms-doctor-row-sub">
                                  <span className="hms-doctor-code">{d.doctorCode}</span>
                                  {d.specialization && <> · {d.specialization}</>}
                                </div>
                              </div>
                            </div>
                          </td>
                          <td>
                            {d.primaryDepartmentName
                              ? <span className="hms-dept-pill primary">{d.primaryDepartmentName}</span>
                              : <span className="hms-text-muted">—</span>}
                          </td>
                          <td>
                            <span className={typeClass(d.doctorType)}>{d.doctorType}</span>
                          </td>
                          <td>
                            <div style={{ fontSize: 12 }}>
                              {d.primaryPhone || '—'}
                              {d.email && <div style={{ fontSize: 11, color: '#64748b' }}>{d.email}</div>}
                            </div>
                          </td>
                          <td>Rs {Number(d.consultationFee || 0).toLocaleString()}</td>
                          <td>
                            {d.isActive
                              ? <span className="hms-status-badge hms-status-active">Active</span>
                              : <span className="hms-status-badge hms-status-inactive">Inactive</span>}
                          </td>
                          <td style={{ textAlign: 'right', whiteSpace: 'nowrap' }}>
                            <button
                              className="hms-btn hms-btn-secondary hms-btn-sm"
                              onClick={() => navigate(`/hms/doctors/${d.id}`)}
                              title="View"
                              style={{ marginRight: 6 }}
                            >
                              <FaEye />
                            </button>
                            <button
                              className="hms-btn hms-btn-secondary hms-btn-sm"
                              onClick={() => navigate(`/hms/doctors/${d.id}/edit`)}
                              title="Edit"
                              style={{ marginRight: 6 }}
                            >
                              <FaEdit />
                            </button>
                            <button
                              className="hms-btn hms-btn-secondary hms-btn-sm"
                              onClick={() => toggleActive(d)}
                              title={d.isActive ? 'Deactivate' : 'Activate'}
                            >
                              {d.isActive ? <FaToggleOn size={14} /> : <FaToggleOff size={14} />}
                            </button>
                          </td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>

                <div className="hms-pagination">
                  <div>Page {page} of {totalPages}</div>
                  <div className="hms-pagination-buttons">
                    <button
                      className="hms-btn hms-btn-secondary hms-btn-sm"
                      disabled={page <= 1 || loading}
                      onClick={() => load({ page: page - 1 })}
                    >
                      Prev
                    </button>
                    <button
                      className="hms-btn hms-btn-secondary hms-btn-sm"
                      disabled={page >= totalPages || loading}
                      onClick={() => load({ page: page + 1 })}
                    >
                      Next
                    </button>
                  </div>
                </div>
              </>
            )}
          </div>
        </div>
      </div>
    </div>
  );
};

export default DoctorList;