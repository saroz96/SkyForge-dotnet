// import React, { useEffect } from 'react';
// import { createPortal } from 'react-dom';

// const PRINT_STYLES = `
// @page {
//   size: A5 portrait;
//   margin: 8mm;
// }

// @media print {
//   html, body {
//     margin: 0 !important;
//     padding: 0 !important;
//     width: 100% !important;
//     height: auto !important;
//     overflow: visible !important;
//     background: #fff !important;
//   }

//   body > *:not(#rx-print-portal) {
//     display: none !important;
//   }

//   #rx-print-portal {
//     display: block !important;
//     position: static !important;
//     width: 100% !important;
//     margin: 0 !important;
//     padding: 0 !important;
//   }

//   #rx-print-portal > *:not(#rx-print-area) {
//     display: none !important;
//   }

//   #rx-print-area {
//     display: block !important;
//     position: static !important;
//     width: 100% !important;
//     max-width: none !important;
//     max-height: none !important;
//     height: auto !important;
//     overflow: visible !important;
//     margin: 0 !important;
//     padding: 0 !important;
//     box-shadow: none !important;
//     background: #fff !important;
//     font-size: 11px !important;
//     line-height: 1.35 !important;
//   }

//   .rx-item,
//   #rx-print-area header,
//   #rx-print-area section,
//   #rx-print-area footer {
//     page-break-inside: avoid;
//     break-inside: avoid;
//   }
// }
// `;

// const PrescriptionPrintPreview = ({ prescription, onClose }) => {
//   useEffect(() => {
//     const prevOverflow = document.body.style.overflow;
//     document.body.style.overflow = 'hidden';

//     const styleEl = document.createElement('style');
//     styleEl.setAttribute('data-rx-print', 'true');
//     styleEl.innerHTML = PRINT_STYLES;
//     document.head.appendChild(styleEl);

//     return () => {
//       document.body.style.overflow = prevOverflow;
//       if (styleEl.parentNode) styleEl.parentNode.removeChild(styleEl);
//     };
//   }, []);

//   const handlePrint = () => {
//     const prevOverflow = document.body.style.overflow;
//     document.body.style.overflow = 'visible';

//     setTimeout(() => {
//       window.print();
//       setTimeout(() => {
//         document.body.style.overflow = prevOverflow;
//       }, 100);
//     }, 50);
//   };

//   const items = prescription?.items || [];

//   // Age + Sex
//   const agePart = prescription.patientAgeYears
//     ? `${prescription.patientAgeYears} yrs`
//     : prescription.patientAge
//       ? `${prescription.patientAge}`
//       : prescription.patientDateOfBirth
//         ? (() => {
//           const dob = new Date(prescription.patientDateOfBirth);
//           const ageDiff = Date.now() - dob.getTime();
//           const ageDate = new Date(ageDiff);
//           return `${Math.abs(ageDate.getUTCFullYear() - 1970)} yrs`;
//         })()
//         : '';
//   const sexPart = prescription.patientGender || prescription.patientSex || '';
//   const ageSex = [agePart, sexPart].filter(Boolean).join(' / ');

//   const patientAddress = prescription.patientAddress || prescription.address || '';
//   const patientPhone = prescription.patientPhone || '';

//   // Diagnosis: prefer DTO diagnosisSummary, else map diagnoses list
//   const diagnosisText =
//     prescription.diagnosisSummary ||
//     (prescription.diagnoses && prescription.diagnoses.length > 0
//       ? prescription.diagnoses
//         .map(d => `${d.code ? d.code + ' ' : ''}${d.description || d.name || ''}`)
//         .join('; ')
//       : '');

//   // Doctor details
//   const doctorNmc =
//     prescription.doctorRegistration ||
//     prescription.doctorNmcNumber ||
//     prescription.nmcNumber ||
//     '';
//   const doctorQualification = prescription.doctorQualification || '';
//   const doctorSpecialization = prescription.doctorSpecialization || '';
//   const doctorNameDisplay = prescription.doctorName
//     ? prescription.doctorName.startsWith('Dr.')
//       ? prescription.doctorName
//       : `Dr. ${prescription.doctorName}`
//     : '—';

