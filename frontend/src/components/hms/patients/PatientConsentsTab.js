import React, { useState } from 'react';
import { FaPlus, FaBan } from 'react-icons/fa';
import api from '../../../components/services/api'; // ✅ Direct API import

// Local enum to replace patientService import
const ConsentType = {
  GeneralTreatment: 'GeneralTreatment',
  DataSharing: 'DataSharing',
  Research: 'Research',
  Photography: 'Photography',
  InsuranceDisclosure: 'InsuranceDisclosure',
  Other: 'Other',
};

const empty = () => ({
  consentType: 'GeneralTreatment',
  consentVersion: 'v1',
  expiresAt: '',
  witnessName: '',
  signedByPatient: true,
  signedByGuardian: false,
  notes: '',
});

const PatientConsentsTab = ({ patient, onChanged }) => {
  const [newConsent, setNewConsent] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  const addConsent = async () => {
    setLoading(true);
    setError('');
    try {
      // ✅ Direct API call
      await api.post(`/api/hms/patients/${patient.id}/consents`, {
        ...newConsent,
        expiresAt: newConsent.expiresAt || null,
      });
      setNewConsent(null);
      onChanged?.();
    } catch (e) {
      setError(e?.response?.data?.error || 'Failed to add consent');
    } finally {
      setLoading(false);
    }
  };

  const withdraw = async (consent) => {
    const reason = window.prompt('Reason for withdrawal?');
    if (reason === null) return;
    setLoading(true);
    try {
      // ✅ Direct API call
      await api.post(`/api/hms/patients/${patient.id}/consents/${consent.id}/withdraw`, { reason });
      onChanged?.();
    } catch (e) {
      alert(e?.response?.data?.error || 'Withdrawal failed');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
        <h4 style={{ margin: 0 }}>Consent Records</h4>
        {!newConsent && (
          <button className="hms-btn hms-btn-primary hms-btn-sm" onClick={() => setNewConsent(empty())}>
            <FaPlus /> Add Consent
          </button>
        )}
      </div>

      {error && <div className="hms-alert hms-alert-error" style={{ marginTop: 12 }}>{error}</div>}

      {newConsent && (
        <div style={{ border: '1px solid #e2e8f0', borderRadius: 8, padding: 12, marginTop: 12 }}>
          <div className="hms-form-row">
            <div className="hms-form-group">
              <label className="hms-label">Consent Type</label>
              <select className="hms-select" value={newConsent.consentType} onChange={(e) => setNewConsent({ ...newConsent, consentType: e.target.value })}>
                {Object.keys(ConsentType).map((k) => <option key={k}>{k}</option>)}
              </select>
            </div>
            <div className="hms-form-group">
              <label className="hms-label">Version</label>
              <input className="hms-input" value={newConsent.consentVersion} onChange={(e) => setNewConsent({ ...newConsent, consentVersion: e.target.value })} />
            </div>
            <div className="hms-form-group">
              <label className="hms-label">Expires At</label>
              <input type="date" className="hms-input" value={newConsent.expiresAt} onChange={(e) => setNewConsent({ ...newConsent, expiresAt: e.target.value })} />
            </div>
            <div className="hms-form-group">
              <label className="hms-label">Witness</label>
              <input className="hms-input" value={newConsent.witnessName} onChange={(e) => setNewConsent({ ...newConsent, witnessName: e.target.value })} />
            </div>
          </div>
          <div className="hms-form-row" style={{ marginTop: 8 }}>
            <label style={{ display: 'flex', alignItems: 'center', gap: 6, fontSize: 13 }}>
              <input type="checkbox" checked={newConsent.signedByPatient} onChange={(e) => setNewConsent({ ...newConsent, signedByPatient: e.target.checked })} /> Signed by patient
            </label>
            <label style={{ display: 'flex', alignItems: 'center', gap: 6, fontSize: 13 }}>
              <input type="checkbox" checked={newConsent.signedByGuardian} onChange={(e) => setNewConsent({ ...newConsent, signedByGuardian: e.target.checked })} /> Signed by guardian
            </label>
          </div>
          <div style={{ marginTop: 10, display: 'flex', gap: 8 }}>
            <button className="hms-btn hms-btn-primary hms-btn-sm" onClick={addConsent} disabled={loading}>Save Consent</button>
            <button className="hms-btn hms-btn-secondary hms-btn-sm" onClick={() => setNewConsent(null)} disabled={loading}>Cancel</button>
          </div>
        </div>
      )}

      {patient.consents?.length === 0 ? (
        <div className="hms-empty" style={{ marginTop: 16 }}>No consents recorded.</div>
      ) : (
        <table className="hms-table" style={{ marginTop: 16 }}>
          <thead>
            <tr><th>Type</th><th>Status</th><th>Granted</th><th>Expires</th><th>Withdrawn</th><th>Signed</th><th></th></tr>
          </thead>
          <tbody>
            {patient.consents.map((c) => (
              <tr key={c.id}>
                <td>{c.consentType}</td>
                <td>
                  <span className={`hms-tag ${c.status === 'Granted' ? 'hms-tag-ok' : c.status === 'Withdrawn' ? 'hms-tag-danger' : ''}`}>
                    {c.status}
                  </span>
                </td>
                <td>{new Date(c.grantedAt).toLocaleDateString()}</td>
                <td>{c.expiresAt ? new Date(c.expiresAt).toLocaleDateString() : '—'}</td>
                <td>{c.withdrawnAt ? new Date(c.withdrawnAt).toLocaleDateString() : '—'}</td>
                <td style={{ fontSize: 12 }}>
                  {c.signedByPatient && <span className="hms-tag">Patient</span>}
                  {c.signedByGuardian && <span className="hms-tag">Guardian</span>}
                </td>
                <td>
                  {c.status === 'Granted' && (
                    <button className="hms-btn hms-btn-danger hms-btn-sm" onClick={() => withdraw(c)} disabled={loading}>
                      <FaBan /> Withdraw
                    </button>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  );
};

export default PatientConsentsTab;