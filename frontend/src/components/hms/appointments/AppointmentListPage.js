// import React, { useEffect, useState } from 'react';
// import { useNavigate } from 'react-router-dom';
// import { FaPlus, FaEye, FaUserPlus } from 'react-icons/fa';
// import api from '../../../components/services/api'; // ✅ Direct API import
// import AppointmentSearchBar from './AppointmentSearchBar';
// import AppointmentBookingModal from './AppointmentBookingModal';
// import AppointmentDetailsModal from './AppointmentDetailsModal';
// import HmsSidebar from '../dashboard/hmsSidebar';
// import { useAuth } from '../../../context/AuthContext';
// import '../patients/patientStyles.css';
// import './appointmentStyles.css';

// // ─── Sort priority: active first, done last ─────────────
// const STATUS_ORDER = {
//   InConsultation: 1,
//   CheckedIn:      2,
//   Confirmed:      3,
//   Booked:         4,
//   Completed:      5,
//   NoShow:         6,
//   Cancelled:      7,
//   Rescheduled:    8,
// };
// const statusPriority = (status) => STATUS_ORDER[status] ?? 99;

// const statusPillClass = (s) => `hms-status-pill hms-status-${(s || '').toLowerCase()}`;
// const typePillClass = (t) => {
//   if (t === 'WalkIn')    return 'hms-appt-type-pill walkin';
//   if (t === 'FollowUp')  return 'hms-appt-type-pill followup';
//   if (t === 'Emergency') return 'hms-appt-type-pill emergency';
//   return 'hms-appt-type-pill';
// };

// const AppointmentListPage = () => {
//   const navigate = useNavigate();
//   const { currentUser } = useAuth();

//   const [items, setItems]               = useState([]);
//   const [total, setTotal]               = useState(0);
//   const [page, setPage]                 = useState(1);
//   const [loading, setLoading]           = useState(false);
//   const [error, setError]               = useState('');
//   const [showBooking, setShowBooking]   = useState(false);
//   const [detailAppt, setDetailAppt]     = useState(null);

//   const load = async (req) => {
//     setLoading(true); setError('');
//     try {
//       const request = { page: req?.page ?? page, pageSize: 20, ...req };
      
//       // ✅ Direct API call
//       const res = await api.post('/api/hms/appointments/search', request);

//       // ✅ Sort: active statuses first, done ones last
//       const sorted = (res.data.items || []).sort((a, b) => {
//         const pa = statusPriority(a.status);
//         const pb = statusPriority(b.status);
//         if (pa !== pb) return pa - pb;
//         return (a.slotStart || '').localeCompare(b.slotStart || '');
//       });

//       setItems(sorted);
//       setTotal(res.data.total || 0);
//       setPage(res.data.page || 1);
//     } catch (e) {
//       setError(e?.response?.data?.error || 'Failed to load appointments.');
//     } finally {
//       setLoading(false);
//     }
//   };

//   useEffect(() => {
//     load({ page: 1, date: new Date().toISOString().slice(0, 10) });
//     /* eslint-disable-next-line */
//   }, []);

//   const openDetails = async (id) => {
//     try {
//       // ✅ Direct API call
//       const res = await api.get(`/api/hms/appointments/${id}`);
//       setDetailAppt(res.data);
//     } catch (e) {
//       alert(e?.response?.data?.error || 'Failed to load details.');
//     }
//   };

//   const totalPages = Math.max(1, Math.ceil(total / 20));

//   return (
//     <div style={{ display: 'flex', minHeight: '100vh', background: '#f8fafc' }}>
//       <HmsSidebar currentUser={currentUser} />
//       <div style={{ flex: 1, minWidth: 0, overflow: 'auto' }}>
//         <div className="hms-patient-page">

//           <div className="hms-page-header">
//             <div>
//               <h2 className="hms-page-title">Appointments</h2>
//               <p className="hms-page-subtitle">{total} appointment{total === 1 ? '' : 's'} found</p>
//             </div>
//             <div style={{ display: 'flex', gap: 8 }}>
//               <button className="hms-btn hms-btn-secondary" onClick={() => navigate('/hms/frontdesk/walkin')}>
//                 <FaUserPlus /> Walk-in
//               </button>
//               <button className="hms-btn hms-btn-primary" onClick={() => setShowBooking(true)}>
//                 <FaPlus /> New Appointment
//               </button>
//             </div>
//           </div>

//           <div className="hms-card">
//             <AppointmentSearchBar onSearch={load} loading={loading} />

//             {error && <div className="hms-alert hms-alert-error">{error}</div>}

