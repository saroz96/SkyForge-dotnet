// // ExpiryItemsList.tsx
// import React, { useState, useEffect, useRef, useCallback } from 'react';
// import Header from '../Header';
// import { usePageNotRefreshContext } from '../PageNotRefreshContext';
// import Loader from '../../Loader';
// import ProductModal from '../dashboard/modals/ProductModal';
// import { FixedSizeList as List, ListChildComponentProps } from 'react-window';
// import AutoSizer from 'react-virtualized-auto-sizer';
// import * as XLSX from 'xlsx';
// import NotificationToast from '../../NotificationToast';
// import {
//     FiFileText, FiPrinter, FiDownload, FiSearch,
//     FiRefreshCw, FiCalendar
// } from 'react-icons/fi';
// import './ExpiryItemsList.css';
// import api from '../../services/api';
// import type {
//     ColumnWidths,
//     CompanyInfoState,
//     ExpiryItemRow,
//     ExpiryItemTotals,
//     ExpiryItemsApiResponse,
//     ExpiryRowData,
//     EntryDataApiResponse,
//     NotificationState
// } from './ExpiryItemsList.types';

// // ============================================================
// // Component
// // ============================================================

// const ExpiryItemsList: React.FC = () => {
//     const [exporting, setExporting] = useState<boolean>(false);

//     const [notification, setNotification] = useState<NotificationState>({
//         show: false, message: '', type: 'success', duration: 3000
//     });

//     const { draftSave, setDraftSave } = usePageNotRefreshContext() as {
//         draftSave: any;
//         setDraftSave: (data: any) => void;
//     };
//     const [showProductModal, setShowProductModal] = useState<boolean>(false);

//     // ---- State ----
//     const [items, setItems] = useState<ExpiryItemRow[]>(
//         () => draftSave?.expiryItemsData?.items || []
//     );

//     const [companyInfo, setCompanyInfo] = useState<CompanyInfoState>(() => {
//         if (draftSave?.expiryItemsData) {
//             const d = draftSave.expiryItemsData;
//             return {
//                 company: d.company ?? null,
//                 currentFiscalYear: d.currentFiscalYear ?? null,
//                 currentCompanyName: d.currentCompanyName || '',
//                 companyDateFormat: d.companyDateFormat || 'english',
//                 vatEnabled: d.vatEnabled !== undefined ? d.vatEnabled : true,
//                 isVatExempt: d.isVatExempt || false,
//                 isAdminOrSupervisor: d.isAdminOrSupervisor || false
//             };
//         }
//         return {
//             company: null, currentFiscalYear: null,
//             currentCompanyName: '', companyDateFormat: 'english',
//             vatEnabled: true, isVatExempt: false, isAdminOrSupervisor: false
//         };
//     });

//     const [searchQuery, setSearchQuery] = useState<string>(
//         () => draftSave?.expiryItemsSearch?.searchQuery || ''
//     );
//     const [statusFilter, setStatusFilter] = useState<string>(
//         () => draftSave?.expiryItemsSearch?.statusFilter || ''
//     );
//     const [selectedRowIndex, setSelectedRowIndex] = useState<number>(() => {
//         const saved = draftSave?.expiryItemsSearch?.selectedRowIndex;
//         return typeof saved === 'number' && saved >= 0 ? saved : -1;
//     });

//     // ---- Column widths ----
//     const [columnWidths, setColumnWidths] = useState<ColumnWidths>({
//         batch: 110,
//         itemName: 180,
//         category: 110,
//         unit: 70,
//         quantity: 70,
//         puPrice: 80,
//         mrp: 80,
//         riskValue: 100,
//         expiryBs: 90,
//         expiryAd: 90,
//         daysLeft: 70,
//         status: 90,
//         store: 100,
//         rack: 90
//     });

//     const [isResizing, setIsResizing] = useState<boolean>(false);
//     const [resizingColumn, setResizingColumn] = useState<keyof ColumnWidths | null>(null);
//     const [startX, setStartX] = useState<number>(0);
//     const [startWidth, setStartWidth] = useState<number>(0);

//     const [loading, setLoading] = useState<boolean>(false);
//     const [error, setError] = useState<string | null>(null);
//     const [shouldFetch, setShouldFetch] = useState<boolean>(false);
//     const [totals, setTotals] = useState<ExpiryItemTotals>({
//         totalItems: 0, totalQuantity: 0, totalRiskValue: 0, totalMrpValue: 0, totalPurchaseValue: 0
//     });
//     const [filteredItems, setFilteredItems] = useState<ExpiryItemRow[]>([]);

//     const searchInputRef = useRef<HTMLInputElement>(null);
//     const generateReportRef = useRef<HTMLButtonElement>(null);
//     const tableBodyRef = useRef<HTMLDivElement>(null);
//     const listRef = useRef<List>(null);

//     // ---- Load company / fiscal year once ----
//     useEffect(() => {
//         const fetchInitialData = async () => {
//             try {
//                 const response = await api.get<EntryDataApiResponse>('/api/retailer/expiry-items/entry-data');
//                 if (response.data.success) {
//                     const rd = response.data.data;
//                     setCompanyInfo({
//                         company: rd.company,
//                         currentFiscalYear: rd.currentFiscalYear,
//                         currentCompanyName: rd.company.name,
//                         companyDateFormat: rd.company.dateFormat,
//                         vatEnabled: rd.company.vatEnabled,
//                         isVatExempt: rd.company.isVatExempt || false,
//                         isAdminOrSupervisor: rd.isAdminOrSupervisor || false
//                     });
//                 }
//             } catch (err) {
//                 console.error('Entry-data fetch:', err);
//                 setNotification({ show: true, message: 'Error loading company data', type: 'error' });
//             }
//         };
//         fetchInitialData();
//         // eslint-disable-next-line react-hooks/exhaustive-deps
//     }, []);

//     // ---- Draft save ----
//     useEffect(() => {
//         setDraftSave({
//             ...draftSave,
//             expiryItemsData: {
//                 ...companyInfo,
//                 items
//             },
//             expiryItemsSearch: {
//                 searchQuery, statusFilter, selectedRowIndex
//             }
//         });
//         // eslint-disable-next-line react-hooks/exhaustive-deps
//     }, [items, searchQuery, statusFilter, selectedRowIndex, companyInfo]);

//     // ---- Column widths persist ----
//     useEffect(() => {
//         const saved = localStorage.getItem('expiryItemsColumnWidths');
//         if (saved) {
//             try { setColumnWidths(JSON.parse(saved)); } catch (e) { console.error(e); }
//         }
//     }, []);
//     useEffect(() => {
//         localStorage.setItem('expiryItemsColumnWidths', JSON.stringify(columnWidths));
//     }, [columnWidths]);

//     // ---- Fetch data ----
//     useEffect(() => {
//         const ac = new AbortController();
//         const fetchData = async () => {
//             if (!shouldFetch) return;
//             try {
//                 setLoading(true);
//                 const params = new URLSearchParams();
//                 if (statusFilter && statusFilter !== '') params.append('expiryStatus', statusFilter);
//                 params.append('limit', '500');

//                 const response = await api.get<ExpiryItemsApiResponse>(
//                     `/api/retailer/expiry-items?${params.toString()}`,
//                     { signal: ac.signal }
//                 );

//                 if (response.data.success) {
//                     const d = response.data.data;
//                     setItems(d.items || []);
//                     setTotals(d.totals || {
//                         totalItems: 0, totalQuantity: 0, totalRiskValue: 0, totalMrpValue: 0, totalPurchaseValue: 0
//                     });
//                     setError(null);
//                 } else {
//                     setError(response.data.error || 'Failed to fetch expiry items');
//                 }
//                 setSelectedRowIndex(-1);
//             } catch (err: any) {
//                 if (err.name !== 'AbortError') {
//                     console.error('Fetch:', err);
//                     setError(err.response?.data?.error || 'Failed to fetch expiry items');
//                 }
//             } finally {
//                 setLoading(false);
//                 setShouldFetch(false);
//             }
//         };
//         fetchData();
//         return () => ac.abort();
//     }, [shouldFetch, statusFilter]);

//     // ---- Filter ----
//     useEffect(() => {
//         const arr = Array.isArray(items) ? items : [];
//         const filtered = arr.filter(it => {
//             const matchesSearch =
//                 (it.itemName?.toLowerCase() || '').includes(searchQuery.toLowerCase()) ||
//                 (it.batchNumber?.toLowerCase() || '').includes(searchQuery.toLowerCase());
//             const matchesStatus =
//                 statusFilter === '' || (it.expiryStatus?.toLowerCase() || '') === statusFilter.toLowerCase();
//             return matchesSearch && matchesStatus;
//         });
//         setFilteredItems(filtered);
//         setSelectedRowIndex(-1);
//     }, [items, searchQuery, statusFilter]);

//     // ---- F9 keydown ----
//     useEffect(() => {
//         const h = (e: KeyboardEvent) => {
//             if (e.key === 'F9') { e.preventDefault(); setShowProductModal(p => !p); }
//         };
//         window.addEventListener('keydown', h);
//         return () => window.removeEventListener('keydown', h);
//     }, []);

//     // ---- Arrow-key navigation ----
//     useEffect(() => {
//         const h = (e: KeyboardEvent) => {
//             if (filteredItems.length === 0) return;
//             const tag = (document.activeElement as HTMLElement)?.tagName;
//             if (tag === 'INPUT' || tag === 'SELECT' || tag === 'TEXTAREA') return;
//             if (e.key !== 'ArrowUp' && e.key !== 'ArrowDown') return;
//             e.preventDefault();
//             setSelectedRowIndex(prev => {
//                 let next: number;
//                 if (e.key === 'ArrowDown') next = prev < 0 ? 0 : Math.min(filteredItems.length - 1, prev + 1);
//                 else next = prev <= 0 ? 0 : prev - 1;
//                 if (next >= 0 && listRef.current) {
//                     listRef.current.scrollToItem(next, 'smart');
//                 }
//                 return next;
//             });
//         };
//         window.addEventListener('keydown', h);
//         return () => window.removeEventListener('keydown', h);
//     }, [filteredItems]);

//     // ---- Helpers ----
//     const formatCurrency = useCallback((num: number | string): string => {
//         const number = typeof num === 'string'
//             ? parseFloat(num.replace(/,/g, ''))
//             : Number(num) || 0;
//         return number.toLocaleString('en-IN', {
//             minimumFractionDigits: 2,
//             maximumFractionDigits: 2
//         });
//     }, []);

//     const formatCurrencyForExport = (num: number | string): string => {
//         const number = typeof num === 'string'
//             ? parseFloat(num.replace(/,/g, ''))
//             : Number(num) || 0;
//         return number.toFixed(2);
//     };

//     const handleGenerateReport = () => {
//         setShouldFetch(true);
//     };

//     const resetColumnWidths = () => {
//         setColumnWidths({
//             batch: 110, itemName: 180, category: 110, unit: 70,
//             quantity: 70, puPrice: 80, mrp: 80, riskValue: 100,
//             expiryBs: 90, expiryAd: 90, daysLeft: 70, status: 90,
//             store: 100, rack: 90
//         });
//         setNotification({ show: true, message: 'Column widths reset', type: 'success', duration: 2000 });
//     };

