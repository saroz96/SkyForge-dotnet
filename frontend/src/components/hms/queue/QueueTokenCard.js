import React from 'react';
import { FaPhone, FaForward, FaArrowUp, FaCheck } from 'react-icons/fa';

const priorityClass = (p) => `hms-token-priority-pill ${(p || 'normal').toLowerCase()}`;

const QueueTokenCard = ({ token, onCall, onSkip, onChangePriority, busy }) => {
  const canCall   = token.status === 'Waiting';
  const canSkip   = token.status === 'Waiting' || token.status === 'Called';
  const canChange = token.status !== 'Completed' && token.status !== 'Cancelled';

  return (
    <div className={`hms-token-card ${token.status.toLowerCase()} priority-${(token.priority || 'normal').toLowerCase()}`}>
      <div className="hms-token-number">{token.tokenDisplay}</div>
      <div>
        <div className="hms-token-patient">{token.patientName}</div>
        <div className="hms-token-sub">
          <span>{token.patientUhid}</span>
          <span>•</span>
          <span>{token.slotStart?.slice(0, 5)}</span>
          {token.priority !== 'Normal' && (
            <>
              <span>•</span>
              <span className={priorityClass(token.priority)}>{token.priority}</span>
            </>
          )}
          {token.priorityReason && (
            <span style={{ fontStyle: 'italic', color: '#92400e' }}>"{token.priorityReason}"</span>
          )}
        </div>
      </div>
      <div className="hms-token-actions">
        {canCall && (
          <button className="hms-btn hms-btn-primary hms-btn-sm" disabled={busy} onClick={() => onCall(token)}>
            <FaPhone /> Call
          </button>
        )}
        {canSkip && (
          <button className="hms-btn hms-btn-secondary hms-btn-sm" disabled={busy} onClick={() => onSkip(token)}>
            <FaForward /> Skip
          </button>
        )}
        {canChange && (
          <button className="hms-btn hms-btn-secondary hms-btn-sm" disabled={busy} onClick={() => onChangePriority(token)}>
            <FaArrowUp /> Priority
          </button>
        )}
      </div>
    </div>
  );
};

export default QueueTokenCard;