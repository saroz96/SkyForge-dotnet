// src/hooks/useFormKeyboard.js
import { useCallback, useRef, useEffect } from 'react';

/**
 * Billing-software style keyboard handling.
 * - Enter -> move to next field
 * - Shift+Enter -> move to previous field
 * - Ctrl+Enter -> submit
 * - Escape -> blur current field
 */
export const useFormKeyboard = ({ onSubmit, onEscape } = {}) => {
  const containerRef = useRef(null);

  const getFocusable = useCallback(() => {
    if (!containerRef.current) return [];
    const selector =
      'input:not([type="hidden"]):not([disabled]), select:not([disabled]), textarea:not([disabled]), button:not([disabled]), [tabindex]:not([tabindex="-1"])';
    return Array.from(containerRef.current.querySelectorAll(selector)).filter(
      (el) => el.offsetParent !== null // visible only
    );
  }, []);

  const focusByOffset = useCallback(
    (current, offset) => {
      const list = getFocusable();
      const idx = list.indexOf(current);
      if (idx === -1) return;
      const next = list[idx + offset];
      if (next) {
        next.focus();
        if (next.select && next.tagName === 'INPUT' && next.type !== 'checkbox') {
          try { next.select(); } catch (_) {}
        }
      }
    },
    [getFocusable]
  );

  const handleKeyDown = useCallback(
    (e) => {
      const tag = e.target.tagName;
      const isTextarea = tag === 'TEXTAREA';
      const isButton = tag === 'BUTTON';
      const isCheckbox = e.target.type === 'checkbox';

      // Ctrl+Enter -> submit from anywhere
      if (e.key === 'Enter' && (e.ctrlKey || e.metaKey)) {
        e.preventDefault();
        onSubmit?.();
        return;
      }

      // Escape -> blur
      if (e.key === 'Escape') {
        e.target.blur();
        onEscape?.();
        return;
      }

      // Enter -> next field (not for textarea - allow newline with Shift)
      if (e.key === 'Enter' && !isTextarea) {
        e.preventDefault();
        if (isButton) {
          // let button click happen naturally, then move on
          const btn = e.target;
          btn.click();
          setTimeout(() => focusByOffset(btn, 1), 0);
          return;
        }
        focusByOffset(e.target, e.shiftKey ? -1 : 1);
        return;
      }

      // Space on checkbox handled natively
      if (e.key === ' ' && isCheckbox) return;
    },
    [focusByOffset, onSubmit, onEscape]
  );

  return { containerRef, handleKeyDown, getFocusable };
};