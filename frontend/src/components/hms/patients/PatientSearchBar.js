import React, { useState } from 'react';
import { FaSearch, FaTimes } from 'react-icons/fa';

// Local enums to replace patientService imports
const Gender = { Unknown: 'Unknown', Male: 'Male', Female: 'Female', Other: 'Other' };
const PatientStatus = { Active: 'Active', Inactive: 'Inactive', Deceased: 'Deceased', Merged: 'Merged' };

const PatientSearchBar = ({ onSearch, loading }) => {
  const [query, setQuery] = useState('');
  const [filters, setFilters] = useState({
    uhid: '', firstName: '', lastName: '', phone: '', email: '',
    gender: '', status: '', dobFrom: '', dobTo: '',
  });
  const [showFilters, setShowFilters] = useState(false);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFilters((p) => ({ ...p, [name]: value }));
  };

  const buildRequest = () => {
    const req = {
      page: 1,
      pageSize: 20,
      query: query.trim() || null,
    };
    Object.entries(filters).forEach(([k, v]) => {
      if (v !== '' && v != null) {
        if (k === 'gender')      req.gender = v;
        else if (k === 'status') req.status = v;
        else                     req[k] = v;
      }
    });
    return req;
  };

  const handleSubmit = (e) => {
    e.preventDefault();
    onSearch(buildRequest(), true);
  };

  const handleReset = () => {
    setQuery('');
    setFilters({
      uhid: '', firstName: '', lastName: '', phone: '', email: '',
      gender: '', status: '', dobFrom: '', dobTo: '',
    });
    onSearch({ page: 1, pageSize: 20 }, true);
  };

  return (
    <form onSubmit={handleSubmit} className="hms-search-bar">
      <div style={{ flex: 2, minWidth: 240 }}>
        <input
          type="text"
          className="hms-input"
          placeholder="Search by UHID, name, phone, email..."
          value={query}
          onChange={(e) => setQuery(e.target.value)}
        />
      </div>

      <button type="submit" className="hms-btn hms-btn-primary" disabled={loading}>
        <FaSearch /> Search
      </button>

      <button type="button" className="hms-btn hms-btn-secondary"
              onClick={() => setShowFilters((s) => !s)}>
        {showFilters ? 'Hide Filters' : 'More Filters'}
      </button>

      <button type="button" className="hms-btn hms-btn-secondary" onClick={handleReset}>
        <FaTimes /> Reset
      </button>

      {showFilters && (
        <div style={{ flexBasis: '100%', marginTop: 12 }}>
          <div className="hms-form-row">
            <div className="hms-form-group">
              <label className="hms-label">UHID</label>
              <input className="hms-input" name="uhid" value={filters.uhid} onChange={handleChange} />
            </div>
            <div className="hms-form-group">
              <label className="hms-label">First Name</label>
              <input className="hms-input" name="firstName" value={filters.firstName} onChange={handleChange} />
            </div>
            <div className="hms-form-group">
              <label className="hms-label">Last Name</label>
              <input className="hms-input" name="lastName" value={filters.lastName} onChange={handleChange} />
            </div>
            <div className="hms-form-group">
              <label className="hms-label">Phone</label>
              <input className="hms-input" name="phone" value={filters.phone} onChange={handleChange} />
            </div>
            <div className="hms-form-group">
              <label className="hms-label">Email</label>
              <input className="hms-input" name="email" value={filters.email} onChange={handleChange} />
            </div>
            <div className="hms-form-group">
              <label className="hms-label">Gender</label>
              <select className="hms-select" name="gender" value={filters.gender} onChange={handleChange}>
                <option value="">Any</option>
                {Object.keys(Gender).map((k) => <option key={k} value={k}>{k}</option>)}
              </select>
            </div>
            <div className="hms-form-group">
              <label className="hms-label">Status</label>
              <select className="hms-select" name="status" value={filters.status} onChange={handleChange}>
                <option value="">Any</option>
                {Object.keys(PatientStatus).map((k) => <option key={k} value={k}>{k}</option>)}
              </select>
            </div>
            <div className="hms-form-group">
              <label className="hms-label">DOB From</label>
              <input type="date" className="hms-input" name="dobFrom" value={filters.dobFrom} onChange={handleChange} />
            </div>
            <div className="hms-form-group">
              <label className="hms-label">DOB To</label>
              <input type="date" className="hms-input" name="dobTo" value={filters.dobTo} onChange={handleChange} />
            </div>
          </div>
        </div>
      )}
    </form>
  );
};

export default PatientSearchBar;