// import React, { useState } from 'react';
// import { FaCheck, FaTimes, FaPlay, FaCheckCircle, FaBan, FaUserSlash } from 'react-icons/fa';
// import api from '../../../components/services/api'; // ✅ Direct API import

// const statusPillClass = (s) => `hms-status-pill hms-status-${(s || '').toLowerCase()}`;

// const AppointmentDetailsModal = ({ appointment, onClose, onChanged }) => {
//   const [busy, setBusy] = useState(false);
//   const [error, setError] = useState('');

//   const run = async (action) => {
//     setBusy(true);
//     setError('');
//     try {
//       await action();
//       onChanged?.();
//       onClose?.();
//     } catch (e) {
//       setError(e?.response?.data?.error || 'Action failed.');
//     } finally {
//       setBusy(false);
//     }
//   };

//   if (!appointment) return null;
//   const a = appointment;
//   const canCancel = !['Completed', 'Cancelled', 'Rescheduled', 'NoShow'].includes(a.status);

//   return (
//     <div className="hms-modal-backdrop" onClick={onClose}>
//       <div className="hms-modal" onClick={(e) => e.stopPropagation()} style={{ maxWidth: 560 }}>
//         <h3 className="hms-modal-title">Appointment Details</h3>
//         {error && <div className="hms-alert hms-alert-error">{error}</div>}

//         <div className="hms-appt-detail-grid">
//           <div>
//             <div className="hms-appt-detail-label">Patient</div>
//             <div className="hms-appt-detail-value">{a.patientName}</div>
//             <div style={{ fontSize: 11, color: '#64748b', fontFamily: 'monospace' }}>{a.patientUhid}</div>
//           </div>
//           <div>
//             <div className="hms-appt-detail-label">Doctor</div>
//             <div className="hms-appt-detail-value">{a.doctorName}</div>
//             <div style={{ fontSize: 11, color: '#64748b' }}>{a.doctorSpecialization || '—'}</div>
//           </div>
//           <div>
//             <div className="hms-appt-detail-label">Date</div>
//             <div className="hms-appt-detail-value">{new Date(a.appointmentDate).toLocaleDateString()}</div>
//           </div>
//           <div>
//             <div className="hms-appt-detail-label">Time</div>
//             <div className="hms-appt-detail-value">
//               {a.slotStart?.slice(0, 5)} – {a.slotEnd?.slice(0, 5)}
//             </div>
//           </div>
//           <div>
//             <div className="hms-appt-detail-label">Type</div>
//             <div className="hms-appt-detail-value">{a.type}</div>
//           </div>
//           <div>
//             <div className="hms-appt-detail-label">Status</div>
//             <div><span className={statusPillClass(a.status)}>{a.status}</span></div>
//           </div>
//           <div>
//             <div className="hms-appt-detail-label">Fee</div>
//             <div className="hms-appt-detail-value">Rs {Number(a.consultationFee || 0).toLocaleString()}</div>
//           </div>
//           {a.queueToken && (
//             <div>
//               <div className="hms-appt-detail-label">Queue Token</div>
//               <div className="hms-appt-detail-value" style={{ color: '#0e7490', fontFamily: 'monospace' }}>
//                 {a.queueToken.tokenDisplay}
//               </div>
//             </div>
//           )}
//         </div>

//         {a.chiefComplaint && (
//           <div style={{ marginBottom: 12 }}>
//             <div className="hms-appt-detail-label">Chief Complaint</div>
//             <div style={{ fontSize: 13 }}>{a.chiefComplaint}</div>
//           </div>
//         )}
//         {a.notes && (
//           <div style={{ marginBottom: 12 }}>
//             <div className="hms-appt-detail-label">Notes</div>
//             <div style={{ fontSize: 13, color: '#475569' }}>{a.notes}</div>
//           </div>
//         )}

