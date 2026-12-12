import React from 'react';
import { FaUser, FaBirthdayCake, FaTint, FaExclamationTriangle } from 'react-icons/fa';

const calcAge = (dob) => {
  if (!dob) return null;
  const birth = new Date(dob);
  const ageDiff = Date.now() - birth.getTime();
  const ageDate = new Date(ageDiff);
  return Math.abs(ageDate.getUTCFullYear() - 1970);
};

const PatientClinicalHeader = ({ encounter }) => {
  if (!encounter) return null;

  const hasAllergies = encounter.allergies && encounter.allergies.length > 0;
  const isSensitive = encounter.isSensitiveRecord;

  return (
    <div className="hms-patient-banner">
      <div>
        <div className="hms-patient-banner-name">{encounter.patientName}</div>
        <div className="hms-patient-banner-sub">
          <span><FaUser /> {encounter.patientUhid}</span>
          {encounter.dateOfBirth && (
            <span><FaBirthdayCake /> {calcAge(encounter.dateOfBirth)} y</span>
          )}
          {encounter.gender && <span>{encounter.gender}</span>}
          {encounter.bloodGroup && encounter.bloodGroup !== 'Unknown' && (
            <span><FaTint /> {encounter.bloodGroup}</span>
          )}
        </div>
      </div>

      <div style={{ display: 'flex', gap: 8, flexWrap: 'wrap' }}>
        {isSensitive && (
          <span className="hms-patient-banner-alert">
            <FaExclamationTriangle /> Sensitive
          </span>
        )}
        {hasAllergies && (
          <span className="hms-patient-banner-alert danger">
            <FaExclamationTriangle /> {encounter.allergies.length} Allerg{encounter.allergies.length === 1 ? 'y' : 'ies'}
          </span>
        )}
        <span style={{ opacity: 0.9, fontSize: 12, alignSelf: 'center' }}>
          {new Date(encounter.encounterDate).toLocaleDateString()}
        </span>
      </div>
    </div>
  );
};

export default PatientClinicalHeader;