//   // Follow-up: prefer prescription.followUpInstructions, else encounter followUpDate/Advice
//   const followUpText =
//     prescription.followUpInstructions ||
//     prescription.followUpAdvice ||
//     (prescription.followUpDate
//       ? `Follow-up on ${new Date(prescription.followUpDate).toLocaleDateString()}`
//       : '');

//   const printArea = (
//     <div
//       className="rx-print"
//       id="rx-print-area"
//       style={{
//         background: '#fff',
//         padding: '20px 22px',
//         color: '#0f172a',
//         fontFamily: 'system-ui, -apple-system, sans-serif',
//         lineHeight: 1.45,
//         fontSize: 13,
//       }}
//     >
//       {/* Clinic Header */}
//       <header style={{ borderBottom: '2px solid #0f172a', paddingBottom: 10, marginBottom: 12 }}>
//         <h1 style={{ margin: '0 0 2px', fontSize: 18 }}>
//           {prescription.clinicName || 'Hospital / Clinic'}
//         </h1>
//         {prescription.clinicAddress && (
//           <p style={{ margin: '0 0 2px', fontSize: 12, color: '#475569' }}>
//             {prescription.clinicAddress}
//           </p>
//         )}
//         {(prescription.clinicPhone || prescription.clinicPan) && (
//           <p style={{ margin: '0 0 2px', fontSize: 11, color: '#64748b' }}>
//             {prescription.clinicPhone && <>Tel: {prescription.clinicPhone}</>}
//             {prescription.clinicPhone && prescription.clinicPan && ' | '}
//             {prescription.clinicPan && <>PAN: {prescription.clinicPan}</>}
//           </p>
//         )}
//         <br/>
//         <p style={{ margin: 0, fontSize: 13, fontWeight: 600 }}>
//           {doctorNameDisplay}
//           {doctorQualification && (
//             <span style={{ fontWeight: 400, color: '#475569' }}> · {doctorQualification}</span>
//           )}
//           {doctorSpecialization && (
//             <span style={{ fontWeight: 400, color: '#475569' }}> · {doctorSpecialization}</span>
//           )}
//           {doctorNmc && (
//             <span style={{ fontWeight: 400, color: '#475569' }}> — NMC No. {doctorNmc}</span>
//           )}
//         </p>
//       </header>

//       {/* Patient Info */}
//       <section style={{
//         display: 'flex',
//         flexDirection: 'column',
//         gap: 4,
//         background: '#f8fafc',
//         padding: '8px 12px',
//         borderRadius: 6,
//         marginBottom: 12,
//         fontSize: 12,
//       }}>
//         <div style={{ display: 'flex', justifyContent: 'space-between', flexWrap: 'wrap', gap: 6 }}>
//           <div>
//             <strong>{prescription.patientName || 'Patient'}</strong>
//             {prescription.patientUhid && (
//               <span style={{ color: '#64748b', marginLeft: 6 }}>
//                 ({prescription.patientUhid})
//               </span>
//             )}
//             {ageSex && (
//               <span style={{ color: '#334155', marginLeft: 8 }}>
//                 · {ageSex}
//               </span>
//             )}
//           </div>
//           <div style={{ color: '#64748b' }}>
//             {prescription.prescribedAt
//               ? new Date(prescription.prescribedAt).toLocaleString()
//               : ''}
//           </div>
//         </div>
//         {patientAddress && (
//           <div style={{ color: '#475569', fontSize: 11 }}>
//             <strong>Address:</strong> {patientAddress}
//           </div>
//         )}
//         {patientPhone && (
//           <div style={{ color: '#475569', fontSize: 11 }}>
//             <strong>Phone:</strong> {patientPhone}
//           </div>
//         )}
//       </section>

//       {/* Diagnosis */}
//       {diagnosisText && (
//         <section style={{ marginBottom: 12 }}>
//           <h2 style={{ fontSize: 11, textTransform: 'uppercase', color: '#475569', margin: '0 0 3px' }}>
//             Diagnosis
//           </h2>
//           <p style={{ margin: 0, fontSize: 13, whiteSpace: 'pre-wrap' }}>{diagnosisText}</p>
//         </section>
//       )}
//       {/* Rx Items */}
//       <section style={{ marginBottom: 12 }}>
//         <h2 style={{ fontSize: 16, fontWeight: 700, margin: '0 0 8px' }}>℞</h2>

