import React from 'react';

const PatientClinicalTab = ({ patient }) => (
  <div>
    <h4 style={{ marginTop: 0 }}>Allergies</h4>
    {patient.allergies?.length === 0 ? (
      <div className="hms-empty">No known allergies.</div>
    ) : (
      <div>
        {patient.allergies.map((a) => (
          <span key={a.id} className={`hms-tag ${a.severity === 'Severe' || a.severity === 'LifeThreatening' ? 'hms-tag-danger' : 'hms-tag-warn'}`}>
            {a.allergenName} ({a.severity}) {a.reaction ? `— ${a.reaction}` : ''}
          </span>
        ))}
      </div>
    )}

    <h4 style={{ marginTop: 24 }}>Chronic Conditions</h4>
    {patient.chronicConditions?.length === 0 ? (
      <div className="hms-empty">None recorded.</div>
    ) : (
      <table className="hms-table">
        <thead>
          <tr>
            <th>Condition</th>
            <th>Diagnosed</th>
            <th>Notes</th>
            <th>Active</th>
          </tr>
        </thead>
        <tbody>
          {patient.chronicConditions.map((c) => (
            <tr key={c.id}>
              <td>{c.conditionName}</td>
              <td>{c.diagnosedDate ? new Date(c.diagnosedDate).toLocaleDateString() : '—'}</td>
              <td>{c.notes || '—'}</td>
              <td><span className={c.isActive ? 'hms-tag hms-tag-ok' : 'hms-tag'}>{c.isActive ? 'Yes' : 'No'}</span></td>
            </tr>
          ))}
        </tbody>
      </table>
    )}

    <h4 style={{ marginTop: 24 }}>Medications</h4>
    {patient.medications?.length === 0 ? (
      <div className="hms-empty">No medications recorded.</div>
    ) : (
      <table className="hms-table">
        <thead>
          <tr><th>Medication</th><th>Dose</th><th>Frequency</th><th>Route</th><th>Status</th></tr>
        </thead>
        <tbody>
          {patient.medications.map((m) => (
            <tr key={m.id}>
              <td>{m.medicationName}</td>
              <td>{m.dose || '—'}</td>
              <td>{m.frequency || '—'}</td>
              <td>{m.route || '—'}</td>
              <td><span className={m.isOngoing ? 'hms-tag hms-tag-ok' : 'hms-tag'}>{m.isOngoing ? 'Ongoing' : 'Ended'}</span></td>
            </tr>
          ))}
        </tbody>
      </table>
    )}

    <h4 style={{ marginTop: 24 }}>Diagnoses</h4>
    {patient.diagnoses?.length === 0 ? (
      <div className="hms-empty">No diagnoses recorded.</div>
    ) : (
      <table className="hms-table">
        <thead>
          <tr><th>Diagnosis</th><th>ICD-10</th><th>Date</th><th>Primary</th></tr>
        </thead>
        <tbody>
          {patient.diagnoses.map((d) => (
            <tr key={d.id}>
              <td>{d.diagnosisName}</td>
              <td>{d.icd10Code || '—'}</td>
              <td>{new Date(d.diagnosisDate).toLocaleDateString()}</td>
              <td>{d.isPrimary ? <span className="hms-tag hms-tag-ok">Primary</span> : '—'}</td>
            </tr>
          ))}
        </tbody>
      </table>
    )}
  </div>
);

export default PatientClinicalTab;