//         <div style={{ display: 'flex', gap: 8, flexWrap: 'wrap', marginTop: 16 }}>
//           {a.status === 'Booked' && (
//             <button className="hms-btn hms-btn-primary hms-btn-sm"
//               disabled={busy}
//               onClick={() => run(() => api.patch(`/api/hms/appointments/${a.id}/confirm`))}>
//               <FaCheck /> Confirm
//             </button>
//           )}
//           {(a.status === 'Booked' || a.status === 'Confirmed') && (
//             <>
//               <button className="hms-btn hms-btn-primary hms-btn-sm"
//                 disabled={busy}
//                 onClick={() => run(() => api.patch(`/api/hms/appointments/${a.id}/check-in`))}>
//                 <FaPlay /> Check In
//               </button>
//               <button className="hms-btn hms-btn-secondary hms-btn-sm"
//                 disabled={busy}
//                 onClick={() => run(() => api.patch(`/api/hms/appointments/${a.id}/no-show`))}>
//                 <FaUserSlash /> No-Show
//               </button>
//             </>
//           )}
//           {a.status === 'CheckedIn' && (
//             <button className="hms-btn hms-btn-primary hms-btn-sm"
//               disabled={busy}
//               onClick={async () => {
//                 try {
//                   // 1. Direct API call to transition status
//                   await api.patch(`/api/hms/appointments/${a.id}/start-consultation`);
//                   onClose?.();
//                   // 2. Navigate to the consultation page
//                   window.location.href = `/hms/clinical/consultation?appointmentId=${a.id}`;
//                 } catch (e) {
//                   setError(e?.response?.data?.error || 'Failed to start consultation.');
//                   setBusy(false);
//                 }
//               }}>
//               <FaPlay /> Start Consultation
//             </button>
//           )}
//           {a.status === 'InConsultation' && (
//             <button className="hms-btn hms-btn-primary hms-btn-sm"
//               disabled={busy}
//               onClick={() => run(() => api.patch(`/api/hms/appointments/${a.id}/complete`))}>
//               <FaCheckCircle /> Complete
//             </button>
//           )}
//           {canCancel && (
//             <button className="hms-btn hms-btn-danger hms-btn-sm"
//               disabled={busy}
//               onClick={() => {
//                 const reason = window.prompt('Reason for cancellation?');
//                 if (reason !== null) run(() => api.patch(`/api/hms/appointments/${a.id}/cancel`, { reason }));
//               }}>
//               <FaBan /> Cancel
//             </button>
//           )}
//           <button className="hms-btn hms-btn-secondary hms-btn-sm" style={{ marginLeft: 'auto' }}
//             onClick={onClose}>
//             Close
//           </button>
//         </div>
//       </div>
//     </div>
//   );
// };

// export default AppointmentDetailsModal;

//---------------------------------------------------------------end1

import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';   // ✅ add this
import { FaCheck, FaTimes, FaPlay, FaCheckCircle, FaBan, FaUserSlash } from 'react-icons/fa';
import api from '../../../components/services/api';

const statusPillClass = (s) => `hms-status-pill hms-status-${(s || '').toLowerCase()}`;