//             {loading ? (
//               <div className="hms-empty">Loading appointments...</div>
//             ) : items.length === 0 ? (
//               <div className="hms-empty">No appointments found.</div>
//             ) : (
//               <>
//                 <div className="hms-table-responsive">
//                   <div style={{ minWidth: 900 }}>
//                     {items.map(a => (
//                       <div key={a.id} className="hms-appt-row">
//                         <div className="hms-appt-time">{a.slotStart?.slice(0, 5)}</div>
//                         <div>
//                           <div className="hms-appt-patient-name">{a.patientName}</div>
//                           <div className="hms-appt-patient-uhid">{a.patientUhid}</div>
//                         </div>
//                         <div>
//                           <div className="hms-appt-doctor">{a.doctorName}</div>
//                           <div className="hms-appt-doctor-sub">
//                             {a.queueTokenDisplay && `Token ${a.queueTokenDisplay}`}
//                           </div>
//                         </div>
//                         <div><span className={typePillClass(a.type)}>{a.type}</span></div>
//                         <div><span className={statusPillClass(a.status)}>{a.status}</span></div>
//                         <div className="hms-appt-actions">
//                           <button className="hms-btn hms-btn-secondary hms-btn-sm"
//                                   onClick={() => openDetails(a.id)}>
//                             <FaEye /> View
//                           </button>
//                         </div>
//                       </div>
//                     ))}
//                   </div>
//                 </div>

//                 <div className="hms-pagination">
//                   <div>Page {page} of {totalPages}</div>
//                   <div className="hms-pagination-buttons">
//                     <button className="hms-btn hms-btn-secondary hms-btn-sm"
//                             disabled={page <= 1 || loading}
//                             onClick={() => load({ page: page - 1 })}>Prev</button>
//                     <button className="hms-btn hms-btn-secondary hms-btn-sm"
//                             disabled={page >= totalPages || loading}
//                             onClick={() => load({ page: page + 1 })}>Next</button>
//                   </div>
//                 </div>
//               </>
//             )}
//           </div>
//         </div>
//       </div>

//       {showBooking && (
//         <AppointmentBookingModal
//           onClose={() => setShowBooking(false)}
//           onCreated={() => load({ page })}
//         />
//       )}
//       {detailAppt && (
//         <AppointmentDetailsModal
//           appointment={detailAppt}
//           onClose={() => setDetailAppt(null)}
//           onChanged={() => load({ page })}
//         />
//       )}
//     </div>
//   );
// };

// export default AppointmentListPage;

//------------------------------------------------------------end1

import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { FaPlus, FaEye, FaUserPlus, FaPlay } from 'react-icons/fa';
import api from '../../../components/services/api'; // ✅ Direct API import
import AppointmentSearchBar from './AppointmentSearchBar';
import AppointmentBookingModal from './AppointmentBookingModal';
import AppointmentDetailsModal from './AppointmentDetailsModal';
import HmsSidebar from '../dashboard/hmsSidebar';
import { useAuth } from '../../../context/AuthContext';
import '../patients/patientStyles.css';
import './appointmentStyles.css';

// ─── Sort priority: active first, done last ─────────────
const STATUS_ORDER = {
  InConsultation: 1,
  CheckedIn:      2,
  Confirmed:      3,
  Booked:         4,
  Completed:      5,
  NoShow:         6,
  Cancelled:      7,
  Rescheduled:    8,
};
const statusPriority = (status) => STATUS_ORDER[status] ?? 99;

const statusPillClass = (s) => `hms-status-pill hms-status-${(s || '').toLowerCase()}`;
const typePillClass = (t) => {
  if (t === 'WalkIn')    return 'hms-appt-type-pill walkin';
  if (t === 'FollowUp')  return 'hms-appt-type-pill followup';
  if (t === 'Emergency') return 'hms-appt-type-pill emergency';
  return 'hms-appt-type-pill';
};