//         {items.length === 0 && (
//           <p style={{ color: '#64748b', fontSize: 12 }}>No medications in this prescription.</p>
//         )}

//         {items.map((it, i) => (
//           <div
//             key={i}
//             className="rx-item"
//             style={{
//               padding: '8px 0',
//               borderBottom: i < items.length - 1 ? '1px solid #e2e8f0' : 'none',
//             }}
//           >
//             <div className="rx-drug" style={{ fontSize: 13, fontWeight: 600 }}>
//               {i + 1}. {it.drugName} {it.strength || ''} {it.form || ''}
//               {it.genericName && (
//                 <span style={{ fontWeight: 400, color: '#64748b', fontSize: 11, marginLeft: 5 }}>
//                   ({it.genericName})
//                 </span>
//               )}
//               {it.isFreeText && (
//                 <span style={{
//                   fontSize: 10,
//                   color: '#b45309',
//                   border: '1px solid #f59e0b',
//                   borderRadius: 4,
//                   padding: '1px 4px',
//                   marginLeft: 5,
//                 }}>
//                   FREE TEXT
//                 </span>
//               )}
//             </div>

//             <div style={{ fontSize: 12, color: '#334155', marginTop: 2 }}>
//               {it.dose} {it.doseUnit}
//               {it.route && ` · ${it.route}`}
//               {it.frequency && ` · ${it.frequency}`}
//               {it.durationDays ? ` × ${it.durationDays} day${it.durationDays > 1 ? 's' : ''}` : ''}
//               {it.isPrn && ` · PRN${it.prnReason ? ` (${it.prnReason})` : ''}`}
//             </div>

//             {it.timing && (
//               <div style={{ fontSize: 11, color: '#475569', marginTop: 2 }}>
//                 Timing: {it.timing}
//               </div>
//             )}

//             {it.instructions && (
//               <div className="rx-instructions" style={{ fontSize: 11, color: '#475569', marginTop: 2 }}>
//                 Instructions: {it.instructions}
//               </div>
//             )}

//             {it.quantityToDispense != null && (
//               <div style={{ fontSize: 11, color: '#475569', marginTop: 2 }}>
//                 Dispense: <strong>{it.quantityToDispense}</strong>
//               </div>
//             )}
//           </div>
//         ))}
//       </section>

//       {/* Advice */}
//       {prescription.advice && (
//         <section style={{ marginBottom: 12 }}>
//           <h2 style={{ fontSize: 11, textTransform: 'uppercase', color: '#475569', margin: '0 0 3px' }}>
//             Advice
//           </h2>
//           <p style={{ margin: 0, fontSize: 12, whiteSpace: 'pre-wrap' }}>{prescription.advice}</p>
//         </section>
//       )}

//       {/* Follow-up */}
//       {followUpText && (
//         <section style={{ marginBottom: 12 }}>
//           <h2 style={{ fontSize: 11, textTransform: 'uppercase', color: '#475569', margin: '0 0 3px' }}>
//             Follow-up
//           </h2>
//           <p style={{ margin: 0, fontSize: 12, whiteSpace: 'pre-wrap' }}>{followUpText}</p>
//         </section>
//       )}

//       {/* Footer */}
//       <footer style={{
//         marginTop: 16,
//         paddingTop: 10,
//         borderTop: '1px solid #cbd5e1',
//         display: 'flex',
//         justifyContent: 'space-between',
//         alignItems: 'flex-end',
//         flexWrap: 'wrap',
//         gap: 10,
//         fontSize: 11,
//         color: '#475569',
//       }}>
//         <div>
//           <div><strong>Rx No:</strong> {prescription.prescriptionNumber || '—'}</div>
//           <div>
//             <strong>Issued:</strong>{' '}
//             {prescription.prescribedAt
//               ? new Date(prescription.prescribedAt).toLocaleString()
//               : '—'}
//           </div>
//           <div style={{ marginTop: 3, fontSize: 10 }}>
//             Valid for 30 days from date of issue.
//           </div>
//         </div>

