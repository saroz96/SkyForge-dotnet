import React, { useState } from 'react';
import { FaCodeBranch } from 'react-icons/fa';
import api from '../../../components/services/api'; // ✅ Direct API import

const PatientMergeModal = ({ onClose, onMerged }) => {
  const [sourceId, setSourceId] = useState('');
  const [targetId, setTargetId] = useState('');
  const [reason, setReason] = useState('');
  const [step, setStep] = useState('request'); // request → approve → execute
  const [mergeId, setMergeId] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  const requestMerge = async () => {
    setLoading(true);
    setError('');
    try {
      // ✅ Direct API call
      const res = await api.post('/api/hms/patients/merge/request', {
        sourcePatientId: Number(sourceId),
        targetPatientId: Number(targetId),
        reason,
      });
      setMergeId(res.data); // The backend returns the merge ID as a number
      setStep('approve');
    } catch (e) {
      setError(e?.response?.data?.error || 'Request failed');
    } finally {
      setLoading(false);
    }
  };

  const approve = async () => {
    setLoading(true);
    setError('');
    try {
      // ✅ Direct API call
      await api.post(`/api/hms/patients/merge/${mergeId}/approve`, { 
        approve: true, 
        notes: 'Approved via UI' 
      });
      setStep('execute');
    } catch (e) {
      setError(e?.response?.data?.error || 'Approve failed');
    } finally {
      setLoading(false);
    }
  };

  const execute = async () => {
    setLoading(true);
    setError('');
    try {
      // ✅ Direct API call
      await api.post(`/api/hms/patients/merge/${mergeId}/execute`);
      onMerged?.();
      onClose?.();
    } catch (e) {
      setError(e?.response?.data?.error || 'Execute failed');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="hms-modal-backdrop" onClick={onClose}>
      <div className="hms-modal" onClick={(e) => e.stopPropagation()}>
        <h3 className="hms-modal-title"><FaCodeBranch /> Merge Duplicate Patients</h3>

        {error && <div className="hms-alert hms-alert-error">{error}</div>}

        {step === 'request' && (
          <>
            <div className="hms-form-group">
              <label className="hms-label">Source Patient Id (duplicate to merge away)</label>
              <input className="hms-input" value={sourceId} onChange={(e) => setSourceId(e.target.value)} />
            </div>
            <div className="hms-form-group" style={{ marginTop: 10 }}>
              <label className="hms-label">Target Patient Id (surviving record)</label>
              <input className="hms-input" value={targetId} onChange={(e) => setTargetId(e.target.value)} />
            </div>
            <div className="hms-form-group" style={{ marginTop: 10 }}>
              <label className="hms-label">Reason</label>
              <textarea className="hms-textarea" rows={3} value={reason} onChange={(e) => setReason(e.target.value)} />
            </div>
            <div className="hms-modal-actions">
              <button className="hms-btn hms-btn-secondary" onClick={onClose}>Cancel</button>
              <button className="hms-btn hms-btn-primary" onClick={requestMerge} disabled={loading || !sourceId || !targetId}>
                {loading ? 'Submitting...' : 'Request Merge'}
              </button>
            </div>
          </>
        )}

        {step === 'approve' && (
          <>
            <div className="hms-alert hms-alert-success">Merge request #{mergeId} created successfully.</div>
            <p style={{ fontSize: 13, color: '#475569' }}>
              A supervisor must approve this merge before it can be executed.
            </p>
            <div className="hms-modal-actions">
              <button className="hms-btn hms-btn-secondary" onClick={onClose}>Later</button>
              <button className="hms-btn hms-btn-primary" onClick={approve} disabled={loading}>
                {loading ? 'Approving...' : 'Approve Now'}
              </button>
            </div>
          </>
        )}

        {step === 'execute' && (
          <>
            <div className="hms-alert hms-alert-warning">
              Approved. Executing will move all child records from the source to target and soft-delete the source.
            </div>
            <div className="hms-modal-actions">
              <button className="hms-btn hms-btn-secondary" onClick={onClose}>Cancel</button>
              <button className="hms-btn hms-btn-danger" onClick={execute} disabled={loading}>
                {loading ? 'Executing...' : 'Execute Merge'}
              </button>
            </div>
          </>
        )}
      </div>
    </div>
  );
};

export default PatientMergeModal;