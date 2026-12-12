import React, { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { FaEdit, FaArrowLeft, FaShieldAlt, FaUserSlash } from 'react-icons/fa';
import api from '../../../components/services/api'; // ✅ Direct API import
import PatientOverviewTab from './PatientOverviewTab';
import PatientClinicalTab from './PatientClinicalTab';
import PatientConsentsTab from './PatientConsentsTab';
import PatientDocumentsTab from './PatientDocumentsTab';
import HmsSidebar from '../dashboard/hmsSidebar';
import { useAuth } from '../../../context/AuthContext';
import './patientStyles.css';

const TABS = [
  { key: 'overview',   label: 'Overview'   },
  { key: 'clinical',   label: 'Clinical'   },
  { key: 'consents',   label: 'Consents'   },
  { key: 'documents',  label: 'Documents'  },
];

const statusClass = (status) =>
  `hms-status-badge hms-status-${(status || 'inactive').toLowerCase()}`;

const PatientDetails = () => {
  const { id } = useParams();
  const navigate = useNavigate();
  const { currentUser } = useAuth();

  const [patient, setPatient] = useState(null);
  const [tab, setTab] = useState('overview');
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const load = async () => {
    setLoading(true);
    setError('');
    try {
      // ✅ Direct API call
      const res = await api.get(`/api/hms/patients/${id}`);
      setPatient(res.data);
    } catch (e) {
      setError(e?.response?.data?.error || 'Failed to load patient');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { load(); /* eslint-disable-next-line */ }, [id]);

  // ─── Loading / error / null states also wrapped in layout so the sidebar
  //     shows up during load and on error, matching PatientList / PatientForm.
  if (loading) {
    return (
      <div style={{ display: 'flex', minHeight: '100vh', background: '#f8fafc' }}>
        <HmsSidebar currentUser={currentUser} />
        <div style={{ flex: 1, minWidth: 0, overflow: 'auto' }}>
          <div className="hms-patient-page">
            <div className="hms-card hms-empty">Loading patient...</div>
          </div>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div style={{ display: 'flex', minHeight: '100vh', background: '#f8fafc' }}>
        <HmsSidebar currentUser={currentUser} />
        <div style={{ flex: 1, minWidth: 0, overflow: 'auto' }}>
          <div className="hms-patient-page">
            <div className="hms-card hms-alert hms-alert-error">{error}</div>
          </div>
        </div>
      </div>
    );
  }

  if (!patient) return null;

  return (
    // ⬇️ Sidebar + content, flex container
    <div style={{ display: 'flex', minHeight: '100vh', background: '#f8fafc' }}>
      <HmsSidebar currentUser={currentUser} />

      <div style={{ flex: 1, minWidth: 0, overflow: 'auto' }}>
        <div className="hms-patient-page">
          <div className="hms-page-header">
            <div>
              <button className="hms-btn hms-btn-secondary hms-btn-sm" onClick={() => navigate('/hms/patients')}>
                <FaArrowLeft /> Back to List
              </button>
              <h2 className="hms-page-title" style={{ marginTop: 8 }}>
                {patient.fullName}
              </h2>
              <p className="hms-page-subtitle" style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
                <span className="hms-uhid">{patient.uhid}</span>
                <span className={statusClass(patient.status)}>{patient.status}</span>
                {patient.isSensitiveRecord && (
                  <span className="hms-tag hms-tag-warn"><FaShieldAlt /> Sensitive</span>
                )}
                {patient.isDeceased && (
                  <span className="hms-tag hms-tag-danger"><FaUserSlash /> Deceased</span>
                )}
              </p>
            </div>
            <button className="hms-btn hms-btn-primary" onClick={() => navigate(`/hms/patients/${patient.id}/edit`)}>
              <FaEdit /> Edit Patient
            </button>
          </div>

          <div className="hms-card" style={{ paddingBottom: 0 }}>
            <div className="hms-tabs">
              {TABS.map((t) => (
                <button
                  key={t.key}
                  className={`hms-tab ${tab === t.key ? 'active' : ''}`}
                  onClick={() => setTab(t.key)}
                >
                  {t.label}
                </button>
              ))}
            </div>
          </div>

          <div className="hms-card">
            {tab === 'overview'  && <PatientOverviewTab patient={patient} />}
            {tab === 'clinical'  && <PatientClinicalTab patient={patient} onChanged={load} />}
            {tab === 'consents'  && <PatientConsentsTab patient={patient} onChanged={load} />}
            {tab === 'documents' && <PatientDocumentsTab patient={patient} onChanged={load} />}
          </div>
        </div>
      </div>
    </div>
  );
};

export default PatientDetails;