//     const handleRowClick = useCallback((index: number) => {
//         setSelectedRowIndex(index);
//     }, []);

//     // ---- Print ----
//     const handlePrint = (filtered: boolean = false) => {
//         const rowsToPrint = filtered ? filteredItems : items;
//         if (rowsToPrint.length === 0) {
//             setNotification({ show: true, message: 'No expiry items to print', type: 'warning' });
//             return;
//         }

//         const printWindow = window.open('', '_blank');
//         if (!printWindow) {
//             setNotification({ show: true, message: 'Popup blocked. Please allow popups for this site.', type: 'error' });
//             return;
//         }

//         const tableContent = generatePrintContent(rowsToPrint);
//         printWindow.document.write(`
//             <html>
//                 <head>
//                     <title>Expiry Items Register</title>
//                     <meta charset="UTF-8" />
//                     <style>
//                         @page { margin: 5mm; size: A4 landscape; }
//                         body { font-family: 'Segoe UI', Arial, sans-serif; font-size: 10px; margin: 0; padding: 5mm; background: #fff; color: #000; }
//                         table { width: 100%; border-collapse: collapse; font-size: 10px; }
//                         th, td { border: 1px solid #333; padding: 4px 6px; text-align: left; white-space: nowrap; }
//                         th { background-color: #e8e8e8 !important; -webkit-print-color-adjust: exact; print-color-adjust: exact; font-size: 11px; font-weight: 700; }
//                         .text-end { text-align: right; }
//                         .nowrap { white-space: nowrap; }
//                         .report-title { text-align: center; text-decoration: underline; font-size: 14px; font-weight: 700; margin: 6px 0; }
//                         .grand-total-row td { font-weight: 700; border-top: 3px double #000; background-color: #f5f5f5 !important; -webkit-print-color-adjust: exact; print-color-adjust: exact; }
//                         .company-name { font-size: 18px; font-weight: 700; margin: 0; padding: 0; letter-spacing: 1px; }
//                         .company-details { font-size: 10px; margin: 4px 0; line-height: 1.4; }
//                         .footer { margin-top: 15px; font-size: 9px; text-align: center; border-top: 1px solid #ccc; padding-top: 8px; color: #666; }
//                         .badge-expired { color: #b91c1c; font-weight: 700; }
//                         .badge-danger { color: #b45309; font-weight: 700; }
//                         .badge-warning { color: #ca8a04; font-weight: 700; }
//                     </style>
//                 </head>
//                 <body>
//                     ${tableContent}
//                     <script>
//                         window.onload = function() {
//                             setTimeout(function() {
//                                 window.print();
//                                 setTimeout(function() { window.close(); }, 500);
//                             }, 300);
//                         };
//                     <\/script>
//                 </body>
//             </html>
//         `);
//         printWindow.document.close();
//     };

//     const generatePrintContent = (rowsToPrint: ExpiryItemRow[]): string => {
//         let tableContent = `
//             <div style="text-align:center; margin-bottom:10px;">
//                 <div class="company-name">${companyInfo.currentCompanyName || 'Company Name'}</div>
//                 <div class="company-details">
//                     ${companyInfo.company?.address || ''}${companyInfo.company?.city ? ', ' + companyInfo.company.city : ''}<br>
//                     PAN: ${companyInfo.company?.pan || ''} | Phone: ${companyInfo.company?.phone || ''}
//                 </div>
//                 <hr style="margin:6px 0; border: 1px solid #ccc;">
//                 <div class="report-title">Expiry Items Register</div>
//                 <div>
//                     <strong>Total:</strong> ${rowsToPrint.length}
//                     ${statusFilter ? ` &nbsp;|&nbsp; <strong>Status:</strong> ${statusFilter}` : ''}
//                 </div>
//             </div>
//             <table cellspacing="0">
//                 <thead>
//                     <tr>
//                         <th class="nowrap">Batch</th>
//                         <th class="nowrap">Item</th>
//                         <th class="nowrap">Category</th>
//                         <th class="nowrap">Unit</th>
//                         <th class="nowrap text-end">Qty</th>
//                         <th class="nowrap text-end">PU Price</th>
//                         <th class="nowrap text-end">MRP</th>
//                         <th class="nowrap text-end">Risk Value</th>
//                         <th class="nowrap">Expiry (BS)</th>
//                         <th class="nowrap">Expiry (AD)</th>
//                         <th class="nowrap text-end">Days</th>
//                         <th class="nowrap">Status</th>
//                     </tr>
//                 </thead>
//                 <tbody>
//         `;

//         let printTotals = { quantity: 0, riskValue: 0 };

//         rowsToPrint.forEach(it => {
//             const statusClass = it.expiryStatus === 'expired' ? 'badge-expired'
//                 : it.expiryStatus === 'danger' ? 'badge-danger' : 'badge-warning';
//             tableContent += `
//                 <tr>
//                     <td class="nowrap">${it.batchNumber || ''}</td>
//                     <td style="white-space: normal; word-wrap: break-word; max-width: 160px;">${it.itemName || ''}</td>
//                     <td class="nowrap">${it.categoryName || ''}</td>
//                     <td class="nowrap">${it.unitName || ''}</td>
//                     <td class="text-end">${(it.quantity || 0).toFixed(2)}</td>
//                     <td class="text-end">${(it.puPrice || 0).toFixed(2)}</td>
//                     <td class="text-end">${(it.mrp || 0).toFixed(2)}</td>
//                     <td class="text-end">${(it.riskValue || 0).toFixed(2)}</td>
//                     <td class="nowrap">${it.expiryDateBs || ''}</td>
//                     <td class="nowrap">${it.expiryDateAd || ''}</td>
//                     <td class="text-end">${it.daysUntilExpiry}</td>
//                     <td class="nowrap ${statusClass}">${it.expiryStatus}</td>
//                 </tr>
//             `;
//             printTotals.quantity += it.quantity || 0;
//             printTotals.riskValue += it.riskValue || 0;
//         });

//         tableContent += `
//                 <tr class="grand-total-row">
//                     <td colspan="4" class="text-end">GRAND TOTALS</td>
//                     <td class="text-end">${printTotals.quantity.toFixed(2)}</td>
//                     <td></td>
//                     <td></td>
//                     <td class="text-end">${printTotals.riskValue.toFixed(2)}</td>
//                     <td colspan="6"></td>
//                 </tr>
//                 </tbody>
//             </table>
//             <div class="footer">
//                 Generated on: ${new Date().toLocaleString()} | Powered by Ams Software
//             </div>
//         `;
//         return tableContent;
//     };

//     // ---- Excel export ----
//     const handleExportExcel = async () => {
//         if (!filteredItems || filteredItems.length === 0) {
//             setNotification({ show: true, message: 'No data available to export.', type: 'warning' });
//             return;
//         }

//         setExporting(true);
//         try {
//             const currentDate = new Date().toISOString().split('T')[0];
//             const excelData: any[][] = [];

//             excelData.push(['Expiry Items Register']);
//             excelData.push(['Company:', companyInfo.currentCompanyName || 'N/A']);
//             excelData.push(['Address:', companyInfo.company?.address || '', companyInfo.company?.city ? ', ' + companyInfo.company.city : '']);
//             excelData.push(['PAN:', companyInfo.company?.pan || '']);
//             excelData.push(['Total:', filteredItems.length]);
//             if (searchQuery) excelData.push(['Search:', searchQuery]);
//             if (statusFilter) excelData.push(['Status:', statusFilter]);
//             excelData.push(['Export Date:', new Date().toLocaleString()]);
//             excelData.push([]);

//             excelData.push([
//                 'S.No', 'Batch', 'Item', 'Category', 'Unit',
//                 'Qty', 'PU Price', 'MRP', 'Risk Value',
//                 'Expiry (BS)', 'Expiry (AD)', 'Days', 'Status'
//             ]);

//             let totalQty = 0, totalRisk = 0;

//             filteredItems.forEach((it, index) => {
//                 excelData.push([
//                     index + 1,
//                     it.batchNumber || '',
//                     it.itemName || '',
//                     it.categoryName || '',
//                     it.unitName || '',
//                     formatCurrencyForExport(it.quantity),
//                     formatCurrencyForExport(it.puPrice),
//                     formatCurrencyForExport(it.mrp),
//                     formatCurrencyForExport(it.riskValue),
//                     it.expiryDateBs || '',
//                     it.expiryDateAd || '',
//                     it.daysUntilExpiry,
//                     it.expiryStatus,
//                     // it.storeName || '',
//                     // it.rackName || ''
//                 ]);
//                 totalQty += it.quantity || 0;
//                 totalRisk += it.riskValue || 0;
//             });

//             excelData.push([]);
//             excelData.push([
//                 '', '', '', 'TOTALS', '',
//                 formatCurrencyForExport(totalQty),
//                 '', '', formatCurrencyForExport(totalRisk),
//                 '', '', '', '', '', ''
//             ]);

//             const ws = XLSX.utils.aoa_to_sheet(excelData);
//             ws['!cols'] = [
//                 { wch: 6 }, { wch: 14 }, { wch: 28 }, { wch: 16 }, { wch: 10 },
//                 { wch: 10 }, { wch: 12 }, { wch: 10 }, { wch: 14 },
//                 { wch: 14 }, { wch: 14 }, { wch: 8 }, { wch: 12 }, { wch: 16 }, { wch: 14 }
//             ];
//             const wb = XLSX.utils.book_new();
//             XLSX.utils.book_append_sheet(wb, ws, 'Expiry Items');
//             const fileName = `Expiry_Items_${currentDate}.xlsx`;
//             XLSX.writeFile(wb, fileName);

//             setNotification({ show: true, message: 'Excel file exported successfully!', type: 'success' });
//         } catch (err: any) {
//             console.error('Export:', err);
//             setNotification({ show: true, message: 'Failed to export Excel file: ' + err.message, type: 'error' });
//         } finally {
//             setExporting(false);
//         }
//     };

//     // ---- Resize handle ----
//     const ResizeHandle = React.memo(({
//         onResizeStart, left, columnName
//     }: {
//         onResizeStart: (e: React.MouseEvent, col: keyof ColumnWidths) => void;
//         left: number;
//         columnName: keyof ColumnWidths;
//     }) => (
//         <div
//             className="ei-resize-handle"
//             style={{
//                 position: 'absolute', top: 0, left: `${left}px`,
//                 width: '5px', height: '100%', cursor: 'col-resize',
//                 backgroundColor: 'transparent', zIndex: 10, userSelect: 'none'
//             }}
//             onMouseDown={(e) => { e.preventDefault(); onResizeStart(e, columnName); }}
//         />
//     ));
//     ResizeHandle.displayName = 'ResizeHandle';

//     // ---- Header ----
//     const TableHeader = React.memo(() => {
//         const totalWidth = columnWidths.batch + columnWidths.itemName + columnWidths.category +
//             columnWidths.unit + columnWidths.quantity + columnWidths.puPrice + columnWidths.mrp +
//             columnWidths.riskValue + columnWidths.expiryBs + columnWidths.expiryAd +
//             columnWidths.daysLeft + columnWidths.status + columnWidths.store + columnWidths.rack;

