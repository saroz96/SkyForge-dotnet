import React, { useEffect, useRef, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { FaSave, FaPlus, FaTrash, FaArrowLeft, FaKeyboard } from 'react-icons/fa';
import api from '../../../components/services/api'; // ✅ Direct API import
import DuplicateWarningModal from './DuplicateWarningModal';
import LivePatientMatches from './LivePatientMatches';
import HmsSidebar from '../dashboard/hmsSidebar';
import { useAuth } from '../../../context/AuthContext';
import { useFormKeyboard } from '../../hooks/useFormKeyboard';
import './patientStyles.css';

// ─── Local Enums ──────────────────────────────────────────────
const Gender = { Unknown: 'Unknown', Male: 'Male', Female: 'Female', Other: 'Other' };
const MaritalStatus = { Unknown: 'Unknown', Single: 'Single', Married: 'Married', Divorced: 'Divorced', Widowed: 'Widowed' };
const BloodGroup = { Unknown: 'Unknown', APositive: 'APositive', ANegative: 'ANegative', BPositive: 'BPositive', BNegative: 'BNegative', OPositive: 'OPositive', ONegative: 'ONegative', ABPositive: 'ABPositive', ABNegative: 'ABNegative' };
const ContactType = { Mobile: 'Mobile', Home: 'Home', Work: 'Work', Guardian: 'Guardian', Emergency: 'Emergency', Other: 'Other' };
const AddressType = { Permanent: 'Permanent', Temporary: 'Temporary', Correspondence: 'Correspondence', Other: 'Other' };
const RelationshipType = { Self: 'Self', Spouse: 'Spouse', Father: 'Father', Mother: 'Mother', Son: 'Son', Daughter: 'Daughter', Brother: 'Brother', Sister: 'Sister', Guardian: 'Guardian', Friend: 'Friend', Other: 'Other' };
const PatientIdentifierType = { Uhid: 'Uhid', NationalId: 'NationalId', Passport: 'Passport', InsurancePolicy: 'InsurancePolicy', DrivingLicense: 'DrivingLicense', VoterId: 'VoterId', Other: 'Other' };
const ConsentType = { GeneralTreatment: 'GeneralTreatment', DataSharing: 'DataSharing', Research: 'Research', Photography: 'Photography', InsuranceDisclosure: 'InsuranceDisclosure', Other: 'Other' };

// ─── Constants ──────────────────────────────────────────────
const emptyContact    = () => ({ type: 'Mobile', value: '', isPrimary: false });
const emptyAddress    = () => ({ type: 'Permanent', addressLine1: '', addressLine2: '', city: '', district: '', state: '', postalCode: '', country: 'Nepal', isPrimary: false });
const emptyEmergency  = () => ({ fullName: '', relationship: 'Other', phone: '', email: '', isPrimary: false });
const emptyIdentifier = () => ({ type: 'NationalId', value: '', isPrimary: false });
const emptyConsent    = () => ({ consentType: 'GeneralTreatment', consentVersion: 'v1', expiresAt: '', witnessName: '', signedByPatient: true, signedByGuardian: false, notes: '' });

const toDateInput = (val) => (val ? new Date(val).toISOString().slice(0, 10) : '');

const STEPS = [
  { id: 'demographics', label: 'Demographics' },
  { id: 'contact',      label: 'Contact' },
  { id: 'address',      label: 'Address' },
  { id: 'emergency',    label: 'Emergency' },
  { id: 'identifiers',  label: 'Identifiers' },
  { id: 'guardian',     label: 'Guardian' },
  { id: 'consents',     label: 'Consents' },
];

const PatientForm = () => {
  const { id } = useParams();
  const isEdit = Boolean(id);
  const navigate = useNavigate();
  const { currentUser } = useAuth();

  const [form, setForm] = useState({
    firstName: '', middleName: '', lastName: '',
    gender: 'Unknown', dateOfBirth: '', isDobEstimated: false, ageYears: '',
    maritalStatus: 'Unknown', bloodGroup: 'Unknown',
    nationality: 'Nepali', religion: '', occupation: '', preferredLanguage: 'Nepali',
    primaryPhone: '', primaryEmail: '',
    isSensitiveRecord: false, isDeceased: false, dateOfDeath: '',
    photoUrl: '',
    contacts: [], addresses: [], emergencyContacts: [], identifiers: [], consents: [],
    guardian: null,
  });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const [duplicates, setDuplicates] = useState(null);
  const [activeStep, setActiveStep] = useState('demographics');

  const formRef = useRef(null);
  const submitRef = useRef(null);

  const { containerRef, handleKeyDown } = useFormKeyboard({
    onSubmit: () => submitRef.current?.(),
  });

  /* ---------- LOAD FOR EDIT ---------- */
  useEffect(() => {
    if (!isEdit) return;
    (async () => {
      setLoading(true);
      try {
        // ✅ Direct API call
        const res = await api.get(`/api/hms/patients/${id}`);
        const p = res.data;
        setForm({
          firstName: p.firstName, middleName: p.middleName || '', lastName: p.lastName,
          gender: p.gender, dateOfBirth: toDateInput(p.dateOfBirth), isDobEstimated: p.isDobEstimated,
          ageYears: p.ageYears ?? '',
          maritalStatus: p.maritalStatus, bloodGroup: p.bloodGroup,
          nationality: p.nationality || '', religion: p.religion || '',
          occupation: p.occupation || '', preferredLanguage: p.preferredLanguage || '',
          primaryPhone: p.primaryPhone || '', primaryEmail: p.primaryEmail || '',
          isSensitiveRecord: p.isSensitiveRecord, isDeceased: p.isDeceased,
          dateOfDeath: toDateInput(p.dateOfDeath), photoUrl: p.photoUrl || '',
          contacts: (p.contacts || []).map((c) => ({ type: c.type, value: c.value, isPrimary: c.isPrimary })),
          addresses: (p.addresses || []).map((a) => ({ ...a })),
          emergencyContacts: (p.emergencyContacts || []).map((e) => ({ ...e })),
          identifiers: (p.identifiers || []).map((i) => ({ type: i.type, value: i.value, isPrimary: i.isPrimary })),
          consents: [],
          guardian: p.guardians?.[0] || null,
        });
      } catch (e) {
        setError(e?.response?.data?.error || 'Failed to load patient');
      } finally {
        setLoading(false);
      }
    })();
  }, [id, isEdit]);

  const set = (field, value) => setForm((f) => ({ ...f, [field]: value }));

  /* ---------- ROW HELPERS ---------- */
  const addRow = (field, factory) =>
    setForm((f) => ({ ...f, [field]: [...f[field], factory()] }));

  const removeRow = (field, index) =>
    setForm((f) => ({ ...f, [field]: f[field].filter((_, i) => i !== index) }));

  const updateRow = (field, index, patch) =>
    setForm((f) => ({
      ...f,
      [field]: f[field].map((row, i) => (i === index ? { ...row, ...patch } : row)),
    }));

  /* ---------- PAYLOAD ---------- */
  const buildPayload = () => {
    const payload = {
      firstName: form.firstName.trim(),
      middleName: form.middleName?.trim() || null,
      lastName: form.lastName.trim(),
      gender: form.gender,
      dateOfBirth: form.dateOfBirth || null,
      isDobEstimated: form.isDobEstimated,
      ageYears: form.ageYears ? Number(form.ageYears) : null,
      maritalStatus: form.maritalStatus,
      bloodGroup: form.bloodGroup,
      nationality: form.nationality || null,
      religion: form.religion || null,
      occupation: form.occupation || null,
      preferredLanguage: form.preferredLanguage || null,
      primaryPhone: form.primaryPhone || null,
      primaryEmail: form.primaryEmail || null,
      isSensitiveRecord: form.isSensitiveRecord,
      contacts: form.contacts.filter((c) => c.value.trim()),
      addresses: form.addresses.filter((a) => a.addressLine1.trim()),
      emergencyContacts: form.emergencyContacts.filter((e) => e.fullName.trim() && e.phone.trim()),
      identifiers: form.identifiers.filter((i) => i.value.trim()),
      consents: form.consents,
      guardian: form.guardian,
    };
    if (isEdit) {
      payload.id = Number(id);
      payload.isDeceased = form.isDeceased;
      payload.dateOfDeath = form.dateOfDeath || null;
      payload.photoUrl = form.photoUrl || null;
    }
    return payload;
  };

  /* ---------- SUBMIT ---------- */
  const preSubmit = async (e) => {
    e?.preventDefault?.();
    setError('');
    if (!form.firstName.trim() || !form.lastName.trim()) {
      setError('First name and last name are required.');
      setActiveStep('demographics');
      return;
    }

    if (!isEdit) {
      try {
        // ✅ Direct API call
        const dupRes = await api.post('/api/hms/patients/check-duplicates', {
          firstName: form.firstName,
          lastName: form.lastName,
          dateOfBirth: form.dateOfBirth || null,
          phone: form.primaryPhone || null,
          email: form.primaryEmail || null,
        });
        if (dupRes.data.length > 0) {
          setDuplicates(dupRes.data);
          return;
        }
      } catch (err) {
        console.warn('Duplicate check failed', err);
      }
    }
    await submit();
  };

  const submit = async () => {
    setDuplicates(null);
    setLoading(true);
    setError('');
    try {
      const payload = buildPayload();
      let saved;
      
      // ✅ Direct API calls
      if (isEdit) {
        const res = await api.put('/api/hms/patients', payload);
        saved = res.data;
      } else {
        const res = await api.post('/api/hms/patients', payload);
        saved = res.data;
      }
      
      navigate(`/hms/patients/${saved.id}`);
    } catch (err) {
      setError(err?.response?.data?.error || err.message || 'Save failed');
    } finally {
      setLoading(false);
    }
  };
  submitRef.current = submit;

  /* ---------- STEP HELPERS ---------- */
  const stepDone = (stepId) => {
    switch (stepId) {
      case 'demographics': return Boolean(form.firstName.trim() && form.lastName.trim());
      default: return true;
    }
  };

  const currentIdx = STEPS.findIndex((s) => s.id === activeStep);

  return (
    <div style={{ display: 'flex', minHeight: '100vh', background: '#f8fafc' }}>
      <HmsSidebar currentUser={currentUser} />

      <div style={{ flex: 1, minWidth: 0, overflow: 'auto' }}>
        <div className="hms-patient-page hms-billing-page">
          {/* ── HEADER ── */}
          <div className="hms-page-header">
            <div>
              <button className="hms-btn hms-btn-secondary hms-btn-sm" onClick={() => navigate(-1)} tabIndex={-1}>
                <FaArrowLeft /> Back
              </button>
              <h2 className="hms-page-title" style={{ marginTop: 8 }}>
                {isEdit ? `Edit Patient #${id}` : 'Register New Patient'}
              </h2>
              <p className="hms-page-subtitle">
                {isEdit
                  ? 'Update patient demographics and contact details.'
                  : 'Fill the form — press Enter to move to the next field.'}
              </p>
            </div>
            <div className="hms-keyboard-hint">
              <FaKeyboard />
              <span>
                <kbd>Enter</kbd> next · <kbd>Shift</kbd>+<kbd>Enter</kbd> prev · <kbd>Ctrl</kbd>+<kbd>Enter</kbd> save · <kbd>Esc</kbd> close
              </span>
            </div>
          </div>

          {error && <div className="hms-alert hms-alert-error">{error}</div>}

          {/* ── STEP TABS ── */}
          <div className="hms-step-tabs" role="tablist">
            {STEPS.map((s, i) => (
              <button
                key={s.id}
                role="tab"
                type="button"
                aria-selected={activeStep === s.id}
                className={`hms-step-tab ${activeStep === s.id ? 'active' : ''} ${stepDone(s.id) ? 'done' : ''}`}
                onClick={() => setActiveStep(s.id)}
                onKeyDown={(e) => {
                  if (e.key === 'ArrowRight') {
                    e.preventDefault();
                    const next = STEPS[i + 1];
                    if (next) setActiveStep(next.id);
                  }
                  if (e.key === 'ArrowLeft') {
                    e.preventDefault();
                    const prev = STEPS[i - 1];
                    if (prev) setActiveStep(prev.id);
                  }
                }}
              >
                <span className="hms-step-num">{i + 1}</span>
                {s.label}
              </button>
            ))}
          </div>

          <div className="hms-form-with-aside">
            <form
              ref={(el) => { formRef.current = el; containerRef.current = el; }}
              onSubmit={preSubmit}
              onKeyDown={handleKeyDown}
              className="hms-card hms-billing-card"
              style={{ margin: 0 }}
              autoComplete="off"
            >
              {/* ── STEP 1: DEMOGRAPHICS ── */}
              {activeStep === 'demographics' && (
                <div className="hms-form-section">
                  <div className="hms-form-section-title">Patient Details</div>
                  <div className="hms-form-row">
                    <div className="hms-form-group">
                      <label className="hms-label">First Name *</label>
                      <input className="hms-input" value={form.firstName}
                        onChange={(e) => set('firstName', e.target.value)} required autoFocus />
                    </div>
                    <div className="hms-form-group">
                      <label className="hms-label">Middle Name</label>
                      <input className="hms-input" value={form.middleName}
                        onChange={(e) => set('middleName', e.target.value)} />
                    </div>
                    <div className="hms-form-group">
                      <label className="hms-label">Last Name *</label>
                      <input className="hms-input" value={form.lastName}
                        onChange={(e) => set('lastName', e.target.value)} required />
                    </div>
                    <div className="hms-form-group">
                      <label className="hms-label">Gender</label>
                      <select className="hms-select" value={form.gender}
                        onChange={(e) => set('gender', e.target.value)}>
                        {Object.keys(Gender).map((k) => <option key={k} value={k}>{k}</option>)}
                      </select>
                    </div>
                    <div className="hms-form-group">
                      <label className="hms-label">Date of Birth</label>
                      <input type="date" className="hms-input" value={form.dateOfBirth}
                        onChange={(e) => set('dateOfBirth', e.target.value)} />
                    </div>
                    <div className="hms-form-group">
                      <label className="hms-label">Age (if DOB unknown)</label>
                      <input type="number" className="hms-input" value={form.ageYears}
                        onChange={(e) => set('ageYears', e.target.value)} min={0} max={150} />
                    </div>
                    <div className="hms-form-group">
                      <label className="hms-label">Marital Status</label>
                      <select className="hms-select" value={form.maritalStatus}
                        onChange={(e) => set('maritalStatus', e.target.value)}>
                        {Object.keys(MaritalStatus).map((k) => <option key={k} value={k}>{k}</option>)}
                      </select>
                    </div>
                    <div className="hms-form-group">
                      <label className="hms-label">Blood Group</label>
                      <select className="hms-select" value={form.bloodGroup}
                        onChange={(e) => set('bloodGroup', e.target.value)}>
                        {Object.keys(BloodGroup).map((k) => <option key={k} value={k}>{k}</option>)}
                      </select>
                    </div>
                    <div className="hms-form-group">
                      <label className="hms-label">Nationality</label>
                      <input className="hms-input" value={form.nationality}
                        onChange={(e) => set('nationality', e.target.value)} />
                    </div>
                    <div className="hms-form-group">
                      <label className="hms-label">Religion</label>
                      <input className="hms-input" value={form.religion}
                        onChange={(e) => set('religion', e.target.value)} />
                    </div>
                    <div className="hms-form-group">
                      <label className="hms-label">Occupation</label>
                      <input className="hms-input" value={form.occupation}
                        onChange={(e) => set('occupation', e.target.value)} />
                    </div>
                    <div className="hms-form-group">
                      <label className="hms-label">Preferred Language</label>
                      <input className="hms-input" value={form.preferredLanguage}
                        onChange={(e) => set('preferredLanguage', e.target.value)} />
                    </div>
                  </div>
                </div>
              )}

              {/* ── STEP 2: CONTACT ── */}
              {activeStep === 'contact' && (
                <>
                  <div className="hms-form-section">
                    <div className="hms-form-section-title">Primary Contact</div>
                    <div className="hms-form-row">
                      <div className="hms-form-group">
                        <label className="hms-label">Phone</label>
                        <input className="hms-input" value={form.primaryPhone}
                          onChange={(e) => set('primaryPhone', e.target.value)} autoFocus />
                      </div>
                      <div className="hms-form-group">
                        <label className="hms-label">Email</label>
                        <input type="email" className="hms-input" value={form.primaryEmail}
                          onChange={(e) => set('primaryEmail', e.target.value)} />
                      </div>
                    </div>
                    <div style={{ marginTop: 10 }}>
                      <label className="hms-checkbox-row">
                        <input type="checkbox" checked={form.isSensitiveRecord}
                          onChange={(e) => set('isSensitiveRecord', e.target.checked)} />
                        Mark as sensitive record (restricted access)
                      </label>
                    </div>
                  </div>

                  <div className="hms-form-section">
                    <div className="hms-form-section-title">
                      Additional Contacts
                      <button type="button" className="hms-btn hms-btn-secondary hms-btn-sm"
                        style={{ marginLeft: 12 }} onClick={() => addRow('contacts', emptyContact)} tabIndex={-1}>
                        <FaPlus /> Add
                      </button>
                    </div>
                    {form.contacts.map((c, i) => (
                      <div className="hms-form-row" key={i} style={{ marginBottom: 8 }}>
                        <select className="hms-select" value={c.type}
                          onChange={(e) => updateRow('contacts', i, { type: e.target.value })}>
                          {Object.keys(ContactType).map((k) => <option key={k}>{k}</option>)}
                        </select>
                        <input className="hms-input" placeholder="Value" value={c.value}
                          onChange={(e) => updateRow('contacts', i, { value: e.target.value })} />
                        <label className="hms-checkbox-row">
                          <input type="checkbox" checked={c.isPrimary}
                            onChange={(e) => updateRow('contacts', i, { isPrimary: e.target.checked })} /> Primary
                        </label>
                        <button type="button" className="hms-btn hms-btn-danger hms-btn-sm"
                          onClick={() => removeRow('contacts', i)} tabIndex={-1}><FaTrash /></button>
                      </div>
                    ))}
                  </div>
                </>
              )}

              {/* ── STEP 3: ADDRESS ── */}
              {activeStep === 'address' && (
                <div className="hms-form-section">
                  <div className="hms-form-section-title">
                    Addresses
                    <button type="button" className="hms-btn hms-btn-secondary hms-btn-sm"
                      style={{ marginLeft: 12 }} onClick={() => addRow('addresses', emptyAddress)} tabIndex={-1}>
                      <FaPlus /> Add
                    </button>
                  </div>
                  {form.addresses.map((a, i) => (
                    <div key={i} className="hms-address-block">
                      <div className="hms-form-row">
                        <select className="hms-select" value={a.type}
                          onChange={(e) => updateRow('addresses', i, { type: e.target.value })}>
                          {Object.keys(AddressType).map((k) => <option key={k}>{k}</option>)}
                        </select>
                        <input className="hms-input" placeholder="Address line 1 *" value={a.addressLine1}
                          onChange={(e) => updateRow('addresses', i, { addressLine1: e.target.value })} />
                        <input className="hms-input" placeholder="Address line 2" value={a.addressLine2}
                          onChange={(e) => updateRow('addresses', i, { addressLine2: e.target.value })} />
                        <input className="hms-input" placeholder="City" value={a.city}
                          onChange={(e) => updateRow('addresses', i, { city: e.target.value })} />
                        <input className="hms-input" placeholder="District" value={a.district}
                          onChange={(e) => updateRow('addresses', i, { district: e.target.value })} />
                        <input className="hms-input" placeholder="State" value={a.state}
                          onChange={(e) => updateRow('addresses', i, { state: e.target.value })} />
                        <input className="hms-input" placeholder="Postal code" value={a.postalCode}
                          onChange={(e) => updateRow('addresses', i, { postalCode: e.target.value })} />
                        <input className="hms-input" placeholder="Country" value={a.country}
                          onChange={(e) => updateRow('addresses', i, { country: e.target.value })} />
                      </div>
                      <button type="button" className="hms-btn hms-btn-danger hms-btn-sm"
                        style={{ marginTop: 8 }} onClick={() => removeRow('addresses', i)} tabIndex={-1}>
                        <FaTrash /> Remove
                      </button>
                    </div>
                  ))}
                </div>
              )}

              {/* ── STEP 4: EMERGENCY ── */}
              {activeStep === 'emergency' && (
                <div className="hms-form-section">
                  <div className="hms-form-section-title">
                    Emergency Contacts
                    <button type="button" className="hms-btn hms-btn-secondary hms-btn-sm"
                      style={{ marginLeft: 12 }} onClick={() => addRow('emergencyContacts', emptyEmergency)} tabIndex={-1}>
                      <FaPlus /> Add
                    </button>
                  </div>
                  {form.emergencyContacts.map((e, i) => (
                    <div className="hms-form-row" key={i} style={{ marginBottom: 8 }}>
                      <input className="hms-input" placeholder="Full name *" value={e.fullName}
                        onChange={(ev) => updateRow('emergencyContacts', i, { fullName: ev.target.value })} />
                      <select className="hms-select" value={e.relationship}
                        onChange={(ev) => updateRow('emergencyContacts', i, { relationship: ev.target.value })}>
                        {Object.keys(RelationshipType).map((k) => <option key={k}>{k}</option>)}
                      </select>
                      <input className="hms-input" placeholder="Phone *" value={e.phone}
                        onChange={(ev) => updateRow('emergencyContacts', i, { phone: ev.target.value })} />
                      <input className="hms-input" placeholder="Email" value={e.email}
                        onChange={(ev) => updateRow('emergencyContacts', i, { email: ev.target.value })} />
                      <button type="button" className="hms-btn hms-btn-danger hms-btn-sm"
                        onClick={() => removeRow('emergencyContacts', i)} tabIndex={-1}><FaTrash /></button>
                    </div>
                  ))}
                </div>
              )}

              {/* ── STEP 5: IDENTIFIERS ── */}
              {activeStep === 'identifiers' && (
                <div className="hms-form-section">
                  <div className="hms-form-section-title">
                    Identifiers
                    <button type="button" className="hms-btn hms-btn-secondary hms-btn-sm"
                      style={{ marginLeft: 12 }} onClick={() => addRow('identifiers', emptyIdentifier)} tabIndex={-1}>
                      <FaPlus /> Add
                    </button>
                  </div>
                  {form.identifiers.map((it, i) => (
                    <div className="hms-form-row" key={i} style={{ marginBottom: 8 }}>
                      <select className="hms-select" value={it.type}
                        onChange={(e) => updateRow('identifiers', i, { type: e.target.value })}>
                        {Object.keys(PatientIdentifierType).map((k) => <option key={k}>{k}</option>)}
                      </select>
                      <input className="hms-input" placeholder="Value *" value={it.value}
                        onChange={(e) => updateRow('identifiers', i, { value: e.target.value })} />
                      <label className="hms-checkbox-row">
                        <input type="checkbox" checked={it.isPrimary}
                          onChange={(e) => updateRow('identifiers', i, { isPrimary: e.target.checked })} /> Primary
                      </label>
                      <button type="button" className="hms-btn hms-btn-danger hms-btn-sm"
                        onClick={() => removeRow('identifiers', i)} tabIndex={-1}><FaTrash /></button>
                    </div>
                  ))}
                </div>
              )}

              {/* ── STEP 6: GUARDIAN ── */}
              {activeStep === 'guardian' && (
                <div className="hms-form-section">
                  <div className="hms-form-section-title">
                    Guardian
                    {!form.guardian && (
                      <button type="button" className="hms-btn hms-btn-secondary hms-btn-sm" style={{ marginLeft: 12 }}
                        onClick={() => set('guardian', { fullName: '', relationship: 'Guardian', phone: '', email: '', address: '', isLegalGuardian: false })}
                        tabIndex={-1}>
                        <FaPlus /> Add Guardian
                      </button>
                    )}
                  </div>
                  {form.guardian && (
                    <div className="hms-form-row">
                      <input className="hms-input" placeholder="Full name" value={form.guardian.fullName}
                        onChange={(e) => set('guardian', { ...form.guardian, fullName: e.target.value })} />
                      <select className="hms-select" value={form.guardian.relationship}
                        onChange={(e) => set('guardian', { ...form.guardian, relationship: e.target.value })}>
                        {Object.keys(RelationshipType).map((k) => <option key={k}>{k}</option>)}
                      </select>
                      <input className="hms-input" placeholder="Phone" value={form.guardian.phone}
                        onChange={(e) => set('guardian', { ...form.guardian, phone: e.target.value })} />
                      <input className="hms-input" placeholder="Email" value={form.guardian.email}
                        onChange={(e) => set('guardian', { ...form.guardian, email: e.target.value })} />
                      <label className="hms-checkbox-row">
                        <input type="checkbox" checked={form.guardian.isLegalGuardian}
                          onChange={(e) => set('guardian', { ...form.guardian, isLegalGuardian: e.target.checked })} /> Legal guardian
                      </label>
                      <button type="button" className="hms-btn hms-btn-danger hms-btn-sm"
                        onClick={() => set('guardian', null)} tabIndex={-1}><FaTrash /></button>
                    </div>
                  )}
                </div>
              )}

              {/* ── STEP 7: CONSENTS ── */}
              {activeStep === 'consents' && !isEdit && (
                <div className="hms-form-section">
                  <div className="hms-form-section-title">
                    Consents
                    <button type="button" className="hms-btn hms-btn-secondary hms-btn-sm"
                      style={{ marginLeft: 12 }} onClick={() => addRow('consents', emptyConsent)} tabIndex={-1}>
                      <FaPlus /> Add
                    </button>
                  </div>
                  {form.consents.map((c, i) => (
                    <div className="hms-form-row" key={i} style={{ marginBottom: 8 }}>
                      <select className="hms-select" value={c.consentType}
                        onChange={(e) => updateRow('consents', i, { consentType: e.target.value })}>
                        {Object.keys(ConsentType).map((k) => <option key={k}>{k}</option>)}
                      </select>
                      <input className="hms-input" placeholder="Version" value={c.consentVersion}
                        onChange={(e) => updateRow('consents', i, { consentVersion: e.target.value })} />
                      <input type="date" className="hms-input" value={c.expiresAt}
                        onChange={(e) => updateRow('consents', i, { expiresAt: e.target.value })} />
                      <input className="hms-input" placeholder="Witness name" value={c.witnessName}
                        onChange={(e) => updateRow('consents', i, { witnessName: e.target.value })} />
                      <button type="button" className="hms-btn hms-btn-danger hms-btn-sm"
                        onClick={() => removeRow('consents', i)} tabIndex={-1}><FaTrash /></button>
                    </div>
                  ))}
                </div>
              )}

              {activeStep === 'consents' && isEdit && (
                <div className="hms-empty">Consents are only recorded at registration.</div>
              )}

              {/* ── STICKY ACTION BAR ── */}
              <div className="hms-form-actions">
                <div className="hms-form-actions-left">
                  <span className="hms-step-counter">
                    Step {currentIdx + 1} of {STEPS.length}
                  </span>
                </div>
                <div className="hms-form-actions-right">
                  <button type="button" className="hms-btn hms-btn-secondary"
                    onClick={() => currentIdx > 0 && setActiveStep(STEPS[currentIdx - 1].id)}
                    disabled={currentIdx === 0} tabIndex={-1}>
                    ← Previous
                  </button>
                  <button type="button" className="hms-btn hms-btn-secondary"
                    onClick={() => {
                      const next = STEPS[currentIdx + 1];
                      if (next) setActiveStep(next.id);
                      else preSubmit();
                    }} tabIndex={-1}>
                    {currentIdx === STEPS.length - 1 ? 'Finish' : 'Next →'}
                  </button>
                  <button type="submit" className="hms-btn hms-btn-primary" disabled={loading} tabIndex={-1}>
                    <FaSave /> {loading ? 'Saving...' : isEdit ? 'Update (Ctrl+Enter)' : 'Register (Ctrl+Enter)'}
                  </button>
                  <button type="button" className="hms-btn hms-btn-secondary"
                    onClick={() => navigate(-1)} disabled={loading} tabIndex={-1}>
                    Cancel
                  </button>
                </div>
              </div>
            </form>

            <LivePatientMatches
              firstName={form.firstName}
              lastName={form.lastName}
              phone={form.primaryPhone}
              currentPatientId={isEdit ? Number(id) : null}
            />
          </div>
        </div>
      </div>

      {duplicates && (
        <DuplicateWarningModal
          candidates={duplicates}
          onCancel={() => setDuplicates(null)}
          onContinue={submit}
        />
      )}
    </div>
  );
};

export default PatientForm;