// import React, { useEffect, useState } from 'react';
// import { FaPlus, FaTrash } from 'react-icons/fa';
// import api from '../../services/api';

// const TYPES = ['Primary', 'Secondary', 'Differential', 'RuleOut'];
// const CERTAINTIES = ['Suspected', 'Provisional', 'Confirmed', 'RuledOut'];

// const DiagnosisPanel = ({ encounter, isFinalized }) => {
//   const [items, setItems] = useState([]);
//   const [query, setQuery] = useState('');
//   const [results, setResults] = useState([]);
//   const [loading, setLoading] = useState(false);
//   const [error, setError] = useState('');

//   const load = async () => {
//     try {
//       const res = await api.get(`/api/hms/encounters/${encounter.id}/diagnoses`);
//       setItems(res.data);
//     } catch (e) {
//       setError(e?.response?.data?.error || 'Failed to load diagnoses.');
//     }
//   };

//   useEffect(() => { if (encounter) load(); }, [encounter?.id]);

//   useEffect(() => {
//     if (query.trim().length < 2) { setResults([]); return; }
//     const t = setTimeout(async () => {
//       try {
//         const res = await api.get('/api/hms/diagnosis-codes', { params: { q: query } });
//         setResults(res.data);
//       } catch { /* ignore */ }
//     }, 250);
//     return () => clearTimeout(t);
//   }, [query]);

//   const addDiagnosis = async (code) => {
//     setLoading(true); setError('');
//     try {
//       const res = await api.post(`/api/hms/encounters/${encounter.id}/diagnoses`, {
//         diagnosisCodeId: code.id,
//         description: code.display,
//         type: 'Primary',
//         certainty: 'Confirmed',
//       });
//       setItems(prev => [...prev, res.data]);
//       setQuery(''); setResults([]);
//     } catch (e) {
//       setError(e?.response?.data?.error || 'Failed to add diagnosis.');
//     } finally { setLoading(false); }
//   };

//   const remove = async (id) => {
//     try {
//       await api.delete(`/api/hms/encounters/${encounter.id}/diagnoses/${id}`);
//       setItems(prev => prev.filter(d => d.id !== id));
//     } catch (e) {
//       setError(e?.response?.data?.error || 'Failed to remove diagnosis.');
//     }
//   };

//   return (
//     <div className="hms-card">
//       <h4 style={{ margin: '0 0 12px', fontSize: 15 }}>Diagnoses</h4>
//       {error && <div className="hms-alert hms-alert-error">{error}</div>}

//       {items.length === 0 && <div className="hms-history-empty" style={{ marginBottom: 12 }}>No diagnoses added.</div>}

//       {items.map(d => (
//         <div key={d.id} className="hms-history-item" style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
//           <div>
//             <div className="hms-history-item-main">
//               {d.code && <span style={{ fontFamily: 'monospace', marginRight: 6 }}>{d.code}</span>}
//               {d.description}
//             </div>
//             <div className="hms-history-item-sub">{d.type} · {d.certainty}</div>
//           </div>
//           {!isFinalized && (
//             <button className="hms-btn hms-btn-secondary hms-btn-sm" onClick={() => remove(d.id)}>
//               <FaTrash />
//             </button>
//           )}
//         </div>
//       ))}

//       {!isFinalized && (
//         <div style={{ marginTop: 12, position: 'relative' }}>
//           <input className="hms-input" placeholder="Search ICD-10 code or description…"
//                  value={query} onChange={e => setQuery(e.target.value)} disabled={loading} />
//           {results.length > 0 && (
//             <div className="hms-card" style={{
//               position: 'absolute', zIndex: 20, top: '100%', left: 0, right: 0,
//               maxHeight: 240, overflow: 'auto', marginTop: 4, padding: 4,
//             }}>
//               {results.map(r => (
//                 <div key={r.id} onClick={() => addDiagnosis(r)}
//                      style={{ padding: '8px 10px', cursor: 'pointer', borderBottom: '1px solid #f1f5f9' }}>
//                   <div style={{ fontFamily: 'monospace', fontSize: 12, color: '#64748b' }}>{r.code}</div>
//                   <div style={{ fontSize: 13 }}>{r.display}</div>
//                 </div>
//               ))}
//             </div>
//           )}
//         </div>
//       )}
//     </div>
//   );
// };

// export default DiagnosisPanel;

//-----------------------------------------------------------------------end1

import React, { useEffect, useState } from 'react';
import { FaPlus, FaTrash } from 'react-icons/fa';
import api from '../../services/api';

const TYPES = ['Primary', 'Secondary', 'Differential', 'RuleOut'];
const CERTAINTIES = ['Suspected', 'Provisional', 'Confirmed', 'RuledOut'];

