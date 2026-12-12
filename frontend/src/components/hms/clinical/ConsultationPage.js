import React, { useState, useEffect, useCallback } from 'react';
import { useNavigate, useParams, useSearchParams } from 'react-router-dom';
import { FaArrowLeft, FaCheckCircle, FaSpinner, FaExclamationCircle } from 'react-icons/fa';
import HmsSidebar from '../dashboard/hmsSidebar';
import { useAuth } from '../../../context/AuthContext';
import api from '../../services/api'; // ✅ Direct API import
import PatientClinicalHeader from './PatientClinicalHeader';
import PatientHistorySidebar from './PatientHistorySidebar';
import VitalsPanel from './VitalsPanel';
import ClinicalNotesForm from './ClinicalNotesForm';
import '../patients/patientStyles.css';
import './consultationStyles.css';
import DiagnosisPanel from './DiagnosisPanel';
import PrescriptionPanel from './PrescriptionPanel';

const ConsultationPage = () => {
  const navigate = useNavigate();
  const { id } = useParams(); // encounter id (if resuming)
  const [searchParams] = useSearchParams();
  const appointmentId = searchParams.get('appointmentId');
  const { currentUser } = useAuth();

  const [encounter, setEncounter] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [finalizing, setFinalizing] = useState(false);

  // ─── API Calls Directly from Component ───────────────────────

  const fetchEncounter = useCallback(async (encId) => {
    setLoading(true);
    setError('');
    try {
      const res = await api.get(`/api/hms/encounters/${encId}`);
      setEncounter(res.data);
    } catch (err) {
      setError(err.response?.data?.error || 'Failed to load consultation.');
    } finally {
      setLoading(false);
    }
  }, []);

  const createEncounter = useCallback(async (apptId) => {
    setLoading(true);
    setError('');
    try {
      const res = await api.post('/api/hms/encounters', { appointmentId: Number(apptId) });
      const newEnc = res.data;
      // Redirect to canonical URL with encounter id
      navigate(`/hms/clinical/consultation/${newEnc.id}`, { replace: true });
    } catch (err) {
      setError(err.response?.data?.error || 'Failed to create consultation.');
      setLoading(false);
    }
  }, [navigate]);

  const finalizeEncounter = async () => {
    if (!window.confirm('Finalize this consultation? This will lock the record and generate a bill. This cannot be undone.')) return;

    setFinalizing(true);
    setError('');

    try {
      // 1. Finalize the encounter
      const res = await api.post(`/api/hms/encounters/${encounter.id}/finalize`);
      setEncounter(res.data);

      // 2. Complete the linked appointment
      if (encounter.appointmentId) {
        try {
          await api.patch(`/api/hms/appointments/${encounter.appointmentId}/complete`);
        } catch (e) {
          console.warn('Failed to complete appointment:', e);
        }
      }
    } catch (err) {
      setError(err.response?.data?.error || 'Failed to finalize consultation.');
    } finally {
      setFinalizing(false);
    }
  };

  // ─── Lifecycle Hooks ─────────────────────────────────────────

  useEffect(() => {
    if (id) {
      fetchEncounter(id);
    } else if (appointmentId) {
      createEncounter(appointmentId);
    } else {
      setError('No encounter or appointment specified.');
      setLoading(false);
    }
  }, [id, appointmentId, fetchEncounter, createEncounter]);

  const isFinalized = encounter?.status === 'Finalized';

  // ─── Render States ───────────────────────────────────────────

  if (loading) {
    return (
      <div style={{ display: 'flex', minHeight: '100vh', background: '#f8fafc' }}>
        <HmsSidebar currentUser={currentUser} />
        <div style={{ flex: 1, minWidth: 0, overflow: 'auto' }}>
          <div className="hms-patient-page">
            <div className="hms-card hms-empty">
              <FaSpinner className="fa-spin" style={{ marginRight: 8 }} />
              Loading consultation...
            </div>
          </div>
        </div>
      </div>
    );
  }

  if (error && !encounter) {
    return (
      <div style={{ display: 'flex', minHeight: '100vh', background: '#f8fafc' }}>
        <HmsSidebar currentUser={currentUser} />
        <div style={{ flex: 1, minWidth: 0, overflow: 'auto' }}>
          <div className="hms-patient-page">
            <div className="hms-alert hms-alert-error" style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
              <FaExclamationCircle /> {error}
            </div>
            <button className="hms-btn hms-btn-secondary" onClick={() => navigate('/hms/frontdesk/appointments')}>
              <FaArrowLeft /> Back to Appointments
            </button>
          </div>
        </div>
      </div>
    );
  }

  if (!encounter) return null;

  // ─── Main Render ─────────────────────────────────────────────

  return (
    <div style={{ display: 'flex', minHeight: '100vh', background: '#f8fafc' }}>
      <HmsSidebar currentUser={currentUser} />
      <div style={{ flex: 1, minWidth: 0, overflow: 'auto' }}>
        <div className="hms-patient-page">

          {/* Top toolbar */}
          <div className="hms-page-header">
            <div>
              <button className="hms-btn hms-btn-secondary hms-btn-sm"
                onClick={() => navigate('/hms/frontdesk/appointments')}>
                <FaArrowLeft /> Back to Appointments
              </button>
              <h2 className="hms-page-title" style={{ marginTop: 8 }}>
                Consultation — {encounter.doctorName}
              </h2>
              <p className="hms-page-subtitle">
                {encounter.type} visit · {new Date(encounter.encounterDate).toLocaleString()}
              </p>
            </div>
          </div>

          {/* Patient banner */}
          <PatientClinicalHeader encounter={encounter} />

          {/* Finalized banner */}
          {isFinalized && (
            <div className="hms-finalized-banner">
              <span>
                <FaCheckCircle style={{ marginRight: 6 }} />
                This consultation has been finalized and is now read-only.
              </span>
              <span style={{ fontSize: 11, fontWeight: 400 }}>
                {new Date(encounter.finalizedAt).toLocaleString()}
              </span>
            </div>
          )}

          {error && <div className="hms-alert hms-alert-error">{error}</div>}

          {/* Two-column layout */}
          <div className="hms-consult-layout">
            <PatientHistorySidebar encounter={encounter} />

            <div>
              <VitalsPanel
                encounter={encounter}
                onSaved={() => fetchEncounter(encounter.id)}
                isFinalized={isFinalized}
              />

              <ClinicalNotesForm
                encounter={encounter}
                onSaved={() => fetchEncounter(encounter.id)}
                isFinalized={isFinalized}
              />

              {/* Sprint 2 placeholder — Diagnosis and Prescription */}
              {/* {!isFinalized && (
                <div className="hms-card" style={{ background: '#f8fafc', border: '1px dashed #cbd5e1', textAlign: 'center', padding: 24 }}>
                  <div style={{ fontSize: 13, color: '#64748b' }}>
                    Diagnosis and Prescription sections coming in Sprint 2
                  </div>
                </div>
              )} */}

              <DiagnosisPanel encounter={encounter} isFinalized={isFinalized} />

              <PrescriptionPanel encounter={encounter} isFinalized={isFinalized} />

              {/* Action bar */}
              {!isFinalized && (
                <div className="hms-consult-actionbar">
                  <div className="hms-consult-status">
                    <span className="dot draft" />
                    Draft — not yet finalized
                  </div>
                  <button className="hms-btn hms-btn-primary"
                    onClick={finalizeEncounter}
                    disabled={finalizing}>
                    <FaCheckCircle /> {finalizing ? 'Finalizing...' : 'Finalize Consultation'}
                  </button>
                </div>
              )}
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default ConsultationPage;