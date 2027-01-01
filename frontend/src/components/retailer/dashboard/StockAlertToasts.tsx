import React, { useState, useEffect, useRef, useCallback } from 'react';
import axios from 'axios';
import { useAuth } from '../../../context/AuthContext';
import './StockAlertToasts.css';
import type {
    AlertQueueItem,
    AlertTone,
    ExpiryAlert,
    OverstockAlert,
    StockAlertResponse,
    StockShortageAlert,
    ToastMeta
} from './StockAlertToasts.types';

interface StockAlertToastsProps {
    companyId: string;
    companyName?: string;
    fiscalYearJson?: string | null;
    enabled?: boolean;
    fetchIntervalMs?: number;
    displayDurationMs?: number;
    gapBetweenToastsMs?: number;
    maxPerCycle?: number;
}

const StockAlertToasts: React.FC<StockAlertToastsProps> = ({
    companyId,
    companyName,
    fiscalYearJson,
    enabled = true,
    fetchIntervalMs = 60000,
    displayDurationMs = 4000,
    gapBetweenToastsMs = 600,
    maxPerCycle = 5
}) => {
    const { currentCompany } = useAuth();

    const [queue, setQueue] = useState<AlertQueueItem[]>([]);
    const [current, setCurrent] = useState<AlertQueueItem | null>(null);

    const seenKeysRef = useRef<Set<string>>(new Set());
    const timersRef = useRef<number[]>([]);
    const isMountedRef = useRef(true);
    const pipelineBusyRef = useRef(false);

    const API_BASE_URL =
        process.env.REACT_APP_API_BASE_URL || 'http://localhost:5142';

    // ---- currency ----
    const formatCurrency = useCallback(
        (num: number | string): string => {
            const number =
                typeof num === 'string'
                    ? parseFloat(num.replace(/,/g, ''))
                    : Number(num) || 0;
            const isNepali = currentCompany?.dateFormat === 'nepali';
            const locale = isNepali ? 'en-IN' : 'en-US';
            return number.toLocaleString(locale, {
                minimumFractionDigits: 2,
                maximumFractionDigits: 2
            });
        },
        [currentCompany?.dateFormat]
    );

    // ---- stable key ----
    const makeKey = (
        type: 'expiry' | 'shortage' | 'overstock',
        alert: { itemId: string; stockEntryId?: string }
    ): string => {
        if (type === 'expiry' && alert.stockEntryId) {
            return `exp-${alert.stockEntryId}`;
        }
        return `${type}-${alert.itemId}`;
    };

    // ---- fetch ----
    const fetchAlerts = useCallback(async () => {
        if (!companyId) return;

        try {
            const params = new URLSearchParams();
            params.append('limit', '50');
            if (fiscalYearJson) params.append('fiscalYearJson', fiscalYearJson);

            const response = await axios.get<StockAlertResponse>(
                `${API_BASE_URL}/api/retailer/stock-alerts?${params.toString()}`,
                {
                    headers: {
                        'Content-Type': 'application/json',
                        Authorization: `Bearer ${localStorage.getItem('token') || ''}`
                    },
                    withCredentials: true
                }
            );

            if (!response.data?.success) return;

            const {
                stockShortages = [],
                overstocks = [],
                expiryAlerts = []
            } = response.data;

            const all: AlertQueueItem[] = [
                ...expiryAlerts.map<AlertQueueItem>((a) => ({
                    type: 'expiry',
                    key: makeKey('expiry', a),
                    data: a,
                    priority: 0
                })),
                ...stockShortages.map<AlertQueueItem>((a) => ({
                    type: 'shortage',
                    key: makeKey('shortage', a),
                    data: a,
                    priority: 1
                })),
                ...overstocks.map<AlertQueueItem>((a) => ({
                    type: 'overstock',
                    key: makeKey('overstock', a),
                    data: a,
                    priority: 2
                }))
            ];

            all.sort((a, b) => a.priority - b.priority);

            // Filter out anything already seen (shown) OR already queued
            setQueue((prev) => {
                const queuedKeys = new Set(prev.map((q) => q.key));
                const fresh = all
                    .filter(
                        (a) =>
                            !seenKeysRef.current.has(a.key) &&
                            !queuedKeys.has(a.key)
                    )
                    .slice(0, maxPerCycle);

                if (fresh.length === 0) return prev;
                return [...prev, ...fresh];
            });
        } catch (err: unknown) {
            const error = err as { name?: string; message?: string };
            if (
                error.name !== 'AbortError' &&
                error.name !== 'CanceledError'
            ) {
                console.warn('StockAlertToasts: failed to fetch alerts', err);
            }
        }
    }, [companyId, fiscalYearJson, API_BASE_URL, maxPerCycle]);

    // ---- pipeline: pop -> show -> dismiss -> gap -> release ----
    // This effect ONLY POPS. It does NOT schedule dismiss or gap timers.
    useEffect(() => {
        if (!enabled) return;
        if (pipelineBusyRef.current) return;
        if (current) return;
        if (queue.length === 0) return;

        pipelineBusyRef.current = true;

        const next = queue[0];
        setQueue((prev) => prev.slice(1));
        setCurrent(next);
        seenKeysRef.current.add(next.key);
    }, [queue, current, enabled]);

    // ---- display timer: tied ONLY to `current` ----
    // Because its deps are `[current]`, queue changes CANNOT cancel it.
    useEffect(() => {
        if (!enabled || !current) return;

        const dismissTimer = window.setTimeout(() => {
            if (!isMountedRef.current) return;
            setCurrent(null);
        }, displayDurationMs);

        return () => window.clearTimeout(dismissTimer);
    }, [current, enabled, displayDurationMs]);

    // ---- gap timer: starts when `current` becomes null and queue has next ----
    useEffect(() => {
        if (current) return;             // a toast is visible
        if (!pipelineBusyRef.current) return; // not in the middle of a cycle
        if (queue.length === 0) {
            // nothing left to show — release the gate immediately
            pipelineBusyRef.current = false;
            return;
        }

        const gapTimer = window.setTimeout(() => {
            if (!isMountedRef.current) return;
            pipelineBusyRef.current = false;
            // Nudge the pipeline effect so it pops the next toast
            setQueue((prev) => [...prev]);
        }, gapBetweenToastsMs);

        return () => window.clearTimeout(gapTimer);
    }, [current, queue.length, gapBetweenToastsMs]);

    // ---- initial fetch + interval refresh ----
    useEffect(() => {
        isMountedRef.current = true;

        if (!enabled || !companyId) return;

        const initialTimer = window.setTimeout(fetchAlerts, 1500);
        const intervalTimer = window.setInterval(fetchAlerts, fetchIntervalMs);

        return () => {
            isMountedRef.current = false;
            window.clearTimeout(initialTimer);
            window.clearInterval(intervalTimer);
            timersRef.current.forEach((t) => window.clearTimeout(t));
            timersRef.current = [];
            pipelineBusyRef.current = false;
        };
    }, [enabled, companyId, fetchAlerts, fetchIntervalMs]);

    // ---- manual dismiss ----
    const dismissNow = useCallback(() => {
        timersRef.current.forEach((t) => window.clearTimeout(t));
        timersRef.current = [];
        setCurrent(null);
    }, []);

    // ---- toast meta ----
    const getToastMeta = (alert: AlertQueueItem): ToastMeta => {
        if (alert.type === 'expiry') {
            const d: ExpiryAlert = alert.data;
            const isExpired = d.expiryStatus === 'expired';
            const isDanger = d.expiryStatus === 'danger';
            const icon = isExpired
                ? 'bi-x-octagon-fill'
                : isDanger
                    ? 'bi-exclamation-octagon-fill'
                    : 'bi-clock-history';
            const label = isExpired
                ? 'Expired'
                : isDanger
                    ? 'Expiring Soon'
                    : 'Expiry Warning';
            const tone: AlertTone = isExpired || isDanger ? 'danger' : 'warning';

            return {
                icon,
                label,
                tone,
                title: d.itemName,
                detail: `Batch ${d.batchNumber || '—'} • ${isExpired
                        ? `Expired ${Math.abs(d.daysUntilExpiry)} day(s) ago`
                        : `Expires in ${d.daysUntilExpiry} day(s)`
                    }`,
                qty: `${d.quantity} × ${formatCurrency(d.purchasePrice || d.price)}`,
                value: formatCurrency(d.riskValue)
            };
        }

        if (alert.type === 'shortage') {
            const d: StockShortageAlert = alert.data;
            const isOut = d.severity === 'out_of_stock';
            const isCritical = d.severity === 'critical';
            const icon = isOut
                ? 'bi-cart-x-fill'
                : isCritical
                    ? 'bi-exclamation-triangle-fill'
                    : 'bi-arrow-down-circle-fill';
            const label = isOut
                ? 'Out of Stock'
                : isCritical
                    ? 'Critical Shortage'
                    : 'Low Stock';
            const tone: AlertTone = isOut || isCritical ? 'danger' : 'warning';

            return {
                icon,
                label,
                tone,
                title: d.itemName,
                detail: `Stock ${d.currentStock} / Reorder ${d.reorderLevel} • Need ${d.neededStock}`,
                qty: null,
                value: formatCurrency(d.shortageValue)
            };
        }

        const d: OverstockAlert = alert.data;
        const isCritical = d.severity === 'critical';

        return {
            icon: isCritical ? 'bi-boxes' : 'bi-box',
            label: isCritical ? 'Overstocked' : 'High Stock',
            tone: isCritical ? 'danger' : 'warning',
            title: d.itemName,
            detail: `Stock ${d.currentStock} / Max ${d.maxStock} • Excess ${d.excessStock}`,
            qty: null,
            value: formatCurrency(d.excessValue)
        };
    };

    if (!enabled || !current) return null;

    const meta = getToastMeta(current);

    return (
        <div
            className="sat-container"
            role="region"
            aria-live="polite"
            aria-label="Stock alerts"
        >
            <div
                className={`sat-toast sat-toast--${meta.tone}`}
                onClick={dismissNow}
                role="alert"
                title="Click to dismiss"
            >
                <div className="sat-toast__icon">
                    <i className={`bi ${meta.icon}`}></i>
                </div>

                <div className="sat-toast__body">
                    <div className="sat-toast__label">{meta.label}</div>
                    <div className="sat-toast__title">{meta.title}</div>
                    <div className="sat-toast__detail">{meta.detail}</div>
                    <div className="sat-toast__footer">
                        {meta.qty && (
                            <span className="sat-toast__qty">{meta.qty}</span>
                        )}
                        <span className="sat-toast__value">{meta.value}</span>
                    </div>
                </div>

                <button
                    type="button"
                    className="sat-toast__close"
                    onClick={(e) => {
                        e.stopPropagation();
                        dismissNow();
                    }}
                    aria-label="Dismiss alert"
                >
                    <i className="bi bi-x-lg"></i>
                </button>

                <div
                    className="sat-toast__progress"
                    style={{ animationDuration: `${displayDurationMs}ms` }}
                />
            </div>
        </div>
    );
};

export default StockAlertToasts;