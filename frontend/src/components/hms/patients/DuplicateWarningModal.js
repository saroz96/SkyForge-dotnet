import React from 'react';
import './patientStyles.css';

const DuplicateWarningModal = ({ candidates, onCancel, onContinue }) => {
  if (!candidates || candidates.length === 0) return null;

  return (
    <div className="hms-modal-backdrop" onClick={onCancel}>
      <div className="hms-modal" onClick={(e) => e.stopPropagation()}>
        <h3 className="hms-modal-title">Potential Duplicate Patients</h3>
        <p style={{ fontSize: 13, color: '#475569', marginTop: 0 }}>
          We found {candidates.length} existing record(s) that may match this patient.
          Review them before creating a new record to avoid duplicates.
        </p>

        <div style={{ maxHeight: 320, overflowY: 'auto', marginTop: 12 }}>
          {candidates.map((c) => (
            <div
              key={c.id}
              style={{
                border: '1px solid #e2e8f0',
                borderRadius: 8,
                padding: 12,
                marginBottom: 8,
              }}
            >
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'start' }}>
                <div>
                  <div style={{ fontWeight: 600, color: '#0f172a' }}>{c.fullName}</div>
                  <div style={{ fontSize: 12, color: '#64748b' }}>
                    <span className="hms-uhid" style={{ fontSize: 11 }}>{c.uhid}</span>
                    {c.dateOfBirth && ` • DOB ${new Date(c.dateOfBirth).toLocaleDateString()}`}
                    {c.primaryPhone && ` • ${c.primaryPhone}`}
                  </div>
                </div>
                <div style={{ fontSize: 20, fontWeight: 700, color: '#dc2626' }}>{c.matchScore}%</div>
              </div>
              <div style={{ marginTop: 6 }}>
                {c.matchReasons?.map((r, i) => (
                  <span key={i} className="hms-tag hms-tag-warn">{r}</span>
                ))}
              </div>
            </div>
          ))}
        </div>

        <div className="hms-modal-actions">
          <button className="hms-btn hms-btn-secondary" onClick={onCancel}>
            Go Back & Edit
          </button>
          <button className="hms-btn hms-btn-danger" onClick={onContinue}>
            Continue Anyway
          </button>
        </div>
      </div>
    </div>
  );
};

export default DuplicateWarningModal;