import React from 'react';
import { FaHistory, FaPills, FaExclamationTriangle, FaHeartbeat } from 'react-icons/fa';

const PatientHistorySidebar = ({ encounter }) => {
  if (!encounter) return null;

  // These fields will come from the encounter response once we add
  // previous encounters, allergies, current meds to the DTO.
  // For now, show placeholders if empty.

  const previousVisits = encounter.previousVisits || [];
  const allergies = encounter.allergies || [];
  const currentMeds = encounter.currentMedications || [];
  const chronicConditions = encounter.chronicConditions || [];

  return (
    <div className="hms-history-sidebar">
      {/* Allergies */}
      <div className="hms-history-card">
        <div className="hms-history-card-title">
          <span><FaExclamationTriangle style={{ color: '#dc2626', marginRight: 4 }} /> Allergies</span>
        </div>
        {allergies.length === 0 ? (
          <div className="hms-history-empty">No known allergies.</div>
        ) : (
          <div>
            {allergies.map((a, i) => (
              <span key={i} className="hms-allergy-tag">{a}</span>
            ))}
          </div>
        )}
      </div>

      {/* Chronic Conditions */}
      <div className="hms-history-card">
        <div className="hms-history-card-title">
          <span><FaHeartbeat style={{ color: '#0891b2', marginRight: 4 }} /> Chronic Conditions</span>
        </div>
        {chronicConditions.length === 0 ? (
          <div className="hms-history-empty">None recorded.</div>
        ) : (
          chronicConditions.map((c, i) => (
            <div key={i} className="hms-history-item">
              <div className="hms-history-item-main">{c.name || c}</div>
            </div>
          ))
        )}
      </div>

      {/* Current Medications */}
      <div className="hms-history-card">
        <div className="hms-history-card-title">
          <span><FaPills style={{ color: '#7c3aed', marginRight: 4 }} /> Current Medications</span>
        </div>
        {currentMeds.length === 0 ? (
          <div className="hms-history-empty">None recorded.</div>
        ) : (
          currentMeds.map((m, i) => (
            <div key={i} className="hms-history-item">
              <div className="hms-history-item-main">{m.medicationName || m}</div>
              {m.dose && <div className="hms-history-item-sub">{m.dose} {m.frequency && `• ${m.frequency}`}</div>}
            </div>
          ))
        )}
      </div>

      {/* Previous Visits */}
      <div className="hms-history-card">
        <div className="hms-history-card-title">
          <span><FaHistory style={{ color: '#0e7490', marginRight: 4 }} /> Recent Visits</span>
        </div>
        {previousVisits.length === 0 ? (
          <div className="hms-history-empty">First visit.</div>
        ) : (
          previousVisits.slice(0, 5).map((v, i) => (
            <div key={i} className="hms-history-item">
              <div className="hms-history-item-date">{new Date(v.encounterDate).toLocaleDateString()}</div>
              <div className="hms-history-item-main">{v.chiefComplaint || 'Visit'}</div>
              {v.diagnosis && <div className="hms-history-item-sub">{v.diagnosis}</div>}
            </div>
          ))
        )}
      </div>
    </div>
  );
};

export default PatientHistorySidebar;