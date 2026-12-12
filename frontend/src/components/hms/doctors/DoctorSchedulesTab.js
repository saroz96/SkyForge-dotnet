import React, { useEffect, useState } from 'react';
import { FaPlus, FaTrash, FaClock } from 'react-icons/fa';
import api from '../../../components/services/api'; // ✅ Direct API import

const DAYS = ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'];

const emptySlot = (day = 0) => ({
  dayOfWeek: day,
  startTime: '09:00',
  endTime: '12:00',
  slotDurationMinutes: 15,
  maxPatients: 20,
  roomNumber: '',
  location: '',
});

const DoctorSchedulesTab = ({ doctor, onChanged }) => {
  const [schedules, setSchedules] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const [modal, setModal] = useState(null);   // null | { mode, data, id? }

  const load = async () => {
    setLoading(true);
    try {
      // ✅ Direct API call
      const res = await api.get(`/api/hms/doctors/${doctor.id}/schedules`);
      setSchedules(res.data || []);
    } catch (e) {
      setError(e?.response?.data?.error || 'Failed to load schedules');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { load(); /* eslint-disable-next-line */ }, [doctor.id]);

  const openAdd = (day) => setModal({ mode: 'add', data: emptySlot(day) });
  const openEdit = (slot) => setModal({
    mode: 'edit',
    id: slot.id,
    data: {
      dayOfWeek: slot.dayOfWeek,
      startTime: toHHMM(slot.startTime),
      endTime: toHHMM(slot.endTime),
      slotDurationMinutes: slot.slotDurationMinutes,
      maxPatients: slot.maxPatients,
      roomNumber: slot.roomNumber || '',
      location: '',
    },
  });

  const toHHMM = (t) => {
    if (!t) return '00:00';
    if (typeof t === 'string') return t.length >= 5 ? t.slice(0, 5) : t;
    return `${String(t.hours ?? t.Hours ?? 0).padStart(2, '0')}:${String(t.minutes ?? t.Minutes ?? 0).padStart(2, '0')}`;
  };

  const submit = async () => {
    setError('');
    try {
      const req = {
        dayOfWeek: modal.data.dayOfWeek,
        startTime: modal.data.startTime + ':00',
        endTime: modal.data.endTime + ':00',
        slotDurationMinutes: Number(modal.data.slotDurationMinutes),
        maxPatients: Number(modal.data.maxPatients),
        roomNumber: modal.data.roomNumber || null,
        location: modal.data.location || null,
      };
      
      // ✅ Direct API calls
      if (modal.mode === 'add') {
        await api.post(`/api/hms/doctors/${doctor.id}/schedules`, req);
      } else {
        await api.put(`/api/hms/doctors/${doctor.id}/schedules/${modal.id}`, req);
      }
      
      setModal(null);
      await load();
      onChanged?.();
    } catch (e) {
      setError(e?.response?.data?.error || 'Save failed');
    }
  };

  const remove = async (slot) => {
    if (!window.confirm(`Delete ${DAYS[slot.dayOfWeek]} ${toHHMM(slot.startTime)}–${toHHMM(slot.endTime)} slot?`)) return;
    try {
      // ✅ Direct API call
      await api.delete(`/api/hms/doctors/${doctor.id}/schedules/${slot.id}`);
      await load();
      onChanged?.();
    } catch (e) {
      alert(e?.response?.data?.error || 'Delete failed');
    }
  };

  return (
    <div>
      <div className="hms-detail-section">
        <div className="hms-detail-section-title" style={{ display: 'flex', justifyContent: 'space-between' }}>
          <span>Weekly Schedule</span>
          <button className="hms-btn hms-btn-primary hms-btn-sm" onClick={() => openAdd(0)}>
            <FaPlus /> Add Slot
          </button>
        </div>
      </div>

      {error && <div className="hms-alert hms-alert-error">{error}</div>}
      {loading && <div className="hms-empty">Loading schedules...</div>}

      {!loading && (
        <div className="hms-schedule-grid">
          <div className="hms-schedule-header"></div>
          {DAYS.map(d => (
            <div key={d} className="hms-schedule-header">{d.slice(0, 3)}</div>
          ))}

          <div className="hms-schedule-header" style={{ textAlign: 'right', paddingRight: 8 }}>
            <FaClock size={11} style={{ marginRight: 4, verticalAlign: 'middle' }} />
          </div>
          {DAYS.map((d, dayIdx) => {
            const slots = schedules.filter(s => Number(s.dayOfWeek) === dayIdx);
            return (
              <div key={dayIdx} className="hms-schedule-cell">
                {slots.map(s => (
                  <div
                    key={s.id}
                    className={`hms-schedule-slot ${s.status === 'Inactive' ? 'inactive' : ''}`}
                    onClick={() => openEdit(s)}
                    title={`${toHHMM(s.startTime)}–${toHHMM(s.endTime)}${s.roomNumber ? ' · Room ' + s.roomNumber : ''}`}
                  >
                    <span>{toHHMM(s.startTime)}–{toHHMM(s.endTime)}</span>
                    <FaTrash
                      size={9}
                      onClick={(e) => { e.stopPropagation(); remove(s); }}
                      style={{ cursor: 'pointer', opacity: 0.7 }}
                    />
                  </div>
                ))}
                <button
                  className="hms-btn hms-btn-secondary hms-btn-sm"
                  style={{ padding: '1px 6px', fontSize: 10 }}
                  onClick={() => openAdd(dayIdx)}
                  title="Add slot"
                >
                  <FaPlus size={8} />
                </button>
              </div>
            );
          })}
        </div>
      )}

      {/* Inline modal */}
      {modal && (
        <div className="hms-modal-backdrop" onClick={() => setModal(null)}>
          <div className="hms-modal" onClick={(e) => e.stopPropagation()}>
            <h3 className="hms-modal-title">
              {modal.mode === 'add' ? 'Add Schedule Slot' : 'Edit Schedule Slot'}
            </h3>
            <div className="hms-form-row">
              <div className="hms-form-group">
                <label className="hms-label">Day</label>
                <select className="hms-select" value={modal.data.dayOfWeek}
                        onChange={(e) => setModal({ ...modal, data: { ...modal.data, dayOfWeek: Number(e.target.value) } })}>
                  {DAYS.map((d, i) => <option key={i} value={i}>{d}</option>)}
                </select>
              </div>
              <div className="hms-form-group">
                <label className="hms-label">Start Time</label>
                <input type="time" className="hms-input" value={modal.data.startTime}
                       onChange={(e) => setModal({ ...modal, data: { ...modal.data, startTime: e.target.value } })} />
              </div>
              <div className="hms-form-group">
                <label className="hms-label">End Time</label>
                <input type="time" className="hms-input" value={modal.data.endTime}
                       onChange={(e) => setModal({ ...modal, data: { ...modal.data, endTime: e.target.value } })} />
              </div>
              <div className="hms-form-group">
                <label className="hms-label">Slot Duration (min)</label>
                <input type="number" className="hms-input" value={modal.data.slotDurationMinutes}
                       onChange={(e) => setModal({ ...modal, data: { ...modal.data, slotDurationMinutes: e.target.value } })} />
              </div>
              <div className="hms-form-group">
                <label className="hms-label">Max Patients</label>
                <input type="number" className="hms-input" value={modal.data.maxPatients}
                       onChange={(e) => setModal({ ...modal, data: { ...modal.data, maxPatients: e.target.value } })} />
              </div>
              <div className="hms-form-group">
                <label className="hms-label">Room</label>
                <input className="hms-input" value={modal.data.roomNumber}
                       onChange={(e) => setModal({ ...modal, data: { ...modal.data, roomNumber: e.target.value } })} />
              </div>
            </div>
            <div className="hms-modal-actions">
              <button className="hms-btn hms-btn-secondary" onClick={() => setModal(null)}>Cancel</button>
              <button className="hms-btn hms-btn-primary" onClick={submit}>
                {modal.mode === 'add' ? 'Add Slot' : 'Save Changes'}
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default DoctorSchedulesTab;