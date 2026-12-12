import React, { useState } from 'react';
import { FaUpload, FaTrash, FaFileAlt } from 'react-icons/fa';
import api from '../../../components/services/api'; // ✅ Direct API import

const DOC_TYPES = ['Degree', 'NMC Registration', 'ID Proof', 'Signature', 'Photo', 'Other'];

const DoctorDocumentsTab = ({ doctor, onChanged }) => {
  const [uploading, setUploading] = useState(false);
  const [error, setError]         = useState('');
  const [documentType, setDocumentType] = useState('Degree');
  const [expiryDate, setExpiryDate]     = useState('');
  const [file, setFile]                 = useState(null);

  const upload = async () => {
    if (!file) return;
    setUploading(true);
    setError('');
    try {
      const formData = new FormData();
      formData.append('documentType', documentType);
      formData.append('file', file);
      if (expiryDate) formData.append('expiryDate', expiryDate);

      // ✅ Direct API call
      await api.post(`/api/hms/doctors/${doctor.id}/documents`, formData, {
        headers: { 'Content-Type': 'multipart/form-data' },
      });

      setFile(null);
      setExpiryDate('');
      setDocumentType('Degree');
      // Reset file input by clearing value if needed, but state is enough
      onChanged?.();
    } catch (e) {
      setError(e?.response?.data?.error || 'Upload failed');
    } finally {
      setUploading(false);
    }
  };

  const remove = async (doc) => {
    if (!window.confirm(`Delete "${doc.fileName}"?`)) return;
    try {
      // ✅ Direct API call
      await api.delete(`/api/hms/doctors/${doctor.id}/documents/${doc.id}`);
      onChanged?.();
    } catch (e) {
      alert(e?.response?.data?.error || 'Delete failed');
    }
  };

  return (
    <div>
      <div className="hms-detail-section">
        <div className="hms-detail-section-title">Upload Document</div>
      </div>

      {error && <div className="hms-alert hms-alert-error">{error}</div>}

      <div className="hms-form-row">
        <div className="hms-form-group">
          <label className="hms-label">Document Type</label>
          <select className="hms-select" value={documentType} onChange={(e) => setDocumentType(e.target.value)}>
            {DOC_TYPES.map(t => <option key={t}>{t}</option>)}
          </select>
        </div>
        <div className="hms-form-group">
          <label className="hms-label">Expiry (optional)</label>
          <input type="date" className="hms-input" value={expiryDate} onChange={(e) => setExpiryDate(e.target.value)} />
        </div>
        <div className="hms-form-group">
          <label className="hms-label">File</label>
          <input type="file" className="hms-input" onChange={(e) => setFile(e.target.files[0])} />
        </div>
      </div>

      <button className="hms-btn hms-btn-primary hms-btn-sm" style={{ marginTop: 8 }}
              onClick={upload} disabled={!file || uploading}>
        <FaUpload /> {uploading ? 'Uploading...' : 'Upload'}
      </button>

      <div className="hms-detail-section" style={{ marginTop: 24 }}>
        <div className="hms-detail-section-title">
          Documents ({doctor.documents?.length || 0})
        </div>
      </div>

      {(!doctor.documents || doctor.documents.length === 0) ? (
        <div className="hms-empty">No documents uploaded.</div>
      ) : (
        <div className="hms-table-responsive">
          <table className="hms-table hms-table--compact">
            <thead>
              <tr>
                <th>Type</th>
                <th>File</th>
                <th>Size</th>
                <th>Uploaded</th>
                <th>Expiry</th>
                <th></th>
              </tr>
            </thead>
            <tbody>
              {doctor.documents.map(d => (
                <tr key={d.id}>
                  <td>{d.documentType}</td>
                  <td>
                    <a href={d.fileUrl} target="_blank" rel="noreferrer" style={{ color: '#0e7490' }}>
                      <FaFileAlt size={11} style={{ marginRight: 4 }} />{d.fileName}
                    </a>
                  </td>
                  <td>{(d.fileSizeBytes / 1024).toFixed(1)} KB</td>
                  <td>{new Date(d.createdAt).toLocaleDateString()}</td>
                  <td>{d.expiryDate ? new Date(d.expiryDate).toLocaleDateString() : '—'}</td>
                  <td>
                    <button className="hms-btn hms-btn-danger hms-btn-sm" onClick={() => remove(d)}>
                      <FaTrash />
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
};

export default DoctorDocumentsTab;