//         const handleResizeStart = (e: React.MouseEvent, columnName: keyof ColumnWidths) => {
//             setIsResizing(true);
//             setResizingColumn(columnName);
//             setStartX(e.clientX);
//             setStartWidth(columnWidths[columnName]);
//             e.preventDefault();
//         };

//         return (
//             <div
//                 className="ei-header"
//                 style={{ minWidth: `${totalWidth}px`, zIndex: 2, height: '28px' }}
//                 onMouseMove={(e) => {
//                     if (isResizing && resizingColumn) {
//                         const diff = e.clientX - startX;
//                         const newWidth = Math.max(50, startWidth + diff);
//                         setColumnWidths(prev => ({ ...prev, [resizingColumn]: newWidth }));
//                     }
//                 }}
//                 onMouseUp={() => { if (isResizing) { setIsResizing(false); setResizingColumn(null); } }}
//                 onMouseLeave={() => { if (isResizing) { setIsResizing(false); setResizingColumn(null); } }}
//             >
//                 <div className="ei-header-cell" style={{ width: `${columnWidths.batch}px`, flexShrink: 0 }}>
//                     <strong>Batch</strong>
//                     <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.batch - 2} columnName="batch" />
//                 </div>
//                 <div className="ei-header-cell" style={{ width: `${columnWidths.itemName}px`, flexShrink: 0 }}>
//                     <strong>Item</strong>
//                     <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.itemName - 2} columnName="itemName" />
//                 </div>
//                 <div className="ei-header-cell" style={{ width: `${columnWidths.category}px`, flexShrink: 0 }}>
//                     <strong>Category</strong>
//                     <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.category - 2} columnName="category" />
//                 </div>
//                 <div className="ei-header-cell" style={{ width: `${columnWidths.unit}px`, flexShrink: 0 }}>
//                     <strong>Unit</strong>
//                     <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.unit - 2} columnName="unit" />
//                 </div>
//                 <div className="ei-header-cell ei-cell--end" style={{ width: `${columnWidths.quantity}px`, flexShrink: 0 }}>
//                     <strong>Qty</strong>
//                     <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.quantity - 2} columnName="quantity" />
//                 </div>
//                 <div className="ei-header-cell ei-cell--end" style={{ width: `${columnWidths.puPrice}px`, flexShrink: 0 }}>
//                     <strong>PU Price</strong>
//                     <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.puPrice - 2} columnName="puPrice" />
//                 </div>
//                 <div className="ei-header-cell ei-cell--end" style={{ width: `${columnWidths.mrp}px`, flexShrink: 0 }}>
//                     <strong>MRP</strong>
//                     <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.mrp - 2} columnName="mrp" />
//                 </div>
//                 <div className="ei-header-cell ei-cell--end" style={{ width: `${columnWidths.riskValue}px`, flexShrink: 0 }}>
//                     <strong>Risk Value</strong>
//                     <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.riskValue - 2} columnName="riskValue" />
//                 </div>
//                 <div className="ei-header-cell ei-cell--center" style={{ width: `${columnWidths.expiryBs}px`, flexShrink: 0 }}>
//                     <strong>Expiry (BS)</strong>
//                     <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.expiryBs - 2} columnName="expiryBs" />
//                 </div>
//                 <div className="ei-header-cell ei-cell--center" style={{ width: `${columnWidths.expiryAd}px`, flexShrink: 0 }}>
//                     <strong>Expiry (AD)</strong>
//                     <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.expiryAd - 2} columnName="expiryAd" />
//                 </div>
//                 <div className="ei-header-cell ei-cell--end" style={{ width: `${columnWidths.daysLeft}px`, flexShrink: 0 }}>
//                     <strong>Days</strong>
//                     <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.daysLeft - 2} columnName="daysLeft" />
//                 </div>
//                 <div className="ei-header-cell ei-cell--center" style={{ width: `${columnWidths.status}px`, flexShrink: 0 }}>
//                     <strong>Status</strong>
//                     <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.status - 2} columnName="status" />
//                 </div>
//                 {/* <div className="ei-header-cell" style={{ width: `${columnWidths.store}px`, flexShrink: 0 }}>
//                     <strong>Store</strong>
//                     <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.store - 2} columnName="store" />
//                 </div>
//                 <div className="ei-header-cell" style={{ width: `${columnWidths.rack}px`, flexShrink: 0 }}>
//                     <strong>Rack</strong>
//                     <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.rack - 2} columnName="rack" />
//                 </div> */}
//                 {isResizing && (
//                     <div style={{ position: 'fixed', top: 0, left: 0, right: 0, bottom: 0, zIndex: 1000, cursor: 'col-resize' }} />
//                 )}
//             </div>
//         );
//     });
//     TableHeader.displayName = 'TableHeader';

//     // ---- Row ----
//     // const TableRow = React.memo(({ index, style, data }: ListChildComponentProps<ExpiryRowData>) => {
//     //     const it = data.items[index];
//     //     if (!it) return null;
//     //     const isSelected = data.selectedRowIndex === index;
//     //     const backgroundColor = isSelected ? '#2563eb' : (index % 2 === 0 ? '#f8fafc' : '#ffffff');
//     //     const textColor = isSelected ? '#ffffff' : 'inherit';

//     //     const statusColor = it.expiryStatus === 'expired' ? '#b91c1c'
//     //         : it.expiryStatus === 'danger' ? '#b45309'
//     //             : '#ca8a04';

//     //     return (
//     //         <div
//     //             style={{
//     //                 ...style,
//     //                 display: 'flex',
//     //                 alignItems: 'center',
//     //                 height: '28px',
//     //                 minHeight: '28px',
//     //                 padding: '0',
//     //                 borderBottom: '1px solid #e2e8f0',
//     //                 cursor: 'pointer',
//     //                 backgroundColor,
//     //                 color: textColor,
//     //                 transition: 'background-color 0.1s ease'
//     //             }}
//     //             className={isSelected ? 'ei-row ei-row--selected' : 'ei-row'}
//     //             onClick={() => data.handleRowClick(index)}
//     //         >
//     //             <div className="ei-cell" style={{ width: `${columnWidths.batch}px`, flexShrink: 0, height: '100%', overflow: 'hidden' }}>
//     //                 <span style={{ whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>{it.batchNumber || ''}</span>
//     //             </div>
//     //             <div className="ei-cell" style={{ width: `${columnWidths.itemName}px`, flexShrink: 0, height: '100%', overflow: 'hidden' }} title={it.itemName}>
//     //                 <span style={{ whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>{it.itemName}</span>
//     //             </div>
//     //             <div className="ei-cell" style={{ width: `${columnWidths.category}px`, flexShrink: 0, height: '100%', overflow: 'hidden' }}>
//     //                 <span>{it.categoryName || ''}</span>
//     //             </div>
//     //             <div className="ei-cell" style={{ width: `${columnWidths.unit}px`, flexShrink: 0, height: '100%' }}>
//     //                 <span>{it.unitName || ''}</span>
//     //             </div>
//     //             <div className="ei-cell ei-cell--end" style={{ width: `${columnWidths.quantity}px`, flexShrink: 0, height: '100%' }}>
//     //                 <span>{data.formatCurrency(it.quantity)}</span>
//     //             </div>
//     //             <div className="ei-cell ei-cell--end" style={{ width: `${columnWidths.puPrice}px`, flexShrink: 0, height: '100%' }}>
//     //                 <span>{data.formatCurrency(it.puPrice)}</span>
//     //             </div>
//     //             <div className="ei-cell ei-cell--end" style={{ width: `${columnWidths.mrp}px`, flexShrink: 0, height: '100%' }}>
//     //                 <span>{data.formatCurrency(it.mrp)}</span>
//     //             </div>
//     //             <div className="ei-cell ei-cell--end" style={{ width: `${columnWidths.riskValue}px`, flexShrink: 0, height: '100%' }}>
//     //                 <span>{data.formatCurrency(it.riskValue)}</span>
//     //             </div>
//     //             <div className="ei-cell ei-cell--center" style={{ width: `${columnWidths.expiryBs}px`, flexShrink: 0, height: '100%' }}>
//     //                 <span>{it.expiryDateBs || ''}</span>
//     //             </div>
//     //             <div className="ei-cell ei-cell--center" style={{ width: `${columnWidths.expiryAd}px`, flexShrink: 0, height: '100%' }}>
//     //                 <span>{it.expiryDateAd || ''}</span>
//     //             </div>
//     //             <div className="ei-cell ei-cell--end" style={{ width: `${columnWidths.daysLeft}px`, flexShrink: 0, height: '100%' }}>
//     //                 <span style={{ color: isSelected ? '#ffffff' : statusColor, fontWeight: 600 }}>
//     //                     {it.daysUntilExpiry}
//     //                 </span>
//     //             </div>
//     //             <div className="ei-cell ei-cell--center" style={{ width: `${columnWidths.status}px`, flexShrink: 0, height: '100%' }}>
//     //                 <span style={{
//     //                     color: isSelected ? '#ffffff' : statusColor,
//     //                     fontWeight: 700,
//     //                     textTransform: 'uppercase',
//     //                     fontSize: '0.7rem'
//     //                 }}>
//     //                     {it.expiryStatus}
//     //                 </span>
//     //             </div>
//     //             {/* <div className="ei-cell" style={{ width: `${columnWidths.store}px`, flexShrink: 0, height: '100%', overflow: 'hidden' }}>
//     //                 <span style={{ whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>{it.storeName || ''}</span>
//     //             </div>
//     //             <div className="ei-cell" style={{ width: `${columnWidths.rack}px`, flexShrink: 0, height: '100%', overflow: 'hidden' }}>
//     //                 <span style={{ whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>{it.rackName || ''}</span>
//     //             </div> */}
//     //         </div>
//     //     );
//     // });

//         // ---- Row ----
//     // const TableRow = React.memo(({ index, style, data }: ListChildComponentProps<ExpiryRowData>) => {
//     //     const it = data.items[index];
//     //     if (!it) return null;
//     //     const isSelected = data.selectedRowIndex === index;

//     //     // Row background tint by expiry status (matches ProductModal colors)
//     //     const statusRowBg =
//     //         it.expiryStatus === 'expired' ? '#ffdddd'
//     //         : it.expiryStatus === 'danger' ? '#ffcccc'
//     //         : it.expiryStatus === 'warning' ? '#fff3cd'
//     //         : (index % 2 === 0 ? '#f8fafc' : '#ffffff');

//     //     // Selected row overrides the tint (matches .product-row.active #518CE8 / #2563eb)
//     //     const backgroundColor = isSelected ? '#2563eb' : statusRowBg;
//     //     const textColor = isSelected ? '#ffffff' : '#0f172a';

//     //     // Pill colors (matches .expiry-status.*)
//     //     const badgeBg =
//     //         it.expiryStatus === 'expired' ? '#dc3545'
//     //         : it.expiryStatus === 'danger' ? '#fd7e14'
//     //         : it.expiryStatus === 'warning' ? '#ffc107'
//     //         : '#28a745';
//     //     const badgeColor =
//     //         it.expiryStatus === 'warning' ? '#212529' : '#ffffff';

//     //     const daysColor =
//     //         it.expiryStatus === 'expired' ? '#b91c1c'
//     //         : it.expiryStatus === 'danger' ? '#b45309'
//     //         : '#ca8a04';

