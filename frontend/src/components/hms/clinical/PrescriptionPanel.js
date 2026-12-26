// import React, { useEffect, useState } from 'react';
// import { FaPlus, FaTrash, FaPrint, FaCheckCircle } from 'react-icons/fa';
// import api from '../../services/api';
// import PrescriptionPrintPreview from './PrescriptionPrintPreview';

// const EMPTY_ITEM = {
//   medicationId: 0, dose: 0, doseUnit: 'mg', route: 'Oral',
//   frequency: 'TID', frequencyPerDay: 3, durationDays: 5,
//   quantityToDispense: null, instructions: '', isPrn: false, prnReason: '',
//   allergyOverride: false, allergyOverrideReason: '', sortOrder: 0,
// };

// const PrescriptionPanel = ({ encounter, isFinalized }) => {
//   const [draft, setDraft]     = useState(null);
//   const [warnings, setWarnings] = useState([]);
//   const [medQuery, setMedQuery] = useState('');
//   const [medResults, setMedResults] = useState([]);
//   const [error, setError]     = useState('');
//   const [saving, setSaving]   = useState(false);
//   const [showPrint, setShowPrint] = useState(false);

//   const load = async () => {
//     try {
//       const res = await api.get(`/api/hms/encounters/${encounter.id}/prescriptions`);
//       const list = res.data || [];
//       const openDraft = list.find(p => p.status === 'Draft');
//       setDraft(openDraft || null);
//     } catch (e) {
//       setError(e?.response?.data?.error || 'Failed to load prescription.');
//     }
//   };

//   useEffect(() => { if (encounter) load(); }, [encounter?.id]);

//   // Medication search
//   useEffect(() => {
//     if (medQuery.trim().length < 2) { setMedResults([]); return; }
//     const t = setTimeout(async () => {
//       try {
//         const res = await api.get('/api/hms/medications', { params: { q: medQuery } });
//         setMedResults(res.data);
//       } catch { /* ignore */ }
//     }, 250);
//     return () => clearTimeout(t);
//   }, [medQuery]);

//   const ensureDraft = async () => {
//     if (draft) return draft;
//     const res = await api.post(`/api/hms/encounters/${encounter.id}/prescriptions`, {
//       diagnosisSummary: '',
//       advice: '',
//       followUpInstructions: '',
//       items: [],
//     });
//     setDraft(res.data);
//     return res.data;
//   };

//   const addMedication = async (med) => {
//     setError('');
//     try {
//       const d = await ensureDraft();
//       const item = {
//         ...EMPTY_ITEM,
//         medicationId: med.id,
//         dose: parseFloat(med.strength) || 1,
//         doseUnit: med.form?.toLowerCase().includes('tablet') ? 'tablet' : 'mg',
//         route: med.route || 'Oral',
//         sortOrder: d.items.length,
//         quantityToDispense: (EMPTY_ITEM.frequencyPerDay * EMPTY_ITEM.durationDays),
//       };
//       const newItems = [...d.items, item];
//       const res = await api.put(`/api/hms/prescriptions/${d.id}`, {
//         diagnosisSummary: d.diagnosisSummary,
//         advice: d.advice,
//         followUpInstructions: d.followUpInstructions,
//         items: newItems,
//       });
//       setDraft(res.data);
//       setMedQuery(''); setMedResults([]);
//       await refreshSafety(res.data);
//     } catch (e) {
//       setError(e?.response?.data?.error || 'Failed to add medication.');
//     }
//   };

//   const updateItem = async (idx, patch) => {
//     const newItems = draft.items.map((it, i) => i === idx ? { ...it, ...patch } : it);
//     const res = await api.put(`/api/hms/prescriptions/${draft.id}`, {
//       diagnosisSummary: draft.diagnosisSummary,
//       advice: draft.advice,
//       followUpInstructions: draft.followUpInstructions,
//       items: newItems,
//     });
//     setDraft(res.data);
//     await refreshSafety(res.data);
//   };

//   const removeItem = async (idx) => {
//     const newItems = draft.items.filter((_, i) => i !== idx);
//     const res = await api.put(`/api/hms/prescriptions/${draft.id}`, {
//       diagnosisSummary: draft.diagnosisSummary,
//       advice: draft.advice,
//       followUpInstructions: draft.followUpInstructions,
//       items: newItems,
//     });
//     setDraft(res.data);
//     await refreshSafety(res.data);
//   };

//   const refreshSafety = async (d) => {
//     try {
//       const res = await api.post(`/api/hms/encounters/${encounter.id}/prescriptions/check-safety`, {
//         diagnosisSummary: d.diagnosisSummary,
//         advice: d.advice,
//         followUpInstructions: d.followUpInstructions,
//         items: d.items,
//       });
//       setWarnings(res.data.warnings || []);
//     } catch { /* ignore */ }
//   };

//   const finalize = async () => {
//     if (!draft) return;
//     if (!window.confirm('Finalize this prescription? It becomes immutable and a number is assigned.')) return;
//     setSaving(true); setError('');
//     try {
//       await api.post(`/api/hms/prescriptions/${draft.id}/finalize`);
//       await load();
//     } catch (e) {
//       setError(e?.response?.data?.error || 'Failed to finalize prescription.');
//     } finally { setSaving(false); }
//   };

