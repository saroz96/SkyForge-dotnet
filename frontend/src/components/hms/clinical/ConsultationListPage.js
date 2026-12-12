import React, { useEffect, useState, useCallback } from 'react';
import { useNavigate } from 'react-router-dom';
import { FaPlay, FaEye, FaSync } from 'react-icons/fa';
import api from '../../services/api';
import HmsSidebar from '../dashboard/hmsSidebar';
import { useAuth } from '../../../context/AuthContext';
import '../patients/patientStyles.css';
import './consultationStyles.css';

// Only these statuses belong in the "awaiting consultation" list.
const CONSULTATION_STATUSES = ['CheckedIn', 'InConsultation'];

const ConsultationListPage = () => {
  const navigate = useNavigate();
  const { currentUser } = useAuth();
  const [items, setItems]     = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError]     = useState('');

  const load = useCallback(async () => {
    setLoading(true);
    setError('');
    try {
      const res = await api.post('/api/hms/appointments/search', {
        page: 1,
        pageSize: 100,
        date: new Date().toISOString().slice(0, 10),
        statuses: CONSULTATION_STATUSES,
      });

      // Defensive filter: even if the backend ignores `statuses`, never show
      // Booked / Confirmed / Completed / Cancelled / NoShow / Rescheduled here.
      const onlyAwaiting = (res.data.items || []).filter(
        a => CONSULTATION_STATUSES.includes(a.status)
      );

      setItems(onlyAwaiting);
    } catch (e) {
      setError(e?.response?.data?.error || 'Failed to load consultations.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => { load(); }, [load]);

  const startOrResume = (a) => {
    if (a.encounterId) {
      navigate(`/hms/clinical/consultation/${a.encounterId}`);
    } else {
      navigate(`/hms/clinical/consultation/new?appointmentId=${a.id}`);
    }
  };

  return (
    <div style={{ display: 'flex', minHeight: '100vh', background: '#f8fafc' }}>
      <HmsSidebar currentUser={currentUser} />
      <div style={{ flex: 1, minWidth: 0, overflow: 'auto' }}>
        <div className="hms-patient-page">

          <div className="hms-page-header">
            <div>
              <h2 className="hms-page-title">Consultations</h2>
              <p className="hms-page-subtitle">
                {items.length} awaiting consultation today
              </p>
            </div>
            <button className="hms-btn hms-btn-secondary" onClick={load} disabled={loading}>
              <FaSync /> Refresh
            </button>
          </div>

          <div className="hms-card">
            {error && <div className="hms-alert hms-alert-error">{error}</div>}

            {loading ? (
              <div className="hms-empty">Loading...</div>
            ) : items.length === 0 ? (
              <div className="hms-empty">No patients waiting for consultation.</div>
            ) : (
              <div className="hms-table-responsive">
                <div style={{ minWidth: 800 }}>
                  {items.map(a => (
                    <div key={a.id} className="hms-appt-row">
                      <div className="hms-appt-time">
                        {a.slotStart?.slice(11, 16) || a.slotStart?.slice(0, 5)}
                      </div>
                      <div>
                        <div className="hms-appt-patient-name">{a.patientName}</div>
                        <div className="hms-appt-patient-uhid">{a.patientUhid}</div>
                      </div>
                      <div>
                        <div className="hms-appt-doctor">{a.doctorName}</div>
                        <div className="hms-appt-doctor-sub">
                          {a.queueTokenDisplay && `Token ${a.queueTokenDisplay}`}
                        </div>
                      </div>
                      <div>
                        <span className={`hms-status-pill hms-status-${a.status?.toLowerCase()}`}>
                          {a.status}
                        </span>
                      </div>
                      <div className="hms-appt-actions">
                        <button
                          className="hms-btn hms-btn-primary hms-btn-sm"
                          onClick={() => startOrResume(a)}
                        >
                          {a.encounterId ? <><FaEye /> Open</> : <><FaPlay /> Start</>}
                        </button>
                      </div>
                    </div>
                  ))}
                </div>
              </div>
            )}
          </div>
        </div>
      </div>
    </div>
  );
};

export default ConsultationListPage;