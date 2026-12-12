import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { FaSearch, FaUserPlus, FaCheckCircle, FaArrowLeft } from 'react-icons/fa';
import api from '../../../components/services/api'; // ✅ Direct API import
import HmsSidebar from '../dashboard/hmsSidebar';
import { useAuth } from '../../../context/AuthContext';
import '../patients/patientStyles.css';

// Local enum to replace appointmentService import
const PriorityLevel = { 
  Normal: 'Normal', 
  Senior: 'Senior', 
  Urgent: 'Urgent', 
  Emergency: 'Emergency' 
};

const WalkInPage = () => {
  const navigate = useNavigate();
  const { currentUser } = useAuth();

  const [patientQuery, setPatientQuery]     = useState('');
  const [patientResults, setPatientResults] = useState([]);
  const [patient, setPatient]               = useState(null);
  const [patientLoading, setPatientLoading] = useState(false);

  const [doctors, setDoctors]               = useState([]);
  const [doctorId, setDoctorId]             = useState('');
  const [chiefComplaint, setChiefComplaint] = useState('');
  const [priority, setPriority]             = useState('Normal');
  const [priorityReason, setPriorityReason] = useState('');

  const [error, setError]                   = useState('');
  const [submitting, setSubmitting]         = useState(false);
  const [created, setCreated]               = useState(null);

  useEffect(() => {
    // ✅ Direct API call
    api.post('/api/hms/doctors/search', { page: 1, pageSize: 200, isActive: true })
      .then(res => setDoctors(res.data.items || []))
      .catch(() => {});
  }, []);

  useEffect(() => {
    const term = patientQuery.trim();
    if (term.length < 2 || patient) { setPatientResults([]); return; }
    const timer = setTimeout(async () => {
      setPatientLoading(true);
      try {
        // ✅ Direct API call
        const res = await api.post('/api/hms/patients/search', { query: term, page: 1, pageSize: 10 });
        setPatientResults(res.data.items || []);
      } finally { setPatientLoading(false); }
    }, 350);
    return () => clearTimeout(timer);
  }, [patientQuery, patient]);

  const submit = async () => {
    setError('');
    if (!patient)   return setError('Select a patient.');
    if (!doctorId)  return setError('Select a doctor.');
    if (priority !== 'Normal' && !priorityReason.trim())
      return setError('Priority reason is required for non-normal priority.');

    setSubmitting(true);
    try {
      // ✅ Direct API call
      const res = await api.post('/api/hms/appointments/walk-in', {
        patientId: patient.id,
        doctorId: Number(doctorId),
        chiefComplaint: chiefComplaint || null,
        priority,
        priorityReason: priority !== 'Normal' ? priorityReason : null,
      });
      setCreated(res.data);
    } catch (e) {
      setError(e?.response?.data?.error || 'Failed to create walk-in.');
    } finally {
      setSubmitting(false);
    }
  };

  const reset = () => {
    setPatient(null); setPatientQuery(''); setDoctorId('');
    setChiefComplaint(''); setPriority('Normal'); setPriorityReason('');
    setCreated(null); setError('');
  };

  return (
    <div style={{ display: 'flex', minHeight: '100vh', background: '#f8fafc' }}>
      <HmsSidebar currentUser={currentUser} />
      <div style={{ flex: 1, minWidth: 0, overflow: 'auto' }}>
        <div className="hms-patient-page">

          <div className="hms-page-header">
            <div>
              <button className="hms-btn hms-btn-secondary hms-btn-sm" onClick={() => navigate('/hms/frontdesk/queue')}>
                <FaArrowLeft /> Back to Queue
              </button>
              <h2 className="hms-page-title" style={{ marginTop: 8 }}>
                <FaUserPlus style={{ marginRight: 8 }} /> Walk-in Registration
              </h2>
              <p className="hms-page-subtitle">Fast registration — patient joins the queue immediately.</p>
            </div>
          </div>

          {error && <div className="hms-alert hms-alert-error">{error}</div>}

          {created ? (
            /* ─── SUCCESS SCREEN ─── */
            <div className="hms-card" style={{ textAlign: 'center', padding: 40 }}>
              <FaCheckCircle size={64} style={{ color: '#16a34a', marginBottom: 16 }} />
              <h3 style={{ marginBottom: 8 }}>Walk-in Registered</h3>
              <p style={{ color: '#64748b', marginBottom: 24 }}>
                {created.patientName} is now in the queue.
              </p>
              <div style={{
                display: 'inline-block', padding: '20px 40px',
                background: '#0e7490', color: '#fff', borderRadius: 12,
                fontSize: 48, fontWeight: 800, fontFamily: 'monospace',
                letterSpacing: '0.05em', marginBottom: 24
              }}>
                {created.queueToken?.tokenDisplay}
              </div>
              <div style={{ fontSize: 14, color: '#64748b', marginBottom: 24 }}>
                Doctor: {created.doctorName}
              </div>
              <div style={{ display: 'flex', gap: 10, justifyContent: 'center' }}>
                <button className="hms-btn hms-btn-primary" onClick={reset}>
                  <FaUserPlus /> Register Another
                </button>
                <button className="hms-btn hms-btn-secondary" onClick={() => navigate('/hms/frontdesk/queue')}>
                  Go to Queue
                </button>
              </div>
            </div>
          ) : (
            /* ─── FORM ─── */
            <div className="hms-card">

              <div className="hms-form-section" style={{ marginTop: 0 }}>
                <div className="hms-form-section-title">Patient</div>
                {patient ? (
                  <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', padding: 12, background: '#f0fdfe', borderRadius: 8 }}>
                    <div>
                      <div style={{ fontWeight: 600, fontSize: 14 }}>{patient.fullName}</div>
                      <div style={{ fontSize: 12, color: '#64748b' }}>
                        {patient.uhid} {patient.primaryPhone && `• ${patient.primaryPhone}`}
                      </div>
                    </div>
                    <button className="hms-btn hms-btn-secondary hms-btn-sm"
                            onClick={() => { setPatient(null); setPatientQuery(''); }}>
                      Change
                    </button>
                  </div>
                ) : (
                  <>
                    <div style={{ position: 'relative' }}>
                      <FaSearch style={{ position: 'absolute', left: 12, top: 12, color: '#94a3b8', fontSize: 12 }} />
                      <input className="hms-input" style={{ paddingLeft: 34, fontSize: 15 }}
                             placeholder="Search patient by name, UHID, or phone..."
                             value={patientQuery} onChange={(e) => setPatientQuery(e.target.value)} autoFocus />
                    </div>
                    {patientLoading && <div className="hms-empty" style={{ padding: 12 }}>Searching...</div>}
                    {patientResults.length > 0 && (
                      <div style={{ marginTop: 6, border: '1px solid #e2e8f0', borderRadius: 8, maxHeight: 240, overflowY: 'auto' }}>
                        {patientResults.map(p => (
                          <button key={p.id} type="button" className="hms-btn hms-btn-secondary"
                                  style={{ display: 'block', width: '100%', textAlign: 'left', borderRadius: 0, borderBottom: '1px solid #f1f5f9' }}
                                  onClick={() => { setPatient(p); setPatientResults([]); }}>
                            <div style={{ fontWeight: 600 }}>{p.fullName}</div>
                            <div style={{ fontSize: 11, color: '#64748b' }}>{p.uhid} {p.primaryPhone && `• ${p.primaryPhone}`}</div>
                          </button>
                        ))}
                      </div>
                    )}
                  </>
                )}
              </div>

              <div className="hms-form-section">
                <div className="hms-form-row">
                  <div className="hms-form-group">
                    <label className="hms-label">Doctor *</label>
                    <select className="hms-select" value={doctorId} onChange={(e) => setDoctorId(e.target.value)}>
                      <option value="">Select doctor</option>
                      {doctors.map(d => (
                        <option key={d.id} value={d.id}>{d.fullName} {d.specialization && `— ${d.specialization}`}</option>
                      ))}
                    </select>
                  </div>
                  <div className="hms-form-group">
                    <label className="hms-label">Priority</label>
                    <select className="hms-select" value={priority} onChange={(e) => setPriority(e.target.value)}>
                      {Object.keys(PriorityLevel).map(k => <option key={k} value={k}>{k}</option>)}
                    </select>
                  </div>
                </div>
                {priority !== 'Normal' && (
                  <div className="hms-form-group" style={{ marginTop: 8 }}>
                    <label className="hms-label">Priority Reason *</label>
                    <input className="hms-input" value={priorityReason}
                           onChange={(e) => setPriorityReason(e.target.value)}
                           placeholder="e.g. Chest pain, elderly patient..." />
                  </div>
                )}
              </div>

              <div className="hms-form-section">
                <div className="hms-form-group">
                  <label className="hms-label">Chief Complaint</label>
                  <input className="hms-input" value={chiefComplaint}
                         onChange={(e) => setChiefComplaint(e.target.value)}
                         placeholder="Optional" />
                </div>
              </div>

              <div style={{ marginTop: 20, display: 'flex', gap: 8 }}>
                <button className="hms-btn hms-btn-primary" onClick={submit}
                        disabled={submitting || !patient || !doctorId}>
                  <FaUserPlus /> {submitting ? 'Creating...' : 'Create Walk-in & Generate Token'}
                </button>
                <button className="hms-btn hms-btn-secondary" onClick={() => navigate('/hms/frontdesk/queue')}>
                  Cancel
                </button>
              </div>
            </div>
          )}
        </div>
      </div>
    </div>
  );
};

export default WalkInPage;