//   // render: draft items table with editable fields, warnings, finalize + print buttons
//   // (see §7.3 for print preview)
//   return (
//     <div className="hms-card">
//       <h4 style={{ margin: '0 0 12px', fontSize: 15 }}>Prescription</h4>
//       {error && <div className="hms-alert hms-alert-error">{error}</div>}

//       {warnings.length > 0 && (
//         <div className="hms-alert hms-alert-warning" style={{ marginBottom: 12 }}>
//           {warnings.map((w, i) => (
//             <div key={i} style={{ color: w.severity === 'error' ? '#b91c1c' : '#92400e' }}>
//               <strong>{w.severity.toUpperCase()}:</strong> {w.message}
//             </div>
//           ))}
//         </div>
//       )}

//       {!draft && !isFinalized && (
//         <div className="hms-empty">No prescription yet. Add medications below.</div>
//       )}

//       {draft && (
//         <div className="hms-table-responsive">
//           <div style={{ minWidth: 900 }}>
//             {draft.items.map((it, idx) => (
//               <div key={idx} style={{ borderBottom: '1px solid #e2e8f0', padding: 12 }}>
//                 <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 8 }}>
//                   <strong>{it.drugName} {it.strength} {it.form}</strong>
//                   {!isFinalized && (
//                     <button className="hms-btn hms-btn-secondary hms-btn-sm" onClick={() => removeItem(idx)}>
//                       <FaTrash />
//                     </button>
//                   )}
//                 </div>
//                 <div style={{ display: 'grid', gridTemplateColumns: 'repeat(4, 1fr)', gap: 8 }}>
//                   <label>Dose <input className="hms-input" type="number" value={it.dose}
//                     onChange={e => updateItem(idx, { dose: parseFloat(e.target.value) || 0 })} disabled={isFinalized} /></label>
//                   <label>Unit
//                     <select className="hms-input" value={it.doseUnit}
//                       onChange={e => updateItem(idx, { doseUnit: e.target.value })} disabled={isFinalized}>
//                       <option>mg</option><option>mL</option><option>tablet</option><option>puff</option><option>drop</option>
//                     </select></label>
//                   <label>Frequency
//                     <select className="hms-input" value={it.frequency}
//                       onChange={e => {
//                         const f = e.target.value;
//                         const map = { OD: 1, BID: 2, TID: 3, QID: 4 };
//                         updateItem(idx, { frequency: f, frequencyPerDay: map[f] ?? it.frequencyPerDay });
//                       }} disabled={isFinalized}>
//                       <option>OD</option><option>BID</option><option>TID</option><option>QID</option>
//                       <option>Every 8h</option><option>Every 12h</option><option>PRN</option>
//                     </select></label>
//                   <label>Duration (days) <input className="hms-input" type="number" value={it.durationDays}
//                     onChange={e => updateItem(idx, { durationDays: parseInt(e.target.value) || 0 })} disabled={isFinalized} /></label>
//                 </div>
//                 <label style={{ display: 'block', marginTop: 8 }}>Instructions
//                   <input className="hms-input" value={it.instructions || ''}
//                     onChange={e => updateItem(idx, { instructions: e.target.value })} disabled={isFinalized} />
//                 </label>
//               </div>
//             ))}
//           </div>
//         </div>
//       )}

//       {!isFinalized && (
//         <div style={{ marginTop: 12, position: 'relative' }}>
//           <input className="hms-input" placeholder="Search medication by name or generic…"
//                  value={medQuery} onChange={e => setMedQuery(e.target.value)} />
//           {medResults.length > 0 && (
//             <div className="hms-card" style={{ position: 'absolute', zIndex: 20, top: '100%', left: 0, right: 0, maxHeight: 240, overflow: 'auto', marginTop: 4 }}>
//               {medResults.map(m => (
//                 <div key={m.id} onClick={() => addMedication(m)} style={{ padding: '8px 10px', cursor: 'pointer', borderBottom: '1px solid #f1f5f9' }}>
//                   <div><strong>{m.name}</strong></div>
//                   <div style={{ fontSize: 12, color: '#64748b' }}>{m.genericName} · {m.strength} {m.form} · {m.route}</div>
//                 </div>
//               ))}
//             </div>
//           )}
//         </div>
//       )}

//       {draft && !isFinalized && (
//         <div style={{ marginTop: 16, display: 'flex', gap: 8, justifyContent: 'flex-end' }}>
//           <button className="hms-btn hms-btn-primary" onClick={finalize}
//                   disabled={saving || warnings.some(w => w.severity === 'error')}>
//             <FaCheckCircle /> {saving ? 'Finalizing…' : 'Finalize Prescription'}
//           </button>
//         </div>
//       )}

//       {draft && draft.status === 'Finalized' && (
//         <div style={{ marginTop: 16, display: 'flex', gap: 8, justifyContent: 'flex-end' }}>
//           <div style={{ marginRight: 'auto', color: '#059669', fontWeight: 600 }}>
//             <FaCheckCircle /> Finalized · {draft.prescriptionNumber}
//           </div>
//           <button className="hms-btn hms-btn-secondary" onClick={() => setShowPrint(true)}>
//             <FaPrint /> Print / Save PDF
//           </button>
//         </div>
//       )}

