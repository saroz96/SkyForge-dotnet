import React, { useState, useEffect } from 'react';
import { FaSave } from 'react-icons/fa';
import api from '../../services/api'; // ✅ Direct API import (Adjust path if necessary)

const SECTIONS = [
  { key: 'chiefComplaint',           label: 'Chief Complaint', placeholder: 'e.g. Chest pain for 3 days' },
  { key: 'historyOfPresentIllness',  label: 'History of Present Illness', placeholder: 'Onset, duration, character, aggravating/relieving factors...' },
  { key: 'pastMedicalHistory',       label: 'Past Medical History', placeholder: 'Previous illnesses, surgeries, hospitalizations...' },
  { key: 'familyHistory',            label: 'Family History', placeholder: 'Diabetes, hypertension, cardiac disease in family...' },
  { key: 'socialHistory',            label: 'Social History', placeholder: 'Smoking, alcohol, occupation, living situation...' },
  { key: 'examinationFindings',      label: 'Examination Findings', placeholder: 'CVS: S1S2 normal. RS: Clear. Abdomen: Soft, non-tender...' },
];

const ClinicalNotesForm = ({ encounter, onSaved, isFinalized }) => {
  const [form, setForm] = useState({
    chiefComplaint: '',
    historyOfPresentIllness: '',
    pastMedicalHistory: '',
    familyHistory: '',
    socialHistory: '',
    examinationFindings: '',
    assessment: '',
    treatmentPlan: '',
    followUpAdvice: '',
    followUpDate: '',
  });
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');
  const [dirty, setDirty] = useState(false);

  useEffect(() => {
    if (encounter) {
      setForm({
        chiefComplaint:          encounter.chiefComplaint || '',
        historyOfPresentIllness: encounter.historyOfPresentIllness || '',
        pastMedicalHistory:      encounter.pastMedicalHistory || '',
        familyHistory:           encounter.familyHistory || '',
        socialHistory:           encounter.socialHistory || '',
        examinationFindings:     encounter.examinationFindings || '',
        assessment:              encounter.assessment || '',
        treatmentPlan:           encounter.treatmentPlan || '',
        followUpAdvice:          encounter.followUpAdvice || '',
        followUpDate:            encounter.followUpDate ? encounter.followUpDate.slice(0, 10) : '',
      });
      setDirty(false);
    }
  }, [encounter]);

  const set = (field, value) => {
    setForm(f => ({ ...f, [field]: value }));
    setDirty(true);
  };

  const save = async () => {
    setSaving(true);
    setError('');
    try {
      // ✅ Direct API call instead of encounterService.update
      await api.put('/api/hms/encounters', {
        id: encounter.id,
        chiefComplaint:          form.chiefComplaint.trim() || null,
        historyOfPresentIllness: form.historyOfPresentIllness.trim() || null,
        pastMedicalHistory:      form.pastMedicalHistory.trim() || null,
        familyHistory:           form.familyHistory.trim() || null,
        socialHistory:           form.socialHistory.trim() || null,
        examinationFindings:     form.examinationFindings.trim() || null,
        assessment:              form.assessment.trim() || null,
        treatmentPlan:           form.treatmentPlan.trim() || null,
        followUpAdvice:          form.followUpAdvice.trim() || null,
        followUpDate:            form.followUpDate || null,
      });
      
      setDirty(false);
      onSaved?.();
    } catch (e) {
      setError(e?.response?.data?.error || 'Failed to save notes.');
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="hms-card">
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 16 }}>
        <h4 style={{ margin: 0, fontSize: 15 }}>Clinical Notes</h4>
        {!isFinalized && (
          <button className="hms-btn hms-btn-primary hms-btn-sm" onClick={save} disabled={saving || !dirty}>
            <FaSave /> {saving ? 'Saving...' : dirty ? 'Save Notes' : 'Saved'}
          </button>
        )}
      </div>

      {error && <div className="hms-alert hms-alert-error">{error}</div>}

      {/* Main sections */}
      {SECTIONS.map(sec => (
        <div key={sec.key} className="hms-clinical-section">
          <label className="hms-clinical-label">
            <span>{sec.label}</span>
          </label>
          <textarea
            className="hms-clinical-textarea"
            rows={sec.key === 'chiefComplaint' ? 2 : 3}
            placeholder={sec.placeholder}
            value={form[sec.key]}
            onChange={(e) => set(sec.key, e.target.value)}
            disabled={isFinalized}
          />
        </div>
      ))}

      {/* Assessment + Plan */}
      <div className="hms-clinical-section">
        <label className="hms-clinical-label"><span>Assessment / Clinical Impression</span></label>
        <textarea className="hms-clinical-textarea" rows={3}
                  placeholder="Working diagnosis, clinical reasoning..."
                  value={form.assessment}
                  onChange={(e) => set('assessment', e.target.value)}
                  disabled={isFinalized} />
      </div>

      <div className="hms-clinical-section">
        <label className="hms-clinical-label"><span>Treatment Plan</span></label>
        <textarea className="hms-clinical-textarea" rows={3}
                  placeholder="Medications, procedures, referrals..."
                  value={form.treatmentPlan}
                  onChange={(e) => set('treatmentPlan', e.target.value)}
                  disabled={isFinalized} />
      </div>

      {/* Follow up */}
      <div className="hms-form-row">
        <div className="hms-form-group" style={{ flex: 2 }}>
          <label className="hms-clinical-label"><span>Follow-up Advice</span></label>
          <input className="hms-input" placeholder="e.g. Return if pain worsens"
                 value={form.followUpAdvice}
                 onChange={(e) => set('followUpAdvice', e.target.value)}
                 disabled={isFinalized} />
        </div>
        <div className="hms-form-group">
          <label className="hms-clinical-label"><span>Next Visit</span></label>
          <input type="date" className="hms-input"
                 value={form.followUpDate}
                 onChange={(e) => set('followUpDate', e.target.value)}
                 disabled={isFinalized} />
        </div>
      </div>
    </div>
  );
};

export default ClinicalNotesForm;