import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { FaEye, FaPlus } from 'react-icons/fa';
import api from '../../../components/services/api'; // ✅ Direct API import
import HmsSidebar from '../dashboard/hmsSidebar';
import { useAuth } from '../../../context/AuthContext';
import '../patients/patientStyles.css';
import './doctorStyles.css';

const DAYS = ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'];

const toHHMM = (t) => {
  if (!t) return '00:00';
  if (typeof t === 'string') return t.slice(0, 5);
  return `${String(t.hours ?? 0).padStart(2, '0')}:${String(t.minutes ?? 0).padStart(2, '0')}`;
};

const DoctorSchedulesListPage = () => {
  const navigate = useNavigate();
  const { currentUser } = useAuth();
  const [rows, setRows]       = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError]     = useState('');
  const [filterDay, setFilterDay] = useState('');

  useEffect(() => {
    (async () => {
      setLoading(true);
      try {
        // ✅ Direct API call to get active doctors
        const docsRes = await api.post('/api/hms/doctors/search', { page: 1, pageSize: 200, isActive: true });
        const docs = docsRes.data.items || [];
        
        const all = [];
        for (const d of docs) {
          // ✅ Direct API call to get schedules for each doctor
          const schedulesRes = await api.get(`/api/hms/doctors/${d.id}/schedules`);
          for (const s of (schedulesRes.data || [])) {
            all.push({ doctor: d, schedule: s });
          }
        }
        
        all.sort((a, b) => {
          if (a.schedule.dayOfWeek !== b.schedule.dayOfWeek) return a.schedule.dayOfWeek - b.schedule.dayOfWeek;
          return toHHMM(a.schedule.startTime).localeCompare(toHHMM(b.schedule.startTime));
        });
        setRows(all);
      } catch (e) {
        setError(e?.response?.data?.error || 'Failed to load schedules');
      } finally {
        setLoading(false);
      }
    })();
  }, []);

  const filtered = filterDay === ''
    ? rows
    : rows.filter(r => Number(r.schedule.dayOfWeek) === Number(filterDay));

  return (
    <div style={{ display: 'flex', minHeight: '100vh', background: '#f8fafc' }}>
      <HmsSidebar currentUser={currentUser} />
      <div style={{ flex: 1, minWidth: 0, overflow: 'auto' }}>
        <div className="hms-patient-page">
          <div className="hms-page-header">
            <div>
              <h2 className="hms-page-title">All Doctor Schedules</h2>
              <p className="hms-page-subtitle">
                {rows.length} active slot{rows.length === 1 ? '' : 's'} across the hospital
              </p>
            </div>
            <button className="hms-btn hms-btn-primary" onClick={() => navigate('/hms/doctors')}>
              <FaPlus /> Manage per Doctor
            </button>
          </div>

          {error && <div className="hms-alert hms-alert-error">{error}</div>}

          <div className="hms-card">
            <div className="hms-search-bar" style={{ marginBottom: 12 }}>
              <select className="hms-select" value={filterDay} onChange={(e) => setFilterDay(e.target.value)}>
                <option value="">All Days</option>
                {DAYS.map((d, i) => <option key={i} value={i}>{d}</option>)}
              </select>
            </div>

            {loading ? (
              <div className="hms-empty">Loading schedules...</div>
            ) : filtered.length === 0 ? (
              <div className="hms-empty">No schedules configured yet.</div>
            ) : (
              <div className="hms-table-responsive">
                <table className="hms-table hms-table--compact">
                  <thead>
                    <tr>
                      <th>Day</th>
                      <th>Time</th>
                      <th>Doctor</th>
                      <th>Room</th>
                      <th>Slot</th>
                      <th>Status</th>
                      <th></th>
                    </tr>
                  </thead>
                  <tbody>
                    {filtered.map(({ doctor, schedule }, i) => (
                      <tr key={`${doctor.id}-${schedule.id}-${i}`}>
                        <td>{DAYS[Number(schedule.dayOfWeek)]}</td>
                        <td>{toHHMM(schedule.startTime)} – {toHHMM(schedule.endTime)}</td>
                        <td>
                          <div className="hms-doctor-row">
                            <div className="hms-doctor-avatar">
                              {doctor.photoUrl
                                ? <img src={doctor.photoUrl} alt="" />
                                : (doctor.fullName || '').split(' ').map(s => s[0]).slice(0, 2).join('')}
                            </div>
                            <div>
                              <div className="hms-doctor-row-name">{doctor.fullName}</div>
                              <div className="hms-doctor-row-sub">{doctor.specialization || '—'}</div>
                            </div>
                          </div>
                        </td>
                        <td>{schedule.roomNumber || '—'}</td>
                        <td>{schedule.slotDurationMinutes} min</td>
                        <td>
                          <span className={`hms-status-badge hms-status-${schedule.status === 'Active' ? 'active' : 'inactive'}`}>
                            {schedule.status}
                          </span>
                        </td>
                        <td style={{ textAlign: 'right' }}>
                          <button className="hms-btn hms-btn-secondary hms-btn-sm"
                                  onClick={() => navigate(`/hms/doctors/${doctor.id}`)}>
                            <FaEye /> Doctor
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

export default DoctorSchedulesListPage;