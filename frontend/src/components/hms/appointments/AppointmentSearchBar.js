import React, { useState, useEffect } from 'react';
import { FaSearch, FaTimes } from 'react-icons/fa';
import api from '../../../components/services/api'; // ✅ Direct API import

// Local enums to remove dependency on appointmentService.js
const AppointmentStatus = {
  Booked: 'Booked', Confirmed: 'Confirmed', CheckedIn: 'CheckedIn',
  InConsultation: 'InConsultation', Completed: 'Completed',
  Cancelled: 'Cancelled', NoShow: 'NoShow', Rescheduled: 'Rescheduled',
};

const AppointmentType = {
  Scheduled: 'Scheduled', WalkIn: 'WalkIn', FollowUp: 'FollowUp',
  Emergency: 'Emergency', Teleconsult: 'Teleconsult',
};

const AppointmentSearchBar = ({ onSearch, loading }) => {
  const [query, setQuery]       = useState('');
  const [date, setDate]         = useState(new Date().toISOString().slice(0, 10));
  const [doctorId, setDoctorId] = useState('');
  const [status, setStatus]     = useState('');
  const [type, setType]         = useState('');
  const [doctors, setDoctors]   = useState([]);
  const [showMore, setShowMore] = useState(false);

  useEffect(() => {
    // ✅ Direct API call to get active doctors
    api.post('/api/hms/doctors/search', { page: 1, pageSize: 200, isActive: true })
      .then(res => setDoctors(res.data.items || []))
      .catch(() => {});
  }, []);

  const buildRequest = () => {
    const req = { page: 1, pageSize: 20 };
    if (query.trim()) req.query = query.trim();
    if (date) req.date = date;
    if (doctorId) req.doctorId = Number(doctorId);
    if (status) req.status = status;
    if (type) req.type = type;
    return req;
  };

  const submit = (e) => { 
    e.preventDefault(); 
    onSearch(buildRequest()); 
  };

  const reset = () => {
    setQuery(''); 
    setDoctorId(''); 
    setStatus(''); 
    setType('');
    setDate(new Date().toISOString().slice(0, 10));
    onSearch({ page: 1, pageSize: 20, date: new Date().toISOString().slice(0, 10) });
  };

  return (
    <form onSubmit={submit} className="hms-search-bar">
      <div style={{ flex: 2, minWidth: 220 }}>
        <input className="hms-input" placeholder="Patient name, UHID, phone..."
               value={query} onChange={(e) => setQuery(e.target.value)} />
      </div>
      <div style={{ minWidth: 150 }}>
        <input type="date" className="hms-input" value={date}
               onChange={(e) => setDate(e.target.value)} />
      </div>
      <button type="submit" className="hms-btn hms-btn-primary" disabled={loading}>
        <FaSearch /> Search
      </button>
      <button type="button" className="hms-btn hms-btn-secondary"
              onClick={() => setShowMore(s => !s)}>
        {showMore ? 'Less' : 'More Filters'}
      </button>
      <button type="button" className="hms-btn hms-btn-secondary" onClick={reset}>
        <FaTimes /> Reset
      </button>

      {showMore && (
        <div style={{ flexBasis: '100%', marginTop: 12 }}>
          <div className="hms-form-row">
            <div className="hms-form-group">
              <label className="hms-label">Doctor</label>
              <select className="hms-select" value={doctorId} onChange={(e) => setDoctorId(e.target.value)}>
                <option value="">All doctors</option>
                {doctors.map(d => <option key={d.id} value={d.id}>{d.fullName}</option>)}
              </select>
            </div>
            <div className="hms-form-group">
              <label className="hms-label">Status</label>
              <select className="hms-select" value={status} onChange={(e) => setStatus(e.target.value)}>
                <option value="">Any</option>
                {Object.keys(AppointmentStatus).map(k => <option key={k} value={k}>{k}</option>)}
              </select>
            </div>
            <div className="hms-form-group">
              <label className="hms-label">Type</label>
              <select className="hms-select" value={type} onChange={(e) => setType(e.target.value)}>
                <option value="">Any</option>
                {Object.keys(AppointmentType).map(k => <option key={k} value={k}>{k}</option>)}
              </select>
            </div>
          </div>
        </div>
      )}
    </form>
  );
};

export default AppointmentSearchBar;