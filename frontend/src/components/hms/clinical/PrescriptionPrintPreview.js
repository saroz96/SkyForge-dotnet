import React from 'react';

const PrescriptionPrintPreview = ({ prescription, onClose }) => {
  const handlePrint = () => window.print();

  return (
    <>
      <div className="hms-modal-backdrop" onClick={onClose} />
      <div className="hms-modal" style={{ maxWidth: 900 }}>
        <div className="hms-modal-header">
          <h3>Prescription Preview</h3>
          <button className="hms-btn hms-btn-secondary hms-btn-sm" onClick={onClose}>Close</button>
        </div>

        <div className="rx-print" id="rx-print-area">
          <header>
            <h1>{prescription.clinicName || 'Clinic'}</h1>
            <p>{prescription.clinicAddress || ''}</p>
            <p>
              Dr. {prescription.doctorName}
              {prescription.doctorRegistration && ` — Reg. No. ${prescription.doctorRegistration}`}
            </p>
          </header>

          <section className="rx-patient">
            <strong>{prescription.patientName}</strong> ({prescription.patientUhid})
            · {new Date(prescription.prescribedAt).toLocaleString()}
          </section>

          {prescription.diagnosisSummary && (
            <section>
              <h2>Diagnosis</h2>
              <p>{prescription.diagnosisSummary}</p>
            </section>
          )}

          <section>
            <h2>℞</h2>
            {prescription.items.map((it, i) => (
              <div key={i} className="rx-item">
                <div className="rx-drug"><strong>{it.drugName} {it.strength} {it.form}</strong></div>
                <div>{it.dose} {it.doseUnit} · {it.route} · {it.frequency} × {it.durationDays} days</div>
                {it.instructions && <div className="rx-instructions">{it.instructions}</div>}
                {it.quantityToDispense && <div>Dispense: {it.quantityToDispense}</div>}
              </div>
            ))}
          </section>

          {prescription.advice && (
            <section>
              <h2>Advice</h2>
              <p>{prescription.advice}</p>
            </section>
          )}

          <footer>
            <div>Rx No: {prescription.prescriptionNumber}</div>
            <div>Issued: {new Date(prescription.prescribedAt).toLocaleString()}</div>
            <div className="rx-signature">
              {prescription.doctorName}<br />
              {prescription.doctorRegistration && `Reg. No. ${prescription.doctorRegistration}`}
            </div>
            <div className="rx-validity">Valid for 30 days from date of issue.</div>
          </footer>
        </div>

        <div className="hms-modal-footer" style={{ display: 'flex', gap: 8, justifyContent: 'flex-end' }}>
          <button className="hms-btn hms-btn-secondary" onClick={onClose}>Cancel</button>
          <button className="hms-btn hms-btn-primary" onClick={handlePrint}>Print / Save PDF</button>
        </div>
      </div>
    </>
  );
};

export default PrescriptionPrintPreview;