//     //     return (
//     //         <div
//     //             style={{
//     //                 ...style,
//     //                 display: 'flex',
//     //                 alignItems: 'center',
//     //                 height: '28px',
//     //                 minHeight: '28px',
//     //                 padding: '0',
//     //                 borderBottom: '1px solid #e2e8f0',
//     //                 cursor: 'pointer',
//     //                 backgroundColor,
//     //                 color: textColor,
//     //                 transition: 'background-color 0.1s ease'
//     //             }}
//     //             className={isSelected ? 'ei-row ei-row--selected' : `ei-row ei-row--${it.expiryStatus}`}
//     //             onClick={() => data.handleRowClick(index)}
//     //         >
//     //             <div className="ei-cell" style={{ width: `${columnWidths.batch}px`, flexShrink: 0, height: '100%', overflow: 'hidden' }}>
//     //                 <span style={{ whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>{it.batchNumber || ''}</span>
//     //             </div>
//     //             <div className="ei-cell" style={{ width: `${columnWidths.itemName}px`, flexShrink: 0, height: '100%', overflow: 'hidden' }} title={it.itemName}>
//     //                 <span style={{ whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>{it.itemName}</span>
//     //             </div>
//     //             <div className="ei-cell" style={{ width: `${columnWidths.category}px`, flexShrink: 0, height: '100%', overflow: 'hidden' }}>
//     //                 <span>{it.categoryName || ''}</span>
//     //             </div>
//     //             <div className="ei-cell" style={{ width: `${columnWidths.unit}px`, flexShrink: 0, height: '100%' }}>
//     //                 <span>{it.unitName || ''}</span>
//     //             </div>
//     //             <div className="ei-cell ei-cell--end" style={{ width: `${columnWidths.quantity}px`, flexShrink: 0, height: '100%' }}>
//     //                 <span>{data.formatCurrency(it.quantity)}</span>
//     //             </div>
//     //             <div className="ei-cell ei-cell--end" style={{ width: `${columnWidths.puPrice}px`, flexShrink: 0, height: '100%' }}>
//     //                 <span>{data.formatCurrency(it.puPrice)}</span>
//     //             </div>
//     //             <div className="ei-cell ei-cell--end" style={{ width: `${columnWidths.mrp}px`, flexShrink: 0, height: '100%' }}>
//     //                 <span>{data.formatCurrency(it.mrp)}</span>
//     //             </div>
//     //             <div className="ei-cell ei-cell--end" style={{ width: `${columnWidths.riskValue}px`, flexShrink: 0, height: '100%' }}>
//     //                 <span>{data.formatCurrency(it.riskValue)}</span>
//     //             </div>
//     //             <div className="ei-cell ei-cell--center" style={{ width: `${columnWidths.expiryBs}px`, flexShrink: 0, height: '100%' }}>
//     //                 <span>{it.expiryDateBs || ''}</span>
//     //             </div>
//     //             <div className="ei-cell ei-cell--center" style={{ width: `${columnWidths.expiryAd}px`, flexShrink: 0, height: '100%' }}>
//     //                 <span>{it.expiryDateAd || ''}</span>
//     //             </div>
//     //             <div className="ei-cell ei-cell--end" style={{ width: `${columnWidths.daysLeft}px`, flexShrink: 0, height: '100%' }}>
//     //                 <span style={{ color: isSelected ? '#ffffff' : daysColor, fontWeight: 600 }}>
//     //                     {it.daysUntilExpiry}
//     //                 </span>
//     //             </div>
//     //             <div className="ei-cell ei-cell--center" style={{ width: `${columnWidths.status}px`, flexShrink: 0, height: '100%' }}>
//     //                 <span
//     //                     className={`expiry-status ${it.expiryStatus}`}
//     //                     style={{
//     //                         backgroundColor: badgeBg,
//     //                         color: badgeColor,
//     //                         padding: '2px 6px',
//     //                         borderRadius: '3px',
//     //                         fontWeight: 700,
//     //                         fontSize: '0.65rem',
//     //                         textTransform: 'uppercase',
//     //                         lineHeight: '1.2'
//     //                     }}
//     //                 >
//     //                     {it.expiryStatus}
//     //                 </span>
//     //             </div>
//     //         </div>
//     //     );
//     // });
//     // TableRow.displayName = 'TableRow';

//         // ---- Row ----
//     const TableRow = React.memo(({ index, style, data }: ListChildComponentProps<ExpiryRowData>) => {
//         const it = data.items[index];
//         if (!it) return null;

//         const isSelected = data.selectedRowIndex === index;

//         // Exact palette matching the legend:
//         // expired  -> #dc3545 (red)
//         // danger   -> #fd7e14 (orange, <=30d)
//         // warning  -> #ffc107 (yellow, <=90d)
//         // safe/ok  -> #28a745 (green)
//         const statusKey = (it.expiryStatus || '').toLowerCase();

//         // Row background tint (matches .expired / .danger / .warning from ProductModal)
//         const rowBg =
//             statusKey === 'expired' ? '#ffdddd'
//             : statusKey === 'danger' ? '#ffcccc'
//             : statusKey === 'warning' ? '#fff3cd'
//             : (index % 2 === 0 ? '#f8fafc' : '#ffffff');

//         const backgroundColor = isSelected ? '#2563eb' : rowBg;
//         const textColor = isSelected ? '#ffffff' : '#0f172a';

//         // Pill background + text color — exact legend colors
//         const badgeBg =
//             statusKey === 'expired' ? '#dc3545'
//             : statusKey === 'danger' ? '#fd7e14'
//             : statusKey === 'warning' ? '#ffc107'
//             : '#28a745';

//         const badgeColor = statusKey === 'warning' ? '#212529' : '#ffffff';

//         // Days text color matches the pill
//         const daysColor = badgeBg;

//         return (
//             <div
//                 style={{
//                     ...style,
//                     display: 'flex',
//                     alignItems: 'center',
//                     height: '28px',
//                     minHeight: '28px',
//                     padding: '0',
//                     borderBottom: '1px solid #e2e8f0',
//                     cursor: 'pointer',
//                     backgroundColor,
//                     color: textColor,
//                     transition: 'background-color 0.1s ease'
//                 }}
//                 className={
//                     isSelected
//                         ? 'ei-row ei-row--selected'
//                         : `ei-row ei-row--${statusKey}`
//                 }
//                 onClick={() => data.handleRowClick(index)}
//             >
//                 <div className="ei-cell" style={{ width: `${columnWidths.batch}px`, flexShrink: 0, height: '100%', overflow: 'hidden' }}>
//                     <span style={{ whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>{it.batchNumber || ''}</span>
//                 </div>
//                 <div className="ei-cell" style={{ width: `${columnWidths.itemName}px`, flexShrink: 0, height: '100%', overflow: 'hidden' }} title={it.itemName}>
//                     <span style={{ whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>{it.itemName}</span>
//                 </div>
//                 <div className="ei-cell" style={{ width: `${columnWidths.category}px`, flexShrink: 0, height: '100%', overflow: 'hidden' }}>
//                     <span>{it.categoryName || ''}</span>
//                 </div>
//                 <div className="ei-cell" style={{ width: `${columnWidths.unit}px`, flexShrink: 0, height: '100%' }}>
//                     <span>{it.unitName || ''}</span>
//                 </div>
//                 <div className="ei-cell ei-cell--end" style={{ width: `${columnWidths.quantity}px`, flexShrink: 0, height: '100%' }}>
//                     <span>{data.formatCurrency(it.quantity)}</span>
//                 </div>
//                 <div className="ei-cell ei-cell--end" style={{ width: `${columnWidths.puPrice}px`, flexShrink: 0, height: '100%' }}>
//                     <span>{data.formatCurrency(it.puPrice)}</span>
//                 </div>
//                 <div className="ei-cell ei-cell--end" style={{ width: `${columnWidths.mrp}px`, flexShrink: 0, height: '100%' }}>
//                     <span>{data.formatCurrency(it.mrp)}</span>
//                 </div>
//                 <div className="ei-cell ei-cell--end" style={{ width: `${columnWidths.riskValue}px`, flexShrink: 0, height: '100%' }}>
//                     <span>{data.formatCurrency(it.riskValue)}</span>
//                 </div>
//                 <div className="ei-cell ei-cell--center" style={{ width: `${columnWidths.expiryBs}px`, flexShrink: 0, height: '100%' }}>
//                     <span>{it.expiryDateBs || ''}</span>
//                 </div>
//                 <div className="ei-cell ei-cell--center" style={{ width: `${columnWidths.expiryAd}px`, flexShrink: 0, height: '100%' }}>
//                     <span>{it.expiryDateAd || ''}</span>
//                 </div>
//                 <div className="ei-cell ei-cell--end" style={{ width: `${columnWidths.daysLeft}px`, flexShrink: 0, height: '100%' }}>
//                     <span style={{ color: isSelected ? '#ffffff' : daysColor, fontWeight: 700 }}>
//                         {it.daysUntilExpiry}
//                     </span>
//                 </div>
//                 <div className="ei-cell ei-cell--center" style={{ width: `${columnWidths.status}px`, flexShrink: 0, height: '100%' }}>
//                     <span
//                         style={{
//                             backgroundColor: isSelected ? 'rgba(255,255,255,0.25)' : badgeBg,
//                             color: badgeColor,
//                             padding: '2px 8px',
//                             borderRadius: '4px',
//                             fontWeight: 700,
//                             fontSize: '0.65rem',
//                             textTransform: 'uppercase',
//                             lineHeight: '1.2',
//                             display: 'inline-block'
//                         }}
//                     >
//                         {statusKey}
//                     </span>
//                 </div>
//             </div>
//         );
//     });
//     TableRow.displayName = 'TableRow';
    
//     // ---- Early returns ----
//     if (loading && items.length === 0) return <Loader />;

//     if (error && items.length === 0) {
//         return (
//             <div className="ei-page">
//                 <Header />
//                 <div className="ei-shell">
//                     <div className="ei-state">
//                         <h3>Error</h3>
//                         <p>{error}</p>
//                     </div>
//                 </div>
//             </div>
//         );
//     }

//     // ---- Render ----
//     return (
//         <div className="ei-page">
//             <Header />

//             <div className="ei-shell">
//                 {/* Top bar */}
//                 <div className="ei-topbar">
//                     <div className="ei-topbar__left">
//                         <div className="ei-topbar__icon"><FiFileText /></div>
//                         <div><h1>Expiry Items Register</h1></div>
//                     </div>
//                     <div className="ei-topbar__actions">
//                         <button className="ei-btn-icon" onClick={handleExportExcel} disabled={filteredItems.length === 0 || exporting}>
//                             <FiDownload /> {exporting ? '…' : 'Excel'}
//                         </button>
//                         <button className="ei-btn-icon" onClick={() => handlePrint(true)} disabled={items.length === 0}>
//                             <FiPrinter /> Print
//                         </button>
//                         <button className="ei-btn-icon" onClick={resetColumnWidths} title="Reset columns">
//                             <FiRefreshCw /> Reset
//                         </button>
//                     </div>
//                 </div>