//         <div className="rx-signature" style={{ textAlign: 'right' }}>
//           <div style={{ borderBottom: '1px solid #0f172a', minWidth: 140, paddingBottom: 3, marginBottom: 3 }}>
//             &nbsp;
//           </div>
//           <div style={{ fontWeight: 600, color: '#0f172a' }}>
//             {doctorNameDisplay}
//           </div>
//           {doctorNmc && (
//             <div>NMC No. {doctorNmc}</div>
//           )}
//         </div>
//       </footer>
//     </div>
//   );

//   return (
//     <>
//       {/* On-screen modal */}
//       <div
//         className="hms-modal-backdrop"
//         onClick={onClose}
//         style={{
//           position: 'fixed',
//           inset: 0,
//           background: 'rgba(15, 23, 42, 0.55)',
//           display: 'flex',
//           alignItems: 'center',
//           justifyContent: 'center',
//           padding: 16,
//           zIndex: 1050,
//         }}
//       >
//         <div
//           className="hms-modal"
//           onClick={e => e.stopPropagation()}
//           style={{
//             background: '#fff',
//             borderRadius: 12,
//             boxShadow: '0 20px 50px rgba(0, 0, 0, 0.25)',
//             maxWidth: 620,
//             width: '100%',
//             maxHeight: '90vh',
//             display: 'flex',
//             flexDirection: 'column',
//             overflow: 'hidden',
//             padding: 0,
//           }}
//         >
//           <div style={{ flex: 1, overflowY: 'auto', minHeight: 0 }}>
//             {printArea}
//           </div>

//           <div
//             className="hms-modal-footer no-print"
//             style={{
//               display: 'flex',
//               gap: 8,
//               justifyContent: 'flex-end',
//               padding: '12px 16px',
//               borderTop: '1px solid #e2e8f0',
//               flexShrink: 0,
//               background: '#fff',
//             }}
//           >
//             <button type="button" className="hms-btn hms-btn-secondary" onClick={onClose}>
//               Cancel
//             </button>
//             <button type="button" className="hms-btn hms-btn-primary" onClick={handlePrint}>
//               Print / Save PDF
//             </button>
//           </div>
//         </div>
//       </div>

//       {/* Print-only portal appended directly to body */}
//       {createPortal(
//         <div id="rx-print-portal">{printArea}</div>,
//         document.body
//       )}
//     </>
//   );
// };

// export default PrescriptionPrintPreview;

//----------------------------------------------------------------------end1

import React, { useEffect } from 'react';
import { createPortal } from 'react-dom';

const PRINT_STYLES = `
@page {
  size: A5 portrait;
  margin: 8mm;
}

@media print {
  html, body {
    margin: 0 !important;
    padding: 0 !important;
    width: 100% !important;
    height: auto !important;
    overflow: visible !important;
    background: #fff !important;
  }

  body > *:not(#rx-print-portal) {
    display: none !important;
  }

  #rx-print-portal {
    display: block !important;
    position: static !important;
    width: 100% !important;
    margin: 0 !important;
    padding: 0 !important;
  }

  #rx-print-portal > *:not(#rx-print-area) {
    display: none !important;
  }

  #rx-print-area {
    display: block !important;
    position: static !important;
    width: 100% !important;
    max-width: none !important;
    max-height: none !important;
    height: auto !important;
    overflow: visible !important;
    margin: 0 !important;
    padding: 0 !important;
    box-shadow: none !important;
    background: #fff !important;
    font-size: 11px !important;
    line-height: 1.4 !important;
  }

  .rx-item,
  #rx-print-area header,
  #rx-print-area section,
  #rx-print-area footer {
    page-break-inside: avoid;
    break-inside: avoid;
  }
}
`;

