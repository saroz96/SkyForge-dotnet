import React from 'react';
import { FaPhone, FaEnvelope, FaMapMarkerAlt, FaIdCard, FaAward } from 'react-icons/fa';

const Item = ({ label, value }) => (
  <div>
    <div className="hms-detail-item-label">{label}</div>
    <div className="hms-detail-item-value">{value || '—'}</div>
  </div>
);

const DoctorOverviewTab = ({ doctor }) => {
  const primaryDept = doctor.departments?.find(d => d.isPrimary)?.departmentName;
  const otherDepts  = (doctor.departments || []).filter(d => !d.isPrimary);

  return (
    <div>
      {/* Quick stats */}
      <div className="hms-stat-grid">
        <div className="hms-stat-tile">
          <div className="hms-stat-tile-label">Consultation Fee</div>
          <div className="hms-stat-tile-value">Rs {Number(doctor.consultationFee || 0).toLocaleString()}</div>
        </div>
        <div className="hms-stat-tile">
          <div className="hms-stat-tile-label">Experience</div>
          <div className="hms-stat-tile-value">
            {doctor.experienceYears || 0}<small>years</small>
          </div>
        </div>
        <div className="hms-stat-tile">
          <div className="hms-stat-tile-label">Doctor Type</div>
          <div className="hms-stat-tile-value" style={{ fontSize: 15 }}>{doctor.doctorType}</div>
        </div>
        <div className="hms-stat-tile">
          <div className="hms-stat-tile-label">Commission</div>
          <div className="hms-stat-tile-value">
            {doctor.defaultCommissionPercent || 0}<small>%</small>
          </div>
        </div>
      </div>

      {/* Demographics */}
      <div className="hms-detail-section">
        <div className="hms-detail-section-title">Demographics</div>
        <div className="hms-detail-grid">
          <Item label="First Name"      value={doctor.firstName} />
          <Item label="Middle Name"     value={doctor.middleName} />
          <Item label="Last Name"       value={doctor.lastName} />
          <Item label="Gender"          value={doctor.gender} />
          <Item label="Date of Birth"   value={doctor.dateOfBirth ? new Date(doctor.dateOfBirth).toLocaleDateString() : null} />
          <Item label="Joining Date"    value={doctor.joiningDate ? new Date(doctor.joiningDate).toLocaleDateString() : null} />
        </div>
      </div>

      {/* Professional */}
      <div className="hms-detail-section">
        <div className="hms-detail-section-title">Professional</div>
        <div className="hms-detail-grid">
          <Item label="Qualification"       value={doctor.qualification} />
          <Item label="Specialization"      value={doctor.specialization} />
          <Item label="Registration No."    value={doctor.registrationNumber} />
          <Item label="Registration Valid"  value={doctor.registrationValidUntil ? new Date(doctor.registrationValidUntil).toLocaleDateString() : null} />
          <Item label="Languages"           value={doctor.languagesSpoken} />
        </div>
        {doctor.bio && (
          <div style={{ marginTop: 12 }}>
            <div className="hms-detail-item-label">Bio</div>
            <div style={{ fontSize: 13, color: '#0f172a', marginTop: 2 }}>{doctor.bio}</div>
          </div>
        )}
      </div>

      {/* Contact */}
      <div className="hms-detail-section">
        <div className="hms-detail-section-title">Contact</div>
        <div className="hms-detail-grid">
          <div>
            <div className="hms-detail-item-label">Primary Phone</div>
            <div className="hms-detail-item-value">
              <FaPhone size={11} style={{ marginRight: 6, color: '#0e7490' }} />
              {doctor.primaryPhone || '—'}
            </div>
          </div>
          <div>
            <div className="hms-detail-item-label">Email</div>
            <div className="hms-detail-item-value">
              <FaEnvelope size={11} style={{ marginRight: 6, color: '#0e7490' }} />
              {doctor.email || '—'}
            </div>
          </div>
          <div>
            <div className="hms-detail-item-label">Address</div>
            <div className="hms-detail-item-value">
              <FaMapMarkerAlt size={11} style={{ marginRight: 6, color: '#0e7490' }} />
              {[doctor.address, doctor.city, doctor.district].filter(Boolean).join(', ') || '—'}
            </div>
          </div>
        </div>
      </div>

      {/* Departments */}
      <div className="hms-detail-section">
        <div className="hms-detail-section-title">Departments</div>
        {(!doctor.departments || doctor.departments.length === 0) ? (
          <div className="hms-empty">Not assigned to any department yet.</div>
        ) : (
          <div>
            {primaryDept && <span className="hms-dept-pill primary">{primaryDept} (Primary)</span>}
            {otherDepts.map(d => (
              <span key={d.departmentId} className="hms-dept-pill">{d.departmentName}</span>
            ))}
          </div>
        )}
      </div>

      {/* Bank */}
      {doctor.bankName && (
        <div className="hms-detail-section">
          <div className="hms-detail-section-title">Bank Details</div>
          <div className="hms-detail-grid">
            <Item label="Bank"        value={doctor.bankName} />
            <Item label="Account No." value={doctor.bankAccountNumber} />
          </div>
        </div>
      )}

      {/* Fees */}
      <div className="hms-detail-section">
        <div className="hms-detail-section-title">Fees</div>
        <div className="hms-detail-grid">
          <Item label="Consultation Fee" value={`Rs ${Number(doctor.consultationFee || 0).toLocaleString()}`} />
          <Item label="Follow-up Fee"    value={`Rs ${Number(doctor.followUpFee || 0).toLocaleString()}`} />
          <Item label="Emergency Fee"    value={`Rs ${Number(doctor.emergencyFee || 0).toLocaleString()}`} />
          <Item label="Teleconsult Fee"  value={`Rs ${Number(doctor.teleconsultFee || 0).toLocaleString()}`} />
        </div>
      </div>
    </div>
  );
};

export default DoctorOverviewTab;