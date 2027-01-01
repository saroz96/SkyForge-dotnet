// ============================================================
// Stock Alert API response shapes (mirrors StockAlertResponseDto)
// ============================================================

export type ExpiryStatus = 'expired' | 'danger' | 'warning' | 'safe';
export type ShortageSeverity = 'out_of_stock' | 'critical' | 'warning';
export type OverstockSeverity = 'critical' | 'warning';
export type AlertTone = 'danger' | 'warning';

export interface StockShortageAlert {
    itemId: string;
    itemName: string;
    categoryName?: string | null;
    unitName?: string | null;
    currentStock: number;
    reorderLevel: number;
    minStock: number;
    neededStock: number;
    price: number;
    purchasePrice: number;
    shortageValue: number;
    severity: ShortageSeverity;
    alertType: 'shortage';
}

export interface OverstockAlert {
    itemId: string;
    itemName: string;
    categoryName?: string | null;
    unitName?: string | null;
    currentStock: number;
    maxStock: number;
    reorderLevel: number;
    excessStock: number;
    price: number;
    purchasePrice: number;
    excessValue: number;
    severity: OverstockSeverity;
    alertType: 'overstock';
}

export interface ExpiryAlert {
    stockEntryId: string;
    itemId: string;
    itemName: string;
    batchNumber: string;
    expiryDate: string;
    daysUntilExpiry: number;
    expiryStatus: ExpiryStatus;
    quantity: number;
    price: number;
    purchasePrice: number;
    riskValue: number;
    storeName?: string | null;
    rackName?: string | null;
    storeId?: string | null;
    rackId?: string | null;
    severity: ExpiryStatus;
}

export interface StockAlertResponse {
    success: boolean;
    stockShortages: StockShortageAlert[];
    overstocks: OverstockAlert[];
    expiryAlerts: ExpiryAlert[];
}

// ============================================================
// Internal queue item (discriminated union)
// ============================================================

export interface ExpiryQueueItem {
    type: 'expiry';
    key: string;
    data: ExpiryAlert;
    priority: number;
}

export interface ShortageQueueItem {
    type: 'shortage';
    key: string;
    data: StockShortageAlert;
    priority: number;
}

export interface OverstockQueueItem {
    type: 'overstock';
    key: string;
    data: OverstockAlert;
    priority: number;
}

export type AlertQueueItem = ExpiryQueueItem | ShortageQueueItem | OverstockQueueItem;

// ============================================================
// Toast display metadata (what the JSX renders)
// ============================================================

export interface ToastMeta {
    icon: string;
    label: string;
    tone: AlertTone;
    title: string;
    detail: string;
    qty: string | null;
    value: string;
}