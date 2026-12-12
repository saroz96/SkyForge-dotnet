import React, { useEffect, useRef, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { FaSearch, FaUserInjured, FaExternalLinkAlt } from 'react-icons/fa';
import api from '../../../components/services/api'; // ✅ Direct API import

/**
 * Debounced live-search panel shown on the right side of PatientForm.
 * Filters existing patients by the first/last name being typed so the
 * reception user can spot a duplicate before submitting.
 */
const LivePatientMatches = ({ firstName, lastName, phone, currentPatientId }) => {
  const navigate = useNavigate();
  const [matches, setMatches]   = useState([]);
  const [loading, setLoading]   = useState(false);
  const [error, setError]       = useState('');
  const [touched, setTouched]   = useState(false);   // ← only show after typing
  const reqIdRef = useRef(0);

  useEffect(() => {
    const fn = (firstName || '').trim();
    const ln = (lastName  || '').trim();
    const ph = (phone     || '').trim();

    // Don't fire until we have at least 2 chars in name OR 3 chars in phone
    if (fn.length + ln.length < 2 && ph.length < 3) {
      setMatches([]);
      setError('');
      setTouched(false);
      return;
    }

    setTouched(true);
    setLoading(true);
    setError('');

    const reqId = ++reqIdRef.current;

    const timer = setTimeout(async () => {
      try {
        // ✅ Direct API call
        const res = await api.post('/api/hms/patients/search', {
          page: 1,
          pageSize: 5,                 // only show top 5
          firstName: fn || undefined,
          lastName:  ln || undefined,
          phone:     ph || undefined,
        });
        
        // Ignore stale responses (user kept typing)
        if (reqId !== reqIdRef.current) return;

        const filtered = (res.data.items || []).filter(
          (p) => String(p.id) !== String(currentPatientId ?? '')
        );
        setMatches(filtered);
      } catch (e) {
        if (reqId !== reqIdRef.current) return;
        setError(e?.response?.data?.error || 'Search failed');
      } finally {
        if (reqId === reqIdRef.current) setLoading(false);
      }
    }, 350);   // 350ms debounce

    return () => clearTimeout(timer);
  }, [firstName, lastName, phone, currentPatientId]);

  if (!touched) {
    return (
      <div className="hms-card hms-live-panel">
        <div className="hms-live-panel-header">
          <FaSearch /> Live Duplicate Check
        </div>
        <div className="hms-empty" style={{ fontSize: 12 }}>
          Start typing a name or phone number. Any existing patients
          matching what you type will appear here.
        </div>
      </div>
    );
  }

  return (
    <div className="hms-card hms-live-panel">
      <div className="hms-live-panel-header">
        <FaSearch /> Live Duplicate Check
        {loading && <span className="hms-live-panel-spinner" />}
      </div>

      {error && (
        <div className="hms-alert hms-alert-error" style={{ fontSize: 12 }}>
          {error}
        </div>
      )}

      {!loading && !error && matches.length === 0 && (
        <div className="hms-live-panel-empty">
          <FaUserInjured size={20} />
          <div>No existing patient matches.</div>
          <div style={{ fontSize: 11, marginTop: 4 }}>
            You can safely register this patient.
          </div>
        </div>
      )}

      {matches.length > 0 && (
        <>
          <div className="hms-live-panel-warn">
            ⚠️ {matches.length} possible match{matches.length === 1 ? '' : 'es'} — check before registering.
          </div>
          <div className="hms-live-panel-list">
            {matches.map((p) => (
              <button
                key={p.id}
                type="button"
                className="hms-live-panel-item"
                onClick={() => navigate(`/hms/patients/${p.id}`)}
                title="Open existing patient"
              >
                <div className="hms-live-panel-item-main">
                  <span className="hms-uhid" style={{ fontSize: 10 }}>{p.uhid}</span>
                  <span className="hms-live-panel-item-name">{p.fullName}</span>
                </div>
                <div className="hms-live-panel-item-meta">
                  {p.gender || '—'} • {p.ageYears ?? '—'} y
                  {p.primaryPhone ? ` • ${p.primaryPhone}` : ''}
                </div>
                <FaExternalLinkAlt size={10} className="hms-live-panel-item-icon" />
              </button>
            ))}
          </div>
        </>
      )}
    </div>
  );
};

export default LivePatientMatches;