//       {showPrint && draft && (
//         <PrescriptionPrintPreview prescription={draft} onClose={() => setShowPrint(false)} />
//       )}
//     </div>
//   );
// };

// export default PrescriptionPanel;

//-----------------------------------------------------------end1

// import React, { useEffect, useState } from 'react';
// import { FaPlus, FaTrash, FaPrint, FaCheckCircle } from 'react-icons/fa';
// import api from '../../services/api';
// import PrescriptionPrintPreview from './PrescriptionPrintPreview';

// const FREQUENCIES = [
//   { code: 'OD',         label: 'OD — once daily',         perDay: 1 },
//   { code: 'BD',         label: 'BD — twice daily',        perDay: 2 },
//   { code: 'BID',        label: 'BID — twice daily',       perDay: 2 },
//   { code: 'TDS',        label: 'TDS — three times daily', perDay: 3 },
//   { code: 'TID',        label: 'TID — three times daily', perDay: 3 },
//   { code: 'QID',        label: 'QID — four times daily',  perDay: 4 },
//   { code: 'Every 4h',   label: 'Every 4 hours',           perDay: 6 },
//   { code: 'Every 6h',   label: 'Every 6 hours',           perDay: 4 },
//   { code: 'Every 8h',   label: 'Every 8 hours',           perDay: 3 },
//   { code: 'Every 12h',  label: 'Every 12 hours',          perDay: 2 },
//   { code: 'Night Only', label: 'Night only (QHS)',        perDay: 1 },
//   { code: 'STAT',       label: 'STAT — single dose',      perDay: 1 },
//   { code: 'PRN',        label: 'PRN — as needed',         perDay: null },
// ];

// const DOSE_UNITS = ['mg', 'mcg', 'g', 'mL', 'tablet', 'capsule', 'puff', 'drop', 'IU', 'unit'];

// const SOURCE_BADGE = {
//   hms:         { text: 'HMS',     color: '#059669' },
//   composition: { text: 'GENERIC', color: '#0369a1' },
//   item:        { text: 'BRAND',   color: '#7c3aed' },
// };

// const EMPTY_ITEM = {
//   medicationId: null, compositionId: null, itemId: null,
//   dose: 0, doseUnit: 'mg', route: 'Oral',
//   frequency: 'TID', frequencyPerDay: 3, durationDays: 5,
//   quantityToDispense: null, instructions: '', isPrn: false, prnReason: '',
//   allergyOverride: false, allergyOverrideReason: '', sortOrder: 0,
// };

// const defaultUnitForForm = (form) => {
//   const f = (form || '').toLowerCase();
//   if (f.includes('tablet')) return 'tablet';
//   if (f.includes('capsule')) return 'capsule';
//   if (f.includes('syrup') || f.includes('suspension') || f.includes('injection') || f.includes('infusion')) return 'mL';
//   if (f.includes('inhaler')) return 'puff';
//   if (f.includes('drop')) return 'drop';
//   return 'mg';
// };

// const PrescriptionPanel = ({ encounter, isFinalized }) => {
//   const [draft, setDraft]       = useState(null);
//   const [warnings, setWarnings] = useState([]);
//   const [medQuery, setMedQuery] = useState('');
//   const [medResults, setMedResults] = useState([]);
//   const [error, setError]       = useState('');
//   const [saving, setSaving]     = useState(false);
//   const [showPrint, setShowPrint] = useState(false);

//   const load = async () => {
//     try {
//       const res = await api.get(`/api/hms/encounters/${encounter.id}/prescriptions`);
//       const list = res.data || [];
//       const openDraft = list.find(p => p.status === 'Draft');
//       setDraft(openDraft || null);
//     } catch (e) {
//       setError(e?.response?.data?.error || 'Failed to load prescription.');
//     }
//   };

//   useEffect(() => { if (encounter) load(); }, [encounter?.id]);

//   // Medication search
//   useEffect(() => {
//     if (medQuery.trim().length < 2) { setMedResults([]); return; }
//     const t = setTimeout(async () => {
//       try {
//         const res = await api.get('/api/hms/medications', { params: { q: medQuery } });
//         setMedResults(res.data);
//       } catch { /* ignore */ }
//     }, 250);
//     return () => clearTimeout(t);
//   }, [medQuery]);

//   const ensureDraft = async () => {
//     if (draft) return draft;
//     const res = await api.post(`/api/hms/encounters/${encounter.id}/prescriptions`, {
//       diagnosisSummary: '',
//       advice: '',
//       followUpInstructions: '',
//       items: [],
//     });
//     setDraft(res.data);
//     return res.data;
//   };

