import React, { useState, useEffect } from 'react';
import { FaSave, FaEdit, FaHeartbeat } from 'react-icons/fa';
import api from '../../../components/services/api'; // ✅ Direct API import

const bmiClass = (bmi) => {
  if (bmi == null) return '';
  if (bmi < 18.5) return 'under';
  if (bmi < 25)   return 'normal';
  if (bmi < 30)   return 'overweight';
  return 'obese';
};

const bmiLabel = (bmi) => {
  if (bmi == null) return '';
  if (bmi < 18.5) return 'Underweight';
  if (bmi < 25)   return 'Normal';
  if (bmi < 30)   return 'Overweight';
  return 'Obese';
};

const VitalsPanel = ({ encounter, onSaved, isFinalized }) => {
  const [editing, setEditing] = useState(!encounter.vitals);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');
  const [form, setForm] = useState({
    systolicBP: '',
    diastolicBP: '',
    pulse: '',
    temperature: '',
    respiratoryRate: '',
    spO2: '',
    heightCm: '',
    weightKg: '',
  });

  useEffect(() => {
    if (encounter.vitals) {
      setForm({
        systolicBP:      encounter.vitals.systolicBP ?? '',
        diastolicBP:     encounter.vitals.diastolicBP ?? '',
        pulse:           encounter.vitals.pulse ?? '',
        temperature:     encounter.vitals.temperature ?? '',
        respiratoryRate: encounter.vitals.respiratoryRate ?? '',
        spO2:            encounter.vitals.spO2 ?? '',
        heightCm:        encounter.vitals.heightCm ?? '',
        weightKg:        encounter.vitals.weightKg ?? '',
      });
    }
  }, [encounter.vitals]);

  const set = (field, value) => setForm(f => ({ ...f, [field]: value }));

  const save = async () => {
    setSaving(true);
    setError('');
    try {
      const dto = {
        systolicBP:      form.systolicBP ? Number(form.systolicBP) : null,
        diastolicBP:     form.diastolicBP ? Number(form.diastolicBP) : null,
        pulse:           form.pulse ? Number(form.pulse) : null,
        temperature:     form.temperature ? Number(form.temperature) : null,
        respiratoryRate: form.respiratoryRate ? Number(form.respiratoryRate) : null,
        spO2:            form.spO2 ? Number(form.spO2) : null,
        heightCm:        form.heightCm ? Number(form.heightCm) : null,
        weightKg:        form.weightKg ? Number(form.weightKg) : null,
      };
      
      // ✅ Direct API call
      await api.post(`/api/hms/encounters/${encounter.id}/vitals`, dto);
      
      setEditing(false);
      onSaved?.();
    } catch (e) {
      setError(e?.response?.data?.error || 'Failed to save vitals.');
    } finally {
      setSaving(false);
    }
  };

  // ─── Read-only display ──────────────────────────────────
  if (!editing && encounter.vitals) {
    const v = encounter.vitals;
    const heightM = v.heightCm ? v.heightCm / 100 : null;
    const bmi = heightM && v.weightKg ? (v.weightKg / (heightM * heightM)).toFixed(1) : null;

    return (
      <div className="hms-card">
        <div className="hms-clinical-label">
          <span><FaHeartbeat style={{ marginRight: 6 }} /> Vitals</span>
          {!isFinalized && (
            <button className="hms-btn hms-btn-secondary hms-btn-sm" onClick={() => setEditing(true)}>
              <FaEdit /> Edit
            </button>
          )}
        </div>
        <div className="hms-vitals-summary">
          {v.systolicBP && v.diastolicBP && (
            <div className="hms-vitals-summary-item">
              <div className="hms-vitals-summary-label">BP</div>
              <div className="hms-vitals-summary-value">{v.systolicBP}/{v.diastolicBP}</div>
            </div>
          )}
          {v.pulse && (
            <div className="hms-vitals-summary-item">
              <div className="hms-vitals-summary-label">Pulse</div>
              <div className="hms-vitals-summary-value">{v.pulse} <span style={{ fontSize: 10, color: '#64748b' }}>bpm</span></div>
            </div>
          )}
          {v.temperature && (
            <div className="hms-vitals-summary-item">
              <div className="hms-vitals-summary-label">Temp</div>
              <div className="hms-vitals-summary-value">{v.temperature}°F</div>
            </div>
          )}
          {v.respiratoryRate && (
            <div className="hms-vitals-summary-item">
              <div className="hms-vitals-summary-label">RR</div>
              <div className="hms-vitals-summary-value">{v.respiratoryRate} <span style={{ fontSize: 10, color: '#64748b' }}>/min</span></div>
            </div>
          )}
          {v.spO2 && (
            <div className="hms-vitals-summary-item">
              <div className="hms-vitals-summary-label">SpO₂</div>
              <div className="hms-vitals-summary-value">{v.spO2}%</div>
            </div>
          )}
          {v.heightCm && (
            <div className="hms-vitals-summary-item">
              <div className="hms-vitals-summary-label">Height</div>
              <div className="hms-vitals-summary-value">{v.heightCm} <span style={{ fontSize: 10, color: '#64748b' }}>cm</span></div>
            </div>
          )}
          {v.weightKg && (
            <div className="hms-vitals-summary-item">
              <div className="hms-vitals-summary-label">Weight</div>
              <div className="hms-vitals-summary-value">{v.weightKg} <span style={{ fontSize: 10, color: '#64748b' }}>kg</span></div>
            </div>
          )}
          {bmi && (
            <div className={`hms-vitals-bmi ${bmiClass(Number(bmi))}`}>
              BMI {bmi} · {bmiLabel(Number(bmi))}
            </div>
          )}
        </div>
      </div>
    );
  }

  // ─── Editable form ──────────────────────────────────────
  return (
    <div className="hms-card">
      <div className="hms-clinical-label">
        <span><FaHeartbeat style={{ marginRight: 6 }} /> Record Vitals</span>
      </div>
      {error && <div className="hms-alert hms-alert-error">{error}</div>}

      <div className="hms-vitals-grid">
        <div className="hms-vital-field">
          <label className="hms-vital-label">Systolic BP</label>
          <div className="hms-vital-input-wrap">
            <input className="hms-vital-input" type="number" value={form.systolicBP}
                   onChange={(e) => set('systolicBP', e.target.value)} placeholder="120" />
            <span className="hms-vital-unit">mmHg</span>
          </div>
        </div>
        <div className="hms-vital-field">
          <label className="hms-vital-label">Diastolic BP</label>
          <div className="hms-vital-input-wrap">
            <input className="hms-vital-input" type="number" value={form.diastolicBP}
                   onChange={(e) => set('diastolicBP', e.target.value)} placeholder="80" />
            <span className="hms-vital-unit">mmHg</span>
          </div>
        </div>
        <div className="hms-vital-field">
          <label className="hms-vital-label">Pulse</label>
          <div className="hms-vital-input-wrap">
            <input className="hms-vital-input" type="number" value={form.pulse}
                   onChange={(e) => set('pulse', e.target.value)} placeholder="72" />
            <span className="hms-vital-unit">bpm</span>
          </div>
        </div>
        <div className="hms-vital-field">
          <label className="hms-vital-label">Temperature</label>
          <div className="hms-vital-input-wrap">
            <input className="hms-vital-input" type="number" step="0.1" value={form.temperature}
                   onChange={(e) => set('temperature', e.target.value)} placeholder="98.6" />
            <span className="hms-vital-unit">°F</span>
          </div>
        </div>
        <div className="hms-vital-field">
          <label className="hms-vital-label">Respiratory Rate</label>
          <div className="hms-vital-input-wrap">
            <input className="hms-vital-input" type="number" value={form.respiratoryRate}
                   onChange={(e) => set('respiratoryRate', e.target.value)} placeholder="16" />
            <span className="hms-vital-unit">/min</span>
          </div>
        </div>
        <div className="hms-vital-field">
          <label className="hms-vital-label">SpO₂</label>
          <div className="hms-vital-input-wrap">
            <input className="hms-vital-input" type="number" value={form.spO2}
                   onChange={(e) => set('spO2', e.target.value)} placeholder="98" />
            <span className="hms-vital-unit">%</span>
          </div>
        </div>
        <div className="hms-vital-field">
          <label className="hms-vital-label">Height</label>
          <div className="hms-vital-input-wrap">
            <input className="hms-vital-input" type="number" value={form.heightCm}
                   onChange={(e) => set('heightCm', e.target.value)} placeholder="170" />
            <span className="hms-vital-unit">cm</span>
          </div>
        </div>
        <div className="hms-vital-field">
          <label className="hms-vital-label">Weight</label>
          <div className="hms-vital-input-wrap">
            <input className="hms-vital-input" type="number" step="0.1" value={form.weightKg}
                   onChange={(e) => set('weightKg', e.target.value)} placeholder="70" />
            <span className="hms-vital-unit">kg</span>
          </div>
        </div>
      </div>

      <div style={{ marginTop: 14, display: 'flex', gap: 8 }}>
        <button className="hms-btn hms-btn-primary hms-btn-sm" onClick={save} disabled={saving}>
          <FaSave /> {saving ? 'Saving...' : 'Save Vitals'}
        </button>
        {encounter.vitals && (
          <button className="hms-btn hms-btn-secondary hms-btn-sm" onClick={() => setEditing(false)} disabled={saving}>
            Cancel
          </button>
        )}
      </div>
    </div>
  );
};

export default VitalsPanel;