const AppointmentListPage = () => {
  const navigate = useNavigate();
  const { currentUser } = useAuth();

  const [items, setItems]               = useState([]);
  const [total, setTotal]               = useState(0);
  const [page, setPage]                 = useState(1);
  const [loading, setLoading]           = useState(false);
  const [error, setError]               = useState('');
  const [showBooking, setShowBooking]   = useState(false);
  const [detailAppt, setDetailAppt]     = useState(null);

  const load = async (req) => {
    setLoading(true); setError('');
    try {
      const request = { page: req?.page ?? page, pageSize: 20, ...req };

      // ✅ Direct API call
      const res = await api.post('/api/hms/appointments/search', request);

      // ✅ Sort: active statuses first, done ones last
      const sorted = (res.data.items || []).sort((a, b) => {
        const pa = statusPriority(a.status);
        const pb = statusPriority(b.status);
        if (pa !== pb) return pa - pb;
        return (a.slotStart || '').localeCompare(b.slotStart || '');
      });

      setItems(sorted);
      setTotal(res.data.total || 0);
      setPage(res.data.page || 1);
    } catch (e) {
      setError(e?.response?.data?.error || 'Failed to load appointments.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    load({ page: 1, date: new Date().toISOString().slice(0, 10) });
    /* eslint-disable-next-line */
  }, []);

  const openDetails = async (id) => {
    try {
      // ✅ Direct API call
      const res = await api.get(`/api/hms/appointments/${id}`);
      setDetailAppt(res.data);
    } catch (e) {
      alert(e?.response?.data?.error || 'Failed to load details.');
    }
  };

  // ✅ Start / Resume consultation
  const startConsultation = (a) => {
    // If the search response already includes an encounterId, jump straight to the workspace.
    // Otherwise go through the launcher which creates-or-returns the encounter idempotently.
    if (a.encounterId) {
      navigate(`/hms/clinical/consultation/${a.encounterId}`);
    } else {
      navigate(`/hms/clinical/consultation/new?appointmentId=${a.id}`);
    }
  };

  const totalPages = Math.max(1, Math.ceil(total / 20));

  return (
    <div style={{ display: 'flex', minHeight: '100vh', background: '#f8fafc' }}>
      <HmsSidebar currentUser={currentUser} />
      <div style={{ flex: 1, minWidth: 0, overflow: 'auto' }}>
        <div className="hms-patient-page">

          <div className="hms-page-header">
            <div>
              <h2 className="hms-page-title">Appointments</h2>
              <p className="hms-page-subtitle">{total} appointment{total === 1 ? '' : 's'} found</p>
            </div>
            <div style={{ display: 'flex', gap: 8 }}>
              <button className="hms-btn hms-btn-secondary" onClick={() => navigate('/hms/frontdesk/walkin')}>
                <FaUserPlus /> Walk-in
              </button>
              <button className="hms-btn hms-btn-primary" onClick={() => setShowBooking(true)}>
                <FaPlus /> New Appointment
              </button>
            </div>
          </div>

          <div className="hms-card">
            <AppointmentSearchBar onSearch={load} loading={loading} />

            {error && <div className="hms-alert hms-alert-error">{error}</div>}

            {loading ? (
              <div className="hms-empty">Loading appointments...</div>
            ) : items.length === 0 ? (
              <div className="hms-empty">No appointments found.</div>
            ) : (
              <>
                <div className="hms-table-responsive">
                  <div style={{ minWidth: 900 }}>
                    {items.map(a => {
                      const canStart = a.status === 'CheckedIn' || a.status === 'InConsultation';
                      return (
                        <div key={a.id} className="hms-appt-row">
                          <div className="hms-appt-time">{a.slotStart?.slice(11, 16) || a.slotStart?.slice(0, 5)}</div>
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
                          <div><span className={typePillClass(a.type)}>{a.type}</span></div>
                          <div><span className={statusPillClass(a.status)}>{a.status}</span></div>
                          <div className="hms-appt-actions">
                            <button className="hms-btn hms-btn-secondary hms-btn-sm"
                                    onClick={() => openDetails(a.id)}>
                              <FaEye /> View
                            </button>
                            {canStart && (
                              <button className="hms-btn hms-btn-primary hms-btn-sm"
                                      onClick={() => startConsultation(a)}>
                                <FaPlay /> {a.status === 'InConsultation' ? 'Resume' : 'Start'}
                              </button>
                            )}
                          </div>
                        </div>
                      );
                    })}
                  </div>
                </div>

                <div className="hms-pagination">
                  <div>Page {page} of {totalPages}</div>
                  <div className="hms-pagination-buttons">
                    <button className="hms-btn hms-btn-secondary hms-btn-sm"
                            disabled={page <= 1 || loading}
                            onClick={() => load({ page: page - 1 })}>Prev</button>
                    <button className="hms-btn hms-btn-secondary hms-btn-sm"
                            disabled={page >= totalPages || loading}
                            onClick={() => load({ page: page + 1 })}>Next</button>
                  </div>
                </div>
              </>
            )}
          </div>
        </div>
      </div>

      {showBooking && (
        <AppointmentBookingModal
          onClose={() => setShowBooking(false)}
          onCreated={() => load({ page })}
        />
      )}
      {detailAppt && (
        <AppointmentDetailsModal
          appointment={detailAppt}
          onClose={() => setDetailAppt(null)}
          onChanged={() => load({ page })}
        />
      )}
    </div>
  );
};

export default AppointmentListPage;