//   const addMedication = async (med) => {
//     setError('');
//     try {
//       const d = await ensureDraft();
//       const item = {
//         ...EMPTY_ITEM,
//         medicationId:  med.source === 'hms'         ? med.id            : null,
//         compositionId: med.source === 'composition' ? med.compositionId : null,
//         itemId:        med.source === 'item'        ? med.itemId        : null,
//         dose:          parseFloat(med.strength) || 1,
//         doseUnit:      defaultUnitForForm(med.form),
//         route:         med.route || 'Oral',
//         sortOrder:     d.items.length,
//         quantityToDispense: EMPTY_ITEM.frequencyPerDay * EMPTY_ITEM.durationDays,
//       };
//       const newItems = [...d.items, item];
//       const res = await api.put(`/api/hms/prescriptions/${d.id}`, {
//         diagnosisSummary: d.diagnosisSummary,
//         advice: d.advice,
//         followUpInstructions: d.followUpInstructions,
//         items: newItems,
//       });
//       setDraft(res.data);
//       setMedQuery(''); setMedResults([]);
//       await refreshSafety(res.data);
//     } catch (e) {
//       setError(e?.response?.data?.error || 'Failed to add medication.');
//     }
//   };

//   const updateItem = async (idx, patch) => {
//     const newItems = draft.items.map((it, i) => i === idx ? { ...it, ...patch } : it);
//     const res = await api.put(`/api/hms/prescriptions/${draft.id}`, {
//       diagnosisSummary: draft.diagnosisSummary,
//       advice: draft.advice,
//       followUpInstructions: draft.followUpInstructions,
//       items: newItems,
//     });
//     setDraft(res.data);
//     await refreshSafety(res.data);
//   };

//   const removeItem = async (idx) => {
//     const newItems = draft.items.filter((_, i) => i !== idx);
//     const res = await api.put(`/api/hms/prescriptions/${draft.id}`, {
//       diagnosisSummary: draft.diagnosisSummary,
//       advice: draft.advice,
//       followUpInstructions: draft.followUpInstructions,
//       items: newItems,
//     });
//     setDraft(res.data);
//     await refreshSafety(res.data);
//   };

//   const refreshSafety = async (d) => {
//     try {
//       const res = await api.post(`/api/hms/encounters/${encounter.id}/prescriptions/check-safety`, {
//         diagnosisSummary: d.diagnosisSummary,
//         advice: d.advice,
//         followUpInstructions: d.followUpInstructions,
//         items: d.items,
//       });
//       setWarnings(res.data.warnings || []);
//     } catch { /* ignore */ }
//   };

//   const finalize = async () => {
//     if (!draft) return;
//     if (!window.confirm('Finalize this prescription? It becomes immutable and a number is assigned.')) return;
//     setSaving(true); setError('');
//     try {
//       await api.post(`/api/hms/prescriptions/${draft.id}/finalize`);
//       await load();
//     } catch (e) {
//       setError(e?.response?.data?.error || 'Failed to finalize prescription.');
//     } finally { setSaving(false); }
//   };

//   const handleFrequencyChange = (idx, it, code) => {
//     const f = FREQUENCIES.find(x => x.code === code);
//     updateItem(idx, { frequency: code, frequencyPerDay: f?.perDay ?? it.frequencyPerDay });
//   };

//   return (
//     <div className="hms-card">
//       <h4 style={{ margin: '0 0 12px', fontSize: 15 }}>Prescription</h4>
//       {error && <div className="hms-alert hms-alert-error">{error}</div>}

//       {warnings.length > 0 && (
//         <div className="hms-alert hms-alert-warning" style={{ marginBottom: 12 }}>
//           {warnings.map((w, i) => (
//             <div key={i} style={{
//               color: w.severity === 'error' ? '#b91c1c'
//                    : w.severity === 'info'  ? '#1d4ed8'
//                    : '#92400e'
//             }}>
//               <strong>{w.severity.toUpperCase()}:</strong> {w.message}
//             </div>
//           ))}
//         </div>
//       )}

//       {!draft && !isFinalized && (
//         <div className="hms-empty">No prescription yet. Add medications below.</div>
//       )}

//       {draft && (
//         <div className="hms-table-responsive">
//           <div style={{ minWidth: 900 }}>
//             {draft.items.map((it, idx) => (
//               <div key={idx} style={{ borderBottom: '1px solid #e2e8f0', padding: 12 }}>
//                 <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 8 }}>
//                   <strong>
//                     {it.drugName} {it.strength} {it.form}
//                     {it.genericName && (
//                       <span style={{ fontSize: 11, color: '#64748b', marginLeft: 6 }}>
//                         ({it.genericName})
//                       </span>
//                     )}
//                   </strong>
//                   {!isFinalized && (
//                     <button className="hms-btn hms-btn-secondary hms-btn-sm" onClick={() => removeItem(idx)}>
//                       <FaTrash />
//                     </button>
//                   )}
//                 </div>

