import React, { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { FaEdit, FaArrowLeft, FaToggleOn, FaToggleOff } from 'react-icons/fa';
import api from '../../../components/services/api'; // ✅ Direct API import
import DoctorOverviewTab     from './DoctorOverviewTab';
import DoctorSchedulesTab    from './DoctorSchedulesTab';
// import DoctorLeavesTab       from './DoctorLeavesTab';
import DoctorCommissionsTab  from './DoctorCommissionsTab';
import DoctorDocumentsTab    from './DoctorDocumentsTab';
import HmsSidebar from '../dashboard/hmsSidebar';
import { useAuth } from '../../../context/AuthContext';
import '../patients/patientStyles.css';
import './doctorStyles.css';

const TABS = [
  { key: 'overview',    label: 'Overview'    },
  { key: 'schedules',   label: 'Schedules'   },
//   { key: 'leaves',      label: 'Leaves'      },
  { key: 'commissions', label: 'Commissions' },
  { key: 'documents',   label: 'Documents'   },
];

const avatarInitials = (fullName) =>
  (fullName || '')
    .split(' ').filter(Boolean).slice(0, 2)
    .map(s => s[0]?.toUpperCase()).join('');

const DoctorDetails = () => {
  const { id } = useParams();
  const navigate = useNavigate();
  const { currentUser } = useAuth();

  const [doctor, setDoctor]   = useState(null);
  const [tab, setTab]         = useState('overview');
  const [loading, setLoading] = useState(true);
  const [error, setError]     = useState('');

  const load = async () => {
    setLoading(true);
    setError('');
    try {
      // ✅ Direct API call
      const res = await api.get(`/api/hms/doctors/${id}`);
      setDoctor(res.data);
    } catch (e) {
      setError(e?.response?.data?.error || 'Failed to load doctor');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { load(); /* eslint-disable-next-line */ }, [id]);

  const toggleActive = async () => {
    if (!doctor) return;
    const next = !doctor.isActive;
    const reason = next ? null : window.prompt('Reason for deactivation?') || 'Deactivated';
    try {
      // ✅ Direct API call
      await api.patch(`/api/hms/doctors/${doctor.id}/active`, { active: next, reason });
      load();
    } catch (e) {
      alert(e?.response?.data?.error || 'Failed to update status');
    }
  };

  if (loading) {
    return (
      <div style={{ display: 'flex', minHeight: '100vh', background: '#f8fafc' }}>
        <HmsSidebar currentUser={currentUser} />
        <div style={{ flex: 1, minWidth: 0, overflow: 'auto' }}>
          <div className="hms-patient-page">
            <div className="hms-card hms-empty">Loading doctor...</div>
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

  if (!doctor) return null;

  return (
    <div style={{ display: 'flex', minHeight: '100vh', background: '#f8fafc' }}>
      <HmsSidebar currentUser={currentUser} />
      <div style={{ flex: 1, minWidth: 0, overflow: 'auto' }}>
        <div className="hms-patient-page">

          <div className="hms-page-header">
            <div>
              <button className="hms-btn hms-btn-secondary hms-btn-sm" onClick={() => navigate('/hms/doctors')}>
                <FaArrowLeft /> Back to Directory
              </button>
              <div style={{ display: 'flex', alignItems: 'center', gap: 14, marginTop: 10 }}>
                <div className="hms-doctor-avatar" style={{ width: 56, height: 56, fontSize: 18 }}>
                  {doctor.photoUrl
                    ? <img src={doctor.photoUrl} alt="" />
                    : avatarInitials(doctor.fullName)}
                </div>
                <div>
                  <h2 className="hms-page-title" style={{ margin: 0 }}>{doctor.fullName}</h2>
                  <p className="hms-page-subtitle" style={{ display: 'flex', alignItems: 'center', gap: 8, margin: 0 }}>
                    <span className="hms-doctor-code">{doctor.doctorCode}</span>
                    {doctor.specialization && <span>{doctor.specialization}</span>}
                    {doctor.isActive
                      ? <span className="hms-status-badge hms-status-active">Active</span>
                      : <span className="hms-status-badge hms-status-inactive">Inactive</span>}
                  </p>
                </div>
              </div>
            </div>
            <div style={{ display: 'flex', gap: 8 }}>
              <button className="hms-btn hms-btn-secondary" onClick={toggleActive}>
                {doctor.isActive ? <><FaToggleOn /> Deactivate</> : <><FaToggleOff /> Activate</>}
              </button>
              <button className="hms-btn hms-btn-primary" onClick={() => navigate(`/hms/doctors/${doctor.id}/edit`)}>
                <FaEdit /> Edit Doctor
              </button>
            </div>
          </div>

          <div className="hms-card" style={{ paddingBottom: 0 }}>
            <div className="hms-tabs">
              {TABS.map(t => (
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
            {tab === 'overview'    && <DoctorOverviewTab    doctor={doctor} />}
            {tab === 'schedules'   && <DoctorSchedulesTab   doctor={doctor} onChanged={load} />}
            {/* {tab === 'leaves'      && <DoctorLeavesTab      doctor={doctor} onChanged={load} />} */}
            {tab === 'commissions' && <DoctorCommissionsTab doctor={doctor} onChanged={load} />}
            {tab === 'documents'   && <DoctorDocumentsTab   doctor={doctor} onChanged={load} />}
          </div>
        </div>
      </div>
    </div>
  );
};

export default DoctorDetails;