const PrescriptionPrintPreview = ({ prescription, onClose }) => {
  useEffect(() => {
    const prevOverflow = document.body.style.overflow;
    document.body.style.overflow = 'hidden';

    const styleEl = document.createElement('style');
    styleEl.setAttribute('data-rx-print', 'true');
    styleEl.innerHTML = PRINT_STYLES;
    document.head.appendChild(styleEl);

    return () => {
      document.body.style.overflow = prevOverflow;
      if (styleEl.parentNode) styleEl.parentNode.removeChild(styleEl);
    };
  }, []);

  // const handlePrint = () => {
  //   const prevOverflow = document.body.style.overflow;
  //   document.body.style.overflow = 'visible';

  //   setTimeout(() => {
  //     window.print();
  //     setTimeout(() => {
  //       document.body.style.overflow = prevOverflow;
  //     }, 100);
  //   }, 50);
  // };

  const handlePrint = () => {
    const prevOverflow = document.body.style.overflow;
    const prevTitle = document.title;

    // Build a filename from patient name + Rx number
    const safeName = (prescription.patientName || 'Prescription')
      .replace(/[\\/:*?"<>|]/g, '')  // remove invalid filename characters
      .trim();
    const rxNo = prescription.prescriptionNumber
      ? `_${prescription.prescriptionNumber.replace(/[\\/:*?"<>|]/g, '')}`
      : '';
    document.title = `${safeName}${rxNo}`;

    document.body.style.overflow = 'visible';

    setTimeout(() => {
      window.print();
      // Restore after the print dialog closes
      setTimeout(() => {
        document.body.style.overflow = prevOverflow;
        document.title = prevTitle;
      }, 100);
    }, 50);
  };

  const items = prescription?.items || [];

  // Age + Sex
  const agePart = prescription.patientAgeYears
    ? `${prescription.patientAgeYears} yrs`
    : prescription.patientAge
      ? `${prescription.patientAge}`
      : prescription.patientDateOfBirth
        ? (() => {
          const dob = new Date(prescription.patientDateOfBirth);
          const ageDiff = Date.now() - dob.getTime();
          const ageDate = new Date(ageDiff);
          return `${Math.abs(ageDate.getUTCFullYear() - 1970)} yrs`;
        })()
        : '';
  const sexPart = prescription.patientGender || prescription.patientSex || '';
  const ageSex = [agePart, sexPart].filter(Boolean).join(' / ');

  const patientAddress = prescription.patientAddress || prescription.address || '';
  const patientPhone = prescription.patientPhone || '';

  // Diagnosis
  const diagnosisText =
    prescription.diagnosisSummary ||
    (prescription.diagnoses && prescription.diagnoses.length > 0
      ? prescription.diagnoses
        .map(d => `${d.code ? d.code + ' ' : ''}${d.description || d.name || ''}`)
        .join('; ')
      : '');

  const chiefComplaint = prescription.chiefComplaint || '';
  const examinationFindings = prescription.examinationFindings || '';
  const assessment = prescription.assessment || '';
  const treatmentPlan = prescription.treatmentPlan || '';

  // Doctor details
  const doctorNmc =
    prescription.doctorRegistration ||
    prescription.doctorNmcNumber ||
    prescription.nmcNumber ||
    '';
  const doctorQualification = prescription.doctorQualification || '';
  const doctorSpecialization = prescription.doctorSpecialization || '';
  const doctorNameDisplay = prescription.doctorName
    ? prescription.doctorName.startsWith('Dr.')
      ? prescription.doctorName
      : `Dr. ${prescription.doctorName}`
    : '—';

  // Follow-up
  const followUpText =
    prescription.followUpInstructions ||
    prescription.followUpAdvice ||
    (prescription.followUpDate
      ? `Follow-up on ${new Date(prescription.followUpDate).toLocaleDateString()}`
      : '');

  const printArea = (
    <div
      className="rx-print"
      id="rx-print-area"
      style={{
        background: '#fff',
        padding: '18px 22px',
        color: '#0f172a',
        fontFamily: '"Segoe UI", system-ui, -apple-system, sans-serif',
        lineHeight: 1.4,
        fontSize: 12,
        border: '1px solid #cbd5e1',
        borderRadius: 4,
      }}
    >
      {/* ─── Clinic Header ─────────────────────────────── */}
      <header style={{
        textAlign: 'center',
        borderBottom: '2px solid #0f172a',
        paddingBottom: 10,
        marginBottom: 12,
      }}>
        <div style={{ fontSize: 20, fontWeight: 800, letterSpacing: 0.5 }}>
          {prescription.clinicName || 'Hospital / Clinic'}
        </div>
        {prescription.clinicAddress && (
          <div style={{ fontSize: 11, color: '#334155', marginTop: 2 }}>
            {prescription.clinicAddress}
          </div>
        )}
        {(prescription.clinicPhone || prescription.clinicPan) && (
          <div style={{ fontSize: 10, color: '#475569', marginTop: 2 }}>
            {prescription.clinicPhone && <>Tel: {prescription.clinicPhone}</>}
            {prescription.clinicPhone && prescription.clinicPan && '  |  '}
            {prescription.clinicPan && <>PAN: {prescription.clinicPan}</>}
          </div>
        )}
        <div style={{ fontSize: 11, fontWeight: 600, marginTop: 6, color: '#1e293b' }}>
          {doctorNameDisplay}
          {doctorQualification && (
            <span style={{ fontWeight: 400, color: '#475569' }}> · {doctorQualification}</span>
          )}
          {doctorSpecialization && (
            <span style={{ fontWeight: 400, color: '#475569' }}> · {doctorSpecialization}</span>
          )}
        </div>
      </header>

      {/* ─── Patient Row ───────────────────────────────── */}
      <section style={{
        display: 'flex',
        justifyContent: 'space-between',
        flexWrap: 'wrap',
        gap: 6,
        borderBottom: '1px dashed #94a3b8',
        paddingBottom: 6,
        marginBottom: 10,
        fontSize: 12,
      }}>
        <div>
          <strong>Name:</strong> {prescription.patientName || 'Patient'}
          {prescription.patientUhid && (
            <span style={{ color: '#475569' }}> &nbsp;(UHID: {prescription.patientUhid})</span>
          )}
          {ageSex && (
            <span style={{ color: '#475569' }}> &nbsp;|&nbsp; {ageSex}</span>
          )}
        </div>
        <div style={{ color: '#475569' }}>
          <strong>Date:</strong>{' '}
          {prescription.prescribedAt
            ? new Date(prescription.prescribedAt).toLocaleDateString()
            : '—'}
        </div>
      </section>

      {(patientAddress || patientPhone) && (
        <section style={{
          fontSize: 11,
          color: '#475569',
          marginBottom: 10,
          borderBottom: '1px dashed #cbd5e1',
          paddingBottom: 6,
        }}>
          {patientAddress && (
            <div><strong>Address:</strong> {patientAddress}</div>
          )}
          {patientPhone && (
            <div><strong>Phone:</strong> {patientPhone}</div>
          )}
        </section>
      )}

      {/* ─── Diagnosis ─────────────────────────────────── */}
      {diagnosisText && (
        <section style={{ marginBottom: 10 }}>
          <div style={{
            fontSize: 10,
            fontWeight: 700,
            textTransform: 'uppercase',
            letterSpacing: 0.5,
            color: '#475569',
            marginBottom: 2,
          }}>
            Clinical Diagnosis
          </div>
          <div style={{ fontSize: 12.5, color: '#0f172a', whiteSpace: 'pre-wrap' }}>
            {diagnosisText}
          </div>
        </section>
      )}

      {/* Chief Complaint */}
      {chiefComplaint && (
        <section style={{ marginBottom: 10 }}>
          <div style={{
            fontSize: 10, fontWeight: 700, textTransform: 'uppercase',
            letterSpacing: 0.5, color: '#475569', marginBottom: 2,
          }}>
            Chief Complaint
          </div>
          <div style={{ fontSize: 12, whiteSpace: 'pre-wrap' }}>{chiefComplaint}</div>
        </section>
      )}

      {/* Examination Findings */}
      {examinationFindings && (
        <section style={{ marginBottom: 10 }}>
          <div style={{
            fontSize: 10, fontWeight: 700, textTransform: 'uppercase',
            letterSpacing: 0.5, color: '#475569', marginBottom: 2,
          }}>
            Examination Findings
          </div>
          <div style={{ fontSize: 12, whiteSpace: 'pre-wrap' }}>{examinationFindings}</div>
        </section>
      )}

      {/* Assessment */}
      {assessment && (
        <section style={{ marginBottom: 10 }}>
          <div style={{
            fontSize: 10, fontWeight: 700, textTransform: 'uppercase',
            letterSpacing: 0.5, color: '#475569', marginBottom: 2,
          }}>
            Assessment
          </div>
          <div style={{ fontSize: 12, whiteSpace: 'pre-wrap' }}>{assessment}</div>
        </section>
      )}

      {/* Treatment Plan */}
      {treatmentPlan && (
        <section style={{ marginBottom: 10 }}>
          <div style={{
            fontSize: 10, fontWeight: 700, textTransform: 'uppercase',
            letterSpacing: 0.5, color: '#475569', marginBottom: 2,
          }}>
            Treatment Plan
          </div>
          <div style={{ fontSize: 12, whiteSpace: 'pre-wrap' }}>{treatmentPlan}</div>
        </section>
      )}

      {/* ─── Rx Symbol & Medication List ───────────────── */}
      <section style={{ marginBottom: 10 }}>
        <div style={{
          display: 'flex',
          alignItems: 'center',
          gap: 8,
          marginBottom: 6,
        }}>
          <span style={{ fontSize: 26, fontWeight: 700, lineHeight: 1 }}>℞</span>
          <span style={{ fontSize: 11, color: '#475569', fontStyle: 'italic' }}>
            Prescription
          </span>
        </div>

        {items.length === 0 && (
          <div style={{ color: '#64748b', fontSize: 11 }}>No medications prescribed.</div>
        )}

        {items.map((it, i) => (
          <div
            key={i}
            className="rx-item"
            style={{
              padding: '6px 0',
              borderBottom: i < items.length - 1 ? '1px dotted #cbd5e1' : 'none',
            }}
          >
            <div style={{ fontSize: 12.5, fontWeight: 700, color: '#0f172a' }}>
              {i + 1}. {it.drugName} {it.strength || ''} {it.form || ''}
              {it.genericName && (
                <span style={{ fontWeight: 400, color: '#64748b', fontSize: 11, marginLeft: 5 }}>
                  ({it.genericName})
                </span>
              )}
              {it.isFreeText && (
                <span style={{
                  fontSize: 9,
                  color: '#b45309',
                  border: '1px solid #f59e0b',
                  borderRadius: 3,
                  padding: '1px 4px',
                  marginLeft: 5,
                  fontWeight: 600,
                }}>
                  FREE TEXT
                </span>
              )}
            </div>

            <div style={{
              fontSize: 11.5,
              color: '#1e293b',
              marginTop: 2,
              display: 'flex',
              flexWrap: 'wrap',
              gap: '4px 12px',
            }}>
              <span><strong>Dose:</strong> {it.dose} {it.doseUnit}</span>
              {it.route && <span><strong>Route:</strong> {it.route}</span>}
              {it.frequency && <span><strong>Freq:</strong> {it.frequency}</span>}
              {it.durationDays > 0 && (
                <span>
                  <strong>Duration:</strong> {it.durationDays} day{it.durationDays > 1 ? 's' : ''}
                </span>
              )}
              {it.isPrn && (
                <span style={{ color: '#b45309' }}>
                  <strong>PRN</strong>{it.prnReason ? ` (${it.prnReason})` : ''}
                </span>
              )}
            </div>

            {it.timing && (
              <div style={{ fontSize: 11, color: '#475569', marginTop: 2 }}>
                <strong>Timing:</strong> {it.timing}
              </div>
            )}

            {it.instructions && (
              <div className="rx-instructions" style={{ fontSize: 11, color: '#475569', marginTop: 2 }}>
                <strong>Sig:</strong> {it.instructions}
              </div>
            )}

            {it.quantityToDispense != null && (
              <div style={{ fontSize: 11, color: '#475569', marginTop: 2 }}>
                <strong>Dispense:</strong> {it.quantityToDispense}
              </div>
            )}
          </div>
        ))}
      </section>

      {/* ─── Advice ────────────────────────────────────── */}
      {prescription.advice && (
        <section style={{ marginBottom: 10 }}>
          <div style={{
            fontSize: 10,
            fontWeight: 700,
            textTransform: 'uppercase',
            letterSpacing: 0.5,
            color: '#475569',
            marginBottom: 2,
          }}>
            Advice
          </div>
          <div style={{ fontSize: 11.5, whiteSpace: 'pre-wrap' }}>{prescription.advice}</div>
        </section>
      )}

      {/* ─── Follow-up ─────────────────────────────────── */}
      {followUpText && (
        <section style={{ marginBottom: 10 }}>
          <div style={{
            fontSize: 10,
            fontWeight: 700,
            textTransform: 'uppercase',
            letterSpacing: 0.5,
            color: '#475569',
            marginBottom: 2,
          }}>
            Follow-up
          </div>
          <div style={{ fontSize: 11.5, whiteSpace: 'pre-wrap' }}>{followUpText}</div>
        </section>
      )}

      {/* ─── Footer / Signature ────────────────────────── */}
      <footer style={{
        marginTop: 18,
        paddingTop: 10,
        borderTop: '1px solid #cbd5e1',
        display: 'flex',
        justifyContent: 'space-between',
        alignItems: 'flex-end',
        flexWrap: 'wrap',
        gap: 12,
        fontSize: 10.5,
        color: '#475569',
      }}>
        <div>
          <div><strong>Rx No:</strong> {prescription.prescriptionNumber || '—'}</div>
          <div>
            <strong>Issued:</strong>{' '}
            {prescription.prescribedAt
              ? new Date(prescription.prescribedAt).toLocaleString()
              : '—'}
          </div>
          <div style={{ marginTop: 3, fontSize: 9.5 }}>
            Valid for 30 days from date of issue.
          </div>
        </div>

        <div className="rx-signature" style={{ textAlign: 'center', minWidth: 150 }}>
          <div style={{
            borderBottom: '1px solid #0f172a',
            minWidth: 140,
            paddingBottom: 3,
            marginBottom: 3,
          }}>
            &nbsp;
          </div>
          <div style={{ fontWeight: 700, color: '#0f172a' }}>
            {doctorNameDisplay}
          </div>
          {doctorNmc && (
            <div style={{ fontSize: 10 }}>NMC No. {doctorNmc}</div>
          )}
          <div style={{ fontSize: 9.5, color: '#64748b', marginTop: 2 }}>
            Signature
          </div>
        </div>
      </footer>
    </div>
  );

  return (
    <>
      {/* On-screen modal */}
      <div
        className="hms-modal-backdrop"
        onClick={onClose}
        style={{
          position: 'fixed',
          inset: 0,
          background: 'rgba(15, 23, 42, 0.55)',
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'center',
          padding: 16,
          zIndex: 1050,
        }}
      >
        <div
          className="hms-modal"
          onClick={e => e.stopPropagation()}
          style={{
            background: '#fff',
            borderRadius: 12,
            boxShadow: '0 20px 50px rgba(0, 0, 0, 0.25)',
            maxWidth: 620,
            width: '100%',
            maxHeight: '90vh',
            display: 'flex',
            flexDirection: 'column',
            overflow: 'hidden',
            padding: 0,
          }}
        >
          <div style={{ flex: 1, overflowY: 'auto', minHeight: 0, padding: 12 }}>
            {printArea}
          </div>

          <div
            className="hms-modal-footer no-print"
            style={{
              display: 'flex',
              gap: 8,
              justifyContent: 'flex-end',
              padding: '12px 16px',
              borderTop: '1px solid #e2e8f0',
              flexShrink: 0,
              background: '#fff',
            }}
          >
            <button type="button" className="hms-btn hms-btn-secondary" onClick={onClose}>
              Cancel
            </button>
            <button type="button" className="hms-btn hms-btn-primary" onClick={handlePrint}>
              Print / Save PDF
            </button>
          </div>
        </div>
      </div>

      {/* Print-only portal appended directly to body */}
      {createPortal(
        <div id="rx-print-portal">{printArea}</div>,
        document.body
      )}
    </>
  );
};

export default PrescriptionPrintPreview;