//                 {/* Toolbar */}
//                 <div className="ei-toolbar">
//                     <button
//                         type="button"
//                         id="generateReport"
//                         ref={generateReportRef}
//                         className="ei-btn-gen"
//                         onClick={handleGenerateReport}
//                         disabled={loading}
//                     >
//                         {loading ? (
//                             <span className="spinner-border spinner-border-sm" style={{ width: 12, height: 12 }} />
//                         ) : (
//                             <><FiSearch className="me-1" /> Generate</>
//                         )}
//                     </button>

//                     <div className="ei-toolbar-divider" />

//                     <div className="ei-field ei-field--search">
//                         <label>Search</label>
//                         <div className="ei-search-wrap">
//                             <FiSearch className="ei-search-icon" />
//                             <input
//                                 type="text"
//                                 id="searchInput"
//                                 ref={searchInputRef}
//                                 value={searchQuery}
//                                 onChange={(e) => setSearchQuery(e.target.value)}
//                                 disabled={items.length === 0}
//                                 autoComplete="off"
//                             />
//                             {searchQuery && (
//                                 <button className="ei-search-clear" onClick={() => setSearchQuery('')}>×</button>
//                             )}
//                         </div>
//                     </div>

//                     <div className="ei-field ei-field--select">
//                         <label>Status</label>
//                         <select
//                             id="statusFilter"
//                             value={statusFilter}
//                             onChange={(e) => setStatusFilter(e.target.value)}
//                         >
//                             <option value="">All</option>
//                             <option value="expired">Expired</option>
//                             <option value="danger">Danger</option>
//                             <option value="warning">Warning</option>
//                         </select>
//                     </div>
//                 </div>

//                 {error && (
//                     <div className="ei-alert">
//                         <i className="bi bi-exclamation-circle" />{error}
//                         <button type="button" className="btn-close btn-sm ms-auto" onClick={() => setError(null)} />
//                     </div>
//                 )}

//                 {/* Main content */}
//                 <div className="ei-main">
//                     {items.length === 0 && !loading ? (
//                         <div className="ei-state">
//                             <FiCalendar size={32} style={{ opacity: 0.3, marginBottom: '0.5rem' }} />
//                             <h3>Click Generate to load expiry items</h3>
//                             <p>Expired, danger, and warning stock entries will appear here.</p>
//                         </div>
//                     ) : loading ? (
//                         <div className="ei-state">
//                             <div className="spinner-border text-primary" />
//                             <p>Loading data...</p>
//                         </div>
//                     ) : filteredItems.length === 0 ? (
//                         <div className="ei-state">
//                             <FiSearch size={32} style={{ opacity: 0.3, marginBottom: '0.5rem' }} />
//                             <h3>No expiry items found</h3>
//                             <p>{searchQuery ? 'Try a different search term' : 'No expired, danger, or warning stock in inventory'}</p>
//                         </div>
//                     ) : (
//                         <>
//                             <div className="ei-main__bar">
//                                 <span><strong>{filteredItems.length}</strong> items</span>
//                                 <span>Expiry Status Report</span>
//                             </div>
//                             <div className="ei-table-wrap" ref={tableBodyRef}>
//                                 <AutoSizer>
//                                     {({ height, width }) => {
//                                         const totalWidth = columnWidths.batch + columnWidths.itemName + columnWidths.category +
//                                             columnWidths.unit + columnWidths.quantity + columnWidths.puPrice + columnWidths.mrp +
//                                             columnWidths.riskValue + columnWidths.expiryBs + columnWidths.expiryAd +
//                                             columnWidths.daysLeft + columnWidths.status + columnWidths.store + columnWidths.rack;

//                                         return (
//                                             <div style={{ position: 'relative', height, width: Math.max(width, totalWidth) }}>
//                                                 <TableHeader />
//                                                 <List<ExpiryRowData>
//                                                     ref={listRef}
//                                                     height={height - 28}
//                                                     itemCount={filteredItems.length}
//                                                     itemSize={28}
//                                                     width={Math.max(width, totalWidth)}
//                                                     itemData={{
//                                                         items: filteredItems,
//                                                         selectedRowIndex,
//                                                         formatCurrency,
//                                                         handleRowClick
//                                                     }}
//                                                 >
//                                                     {TableRow}
//                                                 </List>
//                                             </div>
//                                         );
//                                     }}
//                                 </AutoSizer>
//                             </div>
//                             <div className="ei-footer">
//                                 <div className="ei-footer-cell" style={{ width: `${columnWidths.batch + columnWidths.itemName + columnWidths.category + columnWidths.unit}px`, flexShrink: 0 }}>
//                                     <strong>Totals:</strong>
//                                 </div>
//                                 <div className="ei-footer-cell ei-cell--end" style={{ width: `${columnWidths.quantity}px`, flexShrink: 0 }}>
//                                     <strong>{formatCurrency(totals.totalQuantity)}</strong>
//                                 </div>
//                                 <div className="ei-footer-cell" style={{ width: `${columnWidths.puPrice}px`, flexShrink: 0 }} />
//                                 <div className="ei-footer-cell" style={{ width: `${columnWidths.mrp}px`, flexShrink: 0 }} />
//                                 <div className="ei-footer-cell ei-cell--end" style={{ width: `${columnWidths.riskValue}px`, flexShrink: 0 }}>
//                                     <strong>{formatCurrency(totals.totalRiskValue)}</strong>
//                                 </div>
//                                 <div className="ei-footer-cell" style={{ width: `${columnWidths.expiryBs + columnWidths.expiryAd + columnWidths.daysLeft + columnWidths.status + columnWidths.store + columnWidths.rack}px`, flexShrink: 0 }} />
//                             </div>
//                         </>
//                     )}
//                 </div>
//             </div>

//             {showProductModal && <ProductModal onClose={() => setShowProductModal(false)} />}

//             <NotificationToast
//                 show={notification.show}
//                 message={notification.message}
//                 type={notification.type}
//                 onClose={() => setNotification({ ...notification, show: false })}
//             />
//         </div>
//     );
// };

// export default ExpiryItemsList;

//----------------------------------------------------------------end1

// ExpiryItemsList.tsx
import React, { useState, useEffect, useRef, useCallback } from 'react';
import Header from '../Header';
import { usePageNotRefreshContext } from '../PageNotRefreshContext';
import Loader from '../../Loader';
import ProductModal from '../dashboard/modals/ProductModal';
import { FixedSizeList as List, ListChildComponentProps } from 'react-window';
import AutoSizer from 'react-virtualized-auto-sizer';
import * as XLSX from 'xlsx';
import NotificationToast from '../../NotificationToast';
import {
    FiFileText, FiPrinter, FiDownload, FiSearch,
    FiRefreshCw, FiCalendar
} from 'react-icons/fi';
import './ExpiryItemsList.css';
import api from '../../services/api';
import type {
    ColumnWidths,
    CompanyInfoState,
    ExpiryItemRow,
    ExpiryItemTotals,
    ExpiryItemsApiResponse,
    ExpiryRowData,
    EntryDataApiResponse,
    NotificationState
} from './ExpiryItemsList.types';

// ============================================================
// Component
// ============================================================