//                 <div style={{ display: 'grid', gridTemplateColumns: 'repeat(4, 1fr)', gap: 8 }}>
//                   <label>Dose
//                     <input className="hms-input" type="number" step="any" min="0" value={it.dose}
//                       onChange={e => updateItem(idx, { dose: parseFloat(e.target.value) || 0 })}
//                       disabled={isFinalized} />
//                   </label>
//                   <label>Unit
//                     <select className="hms-input" value={it.doseUnit}
//                       onChange={e => updateItem(idx, { doseUnit: e.target.value })}
//                       disabled={isFinalized}>
//                       {DOSE_UNITS.map(u => <option key={u} value={u}>{u}</option>)}
//                     </select>
//                   </label>
//                   <label>Frequency
//                     <select className="hms-input" value={it.frequency}
//                       onChange={e => handleFrequencyChange(idx, it, e.target.value)}
//                       disabled={isFinalized}>
//                       {FREQUENCIES.map(f => (
//                         <option key={f.code} value={f.code}>{f.label}</option>
//                       ))}
//                     </select>
//                   </label>
//                   <label>Duration (days)
//                     <input className="hms-input" type="number" min="1" value={it.durationDays}
//                       onChange={e => updateItem(idx, { durationDays: parseInt(e.target.value) || 0 })}
//                       disabled={isFinalized} />
//                   </label>
//                 </div>

//                 <label style={{ display: 'block', marginTop: 8 }}>Instructions
//                   <input className="hms-input" value={it.instructions || ''}
//                     onChange={e => updateItem(idx, { instructions: e.target.value })}
//                     disabled={isFinalized} />
//                 </label>

//                 {!isFinalized && (
//                   <label style={{ display: 'flex', alignItems: 'center', gap: 6, marginTop: 8, fontSize: 12 }}>
//                     <input type="checkbox" checked={!!it.isPrn}
//                       onChange={e => updateItem(idx, { isPrn: e.target.checked })} />
//                     PRN (as needed)
//                     {it.isPrn && (
//                       <input className="hms-input" style={{ marginLeft: 8, flex: 1 }}
//                         placeholder="PRN reason…" value={it.prnReason || ''}
//                         onChange={e => updateItem(idx, { prnReason: e.target.value })} />
//                     )}
//                   </label>
//                 )}
//               </div>
//             ))}
//           </div>
//         </div>
//       )}

//       {!isFinalized && (
//         <div style={{ marginTop: 12, position: 'relative' }}>
//           <input className="hms-input" placeholder="Search medication by name or generic…"
//                  value={medQuery} onChange={e => setMedQuery(e.target.value)} />
//           {medResults.length > 0 && (
//             <div className="hms-card" style={{
//               position: 'absolute', zIndex: 20, top: '100%', left: 0, right: 0,
//               maxHeight: 280, overflow: 'auto', marginTop: 4, padding: 4,
//             }}>
//               {medResults.map(m => {
//                 const key = `${m.source}-${m.id || m.compositionId || m.itemId}`;
//                 const badge = SOURCE_BADGE[m.source] || SOURCE_BADGE.hms;
//                 return (
//                   <div key={key} onClick={() => addMedication(m)}
//                        style={{ padding: '8px 10px', cursor: 'pointer', borderBottom: '1px solid #f1f5f9' }}>
//                     <div>
//                       <strong>{m.name}</strong>
//                       <span style={{ fontSize: 11, color: badge.color, marginLeft: 6 }}>
//                         {badge.text}
//                       </span>
//                       {m.needsReview && (
//                         <span style={{ fontSize: 11, color: '#b45309', marginLeft: 6 }}>
//                           UNREVIEWED
//                         </span>
//                       )}
//                     </div>
//                     <div style={{ fontSize: 12, color: '#64748b' }}>
//                       {m.genericName && <>Generic: {m.genericName} · </>}
//                       {m.strength} {m.form}
//                       {m.route && <> · {m.route}</>}
//                       {m.manufacturer && <> · {m.manufacturer}</>}
//                     </div>
//                   </div>
//                 );
//               })}
//             </div>
//           )}
//         </div>
//       )}

//       {draft && !isFinalized && (
//         <div style={{ marginTop: 16, display: 'flex', gap: 8, justifyContent: 'flex-end' }}>
//           <button className="hms-btn hms-btn-primary" onClick={finalize}
//                   disabled={saving || warnings.some(w => w.severity === 'error')}>
//             <FaCheckCircle /> {saving ? 'Finalizing…' : 'Finalize Prescription'}
//           </button>
//         </div>
//       )}

//       {draft && draft.status === 'Finalized' && (
//         <div style={{ marginTop: 16, display: 'flex', gap: 8, justifyContent: 'flex-end' }}>
//           <div style={{ marginRight: 'auto', color: '#059669', fontWeight: 600 }}>
//             <FaCheckCircle /> Finalized · {draft.prescriptionNumber}
//           </div>
//           <button className="hms-btn hms-btn-secondary" onClick={() => setShowPrint(true)}>
//             <FaPrint /> Print / Save PDF
//           </button>
//         </div>
//       )}

//       {showPrint && draft && (
//         <PrescriptionPrintPreview prescription={draft} onClose={() => setShowPrint(false)} />
//       )}
//     </div>
//   );
// };

// export default PrescriptionPanel;

//-----------------------------------------------------------end2
import React, { useEffect, useState } from 'react';
import { FaPlus, FaTrash, FaPrint, FaCheckCircle } from 'react-icons/fa';
import api from '../../services/api';
import PrescriptionPrintPreview from './PrescriptionPrintPreview';