const AppointmentDetailsModal = ({ appointment, onClose, onChanged }) => {
  const navigate = useNavigate();   // ✅ hook
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState('');

  const run = async (action) => {
    setBusy(true);
    setError('');
    try {
      await action();
      onChanged?.();
      onClose?.();
    } catch (e) {
      setError(e?.response?.data?.error || 'Action failed.');
    } finally {
      setBusy(false);
    }
  };

  if (!appointment) return null;
  const a = appointment;
  const canCancel = !['Completed', 'Cancelled', 'Rescheduled', 'NoShow'].includes(a.status);

  return (
    <div className="hms-modal-backdrop" onClick={onClose}>
      <div className="hms-modal" onClick={(e) => e.stopPropagation()} style={{ maxWidth: 560 }}>
        <h3 className="hms-modal-title">Appointment Details</h3>
        {error && <div className="hms-alert hms-alert-error">{error}</div>}

        <div className="hms-appt-detail-grid">
          <div>
            <div className="hms-appt-detail-label">Patient</div>
            <div className="hms-appt-detail-value">{a.patientName}</div>
            <div style={{ fontSize: 11, color: '#64748b', fontFamily: 'monospace' }}>{a.patientUhid}</div>
          </div>
          <div>
            <div className="hms-appt-detail-label">Doctor</div>
            <div className="hms-appt-detail-value">{a.doctorName}</div>
            <div style={{ fontSize: 11, color: '#64748b' }}>{a.doctorSpecialization || '—'}</div>
          </div>
          <div>
            <div className="hms-appt-detail-label">Date</div>
            <div className="hms-appt-detail-value">{new Date(a.appointmentDate).toLocaleDateString()}</div>
          </div>
          <div>
            <div className="hms-appt-detail-label">Time</div>
            <div className="hms-appt-detail-value">
              {a.slotStart?.slice(0, 5)} – {a.slotEnd?.slice(0, 5)}
            </div>
          </div>
          <div>
            <div className="hms-appt-detail-label">Type</div>
            <div className="hms-appt-detail-value">{a.type}</div>
          </div>
          <div>
            <div className="hms-appt-detail-label">Status</div>
            <div><span className={statusPillClass(a.status)}>{a.status}</span></div>
          </div>
          <div>
            <div className="hms-appt-detail-label">Fee</div>
            <div className="hms-appt-detail-value">Rs {Number(a.consultationFee || 0).toLocaleString()}</div>
          </div>
          {a.queueToken && (
            <div>
              <div className="hms-appt-detail-label">Queue Token</div>
              <div className="hms-appt-detail-value" style={{ color: '#0e7490', fontFamily: 'monospace' }}>
                {a.queueToken.tokenDisplay}
              </div>
            </div>
          )}
        </div>

        {a.chiefComplaint && (
          <div style={{ marginBottom: 12 }}>
            <div className="hms-appt-detail-label">Chief Complaint</div>
            <div style={{ fontSize: 13 }}>{a.chiefComplaint}</div>
          </div>
        )}
        {a.notes && (
          <div style={{ marginBottom: 12 }}>
            <div className="hms-appt-detail-label">Notes</div>
            <div style={{ fontSize: 13, color: '#475569' }}>{a.notes}</div>
          </div>
        )}

        <div style={{ display: 'flex', gap: 8, flexWrap: 'wrap', marginTop: 16 }}>
          {a.status === 'Booked' && (
            <button className="hms-btn hms-btn-primary hms-btn-sm"
              disabled={busy}
              onClick={() => run(() => api.patch(`/api/hms/appointments/${a.id}/confirm`))}>
              <FaCheck /> Confirm
            </button>
          )}
          {(a.status === 'Booked' || a.status === 'Confirmed') && (
            <>
              <button className="hms-btn hms-btn-primary hms-btn-sm"
                disabled={busy}
                onClick={() => run(() => api.patch(`/api/hms/appointments/${a.id}/check-in`))}>
                <FaPlay /> Check In
              </button>
              <button className="hms-btn hms-btn-secondary hms-btn-sm"
                disabled={busy}
                onClick={() => run(() => api.patch(`/api/hms/appointments/${a.id}/no-show`))}>
                <FaUserSlash /> No-Show
              </button>
            </>
          )}
          {a.status === 'CheckedIn' && (
            <button className="hms-btn hms-btn-primary hms-btn-sm"
              disabled={busy}
              onClick={async () => {
                setBusy(true);
                setError('');
                try {
                  // 1. Start consultation (transition status)
                  await api.patch(`/api/hms/appointments/${a.id}/start-consultation`);
                  
                  // 2. Close the modal + refresh parent list
                  onChanged?.();
                  onClose?.();
                  
                  // 3. SPA navigation (NOT window.location.href)
                  navigate(`/hms/clinical/consultation?appointmentId=${a.id}`);
                } catch (e) {
                  setError(e?.response?.data?.error || 'Failed to start consultation.');
                  setBusy(false);
                }
              }}>
              <FaPlay /> Start Consultation
            </button>
          )}
          {a.status === 'InConsultation' && (
            <button className="hms-btn hms-btn-primary hms-btn-sm"
              disabled={busy}
              onClick={() => run(() => api.patch(`/api/hms/appointments/${a.id}/complete`))}>
              <FaCheckCircle /> Complete
            </button>
          )}
          {canCancel && (
            <button className="hms-btn hms-btn-danger hms-btn-sm"
              disabled={busy}
              onClick={() => {
                const reason = window.prompt('Reason for cancellation?');
                if (reason !== null) run(() => api.patch(`/api/hms/appointments/${a.id}/cancel`, { reason }));
              }}>
              <FaBan /> Cancel
            </button>
          )}
          <button className="hms-btn hms-btn-secondary hms-btn-sm" style={{ marginLeft: 'auto' }}
            onClick={onClose}>
            Close
          </button>
        </div>
      </div>
    </div>
  );
};

export default AppointmentDetailsModal;