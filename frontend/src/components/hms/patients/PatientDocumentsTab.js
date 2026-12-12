import React, { useState } from 'react';
import { FaUpload, FaTrash, FaFileAlt } from 'react-icons/fa';
import api from '../../../components/services/api'; // ✅ Direct API import

// Local enum to replace patientService import
const DocumentType = {
  IdProof: 'IdProof',
  InsuranceCard: 'InsuranceCard',
  ReferralLetter: 'ReferralLetter',
  LabReport: 'LabReport',
  ImagingReport: 'ImagingReport',
  Prescription: 'Prescription',
  ConsentForm: 'ConsentForm',
  DischargeSummary: 'DischargeSummary',
  Other: 'Other',
};

const PatientDocumentsTab = ({ patient, onChanged }) => {
  const [uploading, setUploading] = useState(false);
  const [error, setError] = useState('');
  const [meta, setMeta] = useState({
    documentType: 'IdProof',
    description: '',
    isSensitive: false,
  });
  const [file, setFile] = useState(null);

  const upload = async () => {
    if (!file) return;
    setUploading(true);
    setError('');
    try {
      const formData = new FormData();
      formData.append('file', file);
      formData.append('documentType', meta.documentType);
      if (meta.description) formData.append('description', meta.description);
      formData.append('isSensitive', !!meta.isSensitive);

      // ✅ Direct API call
      await api.post(`/api/hms/patients/${patient.id}/documents`, formData, {
        headers: { 'Content-Type': 'multipart/form-data' },
      });

      setFile(null);
      setMeta({ documentType: 'IdProof', description: '', isSensitive: false });
      onChanged?.();
    } catch (e) {
      setError(e?.response?.data?.error || 'Upload failed');
    } finally {
      setUploading(false);
    }
  };

  const remove = async (doc) => {
    if (!window.confirm(`Delete document "${doc.fileName}"?`)) return;
    try {
      // ✅ Direct API call
      await api.delete(`/api/hms/patients/${patient.id}/documents/${doc.id}`);
      onChanged?.();
    } catch (e) {
      alert(e?.response?.data?.error || 'Delete failed');
    }
  };

  return (
    <div>
      <h4 style={{ marginTop: 0 }}>Upload Document</h4>

      {error && <div className="hms-alert hms-alert-error">{error}</div>}

      <div className="hms-form-row">
        <div className="hms-form-group">
          <label className="hms-label">Document Type</label>
          <select className="hms-select" value={meta.documentType} onChange={(e) => setMeta({ ...meta, documentType: e.target.value })}>
            {Object.keys(DocumentType).map((k) => <option key={k}>{k}</option>)}
          </select>
        </div>
        <div className="hms-form-group">
          <label className="hms-label">Description</label>
          <input className="hms-input" value={meta.description} onChange={(e) => setMeta({ ...meta, description: e.target.value })} />
        </div>
        <div className="hms-form-group">
          <label className="hms-label">File</label>
          <input type="file" className="hms-input" onChange={(e) => setFile(e.target.files[0])} />
        </div>
        <div className="hms-form-group" style={{ justifyContent: 'flex-end' }}>
          <label style={{ display: 'flex', alignItems: 'center', gap: 6, fontSize: 13, marginBottom: 8 }}>
            <input type="checkbox" checked={meta.isSensitive} onChange={(e) => setMeta({ ...meta, isSensitive: e.target.checked })} />
            Sensitive
          </label>
        </div>
      </div>

      <button className="hms-btn hms-btn-primary hms-btn-sm" style={{ marginTop: 8 }} onClick={upload} disabled={!file || uploading}>
        <FaUpload /> {uploading ? 'Uploading...' : 'Upload'}
      </button>

      <h4 style={{ marginTop: 24 }}>Documents ({patient.documents?.length || 0})</h4>
      {patient.documents?.length === 0 ? (
        <div className="hms-empty">No documents uploaded.</div>
      ) : (
        <table className="hms-table">
          <thead>
            <tr><th>Type</th><th>File</th><th>Size</th><th>Uploaded</th><th>Flags</th><th></th></tr>
          </thead>
          <tbody>
            {patient.documents.map((d) => (
              <tr key={d.id}>
                <td>{d.documentType}</td>
                <td>
                  <a href={d.fileUrl} target="_blank" rel="noreferrer" style={{ color: '#0e7490' }}>
                    <FaFileAlt /> {d.fileName}
                  </a>
                </td>
                <td>{(d.fileSizeBytes / 1024).toFixed(1)} KB</td>
                <td>{new Date(d.createdAt).toLocaleDateString()}</td>
                <td>{d.isSensitive && <span className="hms-tag hms-tag-warn">Sensitive</span>}</td>
                <td>
                  <button className="hms-btn hms-btn-danger hms-btn-sm" onClick={() => remove(d)}>
                    <FaTrash />
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  );
};

export default PatientDocumentsTab;