const FREQUENCIES = [
  { code: 'OD',         label: 'OD — once daily',         perDay: 1 },
  { code: 'BD',         label: 'BD — twice daily',        perDay: 2 },
  { code: 'BID',        label: 'BID — twice daily',       perDay: 2 },
  { code: 'TDS',        label: 'TDS — three times daily', perDay: 3 },
  { code: 'TID',        label: 'TID — three times daily', perDay: 3 },
  { code: 'QID',        label: 'QID — four times daily',  perDay: 4 },
  { code: 'Every 4h',   label: 'Every 4 hours',           perDay: 6 },
  { code: 'Every 6h',   label: 'Every 6 hours',           perDay: 4 },
  { code: 'Every 8h',   label: 'Every 8 hours',           perDay: 3 },
  { code: 'Every 12h',  label: 'Every 12 hours',          perDay: 2 },
  { code: 'Night Only', label: 'Night only (QHS)',        perDay: 1 },
  { code: 'STAT',       label: 'STAT — single dose',      perDay: 1 },
  { code: 'PRN',        label: 'PRN — as needed',         perDay: null },
];

const DOSE_UNITS = ['mg', 'mcg', 'g', 'mL', 'tablet', 'capsule', 'puff', 'drop', 'IU', 'unit'];

const SOURCE_BADGE = {
  hms:         { text: 'HMS',     color: '#059669' },
  composition: { text: 'GENERIC', color: '#0369a1' },
  item:        { text: 'BRAND',   color: '#7c3aed' },
};

const EMPTY_ITEM = {
  medicationId: null, compositionId: null, itemId: null,
  dose: 0, doseUnit: 'mg', route: 'Oral',
  frequency: 'TID', frequencyPerDay: 3, durationDays: 5,
  quantityToDispense: null, instructions: '', isPrn: false, prnReason: '',
  allergyOverride: false, allergyOverrideReason: '', sortOrder: 0,
};

const defaultUnitForForm = (form) => {
  const f = (form || '').toLowerCase();
  if (f.includes('tablet')) return 'tablet';
  if (f.includes('capsule')) return 'capsule';
  if (f.includes('syrup') || f.includes('suspension') || f.includes('injection') || f.includes('infusion')) return 'mL';
  if (f.includes('inhaler')) return 'puff';
  if (f.includes('drop')) return 'drop';
  return 'mg';
};

