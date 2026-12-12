import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { FaEye, FaEdit, FaTrash, FaUserPlus, FaFileMedical } from 'react-icons/fa';
import api from '../../../components/services/api'; // ✅ Direct API import
import PatientSearchBar from './PatientSearchBar';
import HmsSidebar from '../dashboard/hmsSidebar';
import { useAuth } from '../../../context/AuthContext';
import './patientStyles.css';

const PAGE_SIZE = 20;

const statusClass = (status) =>
  `hms-status-badge hms-status-${(status || 'inactive').toLowerCase()}`;

const PatientList = () => {
  const navigate = useNavigate();
  const { currentUser } = useAuth();

  const [items, setItems]     = useState([]);
  const [total, setTotal]     = useState(0);
  const [page, setPage]       = useState(1);
  const [loading, setLoading] = useState(false);
  const [error, setError]     = useState('');

  const load = async (req) => {
    setLoading(true);
    setError('');
    try {
      const request = { page: req?.page ?? page, pageSize: PAGE_SIZE, ...req };
      
      // ✅ Direct API call
      const res = await api.post('/api/hms/patients/search', request);
      
      setItems(res.data.items || []);
      setTotal(res.data.total || 0);
      setPage(res.data.page || 1);
    } catch (e) {
      setError(e?.response?.data?.error || e.message || 'Failed to load patients');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { load({ page: 1 }); /* eslint-disable-next-line */ }, []);

  const handleDelete = async (patient) => {
    if (!window.confirm(`Soft-delete patient ${patient.uhid} — ${patient.fullName}?`)) return;
    try {
      // ✅ Direct API call
      await api.delete(`/api/hms/patients/${patient.id}`);
      load();
    } catch (e) {
      alert(e?.response?.data?.error || 'Delete failed');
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
              <h2 className="hms-page-title">Patients</h2>
              <p className="hms-page-subtitle">
                {total} record{total === 1 ? '' : 's'} found
              </p>
            </div>
            <div style={{ display: 'flex', gap: 8 }}>
              <button
                className="hms-btn hms-btn-secondary"
                onClick={() => navigate('/hms/patients/merge')}
              >
                <FaFileMedical /> Merge Duplicates
              </button>
              <button
                className="hms-btn hms-btn-primary"
                onClick={() => navigate('/hms/patients/new')}
              >
                <FaUserPlus /> Register Patient
              </button>
            </div>
          </div>

          <div className="hms-card">
            <PatientSearchBar onSearch={(req) => load(req)} loading={loading} />

            {error && <div className="hms-alert hms-alert-error">{error}</div>}

            {loading ? (
              <div className="hms-empty">Loading patients...</div>
            ) : items.length === 0 ? (
              <div className="hms-empty">No patients found. Try adjusting your search.</div>
            ) : (
              <>
                <table className="hms-table">
                  <thead>
                    <tr>
                      <th>UHID</th>
                      <th>Name</th>
                      <th>Phone</th>
                      <th>Gender</th>
                      <th>Age</th>
                      <th>Status</th>
                      <th style={{ textAlign: 'right' }}>Actions</th>
                    </tr>
                  </thead>
                  <tbody>
                    {items.map((p) => (
                      <tr key={p.id}>
                        <td><span className="hms-uhid">{p.uhid}</span></td>
                        <td>
                          <a
                            href={`/hms/patients/${p.id}`}
                            onClick={(e) => { e.preventDefault(); navigate(`/hms/patients/${p.id}`); }}
                            style={{ color: '#0e7490', fontWeight: 600 }}
                          >
                            {p.fullName}
                          </a>
                        </td>
                        <td>{p.primaryPhone || '—'}</td>
                        <td>{p.gender}</td>
                        <td>{p.ageYears ?? '—'}</td>
                        <td><span className={statusClass(p.status)}>{p.status}</span></td>
                        <td style={{ textAlign: 'right' }}>
                          <button
                            className="hms-btn hms-btn-secondary hms-btn-sm"
                            onClick={() => navigate(`/hms/patients/${p.id}`)}
                            title="View"
                            style={{ marginRight: 6 }}
                          >
                            <FaEye />
                          </button>
                          <button
                            className="hms-btn hms-btn-secondary hms-btn-sm"
                            onClick={() => navigate(`/hms/patients/${p.id}/edit`)}
                            title="Edit"
                            style={{ marginRight: 6 }}
                          >
                            <FaEdit />
                          </button>
                          <button
                            className="hms-btn hms-btn-danger hms-btn-sm"
                            onClick={() => handleDelete(p)}
                            title="Soft delete"
                          >
                            <FaTrash />
                          </button>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>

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

export default PatientList;