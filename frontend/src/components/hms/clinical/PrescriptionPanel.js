import React, { useEffect, useState } from 'react';
import { FaPlus, FaTrash, FaPrint, FaCheckCircle } from 'react-icons/fa';
import api from '../../services/api';
import PrescriptionPrintPreview from './PrescriptionPrintPreview';

const EMPTY_ITEM = {
  medicationId: 0, dose: 0, doseUnit: 'mg', route: 'Oral',
  frequency: 'TID', frequencyPerDay: 3, durationDays: 5,
  quantityToDispense: null, instructions: '', isPrn: false, prnReason: '',
  allergyOverride: false, allergyOverrideReason: '', sortOrder: 0,
};

const PrescriptionPanel = ({ encounter, isFinalized }) => {
  const [draft, setDraft]     = useState(null);
  const [warnings, setWarnings] = useState([]);
  const [medQuery, setMedQuery] = useState('');
  const [medResults, setMedResults] = useState([]);
  const [error, setError]     = useState('');
  const [saving, setSaving]   = useState(false);
  const [showPrint, setShowPrint] = useState(false);

  const load = async () => {
    try {
      const res = await api.get(`/api/hms/encounters/${encounter.id}/prescriptions`);
      const list = res.data || [];
      const openDraft = list.find(p => p.status === 'Draft');
      setDraft(openDraft || null);
    } catch (e) {
      setError(e?.response?.data?.error || 'Failed to load prescription.');
    }
  };

  useEffect(() => { if (encounter) load(); }, [encounter?.id]);

  // Medication search
  useEffect(() => {
    if (medQuery.trim().length < 2) { setMedResults([]); return; }
    const t = setTimeout(async () => {
      try {
        const res = await api.get('/api/hms/medications', { params: { q: medQuery } });
        setMedResults(res.data);
      } catch { /* ignore */ }
    }, 250);
    return () => clearTimeout(t);
  }, [medQuery]);

  const ensureDraft = async () => {
    if (draft) return draft;
    const res = await api.post(`/api/hms/encounters/${encounter.id}/prescriptions`, {
      diagnosisSummary: '',
      advice: '',
      followUpInstructions: '',
      items: [],
    });
    setDraft(res.data);
    return res.data;
  };

  const addMedication = async (med) => {
    setError('');
    try {
      const d = await ensureDraft();
      const item = {
        ...EMPTY_ITEM,
        medicationId: med.id,
        dose: parseFloat(med.strength) || 1,
        doseUnit: med.form?.toLowerCase().includes('tablet') ? 'tablet' : 'mg',
        route: med.route || 'Oral',
        sortOrder: d.items.length,
        quantityToDispense: (EMPTY_ITEM.frequencyPerDay * EMPTY_ITEM.durationDays),
      };
      const newItems = [...d.items, item];
      const res = await api.put(`/api/hms/prescriptions/${d.id}`, {
        diagnosisSummary: d.diagnosisSummary,
        advice: d.advice,
        followUpInstructions: d.followUpInstructions,
        items: newItems,
      });
      setDraft(res.data);
      setMedQuery(''); setMedResults([]);
      await refreshSafety(res.data);
    } catch (e) {
      setError(e?.response?.data?.error || 'Failed to add medication.');
    }
  };

  const updateItem = async (idx, patch) => {
    const newItems = draft.items.map((it, i) => i === idx ? { ...it, ...patch } : it);
    const res = await api.put(`/api/hms/prescriptions/${draft.id}`, {
      diagnosisSummary: draft.diagnosisSummary,
      advice: draft.advice,
      followUpInstructions: draft.followUpInstructions,
      items: newItems,
    });
    setDraft(res.data);
    await refreshSafety(res.data);
  };

  const removeItem = async (idx) => {
    const newItems = draft.items.filter((_, i) => i !== idx);
    const res = await api.put(`/api/hms/prescriptions/${draft.id}`, {
      diagnosisSummary: draft.diagnosisSummary,
      advice: draft.advice,
      followUpInstructions: draft.followUpInstructions,
      items: newItems,
    });
    setDraft(res.data);
    await refreshSafety(res.data);
  };

  const refreshSafety = async (d) => {
    try {
      const res = await api.post(`/api/hms/encounters/${encounter.id}/prescriptions/check-safety`, {
        diagnosisSummary: d.diagnosisSummary,
        advice: d.advice,
        followUpInstructions: d.followUpInstructions,
        items: d.items,
      });
      setWarnings(res.data.warnings || []);
    } catch { /* ignore */ }
  };

  const finalize = async () => {
    if (!draft) return;
    if (!window.confirm('Finalize this prescription? It becomes immutable and a number is assigned.')) return;
    setSaving(true); setError('');
    try {
      await api.post(`/api/hms/prescriptions/${draft.id}/finalize`);
      await load();
    } catch (e) {
      setError(e?.response?.data?.error || 'Failed to finalize prescription.');
    } finally { setSaving(false); }
  };

  // render: draft items table with editable fields, warnings, finalize + print buttons
  // (see §7.3 for print preview)
  return (
    <div className="hms-card">
      <h4 style={{ margin: '0 0 12px', fontSize: 15 }}>Prescription</h4>
      {error && <div className="hms-alert hms-alert-error">{error}</div>}

      {warnings.length > 0 && (
        <div className="hms-alert hms-alert-warning" style={{ marginBottom: 12 }}>
          {warnings.map((w, i) => (
            <div key={i} style={{ color: w.severity === 'error' ? '#b91c1c' : '#92400e' }}>
              <strong>{w.severity.toUpperCase()}:</strong> {w.message}
            </div>
          ))}
        </div>
      )}

      {!draft && !isFinalized && (
        <div className="hms-empty">No prescription yet. Add medications below.</div>
      )}

      {draft && (
        <div className="hms-table-responsive">
          <div style={{ minWidth: 900 }}>
            {draft.items.map((it, idx) => (
              <div key={idx} style={{ borderBottom: '1px solid #e2e8f0', padding: 12 }}>
                <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 8 }}>
                  <strong>{it.drugName} {it.strength} {it.form}</strong>
                  {!isFinalized && (
                    <button className="hms-btn hms-btn-secondary hms-btn-sm" onClick={() => removeItem(idx)}>
                      <FaTrash />
                    </button>
                  )}
                </div>
                <div style={{ display: 'grid', gridTemplateColumns: 'repeat(4, 1fr)', gap: 8 }}>
                  <label>Dose <input className="hms-input" type="number" value={it.dose}
                    onChange={e => updateItem(idx, { dose: parseFloat(e.target.value) || 0 })} disabled={isFinalized} /></label>
                  <label>Unit
                    <select className="hms-input" value={it.doseUnit}
                      onChange={e => updateItem(idx, { doseUnit: e.target.value })} disabled={isFinalized}>
                      <option>mg</option><option>mL</option><option>tablet</option><option>puff</option><option>drop</option>
                    </select></label>
                  <label>Frequency
                    <select className="hms-input" value={it.frequency}
                      onChange={e => {
                        const f = e.target.value;
                        const map = { OD: 1, BID: 2, TID: 3, QID: 4 };
                        updateItem(idx, { frequency: f, frequencyPerDay: map[f] ?? it.frequencyPerDay });
                      }} disabled={isFinalized}>
                      <option>OD</option><option>BID</option><option>TID</option><option>QID</option>
                      <option>Every 8h</option><option>Every 12h</option><option>PRN</option>
                    </select></label>
                  <label>Duration (days) <input className="hms-input" type="number" value={it.durationDays}
                    onChange={e => updateItem(idx, { durationDays: parseInt(e.target.value) || 0 })} disabled={isFinalized} /></label>
                </div>
                <label style={{ display: 'block', marginTop: 8 }}>Instructions
                  <input className="hms-input" value={it.instructions || ''}
                    onChange={e => updateItem(idx, { instructions: e.target.value })} disabled={isFinalized} />
                </label>
              </div>
            ))}
          </div>
        </div>
      )}

      {!isFinalized && (
        <div style={{ marginTop: 12, position: 'relative' }}>
          <input className="hms-input" placeholder="Search medication by name or generic…"
                 value={medQuery} onChange={e => setMedQuery(e.target.value)} />
          {medResults.length > 0 && (
            <div className="hms-card" style={{ position: 'absolute', zIndex: 20, top: '100%', left: 0, right: 0, maxHeight: 240, overflow: 'auto', marginTop: 4 }}>
              {medResults.map(m => (
                <div key={m.id} onClick={() => addMedication(m)} style={{ padding: '8px 10px', cursor: 'pointer', borderBottom: '1px solid #f1f5f9' }}>
                  <div><strong>{m.name}</strong></div>
                  <div style={{ fontSize: 12, color: '#64748b' }}>{m.genericName} · {m.strength} {m.form} · {m.route}</div>
                </div>
              ))}
            </div>
          )}
        </div>
      )}

      {draft && !isFinalized && (
        <div style={{ marginTop: 16, display: 'flex', gap: 8, justifyContent: 'flex-end' }}>
          <button className="hms-btn hms-btn-primary" onClick={finalize}
                  disabled={saving || warnings.some(w => w.severity === 'error')}>
            <FaCheckCircle /> {saving ? 'Finalizing…' : 'Finalize Prescription'}
          </button>
        </div>
      )}

      {draft && draft.status === 'Finalized' && (
        <div style={{ marginTop: 16, display: 'flex', gap: 8, justifyContent: 'flex-end' }}>
          <div style={{ marginRight: 'auto', color: '#059669', fontWeight: 600 }}>
            <FaCheckCircle /> Finalized · {draft.prescriptionNumber}
          </div>
          <button className="hms-btn hms-btn-secondary" onClick={() => setShowPrint(true)}>
            <FaPrint /> Print / Save PDF
          </button>
        </div>
      )}

      {showPrint && draft && (
        <PrescriptionPrintPreview prescription={draft} onClose={() => setShowPrint(false)} />
      )}
    </div>
  );
};

export default PrescriptionPanel;