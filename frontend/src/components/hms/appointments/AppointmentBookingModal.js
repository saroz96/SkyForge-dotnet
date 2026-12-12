import React, { useEffect, useState } from 'react';
import { FaSearch, FaTimes } from 'react-icons/fa';
import api from '../../../components/services/api'; // ✅ Direct API import
import '../appointments/appointmentStyles.css';
import '../patients/patientStyles.css';

const toHHMM = (t) => {
  if (!t) return '';
  if (typeof t === 'string') return t.slice(0, 5);
  return `${String(t.hours ?? 0).padStart(2, '0')}:${String(t.minutes ?? 0).padStart(2, '0')}`;
};

const AppointmentBookingModal = ({ onClose, onCreated, initialPatient = null }) => {
  const [patientQuery, setPatientQuery]     = useState('');
  const [patientResults, setPatientResults] = useState([]);
  const [patient, setPatient]               = useState(initialPatient);
  const [patientLoading, setPatientLoading] = useState(false);

  const [doctors, setDoctors]               = useState([]);
  const [doctorId, setDoctorId]             = useState('');
  const [date, setDate]                     = useState(new Date().toISOString().slice(0, 10));
  const [slots, setSlots]                   = useState([]);
  const [slotLoading, setSlotLoading]       = useState(false);
  const [selectedSlot, setSelectedSlot]     = useState(null);

  const [type, setType]                     = useState('Scheduled');
  const [chiefComplaint, setChiefComplaint] = useState('');
  const [notes, setNotes]                   = useState('');

  const [error, setError]                   = useState('');
  const [submitting, setSubmitting]         = useState(false);

  // ─── Load doctors once ───────────────────────────
  useEffect(() => {
    (async () => {
      try {
        // ✅ Direct API call
        const res = await api.post('/api/hms/doctors/search', { page: 1, pageSize: 200, isActive: true });
        setDoctors(res.data.items || []);
      } catch (e) {
        setError('Failed to load doctors.');
      }
    })();
  }, []);

  // ─── Patient search (debounced) ──────────────────
  useEffect(() => {
    if (patient) return;
    const term = patientQuery.trim();
    if (term.length < 2) { setPatientResults([]); return; }
    const timer = setTimeout(async () => {
      setPatientLoading(true);
      try {
        // ✅ Direct API call
        const res = await api.post('/api/hms/patients/search', { query: term, page: 1, pageSize: 10 });
        setPatientResults(res.data.items || []);
      } catch { setPatientResults([]); }
      finally { setPatientLoading(false); }
    }, 350);
    return () => clearTimeout(timer);
  }, [patientQuery, patient]);

  // ─── Load availability when doctor+date change ───
  useEffect(() => {
    if (!doctorId || !date) { setSlots([]); return; }
    setSlotLoading(true);
    setSelectedSlot(null);
    
    // ✅ Direct API call
    api.get(`/api/hms/appointments/availability/${doctorId}`, { params: { date } })
      .then(res => setSlots(res.data || []))
      .catch(() => setSlots([]))
      .finally(() => setSlotLoading(false));
  }, [doctorId, date]);

  // ─── Submit ──────────────────────────────────────
  const submit = async () => {
    setError('');
    if (!patient)          return setError('Select a patient.');
    if (!doctorId)         return setError('Select a doctor.');
    if (!selectedSlot)     return setError('Select a time slot.');

    setSubmitting(true);
    try {
      // ✅ Direct API call
      await api.post('/api/hms/appointments', {
        patientId: patient.id,
        doctorId: Number(doctorId),
        appointmentDate: date,
        slotStart: selectedSlot.start,
        slotEnd: selectedSlot.end,
        type,
        chiefComplaint: chiefComplaint || null,
        notes: notes || null,
      });
      onCreated?.();
      onClose?.();
    } catch (e) {
      setError(e?.response?.data?.error || 'Failed to book appointment.');
    } finally {
      setSubmitting(false);
    }
  };

  const selectedDoctor = doctors.find(d => d.id === Number(doctorId));
  const appointmentTypes = ['Scheduled', 'WalkIn', 'FollowUp', 'Emergency', 'Teleconsult'];

  return (
    <div className="hms-modal-backdrop" onClick={onClose}>
      <div className="hms-modal" onClick={(e) => e.stopPropagation()} style={{ maxWidth: 720 }}>
        <h3 className="hms-modal-title">Book Appointment</h3>
        {error && <div className="hms-alert hms-alert-error">{error}</div>}

        {/* ─── Patient picker ─── */}
        <div className="hms-form-section" style={{ marginTop: 0 }}>
          <div className="hms-form-section-title">Patient</div>
          {patient ? (
            <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', padding: 10, background: '#f0fdfe', borderRadius: 8 }}>
              <div>
                <div style={{ fontWeight: 600 }}>{patient.fullName}</div>
                <div style={{ fontSize: 12, color: '#64748b' }}>
                  {patient.uhid} {patient.primaryPhone && `• ${patient.primaryPhone}`}
                </div>
              </div>
              <button className="hms-btn hms-btn-secondary hms-btn-sm" onClick={() => { setPatient(null); setPatientQuery(''); }}>
                <FaTimes /> Change
              </button>
            </div>
          ) : (
            <>
              <div style={{ position: 'relative' }}>
                <FaSearch style={{ position: 'absolute', left: 12, top: 12, color: '#94a3b8', fontSize: 12 }} />
                <input
                  className="hms-input"
                  style={{ paddingLeft: 34 }}
                  placeholder="Search patient by name, UHID, or phone..."
                  value={patientQuery}
                  onChange={(e) => setPatientQuery(e.target.value)}
                />
              </div>
              {patientLoading && <div className="hms-empty" style={{ padding: 12 }}>Searching...</div>}
              {patientResults.length > 0 && (
                <div style={{ marginTop: 6, border: '1px solid #e2e8f0', borderRadius: 8, maxHeight: 200, overflowY: 'auto' }}>
                  {patientResults.map(p => (
                    <button
                      key={p.id}
                      type="button"
                      className="hms-btn hms-btn-secondary"
                      style={{ display: 'block', width: '100%', textAlign: 'left', borderRadius: 0, borderBottom: '1px solid #f1f5f9' }}
                      onClick={() => { setPatient(p); setPatientResults([]); }}
                    >
                      <div style={{ fontWeight: 600 }}>{p.fullName}</div>
                      <div style={{ fontSize: 11, color: '#64748b' }}>
                        {p.uhid} {p.primaryPhone && `• ${p.primaryPhone}`}
                      </div>
                    </button>
                  ))}
                </div>
              )}
            </>
          )}
        </div>

        {/* ─── Doctor + Date ─── */}
        <div className="hms-form-section">
          <div className="hms-form-section-title">Doctor & Date</div>
          <div className="hms-form-row">
            <div className="hms-form-group">
              <label className="hms-label">Doctor *</label>
              <select className="hms-select" value={doctorId} onChange={(e) => setDoctorId(e.target.value)}>
                <option value="">Select doctor</option>
                {doctors.map(d => (
                  <option key={d.id} value={d.id}>
                    {d.fullName} {d.specialization && `— ${d.specialization}`}
                  </option>
                ))}
              </select>
            </div>
            <div className="hms-form-group">
              <label className="hms-label">Date *</label>
              <input type="date" className="hms-input" value={date}
                     min={new Date().toISOString().slice(0, 10)}
                     onChange={(e) => setDate(e.target.value)} />
            </div>
            <div className="hms-form-group">
              <label className="hms-label">Type</label>
              <select className="hms-select" value={type} onChange={(e) => setType(e.target.value)}>
                {appointmentTypes.map(k => <option key={k} value={k}>{k}</option>)}
              </select>
            </div>
          </div>
        </div>

        {/* ─── Slot picker ─── */}
        {doctorId && (
          <div className="hms-form-section">
            <div className="hms-form-section-title">
              Available Slots {selectedDoctor && `— Fee Rs ${selectedDoctor.consultationFee || 0}`}
            </div>
            {slotLoading ? (
              <div className="hms-empty">Loading slots...</div>
            ) : slots.length === 0 ? (
              <div className="hms-empty">No slots available for this doctor on {date}.</div>
            ) : (
              <div className="hms-slot-grid">
                {slots.map((s, i) => {
                  const active = selectedSlot?.start === s.start;
                  return (
                    <button
                      key={i}
                      type="button"
                      className={`hms-slot-btn ${active ? 'selected' : ''}`}
                      onClick={() => setSelectedSlot(s)}
                    >
                      {toHHMM(s.start)}
                      {s.roomNumber && <span className="slot-room">Rm {s.roomNumber}</span>}
                    </button>
                  );
                })}
              </div>
            )}
          </div>
        )}

        {/* ─── Complaint / notes ─── */}
        <div className="hms-form-section">
          <div className="hms-form-row">
            <div className="hms-form-group">
              <label className="hms-label">Chief Complaint</label>
              <input className="hms-input" value={chiefComplaint}
                     onChange={(e) => setChiefComplaint(e.target.value)}
                     placeholder="Optional" />
            </div>
          </div>
          <div className="hms-form-group" style={{ marginTop: 8 }}>
            <label className="hms-label">Notes</label>
            <textarea className="hms-textarea" rows={2} value={notes}
                      onChange={(e) => setNotes(e.target.value)} />
          </div>
        </div>

        <div className="hms-modal-actions">
          <button className="hms-btn hms-btn-secondary" onClick={onClose} disabled={submitting}>Cancel</button>
          <button className="hms-btn hms-btn-primary" onClick={submit} disabled={submitting || !patient || !doctorId || !selectedSlot}>
            {submitting ? 'Booking...' : 'Book Appointment'}
          </button>
        </div>
      </div>
    </div>
  );
};

export default AppointmentBookingModal;