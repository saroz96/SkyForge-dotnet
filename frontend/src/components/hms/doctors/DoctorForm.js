import React, { useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { FaSave, FaArrowLeft } from 'react-icons/fa';
import api from '../../../components/services/api'; // ✅ Direct API import
import HmsSidebar from '../dashboard/hmsSidebar';
import { useAuth } from '../../../context/AuthContext';
import '../patients/patientStyles.css';
import './doctorStyles.css';

// Local enums to replace doctorService imports
const DoctorType = { 
  FullTime: 'FullTime', 
  PartTime: 'PartTime', 
  Visiting: 'Visiting', 
  Consultant: 'Consultant', 
  Resident: 'Resident' 
};

const Gender = { 
  Unknown: 'Unknown', 
  Male: 'Male', 
  Female: 'Female', 
  Other: 'Other' 
};

const DoctorForm = () => {
  const { id } = useParams();
  const isEdit = Boolean(id);
  const navigate = useNavigate();
  const { currentUser } = useAuth();

  const [form, setForm] = useState({
    firstName: '', middleName: '', lastName: '',
    gender: 'Unknown', dateOfBirth: '',
    qualification: '', specialization: '', registrationNumber: '', registrationCouncil: '',
    registrationValidUntil: '', experienceYears: '', bio: '', languagesSpoken: '',
    primaryPhone: '', alternatePhone: '', email: '',
    address: '', city: '', district: '', state: '', postalCode: '', country: 'Nepal',
    emergencyContactName: '', emergencyContactPhone: '', emergencyContactRelation: '',
    doctorType: 'FullTime', joiningDate: '', employmentId: '',
    consultationFee: 0, followUpFee: 0, emergencyFee: 0, teleconsultFee: 0,
    defaultCommissionPercent: 0,
    bankName: '', bankAccountNumber: '', bankAccountHolder: '', bankBranch: '', bankSwift: '',
    photoUrl: '', signatureUrl: '',
    isActive: true, isAvailableForAppointments: true,
    departmentIds: [], primaryDepartmentId: null,
  });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  useEffect(() => {
    if (!isEdit) return;
    (async () => {
      setLoading(true);
      try {
        // ✅ Direct API call
        const res = await api.get(`/api/hms/doctors/${id}`);
        const d = res.data;
        
        setForm({
          firstName: d.firstName || '', middleName: d.middleName || '', lastName: d.lastName || '',
          gender: d.gender || 'Unknown',
          dateOfBirth: toDateInput(d.dateOfBirth),
          qualification: d.qualification || '', specialization: d.specialization || '',
          registrationNumber: d.registrationNumber || '',
          registrationCouncil: d.registrationCouncil || '',
          registrationValidUntil: toDateInput(d.registrationValidUntil),
          experienceYears: d.experienceYears ?? '',
          bio: d.bio || '', languagesSpoken: d.languagesSpoken || '',
          primaryPhone: d.primaryPhone || '', alternatePhone: d.alternatePhone || '',
          email: d.email || '',
          address: d.address || '', city: d.city || '', district: d.district || '',
          state: d.state || '', postalCode: d.postalCode || '', country: d.country || 'Nepal',
          emergencyContactName: d.emergencyContactName || '',
          emergencyContactPhone: d.emergencyContactPhone || '',
          emergencyContactRelation: d.emergencyContactRelation || '',
          doctorType: d.doctorType || 'FullTime',
          joiningDate: toDateInput(d.joiningDate),
          employmentId: d.employmentId || '',
          consultationFee: d.consultationFee ?? 0,
          followUpFee: d.followUpFee ?? 0,
          emergencyFee: d.emergencyFee ?? 0,
          teleconsultFee: d.teleconsultFee ?? 0,
          defaultCommissionPercent: d.defaultCommissionPercent ?? 0,
          bankName: d.bankName || '', bankAccountNumber: d.bankAccountNumber || '',
          bankAccountHolder: d.bankAccountHolder || '', bankBranch: d.bankBranch || '',
          bankSwift: d.bankSwift || '',
          photoUrl: d.photoUrl || '', signatureUrl: d.signatureUrl || '',
          isActive: d.isActive, isAvailableForAppointments: d.isAvailableForAppointments,
          departmentIds: (d.departments || []).map(x => x.departmentId),
          primaryDepartmentId: (d.departments || []).find(x => x.isPrimary)?.departmentId || null,
        });
      } catch (e) {
        setError(e?.response?.data?.error || 'Failed to load doctor');
      } finally {
        setLoading(false);
      }
    })();
  }, [id, isEdit]);

  const toDateInput = (val) => (val ? new Date(val).toISOString().slice(0, 10) : '');
  const set = (field, value) => setForm(f => ({ ...f, [field]: value }));

  const buildPayload = () => {
    const payload = {
      firstName: form.firstName.trim(),
      middleName: form.middleName?.trim() || null,
      lastName: form.lastName.trim(),
      gender: form.gender,
      dateOfBirth: form.dateOfBirth || null,
      qualification: form.qualification || null,
      specialization: form.specialization || null,
      registrationNumber: form.registrationNumber || null,
      registrationCouncil: form.registrationCouncil || null,
      registrationValidUntil: form.registrationValidUntil || null,
      experienceYears: form.experienceYears ? Number(form.experienceYears) : null,
      bio: form.bio || null,
      languagesSpoken: form.languagesSpoken || null,
      primaryPhone: form.primaryPhone || null,
      alternatePhone: form.alternatePhone || null,
      email: form.email || null,
      address: form.address || null,
      city: form.city || null,
      district: form.district || null,
      state: form.state || null,
      postalCode: form.postalCode || null,
      country: form.country || null,
      emergencyContactName: form.emergencyContactName || null,
      emergencyContactPhone: form.emergencyContactPhone || null,
      emergencyContactRelation: form.emergencyContactRelation || null,
      doctorType: form.doctorType,
      joiningDate: form.joiningDate || null,
      employmentId: form.employmentId || null,
      consultationFee: Number(form.consultationFee) || 0,
      followUpFee: Number(form.followUpFee) || 0,
      emergencyFee: Number(form.emergencyFee) || 0,
      teleconsultFee: Number(form.teleconsultFee) || 0,
      defaultCommissionPercent: Number(form.defaultCommissionPercent) || 0,
      bankName: form.bankName || null,
      bankAccountNumber: form.bankAccountNumber || null,
      bankAccountHolder: form.bankAccountHolder || null,
      bankBranch: form.bankBranch || null,
      bankSwift: form.bankSwift || null,
      photoUrl: form.photoUrl || null,
      signatureUrl: form.signatureUrl || null,
      isActive: form.isActive,
      isAvailableForAppointments: form.isAvailableForAppointments,
      departmentIds: form.departmentIds,
      primaryDepartmentId: form.primaryDepartmentId,
    };
    if (isEdit) payload.id = Number(id);
    return payload;
  };

  const submit = async (e) => {
    e.preventDefault();
    setError('');
    if (!form.firstName.trim() || !form.lastName.trim()) {
      setError('First name and last name are required.');
      return;
    }
    setLoading(true);
    try {
      const payload = buildPayload();
      
      // ✅ Direct API calls
      let saved;
      if (isEdit) {
        const res = await api.put('/api/hms/doctors', payload);
        saved = res.data;
      } else {
        const res = await api.post('/api/hms/doctors', payload);
        saved = res.data;
      }
      
      navigate(`/hms/doctors/${saved.id}`);
    } catch (err) {
      setError(err?.response?.data?.error || err.message || 'Save failed');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div style={{ display: 'flex', minHeight: '100vh', background: '#f8fafc' }}>
      <HmsSidebar currentUser={currentUser} />
      <div style={{ flex: 1, minWidth: 0, overflow: 'auto' }}>
        <div className="hms-patient-page">

          <div className="hms-page-header">
            <div>
              <button className="hms-btn hms-btn-secondary hms-btn-sm" onClick={() => navigate(-1)}>
                <FaArrowLeft /> Back
              </button>
              <h2 className="hms-page-title" style={{ marginTop: 8 }}>
                {isEdit ? `Edit Doctor #${id}` : 'Add New Doctor'}
              </h2>
              <p className="hms-page-subtitle">
                {isEdit ? 'Update doctor profile and settings.' : 'All required fields marked with *'}
              </p>
            </div>
          </div>

          {error && <div className="hms-alert hms-alert-error">{error}</div>}

          <form onSubmit={submit} className="hms-card">

            {/* PERSONAL */}
            <div className="hms-form-section">
              <div className="hms-form-section-title">Personal Information</div>
              <div className="hms-form-row">
                <div className="hms-form-group">
                  <label className="hms-label">First Name *</label>
                  <input className="hms-input" value={form.firstName} onChange={(e) => set('firstName', e.target.value)} required />
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">Middle Name</label>
                  <input className="hms-input" value={form.middleName} onChange={(e) => set('middleName', e.target.value)} />
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">Last Name *</label>
                  <input className="hms-input" value={form.lastName} onChange={(e) => set('lastName', e.target.value)} required />
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">Gender</label>
                  <select className="hms-select" value={form.gender} onChange={(e) => set('gender', e.target.value)}>
                    {Object.keys(Gender).map(k => <option key={k} value={k}>{k}</option>)}
                  </select>
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">Date of Birth</label>
                  <input type="date" className="hms-input" value={form.dateOfBirth} onChange={(e) => set('dateOfBirth', e.target.value)} />
                </div>
              </div>
            </div>

            {/* PROFESSIONAL */}
            <div className="hms-form-section">
              <div className="hms-form-section-title">Professional Details</div>
              <div className="hms-form-row">
                <div className="hms-form-group">
                  <label className="hms-label">Qualification</label>
                  <input className="hms-input" placeholder="MBBS, MD" value={form.qualification} onChange={(e) => set('qualification', e.target.value)} />
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">Specialization</label>
                  <input className="hms-input" placeholder="Cardiology" value={form.specialization} onChange={(e) => set('specialization', e.target.value)} />
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">Registration Number (NMC)</label>
                  <input className="hms-input" value={form.registrationNumber} onChange={(e) => set('registrationNumber', e.target.value)} />
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">Registration Council</label>
                  <input className="hms-input" value={form.registrationCouncil} onChange={(e) => set('registrationCouncil', e.target.value)} />
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">Registration Valid Until</label>
                  <input type="date" className="hms-input" value={form.registrationValidUntil} onChange={(e) => set('registrationValidUntil', e.target.value)} />
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">Experience (years)</label>
                  <input type="number" className="hms-input" value={form.experienceYears} onChange={(e) => set('experienceYears', e.target.value)} min={0} max={80} />
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">Languages Spoken</label>
                  <input className="hms-input" placeholder="Nepali, English, Hindi" value={form.languagesSpoken} onChange={(e) => set('languagesSpoken', e.target.value)} />
                </div>
              </div>
              <div className="hms-form-group" style={{ marginTop: 10 }}>
                <label className="hms-label">Bio / Short Profile</label>
                <textarea className="hms-textarea" rows={3} value={form.bio} onChange={(e) => set('bio', e.target.value)} />
              </div>
            </div>

            {/* CONTACT */}
            <div className="hms-form-section">
              <div className="hms-form-section-title">Contact & Address</div>
              <div className="hms-form-row">
                <div className="hms-form-group">
                  <label className="hms-label">Primary Phone</label>
                  <input className="hms-input" value={form.primaryPhone} onChange={(e) => set('primaryPhone', e.target.value)} />
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">Alternate Phone</label>
                  <input className="hms-input" value={form.alternatePhone} onChange={(e) => set('alternatePhone', e.target.value)} />
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">Email</label>
                  <input type="email" className="hms-input" value={form.email} onChange={(e) => set('email', e.target.value)} />
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">Address</label>
                  <input className="hms-input" value={form.address} onChange={(e) => set('address', e.target.value)} />
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">City</label>
                  <input className="hms-input" value={form.city} onChange={(e) => set('city', e.target.value)} />
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">District</label>
                  <input className="hms-input" value={form.district} onChange={(e) => set('district', e.target.value)} />
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">Province / State</label>
                  <input className="hms-input" value={form.state} onChange={(e) => set('state', e.target.value)} />
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">Postal Code</label>
                  <input className="hms-input" value={form.postalCode} onChange={(e) => set('postalCode', e.target.value)} />
                </div>
              </div>
            </div>

            {/* EMPLOYMENT */}
            <div className="hms-form-section">
              <div className="hms-form-section-title">Employment</div>
              <div className="hms-form-row">
                <div className="hms-form-group">
                  <label className="hms-label">Doctor Type</label>
                  <select className="hms-select" value={form.doctorType} onChange={(e) => set('doctorType', e.target.value)}>
                    {Object.keys(DoctorType).map(k => <option key={k} value={k}>{k}</option>)}
                  </select>
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">Joining Date</label>
                  <input type="date" className="hms-input" value={form.joiningDate} onChange={(e) => set('joiningDate', e.target.value)} />
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">Employee ID</label>
                  <input className="hms-input" value={form.employmentId} onChange={(e) => set('employmentId', e.target.value)} />
                </div>
              </div>
            </div>

            {/* FEES */}
            <div className="hms-form-section">
              <div className="hms-form-section-title">Fees</div>
              <div className="hms-form-row">
                <div className="hms-form-group">
                  <label className="hms-label">Consultation Fee (Rs)</label>
                  <input type="number" className="hms-input" value={form.consultationFee} onChange={(e) => set('consultationFee', e.target.value)} min={0} />
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">Follow-up Fee (Rs)</label>
                  <input type="number" className="hms-input" value={form.followUpFee} onChange={(e) => set('followUpFee', e.target.value)} min={0} />
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">Emergency Fee (Rs)</label>
                  <input type="number" className="hms-input" value={form.emergencyFee} onChange={(e) => set('emergencyFee', e.target.value)} min={0} />
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">Teleconsult Fee (Rs)</label>
                  <input type="number" className="hms-input" value={form.teleconsultFee} onChange={(e) => set('teleconsultFee', e.target.value)} min={0} />
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">Default Commission %</label>
                  <input type="number" className="hms-input" value={form.defaultCommissionPercent} onChange={(e) => set('defaultCommissionPercent', e.target.value)} min={0} max={100} />
                </div>
              </div>
            </div>

            {/* BANK */}
            <div className="hms-form-section">
              <div className="hms-form-section-title">Bank Details (for commission payouts)</div>
              <div className="hms-form-row">
                <div className="hms-form-group">
                  <label className="hms-label">Bank Name</label>
                  <input className="hms-input" value={form.bankName} onChange={(e) => set('bankName', e.target.value)} />
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">Account Number</label>
                  <input className="hms-input" value={form.bankAccountNumber} onChange={(e) => set('bankAccountNumber', e.target.value)} />
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">Account Holder</label>
                  <input className="hms-input" value={form.bankAccountHolder} onChange={(e) => set('bankAccountHolder', e.target.value)} />
                </div>
                <div className="hms-form-group">
                  <label className="hms-label">Branch</label>
                  <input className="hms-input" value={form.bankBranch} onChange={(e) => set('bankBranch', e.target.value)} />
                </div>
              </div>
            </div>

            {/* STATUS */}
            <div className="hms-form-section">
              <div className="hms-form-section-title">Status</div>
              <div style={{ display: 'flex', gap: 24, flexWrap: 'wrap' }}>
                <label style={{ display: 'flex', alignItems: 'center', gap: 8, fontSize: 13 }}>
                  <input type="checkbox" checked={form.isActive} onChange={(e) => set('isActive', e.target.checked)} />
                  Active (visible in directory)
                </label>
                <label style={{ display: 'flex', alignItems: 'center', gap: 8, fontSize: 13 }}>
                  <input type="checkbox" checked={form.isAvailableForAppointments}
                         onChange={(e) => set('isAvailableForAppointments', e.target.checked)} />
                  Available for appointments
                </label>
              </div>
            </div>

            <div style={{ marginTop: 24, display: 'flex', gap: 8 }}>
              <button type="submit" className="hms-btn hms-btn-primary" disabled={loading}>
                <FaSave /> {loading ? 'Saving...' : isEdit ? 'Update Doctor' : 'Create Doctor'}
              </button>
              <button type="button" className="hms-btn hms-btn-secondary" onClick={() => navigate(-1)} disabled={loading}>
                Cancel
              </button>
            </div>
          </form>
        </div>
      </div>
    </div>
  );
};

export default DoctorForm;