const ExpiryItemsList: React.FC = () => {
    const [exporting, setExporting] = useState<boolean>(false);

    const [notification, setNotification] = useState<NotificationState>({
        show: false, message: '', type: 'success', duration: 3000
    });

    const { draftSave, setDraftSave } = usePageNotRefreshContext() as {
        draftSave: any;
        setDraftSave: (data: any) => void;
    };
    const [showProductModal, setShowProductModal] = useState<boolean>(false);

    // ---- State ----
    const [items, setItems] = useState<ExpiryItemRow[]>(
        () => draftSave?.expiryItemsData?.items || []
    );

    const [companyInfo, setCompanyInfo] = useState<CompanyInfoState>(() => {
        if (draftSave?.expiryItemsData) {
            const d = draftSave.expiryItemsData;
            return {
                company: d.company ?? null,
                currentFiscalYear: d.currentFiscalYear ?? null,
                currentCompanyName: d.currentCompanyName || '',
                companyDateFormat: d.companyDateFormat || 'english',
                vatEnabled: d.vatEnabled !== undefined ? d.vatEnabled : true,
                isVatExempt: d.isVatExempt || false,
                isAdminOrSupervisor: d.isAdminOrSupervisor || false
            };
        }
        return {
            company: null, currentFiscalYear: null,
            currentCompanyName: '', companyDateFormat: 'english',
            vatEnabled: true, isVatExempt: false, isAdminOrSupervisor: false
        };
    });

    const [searchQuery, setSearchQuery] = useState<string>(
        () => draftSave?.expiryItemsSearch?.searchQuery || ''
    );
    const [statusFilter, setStatusFilter] = useState<string>(
        () => draftSave?.expiryItemsSearch?.statusFilter || ''
    );
    const [selectedRowIndex, setSelectedRowIndex] = useState<number>(() => {
        const saved = draftSave?.expiryItemsSearch?.selectedRowIndex;
        return typeof saved === 'number' && saved >= 0 ? saved : -1;
    });

    // ---- Rows-per-page / pagination ----
    const [rowsPerPage, setRowsPerPage] = useState<number>(() => {
        const saved = draftSave?.expiryItemsSearch?.rowsPerPage;
        return typeof saved === 'number' && saved >= 0 ? saved : 25; // 0 = All
    });
    const [currentPage, setCurrentPage] = useState<number>(() => {
        const saved = draftSave?.expiryItemsSearch?.currentPage;
        return typeof saved === 'number' && saved >= 1 ? saved : 1;
    });

    // ---- Column widths ----
    const [columnWidths, setColumnWidths] = useState<ColumnWidths>({
        batch: 110,
        itemName: 180,
        category: 110,
        unit: 70,
        quantity: 70,
        puPrice: 80,
        mrp: 80,
        riskValue: 100,
        expiryBs: 90,
        expiryAd: 90,
        daysLeft: 70,
        status: 90,
        store: 100,
        rack: 90
    });

    const [isResizing, setIsResizing] = useState<boolean>(false);
    const [resizingColumn, setResizingColumn] = useState<keyof ColumnWidths | null>(null);
    const [startX, setStartX] = useState<number>(0);
    const [startWidth, setStartWidth] = useState<number>(0);

    const [loading, setLoading] = useState<boolean>(false);
    const [error, setError] = useState<string | null>(null);
    const [shouldFetch, setShouldFetch] = useState<boolean>(false);
    const [totals, setTotals] = useState<ExpiryItemTotals>({
        totalItems: 0, totalQuantity: 0, totalRiskValue: 0, totalMrpValue: 0, totalPurchaseValue: 0
    });
    const [filteredItems, setFilteredItems] = useState<ExpiryItemRow[]>([]);

    const searchInputRef = useRef<HTMLInputElement>(null);
    const generateReportRef = useRef<HTMLButtonElement>(null);
    const tableBodyRef = useRef<HTMLDivElement>(null);
    const listRef = useRef<List>(null);

    // ---- Load company / fiscal year once ----
    useEffect(() => {
        const fetchInitialData = async () => {
            try {
                const response = await api.get<EntryDataApiResponse>('/api/retailer/expiry-items/entry-data');
                if (response.data.success) {
                    const rd = response.data.data;
                    setCompanyInfo({
                        company: rd.company,
                        currentFiscalYear: rd.currentFiscalYear,
                        currentCompanyName: rd.company.name,
                        companyDateFormat: rd.company.dateFormat,
                        vatEnabled: rd.company.vatEnabled,
                        isVatExempt: rd.company.isVatExempt || false,
                        isAdminOrSupervisor: rd.isAdminOrSupervisor || false
                    });
                }
            } catch (err) {
                console.error('Entry-data fetch:', err);
                setNotification({ show: true, message: 'Error loading company data', type: 'error' });
            }
        };
        fetchInitialData();
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, []);

    // ---- Draft save ----
    useEffect(() => {
        setDraftSave({
            ...draftSave,
            expiryItemsData: {
                ...companyInfo,
                items
            },
            expiryItemsSearch: {
                searchQuery,
                statusFilter,
                selectedRowIndex,
                rowsPerPage,
                currentPage
            }
        });
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, [items, searchQuery, statusFilter, selectedRowIndex, rowsPerPage, currentPage, companyInfo]);

    // ---- Column widths persist ----
    useEffect(() => {
        const saved = localStorage.getItem('expiryItemsColumnWidths');
        if (saved) {
            try { setColumnWidths(JSON.parse(saved)); } catch (e) { console.error(e); }
        }
    }, []);
    useEffect(() => {
        localStorage.setItem('expiryItemsColumnWidths', JSON.stringify(columnWidths));
    }, [columnWidths]);

    // ---- Fetch data ----
    useEffect(() => {
        const ac = new AbortController();
        const fetchData = async () => {
            if (!shouldFetch) return;
            try {
                setLoading(true);
                const params = new URLSearchParams();
                if (statusFilter && statusFilter !== '') params.append('expiryStatus', statusFilter);
                params.append('limit', '500');

                const response = await api.get<ExpiryItemsApiResponse>(
                    `/api/retailer/expiry-items?${params.toString()}`,
                    { signal: ac.signal }
                );

                if (response.data.success) {
                    const d = response.data.data;
                    setItems(d.items || []);
                    setTotals(d.totals || {
                        totalItems: 0, totalQuantity: 0, totalRiskValue: 0, totalMrpValue: 0, totalPurchaseValue: 0
                    });
                    setError(null);
                } else {
                    setError(response.data.error || 'Failed to fetch expiry items');
                }
                setSelectedRowIndex(-1);
                setCurrentPage(1);
            } catch (err: any) {
                if (err.name !== 'AbortError') {
                    console.error('Fetch:', err);
                    setError(err.response?.data?.error || 'Failed to fetch expiry items');
                }
            } finally {
                setLoading(false);
                setShouldFetch(false);
            }
        };
        fetchData();
        return () => ac.abort();
    }, [shouldFetch, statusFilter]);

    // ---- Filter ----
    useEffect(() => {
        const arr = Array.isArray(items) ? items : [];
        const filtered = arr.filter(it => {
            const matchesSearch =
                (it.itemName?.toLowerCase() || '').includes(searchQuery.toLowerCase()) ||
                (it.batchNumber?.toLowerCase() || '').includes(searchQuery.toLowerCase());
            const matchesStatus =
                statusFilter === '' || (it.expiryStatus?.toLowerCase() || '') === statusFilter.toLowerCase();
            return matchesSearch && matchesStatus;
        });
        setFilteredItems(filtered);
        setSelectedRowIndex(-1);
        setCurrentPage(1);
    }, [items, searchQuery, statusFilter]);

    // ---- Pagination slice ----
    const totalFiltered = filteredItems.length;
    const totalPages = rowsPerPage > 0 ? Math.max(1, Math.ceil(totalFiltered / rowsPerPage)) : 1;
    const safePage = Math.min(Math.max(1, currentPage), totalPages);
    const startIndex = rowsPerPage > 0 ? (safePage - 1) * rowsPerPage : 0;
    const paginatedItems = rowsPerPage > 0
        ? filteredItems.slice(startIndex, startIndex + rowsPerPage)
        : filteredItems;

    // Clamp page when totalPages shrinks
    useEffect(() => {
        if (currentPage > totalPages) setCurrentPage(totalPages);
    }, [totalPages, currentPage]);

    // ---- F9 keydown ----
    useEffect(() => {
        const h = (e: KeyboardEvent) => {
            if (e.key === 'F9') { e.preventDefault(); setShowProductModal(p => !p); }
        };
        window.addEventListener('keydown', h);
        return () => window.removeEventListener('keydown', h);
    }, []);

    // ---- Arrow-key navigation (scoped to current page) ----
    useEffect(() => {
        const h = (e: KeyboardEvent) => {
            if (paginatedItems.length === 0) return;
            const tag = (document.activeElement as HTMLElement)?.tagName;
            if (tag === 'INPUT' || tag === 'SELECT' || tag === 'TEXTAREA') return;
            if (e.key !== 'ArrowUp' && e.key !== 'ArrowDown') return;
            e.preventDefault();
            setSelectedRowIndex(prev => {
                let next: number;
                if (e.key === 'ArrowDown') next = prev < 0 ? 0 : Math.min(paginatedItems.length - 1, prev + 1);
                else next = prev <= 0 ? 0 : prev - 1;
                if (next >= 0 && listRef.current) {
                    listRef.current.scrollToItem(next, 'smart');
                }
                return next;
            });
        };
        window.addEventListener('keydown', h);
        return () => window.removeEventListener('keydown', h);
    }, [paginatedItems]);

    // ---- Helpers ----
    const formatCurrency = useCallback((num: number | string): string => {
        const number = typeof num === 'string'
            ? parseFloat(num.replace(/,/g, ''))
            : Number(num) || 0;
        return number.toLocaleString('en-IN', {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
        });
    }, []);

    const formatCurrencyForExport = (num: number | string): string => {
        const number = typeof num === 'string'
            ? parseFloat(num.replace(/,/g, ''))
            : Number(num) || 0;
        return number.toFixed(2);
    };

    const handleGenerateReport = () => {
        setShouldFetch(true);
    };

    const resetColumnWidths = () => {
        setColumnWidths({
            batch: 110, itemName: 180, category: 110, unit: 70,
            quantity: 70, puPrice: 80, mrp: 80, riskValue: 100,
            expiryBs: 90, expiryAd: 90, daysLeft: 70, status: 90,
            store: 100, rack: 90
        });
        setNotification({ show: true, message: 'Column widths reset', type: 'success', duration: 2000 });
    };

    const handleRowClick = useCallback((index: number) => {
        setSelectedRowIndex(index);
    }, []);

    // ---- Print ----
    const handlePrint = (filtered: boolean = false) => {
        const rowsToPrint = filtered ? filteredItems : items;
        if (rowsToPrint.length === 0) {
            setNotification({ show: true, message: 'No expiry items to print', type: 'warning' });
            return;
        }

        const printWindow = window.open('', '_blank');
        if (!printWindow) {
            setNotification({ show: true, message: 'Popup blocked. Please allow popups for this site.', type: 'error' });
            return;
        }

        const tableContent = generatePrintContent(rowsToPrint);
        printWindow.document.write(`
            <html>
                <head>
                    <title>Expiry Items Register</title>
                    <meta charset="UTF-8" />
                    <style>
                        @page { margin: 5mm; size: A4 landscape; }
                        body { font-family: 'Segoe UI', Arial, sans-serif; font-size: 10px; margin: 0; padding: 5mm; background: #fff; color: #000; }
                        table { width: 100%; border-collapse: collapse; font-size: 10px; }
                        th, td { border: 1px solid #333; padding: 4px 6px; text-align: left; white-space: nowrap; }
                        th { background-color: #e8e8e8 !important; -webkit-print-color-adjust: exact; print-color-adjust: exact; font-size: 11px; font-weight: 700; }
                        .text-end { text-align: right; }
                        .nowrap { white-space: nowrap; }
                        .report-title { text-align: center; text-decoration: underline; font-size: 14px; font-weight: 700; margin: 6px 0; }
                        .grand-total-row td { font-weight: 700; border-top: 3px double #000; background-color: #f5f5f5 !important; -webkit-print-color-adjust: exact; print-color-adjust: exact; }
                        .company-name { font-size: 18px; font-weight: 700; margin: 0; padding: 0; letter-spacing: 1px; }
                        .company-details { font-size: 10px; margin: 4px 0; line-height: 1.4; }
                        .footer { margin-top: 15px; font-size: 9px; text-align: center; border-top: 1px solid #ccc; padding-top: 8px; color: #666; }
                        .badge-expired { color: #b91c1c; font-weight: 700; }
                        .badge-danger { color: #b45309; font-weight: 700; }
                        .badge-warning { color: #ca8a04; font-weight: 700; }
                    </style>
                </head>
                <body>
                    ${tableContent}
                    <script>
                        window.onload = function() {
                            setTimeout(function() {
                                window.print();
                                setTimeout(function() { window.close(); }, 500);
                            }, 300);
                        };
                    <\/script>
                </body>
            </html>
        `);
        printWindow.document.close();
    };

    const generatePrintContent = (rowsToPrint: ExpiryItemRow[]): string => {
        let tableContent = `
            <div style="text-align:center; margin-bottom:10px;">
                <div class="company-name">${companyInfo.currentCompanyName || 'Company Name'}</div>
                <div class="company-details">
                    ${companyInfo.company?.address || ''}${companyInfo.company?.city ? ', ' + companyInfo.company.city : ''}<br>
                    PAN: ${companyInfo.company?.pan || ''} | Phone: ${companyInfo.company?.phone || ''}
                </div>
                <hr style="margin:6px 0; border: 1px solid #ccc;">
                <div class="report-title">Expiry Items Register</div>
                <div>
                    <strong>Total:</strong> ${rowsToPrint.length}
                    ${statusFilter ? ` &nbsp;|&nbsp; <strong>Status:</strong> ${statusFilter}` : ''}
                </div>
            </div>
            <table cellspacing="0">
                <thead>
                    <tr>
                        <th class="nowrap">Batch</th>
                        <th class="nowrap">Item</th>
                        <th class="nowrap">Category</th>
                        <th class="nowrap">Unit</th>
                        <th class="nowrap text-end">Qty</th>
                        <th class="nowrap text-end">PU Price</th>
                        <th class="nowrap text-end">MRP</th>
                        <th class="nowrap text-end">Risk Value</th>
                        <th class="nowrap">Expiry (BS)</th>
                        <th class="nowrap">Expiry (AD)</th>
                        <th class="nowrap text-end">Days</th>
                        <th class="nowrap">Status</th>
                    </tr>
                </thead>
                <tbody>
        `;

        let printTotals = { quantity: 0, riskValue: 0 };

        rowsToPrint.forEach(it => {
            const statusClass = it.expiryStatus === 'expired' ? 'badge-expired'
                : it.expiryStatus === 'danger' ? 'badge-danger' : 'badge-warning';
            tableContent += `
                <tr>
                    <td class="nowrap">${it.batchNumber || ''}</td>
                    <td style="white-space: normal; word-wrap: break-word; max-width: 160px;">${it.itemName || ''}</td>
                    <td class="nowrap">${it.categoryName || ''}</td>
                    <td class="nowrap">${it.unitName || ''}</td>
                    <td class="text-end">${(it.quantity || 0).toFixed(2)}</td>
                    <td class="text-end">${(it.puPrice || 0).toFixed(2)}</td>
                    <td class="text-end">${(it.mrp || 0).toFixed(2)}</td>
                    <td class="text-end">${(it.riskValue || 0).toFixed(2)}</td>
                    <td class="nowrap">${it.expiryDateBs || ''}</td>
                    <td class="nowrap">${it.expiryDateAd || ''}</td>
                    <td class="text-end">${it.daysUntilExpiry}</td>
                    <td class="nowrap ${statusClass}">${it.expiryStatus}</td>
                </tr>
            `;
            printTotals.quantity += it.quantity || 0;
            printTotals.riskValue += it.riskValue || 0;
        });

        tableContent += `
                <tr class="grand-total-row">
                    <td colspan="4" class="text-end">GRAND TOTALS</td>
                    <td class="text-end">${printTotals.quantity.toFixed(2)}</td>
                    <td></td>
                    <td></td>
                    <td class="text-end">${printTotals.riskValue.toFixed(2)}</td>
                    <td colspan="6"></td>
                </tr>
                </tbody>
            </table>
            <div class="footer">
                Generated on: ${new Date().toLocaleString()} | Powered by Ams Software
            </div>
        `;
        return tableContent;
    };

    // ---- Excel export ----
    const handleExportExcel = async () => {
        if (!filteredItems || filteredItems.length === 0) {
            setNotification({ show: true, message: 'No data available to export.', type: 'warning' });
            return;
        }

        setExporting(true);
        try {
            const currentDate = new Date().toISOString().split('T')[0];
            const excelData: any[][] = [];

            excelData.push(['Expiry Items Register']);
            excelData.push(['Company:', companyInfo.currentCompanyName || 'N/A']);
            excelData.push(['Address:', companyInfo.company?.address || '', companyInfo.company?.city ? ', ' + companyInfo.company.city : '']);
            excelData.push(['PAN:', companyInfo.company?.pan || '']);
            excelData.push(['Total:', filteredItems.length]);
            if (searchQuery) excelData.push(['Search:', searchQuery]);
            if (statusFilter) excelData.push(['Status:', statusFilter]);
            excelData.push(['Export Date:', new Date().toLocaleString()]);
            excelData.push([]);

            excelData.push([
                'S.No', 'Batch', 'Item', 'Category', 'Unit',
                'Qty', 'PU Price', 'MRP', 'Risk Value',
                'Expiry (BS)', 'Expiry (AD)', 'Days', 'Status'
            ]);

            let totalQty = 0, totalRisk = 0;

            filteredItems.forEach((it, index) => {
                excelData.push([
                    index + 1,
                    it.batchNumber || '',
                    it.itemName || '',
                    it.categoryName || '',
                    it.unitName || '',
                    formatCurrencyForExport(it.quantity),
                    formatCurrencyForExport(it.puPrice),
                    formatCurrencyForExport(it.mrp),
                    formatCurrencyForExport(it.riskValue),
                    it.expiryDateBs || '',
                    it.expiryDateAd || '',
                    it.daysUntilExpiry,
                    it.expiryStatus
                ]);
                totalQty += it.quantity || 0;
                totalRisk += it.riskValue || 0;
            });

            excelData.push([]);
            excelData.push([
                '', '', '', 'TOTALS', '',
                formatCurrencyForExport(totalQty),
                '', '', formatCurrencyForExport(totalRisk),
                '', '', '', '', '', ''
            ]);

            const ws = XLSX.utils.aoa_to_sheet(excelData);
            ws['!cols'] = [
                { wch: 6 }, { wch: 14 }, { wch: 28 }, { wch: 16 }, { wch: 10 },
                { wch: 10 }, { wch: 12 }, { wch: 10 }, { wch: 14 },
                { wch: 14 }, { wch: 14 }, { wch: 8 }, { wch: 12 }, { wch: 16 }, { wch: 14 }
            ];
            const wb = XLSX.utils.book_new();
            XLSX.utils.book_append_sheet(wb, ws, 'Expiry Items');
            const fileName = `Expiry_Items_${currentDate}.xlsx`;
            XLSX.writeFile(wb, fileName);

            setNotification({ show: true, message: 'Excel file exported successfully!', type: 'success' });
        } catch (err: any) {
            console.error('Export:', err);
            setNotification({ show: true, message: 'Failed to export Excel file: ' + err.message, type: 'error' });
        } finally {
            setExporting(false);
        }
    };

    // ---- Resize handle ----
    const ResizeHandle = React.memo(({
        onResizeStart, left, columnName
    }: {
        onResizeStart: (e: React.MouseEvent, col: keyof ColumnWidths) => void;
        left: number;
        columnName: keyof ColumnWidths;
    }) => (
        <div
            className="ei-resize-handle"
            style={{
                position: 'absolute', top: 0, left: `${left}px`,
                width: '5px', height: '100%', cursor: 'col-resize',
                backgroundColor: 'transparent', zIndex: 10, userSelect: 'none'
            }}
            onMouseDown={(e) => { e.preventDefault(); onResizeStart(e, columnName); }}
        />
    ));
    ResizeHandle.displayName = 'ResizeHandle';

    // ---- Header ----
    const TableHeader = React.memo(() => {
        const totalWidth = columnWidths.batch + columnWidths.itemName + columnWidths.category +
            columnWidths.unit + columnWidths.quantity + columnWidths.puPrice + columnWidths.mrp +
            columnWidths.riskValue + columnWidths.expiryBs + columnWidths.expiryAd +
            columnWidths.daysLeft + columnWidths.status;

        const handleResizeStart = (e: React.MouseEvent, columnName: keyof ColumnWidths) => {
            setIsResizing(true);
            setResizingColumn(columnName);
            setStartX(e.clientX);
            setStartWidth(columnWidths[columnName]);
            e.preventDefault();
        };

        return (
            <div
                className="ei-header"
                style={{ minWidth: `${totalWidth}px`, zIndex: 2, height: '28px' }}
                onMouseMove={(e) => {
                    if (isResizing && resizingColumn) {
                        const diff = e.clientX - startX;
                        const newWidth = Math.max(50, startWidth + diff);
                        setColumnWidths(prev => ({ ...prev, [resizingColumn]: newWidth }));
                    }
                }}
                onMouseUp={() => { if (isResizing) { setIsResizing(false); setResizingColumn(null); } }}
                onMouseLeave={() => { if (isResizing) { setIsResizing(false); setResizingColumn(null); } }}
            >
                <div className="ei-header-cell" style={{ width: `${columnWidths.batch}px`, flexShrink: 0 }}>
                    <strong>Batch</strong>
                    <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.batch - 2} columnName="batch" />
                </div>
                <div className="ei-header-cell" style={{ width: `${columnWidths.itemName}px`, flexShrink: 0 }}>
                    <strong>Item</strong>
                    <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.itemName - 2} columnName="itemName" />
                </div>
                <div className="ei-header-cell" style={{ width: `${columnWidths.category}px`, flexShrink: 0 }}>
                    <strong>Category</strong>
                    <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.category - 2} columnName="category" />
                </div>
                <div className="ei-header-cell" style={{ width: `${columnWidths.unit}px`, flexShrink: 0 }}>
                    <strong>Unit</strong>
                    <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.unit - 2} columnName="unit" />
                </div>
                <div className="ei-header-cell ei-cell--end" style={{ width: `${columnWidths.quantity}px`, flexShrink: 0 }}>
                    <strong>Qty</strong>
                    <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.quantity - 2} columnName="quantity" />
                </div>
                <div className="ei-header-cell ei-cell--end" style={{ width: `${columnWidths.puPrice}px`, flexShrink: 0 }}>
                    <strong>PU Price</strong>
                    <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.puPrice - 2} columnName="puPrice" />
                </div>
                <div className="ei-header-cell ei-cell--end" style={{ width: `${columnWidths.mrp}px`, flexShrink: 0 }}>
                    <strong>MRP</strong>
                    <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.mrp - 2} columnName="mrp" />
                </div>
                <div className="ei-header-cell ei-cell--end" style={{ width: `${columnWidths.riskValue}px`, flexShrink: 0 }}>
                    <strong>Risk Value</strong>
                    <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.riskValue - 2} columnName="riskValue" />
                </div>
                <div className="ei-header-cell ei-cell--center" style={{ width: `${columnWidths.expiryBs}px`, flexShrink: 0 }}>
                    <strong>Expiry (BS)</strong>
                    <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.expiryBs - 2} columnName="expiryBs" />
                </div>
                <div className="ei-header-cell ei-cell--center" style={{ width: `${columnWidths.expiryAd}px`, flexShrink: 0 }}>
                    <strong>Expiry (AD)</strong>
                    <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.expiryAd - 2} columnName="expiryAd" />
                </div>
                <div className="ei-header-cell ei-cell--end" style={{ width: `${columnWidths.daysLeft}px`, flexShrink: 0 }}>
                    <strong>Days</strong>
                    <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.daysLeft - 2} columnName="daysLeft" />
                </div>
                <div className="ei-header-cell ei-cell--center" style={{ width: `${columnWidths.status}px`, flexShrink: 0 }}>
                    <strong>Status</strong>
                    <ResizeHandle onResizeStart={handleResizeStart} left={columnWidths.status - 2} columnName="status" />
                </div>
                {isResizing && (
                    <div style={{ position: 'fixed', top: 0, left: 0, right: 0, bottom: 0, zIndex: 1000, cursor: 'col-resize' }} />
                )}
            </div>
        );
    });
    TableHeader.displayName = 'TableHeader';

    // ---- Row ----
    const TableRow = React.memo(({ index, style, data }: ListChildComponentProps<ExpiryRowData>) => {
        const it = data.items[index];
        if (!it) return null;

        const isSelected = data.selectedRowIndex === index;

        // Exact palette matching the Expiry Legend
        const statusKey = (it.expiryStatus || '').toLowerCase();

        // Row background tint (matches Product Modal .expired / .danger / .warning)
        const rowBg =
            statusKey === 'expired' ? '#ffdddd'
            : statusKey === 'danger' ? '#ffcccc'
            : statusKey === 'warning' ? '#fff3cd'
            : (index % 2 === 0 ? '#f8fafc' : '#ffffff');

        const backgroundColor = isSelected ? '#2563eb' : rowBg;
        const textColor = isSelected ? '#ffffff' : '#0f172a';

        // Pill colors (matches .expiry-status.*)
        const badgeBg =
            statusKey === 'expired' ? '#dc3545'
            : statusKey === 'danger' ? '#fd7e14'
            : statusKey === 'warning' ? '#ffc107'
            : '#28a745';

        const badgeColor = statusKey === 'warning' ? '#212529' : '#ffffff';
        const daysColor = badgeBg;

        return (
            <div
                style={{
                    ...style,
                    display: 'flex',
                    alignItems: 'center',
                    height: '28px',
                    minHeight: '28px',
                    padding: '0',
                    borderBottom: '1px solid #e2e8f0',
                    cursor: 'pointer',
                    backgroundColor,
                    color: textColor,
                    transition: 'background-color 0.1s ease'
                }}
                className={
                    isSelected
                        ? 'ei-row ei-row--selected'
                        : `ei-row ei-row--${statusKey}`
                }
                onClick={() => data.handleRowClick(index)}
            >
                <div className="ei-cell" style={{ width: `${columnWidths.batch}px`, flexShrink: 0, height: '100%', overflow: 'hidden' }}>
                    <span style={{ whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>{it.batchNumber || ''}</span>
                </div>
                <div className="ei-cell" style={{ width: `${columnWidths.itemName}px`, flexShrink: 0, height: '100%', overflow: 'hidden' }} title={it.itemName}>
                    <span style={{ whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>{it.itemName}</span>
                </div>
                <div className="ei-cell" style={{ width: `${columnWidths.category}px`, flexShrink: 0, height: '100%', overflow: 'hidden' }}>
                    <span>{it.categoryName || ''}</span>
                </div>
                <div className="ei-cell" style={{ width: `${columnWidths.unit}px`, flexShrink: 0, height: '100%' }}>
                    <span>{it.unitName || ''}</span>
                </div>
                <div className="ei-cell ei-cell--end" style={{ width: `${columnWidths.quantity}px`, flexShrink: 0, height: '100%' }}>
                    <span>{data.formatCurrency(it.quantity)}</span>
                </div>
                <div className="ei-cell ei-cell--end" style={{ width: `${columnWidths.puPrice}px`, flexShrink: 0, height: '100%' }}>
                    <span>{data.formatCurrency(it.puPrice)}</span>
                </div>
                <div className="ei-cell ei-cell--end" style={{ width: `${columnWidths.mrp}px`, flexShrink: 0, height: '100%' }}>
                    <span>{data.formatCurrency(it.mrp)}</span>
                </div>
                <div className="ei-cell ei-cell--end" style={{ width: `${columnWidths.riskValue}px`, flexShrink: 0, height: '100%' }}>
                    <span>{data.formatCurrency(it.riskValue)}</span>
                </div>
                <div className="ei-cell ei-cell--center" style={{ width: `${columnWidths.expiryBs}px`, flexShrink: 0, height: '100%' }}>
                    <span>{it.expiryDateBs || ''}</span>
                </div>
                <div className="ei-cell ei-cell--center" style={{ width: `${columnWidths.expiryAd}px`, flexShrink: 0, height: '100%' }}>
                    <span>{it.expiryDateAd || ''}</span>
                </div>
                <div className="ei-cell ei-cell--end" style={{ width: `${columnWidths.daysLeft}px`, flexShrink: 0, height: '100%' }}>
                    <span style={{ color: isSelected ? '#ffffff' : daysColor, fontWeight: 700 }}>
                        {it.daysUntilExpiry}
                    </span>
                </div>
                <div className="ei-cell ei-cell--center" style={{ width: `${columnWidths.status}px`, flexShrink: 0, height: '100%' }}>
                    <span
                        style={{
                            backgroundColor: isSelected ? 'rgba(255,255,255,0.25)' : badgeBg,
                            color: badgeColor,
                            padding: '2px 8px',
                            borderRadius: '4px',
                            fontWeight: 700,
                            fontSize: '0.65rem',
                            textTransform: 'uppercase',
                            lineHeight: '1.2',
                            display: 'inline-block'
                        }}
                    >
                        {statusKey}
                    </span>
                </div>
            </div>
        );
    });
    TableRow.displayName = 'TableRow';

    // ---- Early returns ----
    if (loading && items.length === 0) return <Loader />;

    if (error && items.length === 0) {
        return (
            <div className="ei-page">
                <Header />
                <div className="ei-shell">
                    <div className="ei-state">
                        <h3>Error</h3>
                        <p>{error}</p>
                    </div>
                </div>
            </div>
        );
    }

    // ---- Render ----
    return (
        <div className="ei-page">
            <Header />

            <div className="ei-shell">
                {/* Top bar */}
                <div className="ei-topbar">
                    <div className="ei-topbar__left">
                        <div className="ei-topbar__icon"><FiFileText /></div>
                        <div><h1>Expiry Items Register</h1></div>
                    </div>
                    <div className="ei-topbar__actions">
                        <button className="ei-btn-icon" onClick={handleExportExcel} disabled={filteredItems.length === 0 || exporting}>
                            <FiDownload /> {exporting ? '…' : 'Excel'}
                        </button>
                        <button className="ei-btn-icon" onClick={() => handlePrint(true)} disabled={items.length === 0}>
                            <FiPrinter /> Print
                        </button>
                        <button className="ei-btn-icon" onClick={resetColumnWidths} title="Reset columns">
                            <FiRefreshCw /> Reset
                        </button>
                    </div>
                </div>

                {/* Toolbar — all controls on the left, legend on the right */}
                <div className="ei-toolbar">
                    <button
                        type="button"
                        id="generateReport"
                        ref={generateReportRef}
                        className="ei-btn-gen"
                        onClick={handleGenerateReport}
                        disabled={loading}
                    >
                        {loading ? (
                            <span className="spinner-border spinner-border-sm" style={{ width: 12, height: 12 }} />
                        ) : (
                            <><FiSearch className="me-1" /> Generate</>
                        )}
                    </button>

                    <div className="ei-toolbar-divider" />

                    <div className="ei-field ei-field--search">
                        <label>Search</label>
                        <div className="ei-search-wrap">
                            <FiSearch className="ei-search-icon" />
                            <input
                                type="text"
                                id="searchInput"
                                ref={searchInputRef}
                                value={searchQuery}
                                onChange={(e) => setSearchQuery(e.target.value)}
                                disabled={items.length === 0}
                                autoComplete="off"
                            />
                            {searchQuery && (
                                <button className="ei-search-clear" onClick={() => setSearchQuery('')}>×</button>
                            )}
                        </div>
                    </div>

                    <div className="ei-field ei-field--select">
                        <label>Status</label>
                        <select
                            id="statusFilter"
                            value={statusFilter}
                            onChange={(e) => setStatusFilter(e.target.value)}
                        >
                            <option value="">All</option>
                            <option value="expired">Expired</option>
                            <option value="danger">Danger</option>
                            <option value="warning">Warning</option>
                        </select>
                    </div>

                    <div className="ei-field ei-field--select" style={{ width: 90 }}>
                        <label>Rows</label>
                        <select
                            id="rowsPerPage"
                            value={rowsPerPage}
                            onChange={(e) => {
                                setRowsPerPage(Number(e.target.value));
                                setCurrentPage(1);
                            }}
                        >
                            <option value={10}>10</option>
                            <option value={25}>25</option>
                            <option value={50}>50</option>
                            <option value={0}>All</option>
                        </select>
                    </div>

         
                </div>

                {error && (
                    <div className="ei-alert">
                        <i className="bi bi-exclamation-circle" />{error}
                        <button type="button" className="btn-close btn-sm ms-auto" onClick={() => setError(null)} />
                    </div>
                )}

                {/* Main content */}
                <div className="ei-main">
                    {items.length === 0 && !loading ? (
                        <div className="ei-state">
                            <FiCalendar size={32} style={{ opacity: 0.3, marginBottom: '0.5rem' }} />
                            <h3>Click Generate to load expiry items</h3>
                            <p>Expired, danger, and warning stock entries will appear here.</p>
                        </div>
                    ) : loading ? (
                        <div className="ei-state">
                            <div className="spinner-border text-primary" />
                            <p>Loading data...</p>
                        </div>
                    ) : filteredItems.length === 0 ? (
                        <div className="ei-state">
                            <FiSearch size={32} style={{ opacity: 0.3, marginBottom: '0.5rem' }} />
                            <h3>No expiry items found</h3>
                            <p>{searchQuery ? 'Try a different search term' : 'No expired, danger, or warning stock in inventory'}</p>
                        </div>
                    ) : (
                        <>
                            <div className="ei-main__bar">
                                <span>
                                    <strong>{totalFiltered}</strong> items
                                    {rowsPerPage > 0 && totalFiltered > 0 && (
                                        <> &nbsp;·&nbsp; Showing{' '}
                                            <strong>{startIndex + 1}–{Math.min(startIndex + rowsPerPage, totalFiltered)}</strong>
                                        </>
                                    )}
                                </span>

                                <div className="ei-pagination">
                                    <button
                                        type="button"
                                        className="ei-page-btn"
                                        disabled={safePage <= 1}
                                        onClick={() => setCurrentPage(p => Math.max(1, p - 1))}
                                    >
                                        « Prev
                                    </button>
                                    <span className="ei-page-info">
                                        Page <strong>{safePage}</strong> of <strong>{totalPages}</strong>
                                    </span>
                                    <button
                                        type="button"
                                        className="ei-page-btn"
                                        disabled={safePage >= totalPages}
                                        onClick={() => setCurrentPage(p => Math.min(totalPages, p + 1))}
                                    >
                                        Next »
                                    </button>
                                </div>
                            </div>

                            <div className="ei-table-wrap" ref={tableBodyRef}>
                                <AutoSizer>
                                    {({ height, width }) => {
                                        const totalWidth = columnWidths.batch + columnWidths.itemName + columnWidths.category +
                                            columnWidths.unit + columnWidths.quantity + columnWidths.puPrice + columnWidths.mrp +
                                            columnWidths.riskValue + columnWidths.expiryBs + columnWidths.expiryAd +
                                            columnWidths.daysLeft + columnWidths.status;

                                        return (
                                            <div style={{ position: 'relative', height, width: Math.max(width, totalWidth) }}>
                                                <TableHeader />
                                                <List<ExpiryRowData>
                                                    ref={listRef}
                                                    height={height - 28}
                                                    itemCount={paginatedItems.length}
                                                    itemSize={28}
                                                    width={Math.max(width, totalWidth)}
                                                    itemData={{
                                                        items: paginatedItems,
                                                        selectedRowIndex,
                                                        formatCurrency,
                                                        handleRowClick
                                                    }}
                                                >
                                                    {TableRow}
                                                </List>
                                            </div>
                                        );
                                    }}
                                </AutoSizer>
                            </div>

                            <div className="ei-footer">
                                <div className="ei-footer-cell" style={{ width: `${columnWidths.batch + columnWidths.itemName + columnWidths.category + columnWidths.unit}px`, flexShrink: 0 }}>
                                    <strong>Totals:</strong>
                                </div>
                                <div className="ei-footer-cell ei-cell--end" style={{ width: `${columnWidths.quantity}px`, flexShrink: 0 }}>
                                    <strong>{formatCurrency(totals.totalQuantity)}</strong>
                                </div>
                                <div className="ei-footer-cell" style={{ width: `${columnWidths.puPrice}px`, flexShrink: 0 }} />
                                <div className="ei-footer-cell" style={{ width: `${columnWidths.mrp}px`, flexShrink: 0 }} />
                                <div className="ei-footer-cell ei-cell--end" style={{ width: `${columnWidths.riskValue}px`, flexShrink: 0 }}>
                                    <strong>{formatCurrency(totals.totalRiskValue)}</strong>
                                </div>
                                <div className="ei-footer-cell" style={{ width: `${columnWidths.expiryBs + columnWidths.expiryAd + columnWidths.daysLeft + columnWidths.status}px`, flexShrink: 0 }} />
                            </div>
                        </>
                    )}
                </div>
            </div>

            {showProductModal && <ProductModal onClose={() => setShowProductModal(false)} />}

            <NotificationToast
                show={notification.show}
                message={notification.message}
                type={notification.type}
                onClose={() => setNotification({ ...notification, show: false })}
            />
        </div>
    );
};

export default ExpiryItemsList;