const PrescriptionPanel = ({ encounter, isFinalized }) => {
  const [draft, setDraft]           = useState(null);
  const [finalized, setFinalized]   = useState([]);
  const [warnings, setWarnings]     = useState([]);
  const [medQuery, setMedQuery]     = useState('');
  const [medResults, setMedResults] = useState([]);
  const [error, setError]           = useState('');
  const [saving, setSaving]         = useState(false);
  const [printTarget, setPrintTarget] = useState(null);

  const load = async () => {
    try {
      const res = await api.get(`/api/hms/encounters/${encounter.id}/prescriptions`);
      const list = res.data || [];
      const openDraft = list.find(p => p.status === 'Draft');
      const finalizedList = list.filter(p => p.status === 'Finalized');

      setDraft(openDraft || null);
      setFinalized(finalizedList);
    } catch (e) {
      setError(e?.response?.data?.error || 'Failed to load prescription.');
    }
  };

  useEffect(() => { if (encounter) load(); }, [encounter?.id]);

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
        medicationId:  med.source === 'hms'         ? med.id            : null,
        compositionId: med.source === 'composition' ? med.compositionId : null,
        itemId:        med.source === 'item'        ? med.itemId        : null,
        dose:          parseFloat(med.strength) || 1,
        doseUnit:      defaultUnitForForm(med.form),
        route:         med.route || 'Oral',
        sortOrder:     d.items.length,
        quantityToDispense: EMPTY_ITEM.frequencyPerDay * EMPTY_ITEM.durationDays,
      };
      const newItems = [...d.items, item];
      const res = await api.put(`/api/hms/prescriptions/${d.id}`, {
        diagnosisSummary: d.diagnosisSummary,
        advice: d.advice,
        followUpInstructions: d.followUpInstructions,
        items: newItems,
      });
      setDraft(res.data);
      setMedQuery('');
      setMedResults([]);
      await refreshSafety(res.data);
    } catch (e) {
      setError(e?.response?.data?.error || 'Failed to add medication.');
    }
  };

  const updateItem = async (idx, patch) => {
    if (!draft || draft.status !== 'Draft') return;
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
    if (!draft || draft.status !== 'Draft') return;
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
    setSaving(true);
    setError('');
    try {
      await api.post(`/api/hms/prescriptions/${draft.id}/finalize`);
      setWarnings([]);
      await load();
    } catch (e) {
      setError(e?.response?.data?.error || 'Failed to finalize prescription.');
    } finally {
      setSaving(false);
    }
  };

  const handleFrequencyChange = (idx, it, code) => {
    const f = FREQUENCIES.find(x => x.code === code);
    updateItem(idx, { frequency: code, frequencyPerDay: f?.perDay ?? it.frequencyPerDay });
  };

  const fieldLabelStyle = {
    display: 'flex',
    flexDirection: 'column',
    gap: 4,
    fontSize: 12,
    fontWeight: 500,
    color: '#475569',
    minWidth: 0,
  };

  const controlStyle = {
    width: '100%',
    boxSizing: 'border-box',
  };

  const draftLocked = isFinalized || (draft && draft.status !== 'Draft');

  return (
    <div className="hms-card" style={{ maxWidth: '100%', minWidth: 0, boxSizing: 'border-box' }}>
      <h4 style={{ margin: '0 0 12px', fontSize: 15 }}>Prescription</h4>
      {error && <div className="hms-alert hms-alert-error">{error}</div>}

      {warnings.length > 0 && (
        <div className="hms-alert hms-alert-warning" style={{ marginBottom: 12, fontSize: 13 }}>
          {warnings.map((w, i) => (
            <div key={i} style={{
              color: w.severity === 'error' ? '#b91c1c'
                   : w.severity === 'info'  ? '#1d4ed8'
                   : '#92400e',
              marginBottom: 2,
            }}>
              <strong>{w.severity.toUpperCase()}:</strong> {w.message}
            </div>
          ))}
        </div>
      )}

      {/* ── Editable Draft ───────────────────────────────────── */}
      {draft && (
        <div style={{ display: 'flex', flexDirection: 'column', gap: 10, maxWidth: '100%' }}>
          {draft.items.map((it, idx) => (
            <div key={idx} style={{
              border: '1px solid #e2e8f0',
              borderRadius: 8,
              padding: 12,
              background: '#fff',
              boxSizing: 'border-box',
            }}>
              <div style={{
                display: 'flex',
                justifyContent: 'space-between',
                alignItems: 'flex-start',
                gap: 8,
                marginBottom: 10,
              }}>
                <div style={{ fontWeight: 600, fontSize: 14, wordBreak: 'break-word' }}>
                  {it.drugName} {it.strength} {it.form}
                  {it.genericName && (
                    <span style={{ fontSize: 11, color: '#64748b', marginLeft: 6 }}>
                      ({it.genericName})
                    </span>
                  )}
                </div>
                {!draftLocked && (
                  <button
                    type="button"
                    className="hms-btn hms-btn-secondary hms-btn-sm"
                    onClick={() => removeItem(idx)}
                    style={{ flexShrink: 0 }}
                  >
                    <FaTrash />
                  </button>
                )}
              </div>

              <div style={{
                display: 'grid',
                gridTemplateColumns: 'repeat(auto-fit, minmax(110px, 1fr))',
                gap: 8,
              }}>
                <label style={fieldLabelStyle}>
                  Dose
                  <input
                    className="hms-input"
                    style={controlStyle}
                    type="number"
                    step="any"
                    min="0"
                    value={it.dose}
                    onChange={e => updateItem(idx, { dose: parseFloat(e.target.value) || 0 })}
                    disabled={draftLocked}
                  />
                </label>

                <label style={fieldLabelStyle}>
                  Unit
                  <select
                    className="hms-input"
                    style={controlStyle}
                    value={it.doseUnit}
                    onChange={e => updateItem(idx, { doseUnit: e.target.value })}
                    disabled={draftLocked}
                  >
                    {DOSE_UNITS.map(u => <option key={u} value={u}>{u}</option>)}
                  </select>
                </label>

                <label style={fieldLabelStyle}>
                  Frequency
                  <select
                    className="hms-input"
                    style={controlStyle}
                    value={it.frequency}
                    onChange={e => handleFrequencyChange(idx, it, e.target.value)}
                    disabled={draftLocked}
                  >
                    {FREQUENCIES.map(f => (
                      <option key={f.code} value={f.code}>{f.label}</option>
                    ))}
                  </select>
                </label>

                <label style={fieldLabelStyle}>
                  Duration (days)
                  <input
                    className="hms-input"
                    style={controlStyle}
                    type="number"
                    min="1"
                    value={it.durationDays}
                    onChange={e => updateItem(idx, { durationDays: parseInt(e.target.value) || 0 })}
                    disabled={draftLocked}
                  />
                </label>
              </div>

              <label style={{ ...fieldLabelStyle, marginTop: 8 }}>
                Instructions
                <input
                  className="hms-input"
                  style={controlStyle}
                  value={it.instructions || ''}
                  onChange={e => updateItem(idx, { instructions: e.target.value })}
                  disabled={draftLocked}
                />
              </label>

              {!draftLocked && (
                <div style={{
                  display: 'flex',
                  flexWrap: 'wrap',
                  alignItems: 'center',
                  gap: 8,
                  marginTop: 8,
                  fontSize: 12,
                }}>
                  <label style={{ display: 'flex', alignItems: 'center', gap: 6 }}>
                    <input
                      type="checkbox"
                      checked={!!it.isPrn}
                      onChange={e => updateItem(idx, { isPrn: e.target.checked })}
                    />
                    PRN (as needed)
                  </label>
                  {it.isPrn && (
                    <input
                      className="hms-input"
                      style={{ flex: '1 1 160px', minWidth: 0 }}
                      placeholder="PRN reason…"
                      value={it.prnReason || ''}
                      onChange={e => updateItem(idx, { prnReason: e.target.value })}
                    />
                  )}
                </div>
              )}
            </div>
          ))}
        </div>
      )}

      {!draft && finalized.length === 0 && !isFinalized && (
        <div className="hms-empty">No prescription yet. Add medications below.</div>
      )}

      {/* ── Medication Search ────────────────────────────────── */}
      {!draftLocked && (
        <div style={{ marginTop: 12, position: 'relative', maxWidth: '100%' }}>
          <input
            className="hms-input"
            style={controlStyle}
            placeholder="Search medication by name or generic…"
            value={medQuery}
            onChange={e => setMedQuery(e.target.value)}
          />
          {medResults.length > 0 && (
            <div
              className="hms-card"
              style={{
                position: 'absolute',
                zIndex: 20,
                top: '100%',
                left: 0,
                right: 0,
                maxHeight: 260,
                overflowY: 'auto',
                marginTop: 4,
                padding: 4,
                boxShadow: '0 4px 12px rgba(0,0,0,0.1)',
                boxSizing: 'border-box',
              }}
            >
              {medResults.map(m => {
                const key = `${m.source}-${m.id || m.compositionId || m.itemId}`;
                const badge = SOURCE_BADGE[m.source] || SOURCE_BADGE.hms;
                return (
                  <div
                    key={key}
                    onClick={() => addMedication(m)}
                    style={{
                      padding: '8px 10px',
                      cursor: 'pointer',
                      borderBottom: '1px solid #f1f5f9',
                      wordBreak: 'break-word',
                    }}
                  >
                    <div style={{ fontSize: 13 }}>
                      <strong>{m.name}</strong>
                      <span style={{ fontSize: 11, color: badge.color, marginLeft: 6 }}>
                        {badge.text}
                      </span>
                      {m.needsReview && (
                        <span style={{ fontSize: 11, color: '#b45309', marginLeft: 6 }}>
                          UNREVIEWED
                        </span>
                      )}
                    </div>
                    <div style={{ fontSize: 12, color: '#64748b' }}>
                      {m.genericName && <>Generic: {m.genericName} · </>}
                      {m.strength} {m.form}
                      {m.route && <> · {m.route}</>}
                      {m.manufacturer && <> · {m.manufacturer}</>}
                    </div>
                  </div>
                );
              })}
            </div>
          )}
        </div>
      )}

      {/* ── Finalize Draft Button ────────────────────────────── */}
      {draft && !draftLocked && (
        <div style={{
          marginTop: 16,
          display: 'flex',
          gap: 8,
          justifyContent: 'flex-end',
          flexWrap: 'wrap',
        }}>
          <button
            className="hms-btn hms-btn-primary"
            onClick={finalize}
            disabled={saving || draft.items.length === 0 || warnings.some(w => w.severity === 'error')}
          >
            <FaCheckCircle /> {saving ? 'Finalizing…' : 'Finalize Prescription'}
          </button>
        </div>
      )}

      {/* ── Finalized Prescriptions (Read-only) ──────────────── */}
      {finalized.length > 0 && (
        <div style={{ marginTop: 16, display: 'flex', flexDirection: 'column', gap: 12 }}>
          {finalized.map(p => (
            <div key={p.id} style={{
              border: '1px solid #a7f3d0',
              borderRadius: 8,
              padding: 12,
              background: '#f0fdf4',
              boxSizing: 'border-box',
            }}>
              <div style={{
                display: 'flex',
                justifyContent: 'space-between',
                alignItems: 'center',
                flexWrap: 'wrap',
                gap: 8,
                marginBottom: 8,
              }}>
                <div style={{ color: '#059669', fontWeight: 600, fontSize: 13 }}>
                  <FaCheckCircle /> Finalized · {p.prescriptionNumber}
                  {p.finalizedAt && (
                    <span style={{ fontWeight: 400, color: '#64748b', marginLeft: 8 }}>
                      {new Date(p.finalizedAt).toLocaleString()}
                    </span>
                  )}
                </div>
                <button
                  type="button"
                  className="hms-btn hms-btn-secondary hms-btn-sm"
                  onClick={() => setPrintTarget(p)}
                >
                  <FaPrint /> Print
                </button>
              </div>

              {p.items.map((it, i) => (
                <div key={i} style={{
                  padding: '6px 0',
                  borderBottom: i < p.items.length - 1 ? '1px solid #dcfce7' : 'none',
                  fontSize: 13,
                }}>
                  <strong>{it.drugName}</strong> {it.strength} {it.form}
                  {it.genericName && (
                    <span style={{ color: '#64748b' }}> ({it.genericName})</span>
                  )}
                  {' — '}
                  {it.dose} {it.doseUnit} · {it.frequency} · {it.durationDays}d
                  {it.isPrn && ' · PRN'}
                  {it.instructions && (
                    <div style={{ fontSize: 12, color: '#64748b' }}>{it.instructions}</div>
                  )}
                </div>
              ))}
            </div>
          ))}
        </div>
      )}

      {/* ── Print Preview Modal ──────────────────────────────── */}
      {printTarget && (
        <PrescriptionPrintPreview
          prescription={printTarget}
          onClose={() => setPrintTarget(null)}
        />
      )}
    </div>
  );
};

export default PrescriptionPanel;