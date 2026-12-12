import React from 'react';

const Item = ({ label, value }) => (
  <div>
    <div className="hms-detail-item-label">{label}</div>
    <div className="hms-detail-item-value">{value || '—'}</div>
  </div>
);

const PatientOverviewTab = ({ patient }) => {
  if (!patient) {
    return <div className="hms-empty">No patient data available.</div>;
  }

  return (
    <div>
      {/* ─── DEMOGRAPHICS ─────────────────────────────── */}
      <h4 style={{ marginTop: 0 }}>Demographics</h4>
      <div className="hms-detail-grid">
        <Item label="First Name"      value={patient.firstName} />
        <Item label="Middle Name"     value={patient.middleName} />
        <Item label="Last Name"       value={patient.lastName} />
        <Item label="Gender"          value={patient.gender} />
        <Item
          label="Date of Birth"
          value={patient.dateOfBirth ? new Date(patient.dateOfBirth).toLocaleDateString() : null}
        />
        <Item label="Age"             value={patient.ageYears} />
        <Item label="Marital Status"  value={patient.maritalStatus} />
        <Item label="Blood Group"     value={patient.bloodGroup} />
        <Item label="Nationality"     value={patient.nationality} />
        <Item label="Religion"        value={patient.religion} />
        <Item label="Occupation"      value={patient.occupation} />
        <Item label="Preferred Language" value={patient.preferredLanguage} />
      </div>

      {/* ─── PRIMARY CONTACT ──────────────────────────── */}
      <h4 style={{ marginTop: 24 }}>Primary Contact</h4>
      <div className="hms-detail-grid">
        <Item label="Phone" value={patient.primaryPhone} />
        <Item label="Email" value={patient.primaryEmail} />
      </div>

      {/* ─── ADDITIONAL CONTACTS ──────────────────────── */}
      {patient.contacts?.length > 0 && (
        <>
          <h4 style={{ marginTop: 24 }}>Additional Contacts</h4>
          <table className="hms-table">
            <thead>
              <tr>
                <th>Type</th>
                <th>Value</th>
                <th>Primary</th>
              </tr>
            </thead>
            <tbody>
              {patient.contacts.map((c) => (
                <tr key={c.id}>
                  <td>{c.type}</td>
                  <td>{c.value}</td>
                  <td>{c.isPrimary ? 'Yes' : '—'}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </>
      )}

      {/* ─── ADDRESSES ────────────────────────────────── */}
      {patient.addresses?.length > 0 && (
        <>
          <h4 style={{ marginTop: 24 }}>Addresses</h4>
          <div className="hms-detail-grid">
            {patient.addresses.map((a) => (
              <div key={a.id}>
                <div className="hms-detail-item-label">
                  {a.type} {a.isPrimary && '(Primary)'}
                </div>
                <div className="hms-detail-item-value">
                  {[a.addressLine1, a.addressLine2, a.city, a.district, a.state, a.postalCode, a.country]
                    .filter(Boolean)
                    .join(', ')}
                </div>
              </div>
            ))}
          </div>
        </>
      )}

      {/* ─── EMERGENCY CONTACTS ───────────────────────── */}
      {patient.emergencyContacts?.length > 0 && (
        <>
          <h4 style={{ marginTop: 24 }}>Emergency Contacts</h4>
          <div className="hms-detail-grid">
            {patient.emergencyContacts.map((e) => (
              <div key={e.id}>
                <div className="hms-detail-item-label">{e.relationship}</div>
                <div className="hms-detail-item-value">
                  {e.fullName} — {e.phone}
                  {e.email ? ` (${e.email})` : ''}
                </div>
              </div>
            ))}
          </div>
        </>
      )}

      {/* ─── GUARDIANS ────────────────────────────────── */}
      {patient.guardians?.length > 0 && (
        <>
          <h4 style={{ marginTop: 24 }}>Guardians</h4>
          <div className="hms-detail-grid">
            {patient.guardians.map((g) => (
              <div key={g.id}>
                <div className="hms-detail-item-label">
                  {g.relationship}
                  {g.isLegalGuardian ? ' (Legal)' : ''}
                </div>
                <div className="hms-detail-item-value">
                  {g.fullName} — {g.phone}
                  {g.address ? ` • ${g.address}` : ''}
                </div>
              </div>
            ))}
          </div>
        </>
      )}

      {/* ─── IDENTIFIERS ──────────────────────────────── */}
      {patient.identifiers?.length > 0 && (
        <>
          <h4 style={{ marginTop: 24 }}>Identifiers</h4>
          <div className="hms-detail-grid">
            {patient.identifiers.map((i) => (
              <Item
                key={i.id}
                label={`${i.type}${i.isPrimary ? ' (Primary)' : ''}`}
                value={i.value}
              />
            ))}
          </div>
        </>
      )}

      {/* ─── AUDIT SUMMARY ────────────────────────────── */}
      <h4 style={{ marginTop: 24 }}>Record Info</h4>
      <div className="hms-detail-grid">
        <Item
          label="Created"
          value={patient.createdAt ? new Date(patient.createdAt).toLocaleString() : null}
        />
        <Item
          label="Last Updated"
          value={patient.updatedAt ? new Date(patient.updatedAt).toLocaleString() : null}
        />
      </div>
    </div>
  );
};

export default PatientOverviewTab;