import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { FaEye } from 'react-icons/fa';
import api from '../../../components/services/api'; // ✅ Direct API import
import HmsSidebar from '../dashboard/hmsSidebar';
import { useAuth } from '../../../context/AuthContext';
import '../patients/patientStyles.css';
import './doctorStyles.css';

const formatRule = (r) => {
  if (r.type === 'Percentage')    return `${r.value}% of bill`;
  if (r.type === 'FixedPerVisit') return `Rs ${r.value} per visit`;
  if (r.type === 'FixedMonthly')  return `Rs ${r.value} / month`;
  if (r.type === 'PerService')    return `Rs ${r.value} per service`;
  return `${r.value}`;
};

const DoctorCommissionListPage = () => {
  const navigate = useNavigate();
  const { currentUser } = useAuth();
  const [rows, setRows]       = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError]     = useState('');

  useEffect(() => {
    (async () => {
      setLoading(true);
      try {
        // ✅ Direct API call to get doctors
        const docsRes = await api.post('/api/hms/doctors/search', { page: 1, pageSize: 200 });
        const docs = docsRes.data.items || [];
        
        const all = [];
        for (const d of docs) {
          // ✅ Direct API call to get commission rules for each doctor
          const rulesRes = await api.get(`/api/hms/doctors/${d.id}/commission-rules`);
          all.push({ doctor: d, rules: rulesRes.data || [] });
        }
        setRows(all);
      } catch (e) {
        setError(e?.response?.data?.error || 'Failed to load commissions');
      } finally {
        setLoading(false);
      }
    })();
  }, []);

  return (
    <div style={{ display: 'flex', minHeight: '100vh', background: '#f8fafc' }}>
      <HmsSidebar currentUser={currentUser} />
      <div style={{ flex: 1, minWidth: 0, overflow: 'auto' }}>
        <div className="hms-patient-page">
          <div className="hms-page-header">
            <div>
              <h2 className="hms-page-title">Doctor Commissions</h2>
              <p className="hms-page-subtitle">Commission rules across all doctors</p>
            </div>
          </div>

          {error && <div className="hms-alert hms-alert-error">{error}</div>}

          <div className="hms-card">
            {loading ? (
              <div className="hms-empty">Loading...</div>
            ) : rows.length === 0 ? (
              <div className="hms-empty">No doctors found.</div>
            ) : (
              <div className="hms-table-responsive">
                <table className="hms-table hms-table--compact">
                  <thead>
                    <tr>
                      <th>Doctor</th>
                      <th>Default %</th>
                      <th>Custom Rules</th>
                      <th>Bank</th>
                      <th></th>
                    </tr>
                  </thead>
                  <tbody>
                    {rows.map(({ doctor, rules }) => (
                      <tr key={doctor.id}>
                        <td>
                          <div className="hms-doctor-row-name">{doctor.fullName}</div>
                          <div className="hms-doctor-row-sub">{doctor.specialization || '—'}</div>
                        </td>
                        <td>{doctor.defaultCommissionPercent ?? 0}%</td>
                        <td>
                          {rules.length === 0 ? (
                            <span className="hms-tag">Default only</span>
                          ) : rules.map(r => (
                            <span key={r.id} className="hms-tag hms-tag-ok" style={{ marginRight: 4 }}>
                              {formatRule(r)}
                            </span>
                          ))}
                        </td>
                        <td>{doctor.bankName || '—'}</td>
                        <td style={{ textAlign: 'right' }}>
                          <button className="hms-btn hms-btn-secondary hms-btn-sm"
                                  onClick={() => navigate(`/hms/doctors/${doctor.id}`)}>
                            <FaEye /> Open
                          </button>
                        </td>
                      </tr>
                    ))}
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

export default DoctorCommissionListPage;