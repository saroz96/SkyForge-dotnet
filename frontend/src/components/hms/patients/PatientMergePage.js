import React from 'react';
import { useNavigate } from 'react-router-dom';
import { FaArrowLeft, FaCodeBranch } from 'react-icons/fa';
import PatientMergeModal from './PatientMergeModal';
import './patientStyles.css';

const PatientMergePage = () => {
  const navigate = useNavigate();

  return (
    <div className="hms-patient-page">
      {/* Page header with back button */}
      <div className="hms-page-header">
        <div>
          <button
            className="hms-btn hms-btn-secondary hms-btn-sm"
            onClick={() => navigate('/hms/patients')}
          >
            <FaArrowLeft /> Back to Patients
          </button>
          <h2 className="hms-page-title" style={{ marginTop: 8 }}>
            <FaCodeBranch style={{ marginRight: 8 }} />
            Merge Duplicate Patients
          </h2>
          <p className="hms-page-subtitle">
            Move all records from a source patient into a target patient,
            then soft-delete the source. Requires supervisor approval.
          </p>
        </div>
      </div>

      {/* Info card explaining the workflow */}
      <div className="hms-card">
        <div className="hms-alert hms-alert-warning">
          ⚠️ <strong>Merge is permanent.</strong> All child records (contacts, addresses,
          allergies, medications, documents, consents, identifiers) will be moved
          from the source to the target patient. The source patient will be
          soft-deleted and will no longer appear in searches.
        </div>
        <ol style={{ marginTop: 12, fontSize: 13, color: '#475569', paddingLeft: 20 }}>
          <li>Identify the <strong>source</strong> (duplicate) and <strong>target</strong> (surviving) patients</li>
          <li>Submit the merge request with a reason</li>
          <li>Approve the request (supervisor action)</li>
          <li>Execute the merge</li>
        </ol>
      </div>

      {/* The actual merge workflow — reuse your existing modal */}
      <PatientMergeModal
        onClose={() => navigate('/hms/patients')}
        onMerged={() => navigate('/hms/patients')}
      />
    </div>
  );
};

export default PatientMergePage;