const DiagnosisPanel = ({ encounter, isFinalized }) => {
  const [items, setItems] = useState([]);
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  // form state
  const [description, setDescription] = useState('');
  const [type, setType] = useState('Primary');
  const [certainty, setCertainty] = useState('Confirmed');
  const [onsetDate, setOnsetDate] = useState('');
  const [notes, setNotes] = useState('');
  const [selectedCode, setSelectedCode] = useState(null); // {id, code, display}

  // code recommendations
  const [results, setResults] = useState([]);

  const load = async () => {
    try {
      const res = await api.get(`/api/hms/encounters/${encounter.id}/diagnoses`);
      setItems(res.data);
    } catch (e) {
      setError(e?.response?.data?.error || 'Failed to load diagnoses.');
    }
  };

  useEffect(() => { if (encounter) load(); }, [encounter?.id]);

  // Recommend codes from the *description* the doctor is typing
  useEffect(() => {
    const q = description.trim();
    if (q.length < 3 || selectedCode) { setResults([]); return; }
    const t = setTimeout(async () => {
      try {
        const res = await api.get('/api/hms/diagnosis-codes', { params: { q } });
        setResults(res.data);
      } catch { /* ignore */ }
    }, 300);
    return () => clearTimeout(t);
  }, [description, selectedCode]);

  const addDiagnosis = async () => {
    if (!description.trim()) { setError('Description is required.'); return; }
    setLoading(true); setError('');
    try {
      const payload = {
        diagnosisCodeId: selectedCode?.id ?? null,
        description: description.trim(),
        type,
        certainty,
        onsetDate: onsetDate || null,
        notes: notes.trim() || null,
      };
      const res = await api.post(`/api/hms/encounters/${encounter.id}/diagnoses`, payload);
      setItems(prev => [...prev, res.data]);
      // reset form
      setDescription(''); setType('Primary'); setCertainty('Confirmed');
      setOnsetDate(''); setNotes(''); setSelectedCode(null); setResults([]);
    } catch (e) {
      setError(e?.response?.data?.error || 'Failed to add diagnosis.');
    } finally { setLoading(false); }
  };

  const remove = async (id) => {
    try {
      await api.delete(`/api/hms/encounters/${encounter.id}/diagnoses/${id}`);
      setItems(prev => prev.filter(d => d.id !== id));
    } catch (e) {
      setError(e?.response?.data?.error || 'Failed to remove diagnosis.');
    }
  };

  return (
    <div className="hms-card">
      <h4 style={{ margin: '0 0 12px', fontSize: 15 }}>Diagnoses</h4>
      {error && <div className="hms-alert hms-alert-error">{error}</div>}

      {items.length === 0 && (
        <div className="hms-history-empty" style={{ marginBottom: 12 }}>No diagnoses added.</div>
      )}

      {items.map(d => (
        <div key={d.id} className="hms-history-item"
             style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
          <div>
            <div className="hms-history-item-main">
              {d.code
                ? <span style={{ fontFamily: 'monospace', marginRight: 6 }}>{d.code}</span>
                : <span style={{ fontSize: 11, color: '#94a3b8', marginRight: 6 }}>UNCODED</span>}
              {d.description}
            </div>
            <div className="hms-history-item-sub">
              {d.type} · {d.certainty}
              {d.onsetDate && ` · onset ${new Date(d.onsetDate).toLocaleDateString()}`}
            </div>
          </div>
          {!isFinalized && (
            <button className="hms-btn hms-btn-secondary hms-btn-sm"
                    onClick={() => remove(d.id)}><FaTrash /></button>
          )}
        </div>
      ))}

      {!isFinalized && (
        <div style={{ marginTop: 12 }}>
          {/* Free-text description */}
          <textarea
            className="hms-input"
            placeholder="Diagnosis description (free text)…"
            rows={2}
            value={description}
            onChange={e => { setDescription(e.target.value); setSelectedCode(null); }}
            disabled={loading}
          />

          {/* Recommended codes (optional association) */}
          {results.length > 0 && !selectedCode && (
            <div className="hms-card" style={{ marginTop: 4, padding: 4, maxHeight: 180, overflow: 'auto' }}>
              <div style={{ fontSize: 11, color: '#64748b', padding: '4px 8px' }}>
                Suggested codes — click to attach, or ignore to save uncoded:
              </div>
              {results.map(r => (
                <div key={r.id}
                     onClick={() => { setSelectedCode(r); setResults([]); }}
                     style={{ padding: '6px 10px', cursor: 'pointer', borderBottom: '1px solid #f1f5f9' }}>
                  <div style={{ fontFamily: 'monospace', fontSize: 12, color: '#64748b' }}>{r.code}</div>
                  <div style={{ fontSize: 13 }}>{r.display}</div>
                </div>
              ))}
            </div>
          )}

          {selectedCode && (
            <div style={{ marginTop: 6, fontSize: 12 }}>
              Attached code: <span style={{ fontFamily: 'monospace' }}>{selectedCode.code}</span>{' '}
              <button className="hms-btn hms-btn-secondary hms-btn-sm"
                      onClick={() => setSelectedCode(null)}>Remove</button>
            </div>
          )}

          {/* Type / Certainty / Onset */}
          <div style={{ display: 'flex', gap: 8, marginTop: 8, flexWrap: 'wrap' }}>
            <select className="hms-input" value={type} onChange={e => setType(e.target.value)}>
              {TYPES.map(t => <option key={t} value={t}>{t}</option>)}
            </select>
            <select className="hms-input" value={certainty} onChange={e => setCertainty(e.target.value)}>
              {CERTAINTIES.map(c => <option key={c} value={c}>{c}</option>)}
            </select>
            <input className="hms-input" type="date" value={onsetDate}
                   onChange={e => setOnsetDate(e.target.value)} title="Onset date" />
          </div>

          <input className="hms-input" placeholder="Notes (optional)…"
                 value={notes} onChange={e => setNotes(e.target.value)}
                 style={{ marginTop: 8 }} />

          <button className="hms-btn hms-btn-primary hms-btn-sm"
                  style={{ marginTop: 8 }}
                  onClick={addDiagnosis} disabled={loading || !description.trim()}>
            <FaPlus /> Add diagnosis
          </button>
        </div>
      )}
    </div>
  );
};

export default DiagnosisPanel;