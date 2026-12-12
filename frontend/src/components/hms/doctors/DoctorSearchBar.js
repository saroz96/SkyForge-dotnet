import React, { useState } from 'react';
import { FaSearch, FaTimes } from 'react-icons/fa';

// Local enums to replace doctorService imports
const DoctorType = { 
  FullTime: 'FullTime', 
  PartTime: 'PartTime', 
  Visiting: 'Visiting', 
  Consultant: 'Consultant', 
  Resident: 'Resident' 
};

const Gender = { 
  Unknown: 'Unknown', 
  Male: 'Male', 
  Female: 'Female', 
  Other: 'Other' 
};

const DoctorSearchBar = ({ onSearch, loading, departments = [] }) => {
  const [query, setQuery] = useState('');
  const [filters, setFilters] = useState({
    departmentId: '', doctorType: '', isActive: '', gender: '',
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
      if (v === '' || v == null) return;
      if (k === 'departmentId') req.departmentId = Number(v);
      else if (k === 'isActive') req.isActive = v === 'true';
      else if (k === 'doctorType') req.doctorType = v;
      else if (k === 'gender') req.gender = v;
    });
    return req;
  };

  const handleSubmit = (e) => {
    e.preventDefault();
    onSearch(buildRequest(), true);
  };

  const handleReset = () => {
    setQuery('');
    setFilters({ departmentId: '', doctorType: '', isActive: '', gender: '' });
    onSearch({ page: 1, pageSize: 20 }, true);
  };

  return (
    <form onSubmit={handleSubmit} className="hms-search-bar">
      <div style={{ flex: 2, minWidth: 240 }}>
        <input
          type="text"
          className="hms-input"
          placeholder="Search by name, code, phone, email..."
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
              <label className="hms-label">Department</label>
              <select className="hms-select" name="departmentId" value={filters.departmentId} onChange={handleChange}>
                <option value="">All</option>
                {departments.map(d => <option key={d.id} value={d.id}>{d.name}</option>)}
              </select>
            </div>
            <div className="hms-form-group">
              <label className="hms-label">Doctor Type</label>
              <select className="hms-select" name="doctorType" value={filters.doctorType} onChange={handleChange}>
                <option value="">Any</option>
                {Object.keys(DoctorType).map(k => <option key={k} value={k}>{k}</option>)}
              </select>
            </div>
            <div className="hms-form-group">
              <label className="hms-label">Status</label>
              <select className="hms-select" name="isActive" value={filters.isActive} onChange={handleChange}>
                <option value="">Any</option>
                <option value="true">Active</option>
                <option value="false">Inactive</option>
              </select>
            </div>
            <div className="hms-form-group">
              <label className="hms-label">Gender</label>
              <select className="hms-select" name="gender" value={filters.gender} onChange={handleChange}>
                <option value="">Any</option>
                {Object.keys(Gender).map(k => <option key={k} value={k}>{k}</option>)}
              </select>
            </div>
          </div>
        </div>
      )}
    </form>
  );
};

export default DoctorSearchBar;