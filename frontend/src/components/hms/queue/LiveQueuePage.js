import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { FaUserPlus, FaSync } from 'react-icons/fa';
import api from '../../../components/services/api'; // ✅ Direct API import
import QueueTokenCard from './QueueTokenCard';
import HmsSidebar from '../dashboard/hmsSidebar';
import { useAuth } from '../../../context/AuthContext';
import '../patients/patientStyles.css';
import '../queue/queueStyles.css';

// Local enum to replace appointmentService import
const PriorityLevel = { 
  Normal: 'Normal', 
  Senior: 'Senior', 
  Urgent: 'Urgent', 
  Emergency: 'Emergency' 
};

const LiveQueuePage = () => {
  const navigate = useNavigate();
  const { currentUser } = useAuth();

  const [tokens, setTokens]         = useState([]);
  const [doctors, setDoctors]       = useState([]);
  const [doctorId, setDoctorId]     = useState('');
  const [loading, setLoading]       = useState(true);
  const [error, setError]           = useState('');
  const [busy, setBusy]             = useState(false);
  const [lastUpdated, setLastUpdated] = useState(null);

  const today = new Date().toISOString().slice(0, 10);

  const loadDoctors = async () => {
    try {
      // ✅ Direct API call
      const res = await api.post('/api/hms/doctors/search', { page: 1, pageSize: 200, isActive: true });
      setDoctors(res.data.items || []);
    } catch {}
  };

  const loadQueue = async () => {
    try {
      const params = { date: today };
      if (doctorId) params.doctorId = Number(doctorId);
      
      // ✅ Direct API call
      const res = await api.get('/api/hms/queue', { params });
      setTokens(res.data || []);
      setLastUpdated(new Date());
    } catch (e) {
      setError(e?.response?.data?.error || 'Failed to load queue.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { loadDoctors(); }, []);
  useEffect(() => {
    setLoading(true);
    loadQueue();
    const interval = setInterval(loadQueue, 10000);   // auto-refresh every 10s
    return () => clearInterval(interval);
    /* eslint-disable-next-line */
  }, [doctorId]);

  const runAction = async (action) => {
    setBusy(true); setError('');
    try { await action(); await loadQueue(); }
    catch (e) { setError(e?.response?.data?.error || 'Action failed.'); }
    finally { setBusy(false); }
  };

  const changePriority = (token) => {
    const p = window.prompt(
      `Priority for ${token.tokenDisplay} (Normal / Senior / Urgent / Emergency):`,
      token.priority || 'Normal'
    );
    if (!p) return;
    if (!Object.keys(PriorityLevel).includes(p)) {
      alert('Invalid priority.');
      return;
    }
    const reason = p !== 'Normal' ? window.prompt('Reason for priority?') : null;
    
    // ✅ Direct API call
    runAction(() => api.patch(`/api/hms/queue/${token.id}/priority`, { priority: p, reason }));
  };

  const inConsultation = tokens.filter(t => t.status === 'InConsultation');
  const called         = tokens.filter(t => t.status === 'Called');
  const waiting        = tokens.filter(t => t.status === 'Waiting');
  const completed      = tokens.filter(t => t.status === 'Completed');
  const skipped        = tokens.filter(t => t.status === 'Skipped');

  return (
    <div style={{ display: 'flex', minHeight: '100vh', background: '#f8fafc' }}>
      <HmsSidebar currentUser={currentUser} />
      <div style={{ flex: 1, minWidth: 0, overflow: 'auto' }}>
        <div className="hms-patient-page">

          <div className="hms-page-header">
            <div>
              <h2 className="hms-page-title">Live Queue</h2>
              <p className="hms-page-subtitle">
                <span className="hms-refresh-dot" />
                Auto-refreshing every 10s
                {lastUpdated && ` — last updated ${lastUpdated.toLocaleTimeString()}`}
              </p>
            </div>
            <div style={{ display: 'flex', gap: 8 }}>
              <button className="hms-btn hms-btn-secondary" onClick={loadQueue} disabled={busy}>
                <FaSync /> Refresh
              </button>
              <button className="hms-btn hms-btn-primary" onClick={() => navigate('/hms/frontdesk/walkin')}>
                <FaUserPlus /> Walk-in
              </button>
            </div>
          </div>

          <div className="hms-queue-toolbar">
            <label className="hms-label" style={{ margin: 0 }}>Doctor:</label>
            <select className="hms-select" style={{ maxWidth: 280 }}
                    value={doctorId} onChange={(e) => setDoctorId(e.target.value)}>
              <option value="">All doctors</option>
              {doctors.map(d => <option key={d.id} value={d.id}>{d.fullName}</option>)}
            </select>
          </div>

          {error && <div className="hms-alert hms-alert-error">{error}</div>}

          {/* Now Serving */}
          {inConsultation.length > 0 ? (
            <div className="hms-queue-now">
              <div>
                <div className="hms-queue-now-label">Now Serving</div>
                <div className="hms-queue-now-token">{inConsultation[0].tokenDisplay}</div>
                <div className="hms-queue-now-info">
                  {inConsultation[0].patientName} — {inConsultation[0].patientUhid}
                </div>
              </div>
              <div style={{ fontSize: 48, opacity: 0.4 }}>🩺</div>
            </div>
          ) : (
            <div className="hms-queue-now-empty">
              No patient in consultation right now.
            </div>
          )}

          {loading ? (
            <div className="hms-empty">Loading queue...</div>
          ) : (
            <>
              {/* Called */}
              {called.length > 0 && (
                <div className="hms-queue-section">
                  <div className="hms-queue-section-header">
                    <div className="hms-queue-section-title">Called</div>
                    <span className="hms-queue-section-count">{called.length}</span>
                  </div>
                  {called.map(t => (
                    <QueueTokenCard key={t.id} token={t} busy={busy}
                                    onCall={() => {}}
                                    onSkip={(tok) => runAction(() => api.patch(`/api/hms/queue/${tok.id}/skip`))}
                                    onChangePriority={changePriority} />
                  ))}
                </div>
              )}

              {/* Waiting */}
              <div className="hms-queue-section">
                <div className="hms-queue-section-header">
                  <div className="hms-queue-section-title">Waiting</div>
                  <span className="hms-queue-section-count">{waiting.length}</span>
                </div>
                {waiting.length === 0 ? (
                  <div className="hms-queue-empty">No patients waiting.</div>
                ) : waiting.map(t => (
                  <QueueTokenCard key={t.id} token={t} busy={busy}
                                  onCall={(tok) => runAction(() => api.patch(`/api/hms/queue/${tok.id}/call`))}
                                  onSkip={(tok) => runAction(() => api.patch(`/api/hms/queue/${tok.id}/skip`))}
                                  onChangePriority={changePriority} />
                ))}
              </div>

              {/* Completed */}
              {completed.length > 0 && (
                <div className="hms-queue-section">
                  <div className="hms-queue-section-header">
                    <div className="hms-queue-section-title">Completed</div>
                    <span className="hms-queue-section-count">{completed.length}</span>
                  </div>
                  {completed.map(t => (
                    <QueueTokenCard key={t.id} token={t} busy={busy}
                                    onCall={() => {}} onSkip={() => {}} onChangePriority={() => {}} />
                  ))}
                </div>
              )}

              {/* Skipped */}
              {skipped.length > 0 && (
                <div className="hms-queue-section">
                  <div className="hms-queue-section-header">
                    <div className="hms-queue-section-title">Skipped</div>
                    <span className="hms-queue-section-count">{skipped.length}</span>
                  </div>
                  {skipped.map(t => (
                    <QueueTokenCard key={t.id} token={t} busy={busy}
                                    onCall={() => {}} onSkip={() => {}} onChangePriority={() => {}} />
                  ))}
                </div>
              )}
            </>
          )}
        </div>
      </div>
    </div>
  );
};

export default LiveQueuePage;