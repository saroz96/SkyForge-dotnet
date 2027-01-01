// ============================================================
// API DTOs — mirror backend ExpiryItemDtos.cs
// ============================================================

export type ExpiryStatus = 'expired' | 'danger' | 'warning' | 'safe';

export interface ExpiryItemRow {
    stockEntryId: string;
    itemId: string;
    itemName: string;
    categoryName?: string | null;
    unitName?: string | null;
    batchNumber: string;
    nepaliDate?: string | null;
    date: string;             // ISO string (AD)
    expiryDate: string;       // DateOnly serialized as "yyyy-MM-dd"
    expiryDateAd: string;
    expiryDateBs: string;
    daysUntilExpiry: number;
    expiryStatus: ExpiryStatus;
    quantity: number;
    price: number;
    puPrice: number;
    mrp: number;
    riskValue: number;
    storeId?: string | null;
    storeName?: string | null;
    rackId?: string | null;
    rackName?: string | null;
    userName?: string | null;
    createdAt: string;
}

export interface ExpiryItemTotals {
    totalItems: number;
    totalQuantity: number;
    totalRiskValue: number;
    totalMrpValue: number;
    totalPurchaseValue: number;
}

export interface ExpiryItemSummary {
    expiredCount: number;
    dangerCount: number;
    warningCount: number;
    totalCount: number;
}

export interface CompanyInfo {
    id: string;
    name: string;
    address?: string | null;
    city?: string | null;
    pan?: string | null;
    phone?: string | null;
    dateFormat?: string | null;
    vatEnabled: boolean;
    isVatExempt: boolean;
}

export interface FiscalYearInfo {
    id: string;
    name: string;
    startDate: string;
    endDate: string;
    startDateNepali?: string | null;
    endDateNepali?: string | null;
    isActive: boolean;
}

export interface ExpiryItemsApiData {
    items: ExpiryItemRow[];
    totals: ExpiryItemTotals;
    summary?: ExpiryItemSummary;
    company: CompanyInfo;
    currentFiscalYear?: FiscalYearInfo | null;
    currentCompanyName: string;
    companyDateFormat: string;
    vatEnabled: boolean;
    isVatExempt: boolean;
    isAdminOrSupervisor: boolean;
}

export interface ExpiryItemsApiResponse {
    success: boolean;
    data: ExpiryItemsApiData;
    error?: string;
}

export interface EntryDataApiResponse {
    success: boolean;
    data: {
        company: CompanyInfo & { dateFormat: string };
        currentFiscalYear?: FiscalYearInfo | null;
        isAdminOrSupervisor: boolean;
    };
    error?: string;
}

// ============================================================
// Component-level state types
// ============================================================

export interface DateRange {
    fromDate: string;
    toDate: string;
    fromDateAd: string;
    toDateAd: string;
}

export interface CompanyInfoState {
    company: CompanyInfo | null;
    currentFiscalYear: FiscalYearInfo | null;
    currentCompanyName: string;
    companyDateFormat: string;
    vatEnabled: boolean;
    isVatExempt: boolean;
    isAdminOrSupervisor: boolean;
}

export interface ColumnWidths {
    batch: number;
    itemName: number;
    category: number;
    unit: number;
    quantity: number;
    puPrice: number;
    mrp: number;
    riskValue: number;
    expiryBs: number;
    expiryAd: number;
    daysLeft: number;
    status: number;
    store: number;
    rack: number;
}

export interface NotificationState {
    show: boolean;
    message: string;
    type: 'success' | 'warning' | 'error' | 'info';
    duration?: number;
}

// ============================================================
// react-window row data
// ============================================================

export interface ExpiryRowData {
    items: ExpiryItemRow[];
    selectedRowIndex: number;
    formatCurrency: (n: number | string) => string;
    handleRowClick: (index: number) => void;
}