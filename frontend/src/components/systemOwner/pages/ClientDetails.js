import React, { useState, useEffect, useRef } from 'react';
import {
  Container,
  Card,
  Row,
  Col,
  Button,
  Badge,
  Spinner,
  Alert,
  Nav,
  Tab,
  Table,
  ListGroup,
  ProgressBar,
  OverlayTrigger,
  Tooltip,
  Modal,
  Form,
  Toast,
  ToastContainer
} from 'react-bootstrap';
import {
  ArrowLeft,
  Building,
  Envelope,
  Phone,
  Calendar,
  GeoAlt,
  People,
  GraphUp,
  Gear,
  FileText,
  ClockHistory,
  CheckCircle,
  ExclamationCircle,
  InfoCircle,
  Pencil,
  Trash,
  Printer,
  Download,
  Share,
  Copy,
  ArrowRepeat,
  BarChart, Filter, Search
} from 'react-bootstrap-icons';
import { useNavigate, useParams } from 'react-router-dom';
import axios from 'axios';
import { format } from 'date-fns';
import NepaliDate from 'nepali-datetime';

// Create API instance with proper configuration
const api = axios.create({
  baseURL: process.env.REACT_APP_API_BASE_URL || '/api',
  withCredentials: true,
});

// Add authorization header interceptor
api.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('token');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    config.headers.Accept = 'application/json';
    return config;
  },
  (error) => {
    return Promise.reject(error);
  }
);

// Add response interceptor for handling 401 errors
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      // Handle unauthorized access
      localStorage.removeItem('token');
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);

const ClientDetails = () => {
  const navigate = useNavigate();
  const { id } = useParams();

  const [client, setClient] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [activeTab, setActiveTab] = useState('overview');
  const [isExporting, setIsExporting] = useState(false);

  // Renewal modal state
  const [showRenewalModal, setShowRenewalModal] = useState(false);
  const [renewalMonths, setRenewalMonths] = useState(12);
  const [customRenewalDate, setCustomRenewalDate] = useState('');
  const [isRenewing, setIsRenewing] = useState(false);
  const [useCustomDate, setUseCustomDate] = useState(false);
  const [showSuccessToast, setShowSuccessToast] = useState(false);
  const [toastMessage, setToastMessage] = useState('');
  const [toastType, setToastType] = useState('success');

  // ===== Sales report state =====
  const [reportLoading, setReportLoading] = useState(false);
  const [reportError, setReportError] = useState('');
  const [reportData, setReportData] = useState(null);

  // Default: last 30 days (English date)
  const todayStr = new Date().toISOString().split('T')[0];
  const thirtyDaysAgo = new Date();
  thirtyDaysAgo.setDate(thirtyDaysAgo.getDate() - 30);
  const thirtyDaysAgoStr = thirtyDaysAgo.toISOString().split('T')[0];

  const [reportFilters, setReportFilters] = useState({
    fromDate: thirtyDaysAgoStr,
    toDate: todayStr,
    paymentMode: '',
    isVatExempt: ''
  });

  // ===== Purchase report state =====
  const [purchaseReportLoading, setPurchaseReportLoading] = useState(false);
  const [purchaseReportError, setPurchaseReportError] = useState('');
  const [purchaseReportData, setPurchaseReportData] = useState(null);

  const [purchaseFilters, setPurchaseFilters] = useState({
    fromDate: thirtyDaysAgoStr,
    toDate: todayStr,
    paymentMode: '',
    isVatExempt: '',
    isImport: ''
  });

  // ===== Stock status state =====
  const [stockLoading, setStockLoading] = useState(false);
  const [stockError, setStockError] = useState('');
  const [stockData, setStockData] = useState(null);
  const [stockFilters, setStockFilters] = useState({
    fromDate: thirtyDaysAgoStr,
    toDate: todayStr,
    search: '',
    vatFilter: 'all',
    page: 1,
    limit: 10,
    showPurchaseValue: false,
    showSalesValue: false
  });

  // Fiscal year derived from client (active one)
  const activeFiscalYear = client?.fiscalYears?.find(fy => fy.isActive)
    || client?.fiscalYears?.[0];

  // Refs for focus management
  const renewalMonthsRef = useRef(null);
  const customDateRef = useRef(null);

  useEffect(() => {
    fetchClientDetails();
  }, [id]);

  const showToast = (message, type = 'success') => {
    setToastMessage(message);
    setToastType(type);
    setShowSuccessToast(true);
    setTimeout(() => setShowSuccessToast(false), 3000);
  };

  const fetchClientDetails = async () => {
    try {
      setLoading(true);
      setError('');

      const token = localStorage.getItem('token');

      if (!token) {
        setError('Authentication token not found. Please login again.');
        setLoading(false);
        return;
      }

      const response = await api.get(`/api/client/clients/${id}/details`);

      if (response.data.success) {
        setClient(response.data.data);
        setError('');
      } else {
        setError(response.data.message || 'Failed to fetch client details');
      }
    } catch (err) {
      console.error('Error fetching client details:', err);
      if (err.response?.status === 401) {
        setError('Session expired. Please login again.');
        localStorage.removeItem('token');
        setTimeout(() => navigate('/login'), 2000);
      } else if (err.response?.status === 404) {
        setError('Client not found');
      } else if (err.code === 'ECONNABORTED' || err.message.includes('timeout')) {
        setError('Request timeout. Please check your network connection.');
      } else {
        setError(err.response?.data?.message || 'Network error. Please try again.');
      }
    } finally {
      setLoading(false);
    }
  };

  // ===== Fetch sales report for this client/company =====
  const fetchSalesReport = async (overrideFilters) => {
    const filters = overrideFilters || reportFilters;

    if (!client?.id) {
      showToast('Client not loaded yet', 'warning');
      return;
    }

    if (!activeFiscalYear?.id) {
      setReportError('No fiscal year found for this client.');
      return;
    }

    if (!filters.fromDate || !filters.toDate) {
      setReportError('Please select both From and To dates.');
      return;
    }

    if (new Date(filters.toDate) < new Date(filters.fromDate)) {
      setReportError('"To" date must be on or after "From" date.');
      return;
    }

    setReportLoading(true);
    setReportError('');

    try {
      const payload = {
        companyId: client.id,
        fiscalYearId: activeFiscalYear.id,
        fromDate: filters.fromDate,
        toDate: filters.toDate,
        paymentMode: filters.paymentMode || null,
        isVatExempt: filters.isVatExempt === '' ? null : filters.isVatExempt === 'true'
      };

      // Matches the controller route from the backend guide:
      // POST /api/salesbill/report/sales
      const response = await api.post('/api/retailer/report/sales', payload);

      // Backend returns SalesReportResponseDTO directly (no wrapper)
      // If your controller wraps in { success, data }, adjust:
      // const data = response.data.success ? response.data.data : response.data;
      const data = response.data;

      setReportData(data);
    } catch (err) {
      console.error('Error fetching sales report:', err);
      if (err.response?.status === 401) {
        setReportError('Session expired. Please login again.');
      } else {
        setReportError(
          err.response?.data?.message || 'Failed to load sales report.'
        );
      }
      setReportData(null);
    } finally {
      setReportLoading(false);
    }
  };

  // useEffect(() => {
  //   if (activeTab === 'sales-report' && client && activeFiscalYear && !reportData && !reportLoading) {
  //     fetchSalesReport();
  //   }
  //   // eslint-disable-next-line react-hooks/exhaustive-deps
  // }, [activeTab, client, activeFiscalYear?.id]);

  const fetchPurchaseReport = async (overrideFilters) => {
    const filters = overrideFilters || purchaseFilters;

    if (!client?.id) { showToast('Client not loaded yet', 'warning'); return; }
    if (!activeFiscalYear?.id) { setPurchaseReportError('No fiscal year found for this client.'); return; }
    if (!filters.fromDate || !filters.toDate) { setPurchaseReportError('Please select both dates.'); return; }
    if (new Date(filters.toDate) < new Date(filters.fromDate)) {
      setPurchaseReportError('"To" date must be on or after "From" date.'); return;
    }

    setPurchaseReportLoading(true);
    setPurchaseReportError('');

    try {
      const payload = {
        companyId: client.id,
        fiscalYearId: activeFiscalYear.id,
        fromDate: filters.fromDate,
        toDate: filters.toDate,
        paymentMode: filters.paymentMode || null,
        isVatExempt: filters.isVatExempt === '' ? null : filters.isVatExempt === 'true',
        isImport: filters.isImport === '' ? null : filters.isImport === 'true'
      };

      // Matches the new controller route:
      // POST /api/retailer/report/purchases
      const response = await api.post('/api/retailer/report/purchases', payload);
      setPurchaseReportData(response.data);
    } catch (err) {
      console.error('Error fetching purchase report:', err);
      setPurchaseReportError(
        err.response?.status === 401
          ? 'Session expired. Please login again.'
          : (err.response?.data?.message || 'Failed to load purchase report.')
      );
      setPurchaseReportData(null);
    } finally {
      setPurchaseReportLoading(false);
    }
  };

  const fetchStockStatus = async (overrideFilters) => {
    const f = overrideFilters || stockFilters;

    if (!client?.id) { showToast('Client not loaded yet', 'warning'); return; }
    if (!activeFiscalYear?.id) { setStockError('No fiscal year found for this client.'); return; }

    setStockLoading(true);
    setStockError('');

    try {
      const isAll = f.limit === 'all';
      const params = {
        companyId: client.id,
        fiscalYearId: activeFiscalYear.id,
        fromDate: f.fromDate,
        toDate: f.toDate,
        search: f.search || '',
        vatFilter: f.vatFilter || 'all',
        // page: f.page,
        // limit: f.limit,
        page: isAll ? 1 : f.page,
        limit: isAll ? 10 : f.limit,   // server ignores when all=true
        all: isAll,                     // <-- sends true or false
        showPurchaseValue: f.showPurchaseValue,
        showSalesValue: f.showSalesValue
      };

      // GET /api/retailer/stock-status/by-company?...
      const response = await api.get('/api/retailer/stock-status/by-company', { params });

      // Controller wraps in { success, data }
      const body = response.data;
      if (body?.success) {
        setStockData(body.data);
      } else {
        setStockError(body?.error || 'Failed to load stock status.');
        setStockData(null);
      }
    } catch (err) {
      console.error('Error fetching stock status:', err);
      setStockError(
        err.response?.status === 401
          ? 'Session expired. Please login again.'
          : (err.response?.data?.error || err.response?.data?.message || 'Failed to load stock status.')
      );
      setStockData(null);
    } finally {
      setStockLoading(false);
    }
  };

  // useEffect(() => {
  //   if (activeTab === 'sales-report' && client && activeFiscalYear && !reportData && !reportLoading) {
  //     fetchSalesReport();
  //   }
  //   if (activeTab === 'purchase-report' && client && activeFiscalYear && !purchaseReportData && !purchaseReportLoading) {
  //     fetchPurchaseReport();
  //   }
  //   // eslint-disable-next-line react-hooks/exhaustive-deps
  // }, [activeTab, client, activeFiscalYear?.id]);

  useEffect(() => {
    if (activeTab === 'sales-report' && client && activeFiscalYear && !reportData && !reportLoading) {
      fetchSalesReport();
    }
    if (activeTab === 'purchase-report' && client && activeFiscalYear && !purchaseReportData && !purchaseReportLoading) {
      fetchPurchaseReport();
    }
    if (activeTab === 'stock-status' && client && activeFiscalYear && !stockData && !stockLoading) {
      fetchStockStatus();
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [activeTab, client, activeFiscalYear?.id]);

  // Helper function to add months to Nepali date
  const addMonthsToNepaliDate = (nepaliDateStr, months) => {
    try {
      if (!nepaliDateStr) return getCurrentNepaliDate();

      // Parse the Nepali date string (format: YYYY-MM-DD)
      const [year, month, day] = nepaliDateStr.split('-').map(Number);

      // Create Nepali date object (month is 0-indexed in the library)
      const nepaliDate = new NepaliDate(year, month - 1, day);

      // Get current values
      let currentYear = nepaliDate.getYear();
      let currentMonth = nepaliDate.getMonth(); // 0-indexed
      let currentDay = nepaliDate.getDate();

      // Calculate new month and year
      let newMonth = currentMonth + months;
      let newYear = currentYear;

      while (newMonth >= 12) {
        newMonth -= 12;
        newYear++;
      }

      // Create new date with new year and month
      let newNepaliDate = new NepaliDate(newYear, newMonth, currentDay);

      // Check if the date is valid (if day exceeds days in month)
      // If invalid, set to last day of the month
      if (newNepaliDate.getDate() !== currentDay) {
        // Set to last day of the month by going to next month and subtracting a day
        newNepaliDate = new NepaliDate(newYear, newMonth + 1, 0);
      }

      // Format as YYYY-MM-DD (month needs to be 1-indexed for output)
      const formattedDate = `${newNepaliDate.getYear()}-${String(newNepaliDate.getMonth() + 1).padStart(2, '0')}-${String(newNepaliDate.getDate()).padStart(2, '0')}`;

      console.log(`Nepali date calculation: ${nepaliDateStr} + ${months} months = ${formattedDate}`);
      return formattedDate;
    } catch (error) {
      console.error('Error adding months to Nepali date:', error);
      return nepaliDateStr || getCurrentNepaliDate();
    }
  };

  // Helper function to get current Nepali date
  const getCurrentNepaliDate = () => {
    try {
      const today = new NepaliDate();
      const formattedDate = `${today.getYear()}-${String(today.getMonth() + 1).padStart(2, '0')}-${String(today.getDate()).padStart(2, '0')}`;
      return formattedDate;
    } catch (error) {
      console.error('Error getting current Nepali date:', error);
      return new Date().toISOString().split('T')[0];
    }
  };

  const handleRenew = async () => {
    setIsRenewing(true);
    try {
      const token = localStorage.getItem('token');

      if (!token) {
        showToast('Authentication token not found. Please login again.', 'error');
        setIsRenewing(false);
        return;
      }

      let newRenewalDate;

      if (useCustomDate && customRenewalDate) {
        // Use custom date (should be in the company's date format)
        newRenewalDate = customRenewalDate;
        console.log('Using custom renewal date:', newRenewalDate);
      } else {
        // Calculate new renewal date based on company's date format
        const dateFormat = client?.dateFormat?.toLowerCase() || 'english';

        if (dateFormat === 'nepali') {
          // Get current renewal date or current date in Nepali
          let currentNepaliDate;

          // Check if there's an existing renewal date
          if (client.renewalDate && client.renewalDate !== 'N/A' && client.renewalDate !== '') {
            // If renewal date exists and is in Nepali format (YYYY-MM-DD and year > 2000)
            if (/^\d{4}-\d{2}-\d{2}$/.test(client.renewalDate) && parseInt(client.renewalDate.split('-')[0]) > 2000) {
              currentNepaliDate = client.renewalDate;
              console.log('Using existing Nepali renewal date:', currentNepaliDate);
            } else {
              currentNepaliDate = getCurrentNepaliDate();
              console.log('Using current Nepali date (existing date invalid):', currentNepaliDate);
            }
          } else {
            currentNepaliDate = getCurrentNepaliDate();
            console.log('Using current Nepali date (no existing date):', currentNepaliDate);
          }

          // Add months to Nepali date
          newRenewalDate = addMonthsToNepaliDate(currentNepaliDate, renewalMonths);
          console.log(`Calculated new Nepali renewal date: ${currentNepaliDate} + ${renewalMonths} months = ${newRenewalDate}`);
        } else {
          // English date format
          let currentDate;

          if (client.renewalDate && client.renewalDate !== 'N/A' && client.renewalDate !== '') {
            currentDate = new Date(client.renewalDate);
            console.log('Using existing English renewal date:', currentDate);
          } else {
            currentDate = new Date();
            console.log('Using current English date:', currentDate);
          }

          const newDate = new Date(currentDate);
          newDate.setMonth(newDate.getMonth() + renewalMonths);
          newRenewalDate = newDate.toISOString().split('T')[0];
          console.log(`Calculated new English renewal date: ${newRenewalDate}`);
        }
      }

      const payload = {
        monthsToAdd: renewalMonths,
        newRenewalDate: newRenewalDate
      };

      console.log('Sending renewal payload:', payload);

      const response = await api.post(
        `/client/clients/${id}/renew`,
        payload
      );

      if (response.data.success) {
        showToast(response.data.message || 'Subscription renewed successfully!', 'success');
        setShowRenewalModal(false);
        // Refresh client details
        await fetchClientDetails();
        // Reset form
        setRenewalMonths(12);
        setCustomRenewalDate('');
        setUseCustomDate(false);
      } else {
        showToast(response.data.message || 'Failed to renew subscription', 'error');
      }
    } catch (err) {
      console.error('Error renewing client:', err);
      if (err.response?.status === 401) {
        showToast('Session expired. Please login again.', 'error');
        localStorage.removeItem('token');
        setTimeout(() => navigate('/login'), 2000);
      } else {
        showToast(err.response?.data?.message || 'Network error. Please try again.', 'error');
      }
    } finally {
      setIsRenewing(false);
    }
  };

  const getClientStatus = (clientData) => {
    if (!clientData) return 'demo';
    if (!clientData.renewalDate) return 'demo';
    try {
      const renewalDate = new Date(clientData.renewalDate);
      const today = new Date();
      const daysUntilRenewal = Math.ceil((renewalDate - today) / (1000 * 60 * 60 * 24));

      if (renewalDate > today) {
        if (daysUntilRenewal <= 30) return 'expiring_soon';
        return 'active';
      } else {
        return 'inactive';
      }
    } catch {
      return 'demo';
    }
  };

  const getStatusBadge = (status) => {
    const badges = {
      active: { bg: 'success', icon: <CheckCircle size={14} className="me-1" />, text: 'Active' },
      inactive: { bg: 'danger', icon: <ExclamationCircle size={14} className="me-1" />, text: 'Inactive' },
      demo: { bg: 'info', icon: <InfoCircle size={14} className="me-1" />, text: 'Demo' },
      expiring_soon: { bg: 'warning', icon: <ClockHistory size={14} className="me-1" />, text: 'Expiring Soon' }
    };

    const config = badges[status] || badges.active;
    return (
      <Badge
        bg={config.bg}
        className="px-3 py-2 rounded-pill d-inline-flex align-items-center"
        style={{ fontSize: '0.8rem', fontWeight: '500' }}
      >
        {config.icon}
        {config.text}
      </Badge>
    );
  };

  const formatDisplayDate = (dateString) => {
    if (!dateString || dateString === 'N/A' || dateString === '') return 'Not set';

    try {
      const dateFormat = client?.dateFormat?.toLowerCase() || 'english';

      // Check if it's Nepali date (format: YYYY-MM-DD with year > 2000)
      if (dateFormat === 'nepali') {
        const [year, month, day] = dateString.split('-').map(Number);
        if (!year || !month || !day) return dateString;

        const nepaliDate = new NepaliDate(year, month - 1, day);
        const monthNames = ['Baisakh', 'Jestha', 'Ashad', 'Shrawan', 'Bhadra', 'Ashwin', 'Kartik', 'Mangsir', 'Poush', 'Magh', 'Falgun', 'Chaitra'];
        return `${year} ${monthNames[month - 1] || ''} ${day}`;
      } else {
        return new Date(dateString).toLocaleDateString('en-US', {
          year: 'numeric',
          month: 'long',
          day: 'numeric'
        });
      }
    } catch (error) {
      console.error('Error formatting date:', error);
      return dateString;
    }
  };

  const formatDate = (dateString) => {
    if (!dateString) return 'N/A';
    try {
      return format(new Date(dateString), 'MMM dd, yyyy');
    } catch {
      return dateString;
    }
  };

  const handleExport = async () => {
    setIsExporting(true);
    try {
      const exportData = {
        client: {
          name: client.name,
          email: client.email,
          phone: client.phone,
          address: `${client.address || ''}, ${client.city || ''}, ${client.state || ''}, ${client.country || ''}`,
          pan: client.pan,
          tradeType: client.tradeType,
          renewalDate: client.renewalDate,
          status: getClientStatus(client),
          createdAt: client.createdAt,
          dateFormat: client.dateFormat
        },
        owner: client.owner,
        stats: client.stats,
        exportedAt: new Date().toISOString()
      };

      const jsonStr = JSON.stringify(exportData, null, 2);
      const blob = new Blob([jsonStr], { type: 'application/json' });
      const url = URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = `client_${client.name || 'unknown'}_details_${new Date().toISOString().split('T')[0]}.json`;
      a.click();
      URL.revokeObjectURL(url);
      showToast('Client details exported successfully', 'success');
    } catch (err) {
      console.error('Error exporting client details:', err);
      showToast('Failed to export client details', 'error');
    } finally {
      setIsExporting(false);
    }
  };

  const handleExportSalesReportCsv = () => {
    if (!reportData?.rows?.length) {
      showToast('No data to export', 'warning');
      return;
    }

    const esc = (v) => v == null ? '' : `"${String(v).replace(/"/g, '""')}"`;
    const headers = [
      'BillNumber', 'Date', 'PaymentMode', 'Account', 'SubTotal', 'NonVatSales',
      'TaxableAmount', 'Discount', 'VatAmount', 'RoundOff', 'TotalAmount',
      'CashReceived', 'CashRemaining', 'SettlementStatus', 'IsVatExempt', 'ItemCount'
    ];

    const lines = [headers.join(',')];
    reportData.rows.forEach(r => {
      lines.push([
        esc(r.billNumber),
        esc(new Date(r.transactionDate).toISOString().split('T')[0]),
        esc(r.paymentMode),
        esc(r.accountName),
        Number(r.subTotal).toFixed(2),
        Number(r.nonVatSales).toFixed(2),
        Number(r.taxableAmount).toFixed(2),
        Number(r.discountAmount).toFixed(2),
        Number(r.vatAmount).toFixed(2),
        Number(r.roundOffAmount).toFixed(2),
        Number(r.totalAmount).toFixed(2),
        Number(r.cashReceivedAmount).toFixed(2),
        Number(r.cashRemainingAmount).toFixed(2),
        esc(r.cashSettlementStatus),
        r.isVatExempt ? 'Yes' : 'No',
        r.itemCount
      ].join(','));
    });

    // Summary row
    const s = reportData.summary || {};
    lines.push('');
    lines.push([
      'SUMMARY', '', '', '',
      Number(s.totalSubTotal || 0).toFixed(2),
      Number(s.totalNonVatSales || 0).toFixed(2),
      Number(s.totalTaxableAmount || 0).toFixed(2),
      Number(s.totalDiscount || 0).toFixed(2),
      Number(s.totalVatAmount || 0).toFixed(2),
      Number(s.totalRoundOff || 0).toFixed(2),
      Number(s.grandTotal || 0).toFixed(2),
      Number(s.totalCashReceived || 0).toFixed(2),
      Number(s.totalCashRemaining || 0).toFixed(2),
      '', '', ''
    ].join(','));

    const blob = new Blob([lines.join('\n')], { type: 'text/csv;charset=utf-8;' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = `sales_report_${client.name}_${reportFilters.fromDate}_to_${reportFilters.toDate}.csv`;
    a.click();
    URL.revokeObjectURL(url);
    showToast('Sales report exported', 'success');
  };

  const handleExportPurchaseReportCsv = () => {
    if (!purchaseReportData?.rows?.length) {
      showToast('No data to export', 'warning');
      return;
    }

    const esc = (v) => v == null ? '' : `"${String(v).replace(/"/g, '""')}"`;
    const headers = [
      'BillNumber', 'PartyBillNumber', 'Date', 'PaymentMode', 'Supplier',
      'SubTotal', 'NonVatPurchase', 'TaxableAmount', 'CCAmount', 'Discount',
      'VatAmount', 'RoundOff', 'TotalAmount', 'IsVatExempt', 'IsImport',
      'ImportCountry', 'CifValue', 'ItemCount'
    ];

    const lines = [headers.join(',')];
    purchaseReportData.rows.forEach(r => {
      lines.push([
        esc(r.billNumber),
        esc(r.partyBillNumber),
        new Date(r.date).toISOString().split('T')[0],
        esc(r.paymentMode),
        esc(r.accountName),
        Number(r.subTotal).toFixed(2),
        Number(r.nonVatPurchase).toFixed(2),
        Number(r.taxableAmount).toFixed(2),
        Number(r.totalCcAmount).toFixed(2),
        Number(r.discountAmount).toFixed(2),
        Number(r.vatAmount).toFixed(2),
        Number(r.roundOffAmount).toFixed(2),
        Number(r.totalAmount).toFixed(2),
        r.isVatExempt ? 'Yes' : 'No',
        r.isImport ? 'Yes' : 'No',
        esc(r.importCountry),
        r.cifValue != null ? Number(r.cifValue).toFixed(2) : '',
        r.itemCount
      ].join(','));
    });

    const s = purchaseReportData.summary || {};
    lines.push('');
    lines.push([
      'SUMMARY', '', '', '', '',
      Number(s.totalSubTotal || 0).toFixed(2),
      Number(s.totalNonVatPurchase || 0).toFixed(2),
      Number(s.totalTaxableAmount || 0).toFixed(2),
      Number(s.totalCcAmount || 0).toFixed(2),
      Number(s.totalDiscount || 0).toFixed(2),
      Number(s.totalVatAmount || 0).toFixed(2),
      Number(s.totalRoundOff || 0).toFixed(2),
      Number(s.grandTotal || 0).toFixed(2),
      '', '', '', '', ''
    ].join(','));

    const blob = new Blob([lines.join('\n')], { type: 'text/csv;charset=utf-8;' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = `purchase_report_${client.name}_${purchaseFilters.fromDate}_to_${purchaseFilters.toDate}.csv`;
    a.click();
    URL.revokeObjectURL(url);
    showToast('Purchase report exported', 'success');
  };

  const handleExportStockCsv = () => {
    if (!stockData?.items?.length) { showToast('No data to export', 'warning'); return; }

    const esc = (v) => v == null ? '' : `"${String(v).replace(/"/g, '""')}"`;
    const headers = [
      'Name', 'Code', 'Category', 'Unit', 'OpeningStock', 'TotalIn', 'TotalOut', 'Stock',
      'AvgPuPrice', 'AvgPrice', 'MinStock', 'MaxStock',
      ...(stockFilters.showPurchaseValue ? ['TotalStockValuePurchase'] : []),
      ...(stockFilters.showSalesValue ? ['TotalStockValueSales'] : [])
    ];
    const lines = [headers.join(',')];
    stockData.items.forEach(it => {
      lines.push([
        esc(it.name), esc(it.code), esc(it.category), esc(it.unit),
        Number(it.openingStock || 0).toFixed(3),
        Number(it.totalQtyIn || 0).toFixed(3),
        Number(it.totalQtyOut || 0).toFixed(3),
        Number(it.stock || 0).toFixed(3),
        Number(it.avgPuPrice || 0).toFixed(2),
        Number(it.avgPrice || 0).toFixed(2),
        it.minStock ?? '',
        it.maxStock ?? '',
        ...(stockFilters.showPurchaseValue ? [Number(it.totalStockValuePurchase || 0).toFixed(2)] : []),
        ...(stockFilters.showSalesValue ? [Number(it.totalStockValueSales || 0).toFixed(2)] : [])
      ].join(','));
    });
    const blob = new Blob([lines.join('\n')], { type: 'text/csv;charset=utf-8;' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = `stock_status_${client.name}_${stockFilters.fromDate}_to_${stockFilters.toDate}.csv`;
    a.click();
    URL.revokeObjectURL(url);
    showToast('Stock status exported', 'success');
  };

  const handlePrint = () => {
    const clientStatus = getClientStatus(client);
    const printWindow = window.open('', '_blank');
    printWindow.document.write(`
      <html>
        <head>
          <title>Client Details - ${client?.name || 'Client'}</title>
          <style>
            body { font-family: Arial, sans-serif; margin: 20px; }
            .header { text-align: center; margin-bottom: 30px; }
            .section { margin-bottom: 20px; }
            .section-title { background-color: #f2f2f2; padding: 10px; margin-bottom: 15px; }
            table { width: 100%; border-collapse: collapse; margin-bottom: 20px; }
            th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }
            th { background-color: #f2f2f2; }
            .footer { margin-top: 30px; text-align: center; font-size: 12px; color: #666; }
          </style>
        </head>
        <body>
          <div class="header">
            <h1>Client Details Report</h1>
            <p>Generated on: ${new Date().toLocaleString()}</p>
          </div>
          
          <div class="section">
            <h2 class="section-title">Basic Information</h2>
            <table>
              <tr><th>Client Name</th><td>${client?.name || 'N/A'}</td></tr>
              <tr><th>Email</th><td>${client?.email || 'N/A'}</td></tr>
              <tr><th>Phone</th><td>${client?.phone || 'N/A'}</td></tr>
              <tr><th>PAN</th><td>${client?.pan || 'N/A'}</td></tr>
              <tr><th>Trade Type</th><td>${client?.tradeType || 'N/A'}</td></tr>
              <tr><th>Status</th><td>${clientStatus}</td></tr>
              <tr><th>Renewal Date</th><td>${client?.renewalDate || 'N/A'}</td></tr>
              <tr><th>Date Format</th><td>${client?.dateFormat || 'English'}</td></tr>
            </table>
          </div>
          
          <div class="section">
            <h2 class="section-title">Address Information</h2>
            <p>${client?.address || ''}${client?.city ? ', ' + client.city : ''}${client?.state ? ', ' + client.state : ''}${client?.country ? ', ' + client.country : ''}</p>
          </div>
          
          ${client?.owner ? `
          <div class="section">
            <h2 class="section-title">Owner Information</h2>
            <table>
              <tr><th>Name</th><td>${client.owner.name || 'N/A'}</td></tr>
              <tr><th>Email</th><td>${client.owner.email || 'N/A'}</td></tr>
              <tr><th>Phone</th><td>${client.owner.phone || 'N/A'}</td></tr>
            </table>
          </div>
          ` : ''}
          
          <div class="section">
            <h2 class="section-title">Statistics</h2>
            <table>
              <tr><th>Total Users</th><td>${client?.stats?.totalUsers || 0}</td></tr>
              <tr><th>Total Fiscal Years</th><td>${client?.stats?.totalFiscalYears || 0}</td></tr>
              <tr><th>Total Account Groups</th><td>${client?.stats?.totalAccountGroups || 0}</td></tr>
            </table>
          </div>
          
          <div class="footer">
            <p>This report was generated from the Client Management System</p>
          </div>
        </body>
      </html>
    `);
    printWindow.document.close();
    printWindow.print();
    showToast('Print job sent', 'success');
  };

  const copyToClipboard = (text, field) => {
    if (!text) {
      showToast(`No ${field} to copy`, 'warning');
      return;
    }
    navigator.clipboard.writeText(text);
    showToast(`${field} copied to clipboard`, 'success');
  };

  if (loading) {
    return (
      <Container fluid className="py-5">
        <div className="d-flex justify-content-center align-items-center" style={{ minHeight: '60vh' }}>
          <div className="text-center">
            <Spinner animation="border" variant="primary" style={{ width: '3rem', height: '3rem' }} />
            <h4 className="mt-3 text-primary">Loading Client Details...</h4>
            <p className="text-muted">Fetching client information</p>
          </div>
        </div>
      </Container>
    );
  }

  if (error) {
    return (
      <Container fluid className="py-5">
        <Alert variant="danger" className="shadow-lg">
          <Alert.Heading>Error Loading Client Details</Alert.Heading>
          <p>{error}</p>
          <hr />
          <div className="d-flex justify-content-end gap-2">
            <Button variant="outline-secondary" onClick={() => navigate('/system-owner/clients')}>
              Back to Clients
            </Button>
            <Button variant="danger" onClick={fetchClientDetails}>
              Retry
            </Button>
          </div>
        </Alert>
      </Container>
    );
  }

  if (!client) {
    return (
      <Container fluid className="py-5">
        <Alert variant="warning" className="shadow-lg">
          <Alert.Heading>Client Not Found</Alert.Heading>
          <p>The client you're looking for doesn't exist or has been removed.</p>
          <hr />
          <Button variant="primary" onClick={() => navigate('/system-owner/clients')}>
            Back to Clients
          </Button>
        </Alert>
      </Container>
    );
  }

  const clientStatus = getClientStatus(client);

  return (
    <Container fluid className="client-details-container py-4">
      {/* Toast Container for notifications */}
      <ToastContainer position="top-end" className="p-3">
        <Toast
          show={showSuccessToast}
          onClose={() => setShowSuccessToast(false)}
          delay={3000}
          autohide
          className="shadow-lg"
        >
          <Toast.Header closeButton={false}>
            <strong className="me-auto">{toastType === 'success' ? 'Success' : 'Error'}</strong>
            <small>just now</small>
          </Toast.Header>
          <Toast.Body className={toastType === 'success' ? 'text-success' : 'text-danger'}>
            {toastMessage}
          </Toast.Body>
        </Toast>
      </ToastContainer>

      {/* Header Section */}
      <div className="d-flex justify-content-between align-items-start mb-4 flex-wrap gap-2">
        <div className="d-flex align-items-center gap-3">
          <Button
            variant="outline-secondary"
            onClick={() => navigate('/admin-clients')}
            className="d-flex align-items-center gap-2"
          >
            <ArrowLeft size={18} />
            Back
          </Button>

          <div>
            <h1 className="mb-1 display-6">{client.name || 'Unnamed Client'}</h1>
            <div className="d-flex align-items-center gap-3 flex-wrap">
              {getStatusBadge(clientStatus)}
              <span className="text-muted">
                <Building size={14} className="me-1" />
                {client.tradeType || 'Retailer'}
              </span>
              <span className="text-muted">
                <ClockHistory size={14} className="me-1" />
                Joined {formatDate(client.createdAt)}
              </span>
              <span className="text-muted">
                <Calendar size={14} className="me-1" />
                {client.dateFormat || 'English'} Calendar
              </span>
            </div>
          </div>
        </div>

        <div className="d-flex gap-2 flex-wrap">
          <OverlayTrigger placement="top" overlay={<Tooltip>Renew Subscription</Tooltip>}>
            <Button
              variant="success"
              onClick={() => setShowRenewalModal(true)}
            >
              <ArrowRepeat size={16} className="me-1" />
              Renew
            </Button>
          </OverlayTrigger>

          <OverlayTrigger placement="top" overlay={<Tooltip>Edit Client</Tooltip>}>
            <Button
              variant="outline-primary"
              onClick={() => navigate(`/system-owner/clients/${client.id}/edit`)}
            >
              <Pencil size={16} className="me-1" />
              Edit
            </Button>
          </OverlayTrigger>

          <OverlayTrigger placement="top" overlay={<Tooltip>Export Details</Tooltip>}>
            <Button
              variant="outline-secondary"
              onClick={handleExport}
              disabled={isExporting}
            >
              <Download size={16} className="me-1" />
              {isExporting ? 'Exporting...' : 'Export'}
            </Button>
          </OverlayTrigger>

          <OverlayTrigger placement="top" overlay={<Tooltip>Print Report</Tooltip>}>
            <Button variant="outline-secondary" onClick={handlePrint}>
              <Printer size={16} />
            </Button>
          </OverlayTrigger>
        </div>
      </div>

      {/* Renewal Info Card */}
      <Card className="mb-4 border-0 shadow-sm">
        <Card.Body>
          <div className="d-flex justify-content-between align-items-center flex-wrap gap-2">
            <div className="d-flex align-items-center gap-3">
              <Calendar size={24} className="text-primary" />
              <div>
                <div className="text-muted small">Current Renewal Date</div>
                <h4 className="mb-0">{formatDisplayDate(client.renewalDate)}</h4>
                {client.dateFormat?.toLowerCase() === 'nepali' && (
                  <div className="text-muted small">(Nepali Calendar)</div>
                )}
              </div>
            </div>
            <Badge bg={clientStatus === 'active' ? 'success' : clientStatus === 'expiring_soon' ? 'warning' : 'danger'} className="px-3 py-2">
              {clientStatus === 'active' ? 'Active' : clientStatus === 'expiring_soon' ? 'Expiring Soon' : 'Expired'}
            </Badge>
          </div>
        </Card.Body>
      </Card>

      {/* Main Content Tabs */}
      <Card className="border-0 shadow-sm">
        <Card.Header className="bg-white border-0 p-0">
          <Nav variant="tabs" activeKey={activeTab} onSelect={(k) => setActiveTab(k)} className="px-3 pt-2">
            <Nav.Item>
              <Nav.Link eventKey="overview" className="d-flex align-items-center gap-2">
                <Building size={16} />
                Overview
              </Nav.Link>
            </Nav.Item>
            <Nav.Item>
              <Nav.Link eventKey="owner" className="d-flex align-items-center gap-2">
                <People size={16} />
                Owner Info
              </Nav.Link>
            </Nav.Item>
            <Nav.Item>
              <Nav.Link eventKey="fiscal-years" className="d-flex align-items-center gap-2">
                <Calendar size={16} />
                Fiscal Years
              </Nav.Link>
            </Nav.Item>
            <Nav.Item>
              <Nav.Link eventKey="attendance" className="d-flex align-items-center gap-2">
                <ClockHistory size={16} />
                Attendance Settings
              </Nav.Link>
            </Nav.Item>
            <Nav.Item>
              <Nav.Link eventKey="users" className="d-flex align-items-center gap-2">
                <People size={16} />
                Users
              </Nav.Link>
            </Nav.Item>
            <Nav.Item>
              <Nav.Link eventKey="settings" className="d-flex align-items-center gap-2">
                <Gear size={16} />
                Settings
              </Nav.Link>
            </Nav.Item>
            <Nav.Item>
              <Nav.Link eventKey="sales-report" className="d-flex align-items-center gap-2">
                <BarChart size={16} />
                Sales Report
              </Nav.Link>
            </Nav.Item>
            <Nav.Item>
              <Nav.Link eventKey="purchase-report" className="d-flex align-items-center gap-2">
                <GraphUp size={16} />
                Purchase Report
              </Nav.Link>
            </Nav.Item>

            <Nav.Item>
              <Nav.Link eventKey="stock-status" className="d-flex align-items-center gap-2">
                <GraphUp size={16} />
                Stock Status
              </Nav.Link>
            </Nav.Item>
          </Nav>
        </Card.Header>

        <Card.Body className="p-4">
          <Tab.Content>
            {/* Overview Tab */}
            <Tab.Pane eventKey="overview" active={activeTab === 'overview'}>
              <Row>
                <Col md={6}>
                  <h5 className="mb-3">Basic Information</h5>
                  <ListGroup variant="flush" className="border rounded">
                    <ListGroup.Item className="d-flex justify-content-between align-items-center flex-wrap">
                      <span className="text-muted">Company Name</span>
                      <strong>{client.name || 'N/A'}</strong>
                    </ListGroup.Item>
                    <ListGroup.Item className="d-flex justify-content-between align-items-center flex-wrap">
                      <span className="text-muted">Email Address</span>
                      <div>
                        <a href={`mailto:${client.email}`} className="text-decoration-none me-2">
                          {client.email || 'N/A'}
                        </a>
                        {client.email && (
                          <OverlayTrigger placement="top" overlay={<Tooltip>Copy Email</Tooltip>}>
                            <Button
                              variant="link"
                              size="sm"
                              className="p-0"
                              onClick={() => copyToClipboard(client.email, 'Email')}
                            >
                              <Copy size={14} />
                            </Button>
                          </OverlayTrigger>
                        )}
                      </div>
                    </ListGroup.Item>
                    <ListGroup.Item className="d-flex justify-content-between align-items-center flex-wrap">
                      <span className="text-muted">Phone Number</span>
                      <div>
                        <a href={`tel:${client.phone}`} className="text-decoration-none me-2">
                          {client.phone || 'N/A'}
                        </a>
                        {client.phone && (
                          <OverlayTrigger placement="top" overlay={<Tooltip>Copy Phone</Tooltip>}>
                            <Button
                              variant="link"
                              size="sm"
                              className="p-0"
                              onClick={() => copyToClipboard(client.phone, 'Phone')}
                            >
                              <Copy size={14} />
                            </Button>
                          </OverlayTrigger>
                        )}
                      </div>
                    </ListGroup.Item>
                    <ListGroup.Item className="d-flex justify-content-between align-items-center flex-wrap">
                      <span className="text-muted">PAN Number</span>
                      <div>
                        <span className="me-2">{client.pan || 'N/A'}</span>
                        {client.pan && (
                          <OverlayTrigger placement="top" overlay={<Tooltip>Copy PAN</Tooltip>}>
                            <Button
                              variant="link"
                              size="sm"
                              className="p-0"
                              onClick={() => copyToClipboard(client.pan, 'PAN')}
                            >
                              <Copy size={14} />
                            </Button>
                          </OverlayTrigger>
                        )}
                      </div>
                    </ListGroup.Item>
                    <ListGroup.Item className="d-flex justify-content-between align-items-center flex-wrap">
                      <span className="text-muted">Ward Number</span>
                      <strong>{client.ward || 'N/A'}</strong>
                    </ListGroup.Item>
                    <ListGroup.Item className="d-flex justify-content-between align-items-center flex-wrap">
                      <span className="text-muted">Date Format</span>
                      <strong>{client.dateFormat || 'English'}</strong>
                    </ListGroup.Item>
                  </ListGroup>
                </Col>

                <Col md={6}>
                  <h5 className="mb-3">Address Information</h5>
                  <ListGroup variant="flush" className="border rounded">
                    <ListGroup.Item>
                      <GeoAlt size={16} className="text-muted me-2" />
                      {client.address && (
                        <div>{client.address}</div>
                      )}
                      <div className="mt-1">
                        {client.city && <span>{client.city}, </span>}
                        {client.state && <span>{client.state}, </span>}
                        {client.country && <span>{client.country}</span>}
                        {!client.address && !client.city && !client.state && !client.country && (
                          <span className="text-muted">No address information available</span>
                        )}
                      </div>
                    </ListGroup.Item>
                  </ListGroup>

                  <h5 className="mb-3 mt-4">Business Features</h5>
                  <ListGroup variant="flush" className="border rounded">
                    <ListGroup.Item className="d-flex justify-content-between align-items-center">
                      <span>VAT Enabled</span>
                      <Badge bg={client.vatEnabled ? 'success' : 'secondary'}>
                        {client.vatEnabled ? 'Yes' : 'No'}
                      </Badge>
                    </ListGroup.Item>
                    <ListGroup.Item className="d-flex justify-content-between align-items-center">
                      <span>Store Management</span>
                      <Badge bg={client.storeManagement ? 'success' : 'secondary'}>
                        {client.storeManagement ? 'Enabled' : 'Disabled'}
                      </Badge>
                    </ListGroup.Item>
                    <ListGroup.Item>
                      <span>Notification Emails</span>
                      <div className="mt-2">
                        {client.notificationEmails?.length > 0 ? (
                          client.notificationEmails.map((email, idx) => (
                            <div key={idx} className="small mb-1">
                              <Envelope size={12} className="me-1" />
                              {email}
                            </div>
                          ))
                        ) : (
                          <span className="text-muted">No notification emails configured</span>
                        )}
                      </div>
                    </ListGroup.Item>
                  </ListGroup>
                </Col>
              </Row>
            </Tab.Pane>

            {/* Owner Info Tab */}
            <Tab.Pane eventKey="owner" active={activeTab === 'owner'}>
              {client.owner ? (
                <Row>
                  <Col md={6}>
                    <ListGroup variant="flush" className="border rounded">
                      <ListGroup.Item className="d-flex justify-content-between align-items-center flex-wrap">
                        <span className="text-muted">Owner Name</span>
                        <strong>{client.owner.name || 'N/A'}</strong>
                      </ListGroup.Item>
                      <ListGroup.Item className="d-flex justify-content-between align-items-center flex-wrap">
                        <span className="text-muted">Email</span>
                        <a href={`mailto:${client.owner.email}`} className="text-decoration-none">
                          {client.owner.email || 'N/A'}
                        </a>
                      </ListGroup.Item>
                      <ListGroup.Item className="d-flex justify-content-between align-items-center flex-wrap">
                        <span className="text-muted">Phone</span>
                        <a href={`tel:${client.owner.phone}`} className="text-decoration-none">
                          {client.owner.phone || 'N/A'}
                        </a>
                      </ListGroup.Item>
                    </ListGroup>
                  </Col>
                </Row>
              ) : (
                <Alert variant="info">No owner information available</Alert>
              )}
            </Tab.Pane>

            {/* Fiscal Years Tab */}
            <Tab.Pane eventKey="fiscal-years" active={activeTab === 'fiscal-years'}>
              {client.fiscalYears?.length > 0 ? (
                <Table responsive striped hover>
                  <thead>
                    <tr>
                      <th>Name</th>
                      <th>Start Date</th>
                      <th>End Date</th>
                      <th>Status</th>
                    </tr>
                  </thead>
                  <tbody>
                    {client.fiscalYears.map((fy) => (
                      <tr key={fy.id || Math.random()}>
                        <td><strong>{fy.name || 'N/A'}</strong></td>
                        <td>{fy.startDate ? formatDate(fy.startDate) : 'N/A'}</td>
                        <td>{fy.endDate ? formatDate(fy.endDate) : 'N/A'}</td>
                        <td>
                          {fy.isActive ? (
                            <Badge bg="success">Active</Badge>
                          ) : (
                            <Badge bg="secondary">Inactive</Badge>
                          )}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </Table>
              ) : (
                <Alert variant="info">No fiscal years configured</Alert>
              )}
            </Tab.Pane>

            {/* Attendance Settings Tab */}
            <Tab.Pane eventKey="attendance" active={activeTab === 'attendance'}>
              <Row>
                <Col md={6}>
                  <h5 className="mb-3">General Settings</h5>
                  <ListGroup variant="flush" className="border rounded mb-4">
                    <ListGroup.Item className="d-flex justify-content-between align-items-center">
                      <span>Geo-fencing Enabled</span>
                      <Badge bg={client.attendanceSettings?.geoFencingEnabled ? 'success' : 'secondary'}>
                        {client.attendanceSettings?.geoFencingEnabled ? 'Yes' : 'No'}
                      </Badge>
                    </ListGroup.Item>
                  </ListGroup>

                  <h5 className="mb-3">Working Hours</h5>
                  <ListGroup variant="flush" className="border rounded mb-4">
                    <ListGroup.Item className="d-flex justify-content-between align-items-center">
                      <span>Start Time</span>
                      <strong>{client.attendanceSettings?.workingHours?.startTime || '09:00'}</strong>
                    </ListGroup.Item>
                    <ListGroup.Item className="d-flex justify-content-between align-items-center">
                      <span>End Time</span>
                      <strong>{client.attendanceSettings?.workingHours?.endTime || '17:00'}</strong>
                    </ListGroup.Item>
                    <ListGroup.Item className="d-flex justify-content-between align-items-center">
                      <span>Grace Period</span>
                      <strong>{client.attendanceSettings?.workingHours?.gracePeriod || 15} minutes</strong>
                    </ListGroup.Item>
                  </ListGroup>
                </Col>

                <Col md={6}>
                  <h5 className="mb-3">Auto Clock-out</h5>
                  <ListGroup variant="flush" className="border rounded">
                    <ListGroup.Item className="d-flex justify-content-between align-items-center">
                      <span>Enabled</span>
                      <Badge bg={client.attendanceSettings?.autoClockOut?.enabled ? 'success' : 'secondary'}>
                        {client.attendanceSettings?.autoClockOut?.enabled ? 'Yes' : 'No'}
                      </Badge>
                    </ListGroup.Item>
                    {client.attendanceSettings?.autoClockOut?.enabled && (
                      <ListGroup.Item className="d-flex justify-content-between align-items-center">
                        <span>Auto Clock-out Time</span>
                        <strong>{client.attendanceSettings.autoClockOut.time || '17:00'}</strong>
                      </ListGroup.Item>
                    )}
                  </ListGroup>
                </Col>
              </Row>
            </Tab.Pane>

            {/* Users Tab */}
            <Tab.Pane eventKey="users" active={activeTab === 'users'}>
              {client.users?.length > 0 ? (
                <Table responsive striped hover>
                  <thead>
                    <tr>
                      <th>Name</th>
                      <th>Email</th>
                    </tr>
                  </thead>
                  <tbody>
                    {client.users.map((user) => (
                      <tr key={user.id || Math.random()}>
                        <td><strong>{user.name || 'N/A'}</strong></td>
                        <td><a href={`mailto:${user.email}`}>{user.email || 'N/A'}</a></td>
                      </tr>
                    ))}
                  </tbody>
                </Table>
              ) : (
                <Alert variant="info">No additional users have access to this client</Alert>
              )}
            </Tab.Pane>

            {/* Settings Tab */}
            <Tab.Pane eventKey="settings" active={activeTab === 'settings'}>
              {client.settings?.length > 0 ? (
                <Table responsive striped hover>
                  <thead>
                    <tr>
                      <th>Key</th>
                      <th>Value</th>
                    </tr>
                  </thead>
                  <tbody>
                    {client.settings.map((setting, idx) => (
                      <tr key={idx}>
                        <td><code>{setting.key || 'N/A'}</code></td>
                        <td>{setting.value || 'N/A'}</td>
                      </tr>
                    ))}
                  </tbody>
                </Table>
              ) : (
                <Alert variant="info">No custom settings configured</Alert>
              )}
            </Tab.Pane>

            {/* ================= SALES REPORT TAB ================= */}
            <Tab.Pane eventKey="sales-report" active={activeTab === 'sales-report'}>

              {/* Filter Bar */}
              <Card className="border-0 shadow-sm mb-3">
                <Card.Body>
                  <Row className="g-3 align-items-end">
                    <Col md={3}>
                      <Form.Label className="fw-bold small text-muted mb-1">From Date</Form.Label>
                      <Form.Control
                        type="date"
                        value={reportFilters.fromDate}
                        max={reportFilters.toDate || undefined}
                        onChange={(e) =>
                          setReportFilters(prev => ({ ...prev, fromDate: e.target.value }))
                        }
                      />
                    </Col>

                    <Col md={3}>
                      <Form.Label className="fw-bold small text-muted mb-1">To Date</Form.Label>
                      <Form.Control
                        type="date"
                        value={reportFilters.toDate}
                        min={reportFilters.fromDate || undefined}
                        onChange={(e) =>
                          setReportFilters(prev => ({ ...prev, toDate: e.target.value }))
                        }
                      />
                    </Col>

                    <Col md={2}>
                      <Form.Label className="fw-bold small text-muted mb-1">Payment Mode</Form.Label>
                      <Form.Select
                        value={reportFilters.paymentMode}
                        onChange={(e) =>
                          setReportFilters(prev => ({ ...prev, paymentMode: e.target.value }))
                        }
                      >
                        <option value="">All</option>
                        <option value="cash">Cash</option>
                        <option value="credit">Credit</option>
                      </Form.Select>
                    </Col>

                    <Col md={2}>
                      <Form.Label className="fw-bold small text-muted mb-1">VAT</Form.Label>
                      <Form.Select
                        value={reportFilters.isVatExempt}
                        onChange={(e) =>
                          setReportFilters(prev => ({ ...prev, isVatExempt: e.target.value }))
                        }
                      >
                        <option value="">All</option>
                        <option value="false">VAT Applied</option>
                        <option value="true">VAT Exempt</option>
                      </Form.Select>
                    </Col>

                    <Col md={2} className="d-flex gap-2">
                      <Button
                        variant="primary"
                        className="w-100"
                        onClick={() => fetchSalesReport()}
                        disabled={reportLoading || !activeFiscalYear}
                      >
                        {reportLoading ? (
                          <Spinner as="span" animation="border" size="sm" />
                        ) : (
                          <><Search className="me-1" size={14} /> Search</>
                        )}
                      </Button>
                    </Col>
                  </Row>

                  {/* Quick Range Buttons */}
                  <div className="mt-3 d-flex gap-2 flex-wrap">
                    <Button
                      size="sm" variant="outline-secondary"
                      onClick={() => {
                        const to = new Date().toISOString().split('T')[0];
                        const from = new Date(); from.setDate(from.getDate() - 6);
                        const f = { ...reportFilters, fromDate: from.toISOString().split('T')[0], toDate: to };
                        setReportFilters(f); fetchSalesReport(f);
                      }}
                    >Last 7 days</Button>
                    <Button
                      size="sm" variant="outline-secondary"
                      onClick={() => {
                        const to = new Date().toISOString().split('T')[0];
                        const from = new Date(); from.setDate(from.getDate() - 29);
                        const f = { ...reportFilters, fromDate: from.toISOString().split('T')[0], toDate: to };
                        setReportFilters(f); fetchSalesReport(f);
                      }}
                    >Last 30 days</Button>
                    <Button
                      size="sm" variant="outline-secondary"
                      onClick={() => {
                        const now = new Date();
                        const from = new Date(now.getFullYear(), now.getMonth(), 1).toISOString().split('T')[0];
                        const to = new Date(now.getFullYear(), now.getMonth() + 1, 0).toISOString().split('T')[0];
                        const f = { ...reportFilters, fromDate: from, toDate: to };
                        setReportFilters(f); fetchSalesReport(f);
                      }}
                    >This month</Button>
                    <Button
                      size="sm" variant="outline-secondary"
                      onClick={() => {
                        const now = new Date();
                        const from = new Date(now.getFullYear(), now.getMonth() - 1, 1).toISOString().split('T')[0];
                        const to = new Date(now.getFullYear(), now.getMonth(), 0).toISOString().split('T')[0];
                        const f = { ...reportFilters, fromDate: from, toDate: to };
                        setReportFilters(f); fetchSalesReport(f);
                      }}
                    >Last month</Button>
                  </div>

                  {!activeFiscalYear && (
                    <Alert variant="warning" className="mt-3 mb-0">
                      <ExclamationCircle className="me-2" size={16} />
                      No fiscal year is configured for this client. Add a fiscal year before generating reports.
                    </Alert>
                  )}
                  {activeFiscalYear && (
                    <div className="mt-2 small text-muted">
                      Using fiscal year: <strong>{activeFiscalYear.name}</strong>
                      {activeFiscalYear.startDate && activeFiscalYear.endDate && (
                        <> ({formatDate(activeFiscalYear.startDate)} → {formatDate(activeFiscalYear.endDate)})</>
                      )}
                    </div>
                  )}
                </Card.Body>
              </Card>

              {/* Error */}
              {reportError && (
                <Alert variant="danger" dismissible onClose={() => setReportError('')}>
                  <ExclamationCircle className="me-2" size={16} />
                  {reportError}
                </Alert>
              )}

              {/* Loading */}
              {reportLoading && (
                <div className="text-center py-5">
                  <Spinner animation="border" variant="primary" />
                  <p className="text-muted mt-2">Loading sales report...</p>
                </div>
              )}

              {/* Report */}
              {!reportLoading && reportData && (
                <>
                  {/* Summary Cards */}
                  <Row className="g-3 mb-3">
                    <Col md={3} sm={6}>
                      <Card className="border-0 shadow-sm h-100">
                        <Card.Body>
                          <div className="text-muted small">Total Bills</div>
                          <h3 className="mb-0">{reportData.summary?.billCount ?? 0}</h3>
                        </Card.Body>
                      </Card>
                    </Col>
                    <Col md={3} sm={6}>
                      <Card className="border-0 shadow-sm h-100">
                        <Card.Body>
                          <div className="text-muted small">Grand Total</div>
                          <h3 className="mb-0 text-primary">
                            {Number(reportData.summary?.grandTotal ?? 0).toLocaleString(undefined, { minimumFractionDigits: 2 })}
                          </h3>
                        </Card.Body>
                      </Card>
                    </Col>
                    <Col md={3} sm={6}>
                      <Card className="border-0 shadow-sm h-100">
                        <Card.Body>
                          <div className="text-muted small">Total VAT</div>
                          <h3 className="mb-0 text-success">
                            {Number(reportData.summary?.totalVatAmount ?? 0).toLocaleString(undefined, { minimumFractionDigits: 2 })}
                          </h3>
                        </Card.Body>
                      </Card>
                    </Col>
                    <Col md={3} sm={6}>
                      <Card className="border-0 shadow-sm h-100">
                        <Card.Body>
                          <div className="text-muted small">Discount</div>
                          <h3 className="mb-0 text-danger">
                            {Number(reportData.summary?.totalDiscount ?? 0).toLocaleString(undefined, { minimumFractionDigits: 2 })}
                          </h3>
                        </Card.Body>
                      </Card>
                    </Col>
                  </Row>

                  <Row className="g-3 mb-3">
                    <Col md={3} sm={6}>
                      <Card className="border-0 shadow-sm h-100">
                        <Card.Body>
                          <div className="text-muted small">Cash Sales</div>
                          <h4 className="mb-0 text-success">
                            {Number(reportData.summary?.cashSalesTotal ?? 0).toLocaleString(undefined, { minimumFractionDigits: 2 })}
                          </h4>
                        </Card.Body>
                      </Card>
                    </Col>
                    <Col md={3} sm={6}>
                      <Card className="border-0 shadow-sm h-100">
                        <Card.Body>
                          <div className="text-muted small">Credit Sales</div>
                          <h4 className="mb-0 text-warning">
                            {Number(reportData.summary?.creditSalesTotal ?? 0).toLocaleString(undefined, { minimumFractionDigits: 2 })}
                          </h4>
                        </Card.Body>
                      </Card>
                    </Col>
                    <Col md={3} sm={6}>
                      <Card className="border-0 shadow-sm h-100">
                        <Card.Body>
                          <div className="text-muted small">Cash Received</div>
                          <h4 className="mb-0">
                            {Number(reportData.summary?.totalCashReceived ?? 0).toLocaleString(undefined, { minimumFractionDigits: 2 })}
                          </h4>
                        </Card.Body>
                      </Card>
                    </Col>
                    <Col md={3} sm={6}>
                      <Card className="border-0 shadow-sm h-100">
                        <Card.Body>
                          <div className="text-muted small">Cash Pending</div>
                          <h4 className="mb-0 text-danger">
                            {Number(reportData.summary?.totalCashRemaining ?? 0).toLocaleString(undefined, { minimumFractionDigits: 2 })}
                          </h4>
                        </Card.Body>
                      </Card>
                    </Col>
                  </Row>

                  {/* Bills Table */}
                  <Card className="border-0 shadow-sm">
                    <Card.Header className="bg-white d-flex justify-content-between align-items-center">
                      <strong>
                        <FileText className="me-2" size={16} />
                        Bills ({reportData.rows?.length ?? 0})
                      </strong>
                      <Button
                        size="sm" variant="outline-secondary"
                        onClick={handleExportSalesReportCsv}
                        disabled={!reportData?.rows?.length}
                      >
                        <Download size={14} className="me-1" /> Export CSV
                      </Button>
                    </Card.Header>
                    <Card.Body className="p-0">
                      {reportData.rows?.length ? (
                        <div style={{ maxHeight: '500px', overflowY: 'auto' }}>
                          <Table responsive striped hover size="sm" className="mb-0">
                            <thead className="table-light" style={{ position: 'sticky', top: 0, zIndex: 1 }}>
                              <tr>
                                <th>Bill No</th>
                                <th>Date</th>
                                <th>Payment</th>
                                <th>Party</th>
                                <th className="text-end">Sub Total</th>
                                <th className="text-end">Discount</th>
                                <th className="text-end">VAT</th>
                                <th className="text-end">Total</th>
                                <th>Status</th>
                              </tr>
                            </thead>
                            <tbody>
                              {reportData.rows.map((r) => (
                                <tr key={r.billId}>
                                  <td><strong>{r.billNumber}</strong></td>
                                  <td>{formatDate(r.transactionDate)}</td>
                                  <td>
                                    <Badge bg={r.paymentMode?.toLowerCase() === 'cash' ? 'success' : 'warning'}>
                                      {r.paymentMode || 'N/A'}
                                    </Badge>
                                  </td>
                                  <td>{r.accountName || <span className="text-muted">—</span>}</td>
                                  <td className="text-end">{Number(r.subTotal).toFixed(2)}</td>
                                  <td className="text-end">{Number(r.discountAmount).toFixed(2)}</td>
                                  <td className="text-end">{Number(r.vatAmount).toFixed(2)}</td>
                                  <td className="text-end fw-bold">{Number(r.totalAmount).toFixed(2)}</td>
                                  <td>
                                    {r.cashSettlementStatus ? (
                                      <Badge bg={
                                        r.cashSettlementStatus === 'Received' ? 'success' :
                                          r.cashSettlementStatus === 'Partial' ? 'warning' :
                                            'secondary'
                                      }>
                                        {r.cashSettlementStatus}
                                      </Badge>
                                    ) : <span className="text-muted">—</span>}
                                  </td>
                                </tr>
                              ))}
                            </tbody>
                          </Table>
                        </div>
                      ) : (
                        <div className="text-center py-5 text-muted">
                          <FileText size={40} className="mb-2" />
                          <p className="mb-0">No sales found for the selected date range.</p>
                        </div>
                      )}
                    </Card.Body>
                  </Card>
                </>
              )}

              {!reportLoading && !reportData && !reportError && (
                <div className="text-center py-5 text-muted">
                  <BarChart size={40} className="mb-2" />
                  <p className="mb-0">Select a date range and click <strong>Search</strong> to view the sales report.</p>
                </div>
              )}
            </Tab.Pane>

            <Tab.Pane eventKey="purchase-report" active={activeTab === 'purchase-report'}>

              {/* Filter Bar */}
              <Card className="border-0 shadow-sm mb-3">
                <Card.Body>
                  <Row className="g-3 align-items-end">
                    <Col md={3}>
                      <Form.Label className="fw-bold small text-muted mb-1">From Date</Form.Label>
                      <Form.Control
                        type="date"
                        value={purchaseFilters.fromDate}
                        max={purchaseFilters.toDate || undefined}
                        onChange={(e) => setPurchaseFilters(p => ({ ...p, fromDate: e.target.value }))}
                      />
                    </Col>
                    <Col md={3}>
                      <Form.Label className="fw-bold small text-muted mb-1">To Date</Form.Label>
                      <Form.Control
                        type="date"
                        value={purchaseFilters.toDate}
                        min={purchaseFilters.fromDate || undefined}
                        onChange={(e) => setPurchaseFilters(p => ({ ...p, toDate: e.target.value }))}
                      />
                    </Col>
                    <Col md={2}>
                      <Form.Label className="fw-bold small text-muted mb-1">Payment Mode</Form.Label>
                      <Form.Select
                        value={purchaseFilters.paymentMode}
                        onChange={(e) => setPurchaseFilters(p => ({ ...p, paymentMode: e.target.value }))}
                      >
                        <option value="">All</option>
                        <option value="cash">Cash</option>
                        <option value="credit">Credit</option>
                      </Form.Select>
                    </Col>
                    <Col md={2}>
                      <Form.Label className="fw-bold small text-muted mb-1">Type</Form.Label>
                      <Form.Select
                        value={purchaseFilters.isImport}
                        onChange={(e) => setPurchaseFilters(p => ({ ...p, isImport: e.target.value }))}
                      >
                        <option value="">All</option>
                        <option value="false">Local</option>
                        <option value="true">Import</option>
                      </Form.Select>
                    </Col>
                    <Col md={2}>
                      <Button
                        variant="primary" className="w-100"
                        onClick={() => fetchPurchaseReport()}
                        disabled={purchaseReportLoading || !activeFiscalYear}
                      >
                        {purchaseReportLoading
                          ? <Spinner as="span" animation="border" size="sm" />
                          : <><Search className="me-1" size={14} /> Search</>}
                      </Button>
                    </Col>
                  </Row>

                  <div className="mt-3 d-flex gap-2 flex-wrap">
                    {[
                      { label: 'Last 7 days', days: 6 },
                      { label: 'Last 30 days', days: 29 }
                    ].map(q => (
                      <Button
                        key={q.label} size="sm" variant="outline-secondary"
                        onClick={() => {
                          const to = new Date().toISOString().split('T')[0];
                          const from = new Date(); from.setDate(from.getDate() - q.days);
                          const f = { ...purchaseFilters, fromDate: from.toISOString().split('T')[0], toDate: to };
                          setPurchaseFilters(f); fetchPurchaseReport(f);
                        }}
                      >{q.label}</Button>
                    ))}
                    <Button size="sm" variant="outline-secondary" onClick={() => {
                      const now = new Date();
                      const from = new Date(now.getFullYear(), now.getMonth(), 1).toISOString().split('T')[0];
                      const to = new Date(now.getFullYear(), now.getMonth() + 1, 0).toISOString().split('T')[0];
                      const f = { ...purchaseFilters, fromDate: from, toDate: to };
                      setPurchaseFilters(f); fetchPurchaseReport(f);
                    }}>This month</Button>
                  </div>

                  {!activeFiscalYear && (
                    <Alert variant="warning" className="mt-3 mb-0">
                      <ExclamationCircle className="me-2" size={16} />
                      No fiscal year configured for this client.
                    </Alert>
                  )}
                  {activeFiscalYear && (
                    <div className="mt-2 small text-muted">
                      Using fiscal year: <strong>{activeFiscalYear.name}</strong>
                    </div>
                  )}
                </Card.Body>
              </Card>

              {purchaseReportError && (
                <Alert variant="danger" dismissible onClose={() => setPurchaseReportError('')}>
                  <ExclamationCircle className="me-2" size={16} /> {purchaseReportError}
                </Alert>
              )}

              {purchaseReportLoading && (
                <div className="text-center py-5">
                  <Spinner animation="border" variant="primary" />
                  <p className="text-muted mt-2">Loading purchase report...</p>
                </div>
              )}

              {!purchaseReportLoading && purchaseReportData && (
                <>
                  <Row className="g-3 mb-3">
                    <Col md={3} sm={6}><Card className="border-0 shadow-sm h-100"><Card.Body>
                      <div className="text-muted small">Total Bills</div>
                      <h3 className="mb-0">{purchaseReportData.summary?.billCount ?? 0}</h3>
                    </Card.Body></Card></Col>
                    <Col md={3} sm={6}><Card className="border-0 shadow-sm h-100"><Card.Body>
                      <div className="text-muted small">Grand Total</div>
                      <h3 className="mb-0 text-primary">
                        {Number(purchaseReportData.summary?.grandTotal ?? 0).toLocaleString(undefined, { minimumFractionDigits: 2 })}
                      </h3>
                    </Card.Body></Card></Col>
                    <Col md={3} sm={6}><Card className="border-0 shadow-sm h-100"><Card.Body>
                      <div className="text-muted small">Total VAT</div>
                      <h3 className="mb-0 text-success">
                        {Number(purchaseReportData.summary?.totalVatAmount ?? 0).toLocaleString(undefined, { minimumFractionDigits: 2 })}
                      </h3>
                    </Card.Body></Card></Col>
                    <Col md={3} sm={6}><Card className="border-0 shadow-sm h-100"><Card.Body>
                      <div className="text-muted small">Import vs Local</div>
                      <div className="small">
                        Import: <strong>{Number(purchaseReportData.summary?.importTotal ?? 0).toFixed(2)}</strong>
                      </div>
                      <div className="small">
                        Local: <strong>{Number(purchaseReportData.summary?.localTotal ?? 0).toFixed(2)}</strong>
                      </div>
                    </Card.Body></Card></Col>
                  </Row>

                  <Card className="border-0 shadow-sm">
                    <Card.Header className="bg-white d-flex justify-content-between align-items-center">
                      <strong>
                        <FileText className="me-2" size={16} />
                        Purchase Bills ({purchaseReportData.rows?.length ?? 0})
                      </strong>
                      <Button
                        size="sm" variant="outline-secondary"
                        onClick={handleExportPurchaseReportCsv}
                        disabled={!purchaseReportData?.rows?.length}
                      >
                        <Download size={14} className="me-1" /> Export CSV
                      </Button>
                    </Card.Header>
                    <Card.Body className="p-0">
                      {purchaseReportData.rows?.length ? (
                        <div style={{ maxHeight: '500px', overflowY: 'auto' }}>
                          <Table responsive striped hover size="sm" className="mb-0">
                            <thead className="table-light" style={{ position: 'sticky', top: 0, zIndex: 1 }}>
                              <tr>
                                <th>Bill No</th>
                                <th>Party Bill</th>
                                <th>Date</th>
                                <th>Payment</th>
                                <th>Supplier</th>
                                <th className="text-end">CC Amt</th>
                                <th className="text-end">Discount</th>
                                <th className="text-end">VAT</th>
                                <th className="text-end">Total</th>
                                <th>Type</th>
                              </tr>
                            </thead>
                            <tbody>
                              {purchaseReportData.rows.map(r => (
                                <tr key={r.billId}>
                                  <td><strong>{r.billNumber}</strong></td>
                                  <td>{r.partyBillNumber || <span className="text-muted">—</span>}</td>
                                  <td>{formatDate(r.date)}</td>
                                  <td>
                                    <Badge bg={r.paymentMode?.toLowerCase() === 'cash' ? 'success' : 'warning'}>
                                      {r.paymentMode || 'N/A'}
                                    </Badge>
                                  </td>
                                  <td>{r.accountName || <span className="text-muted">—</span>}</td>
                                  <td className="text-end">{Number(r.totalCcAmount).toFixed(2)}</td>
                                  <td className="text-end">{Number(r.discountAmount).toFixed(2)}</td>
                                  <td className="text-end">{Number(r.vatAmount).toFixed(2)}</td>
                                  <td className="text-end fw-bold">{Number(r.totalAmount).toFixed(2)}</td>
                                  <td>
                                    {r.isImport
                                      ? <Badge bg="info">Import{r.importCountry ? ` (${r.importCountry})` : ''}</Badge>
                                      : <Badge bg="secondary">Local</Badge>}
                                  </td>
                                </tr>
                              ))}
                            </tbody>
                          </Table>
                        </div>
                      ) : (
                        <div className="text-center py-5 text-muted">
                          <FileText size={40} className="mb-2" />
                          <p className="mb-0">No purchase bills found for the selected date range.</p>
                        </div>
                      )}
                    </Card.Body>
                  </Card>
                </>
              )}

              {!purchaseReportLoading && !purchaseReportData && !purchaseReportError && (
                <div className="text-center py-5 text-muted">
                  <GraphUp size={40} className="mb-2" />
                  <p className="mb-0">Select a date range and click <strong>Search</strong>.</p>
                </div>
              )}
            </Tab.Pane>

            <Tab.Pane eventKey="stock-status" active={activeTab === 'stock-status'}>

              {/* Filter bar */}
              <Card className="border-0 shadow-sm mb-3">
                <Card.Body>
                  <Row className="g-3 align-items-end">
                    <Col md={2}>
                      <Form.Label className="fw-bold small text-muted mb-1">From</Form.Label>
                      <Form.Control
                        type="date"
                        value={stockFilters.fromDate}
                        max={stockFilters.toDate || undefined}
                        onChange={(e) => setStockFilters(p => ({ ...p, fromDate: e.target.value, page: 1 }))}
                      />
                    </Col>
                    <Col md={2}>
                      <Form.Label className="fw-bold small text-muted mb-1">To</Form.Label>
                      <Form.Control
                        type="date"
                        value={stockFilters.toDate}
                        min={stockFilters.fromDate || undefined}
                        onChange={(e) => setStockFilters(p => ({ ...p, toDate: e.target.value, page: 1 }))}
                      />
                    </Col>
                    <Col md={3}>
                      <Form.Label className="fw-bold small text-muted mb-1">Search</Form.Label>
                      <Form.Control
                        type="text"
                        placeholder="Item name or code..."
                        value={stockFilters.search}
                        onChange={(e) => setStockFilters(p => ({ ...p, search: e.target.value, page: 1 }))}
                      />
                    </Col>
                    <Col md={2}>
                      <Form.Label className="fw-bold small text-muted mb-1">VAT</Form.Label>
                      <Form.Select
                        value={stockFilters.vatFilter}
                        onChange={(e) => setStockFilters(p => ({ ...p, vatFilter: e.target.value, page: 1 }))}
                      >
                        <option value="all">All</option>
                        <option value="13">13%</option>
                        <option value="0">Exempt</option>
                      </Form.Select>
                    </Col>
                    <Col md={2}>
                      <Form.Label className="fw-bold small text-muted mb-1">Rows per page</Form.Label>
                      <Form.Select
                        value={String(stockFilters.limit)}
                        onChange={(e) => {
                          const v = e.target.value;
                          const limit = v === 'all' ? 'all' : parseInt(v, 10);
                          setStockFilters(p => ({ ...p, limit, page: 1 }));
                        }}
                      >
                        <option value="10">10</option>
                        <option value="25">25</option>
                        <option value="50">50</option>
                        <option value="100">100</option>
                        <option value="all">All</option>
                      </Form.Select>
                    </Col>
                    <Col md={3} className="d-flex gap-2 align-items-end">
                      <Form.Check
                        type="switch"
                        id="showPurchaseValue"
                        label="Purchase Value"
                        checked={stockFilters.showPurchaseValue}
                        onChange={(e) => setStockFilters(p => ({ ...p, showPurchaseValue: e.target.checked }))}
                      />
                      <Form.Check
                        type="switch"
                        id="showSalesValue"
                        label="Sales Value"
                        checked={stockFilters.showSalesValue}
                        onChange={(e) => setStockFilters(p => ({ ...p, showSalesValue: e.target.checked }))}
                      />
                    </Col>


                  </Row>

                  <div className="mt-3 d-flex gap-2 align-items-center flex-wrap">
                    <Button
                      variant="primary"
                      onClick={() => fetchStockStatus()}
                      disabled={stockLoading || !activeFiscalYear}
                    >
                      {stockLoading
                        ? <Spinner as="span" animation="border" size="sm" />
                        : <><Search className="me-1" size={14} /> Apply</>}
                    </Button>
                    <Button
                      variant="outline-secondary"
                      onClick={() => {
                        const f = { ...stockFilters, fromDate: thirtyDaysAgoStr, toDate: todayStr, page: 1 };
                        setStockFilters(f); fetchStockStatus(f);
                      }}
                    >
                      Reset Range
                    </Button>
                    <Button
                      variant="outline-secondary"
                      onClick={() => {
                        const to = new Date().toISOString().split('T')[0];
                        const from = new Date(); from.setDate(from.getDate() - 6);
                        const f = { ...stockFilters, fromDate: from.toISOString().split('T')[0], toDate: to, page: 1 };
                        setStockFilters(f); fetchStockStatus(f);
                      }}
                    >Last 7 days</Button>
                    <Button
                      variant="outline-secondary"
                      onClick={() => {
                        const to = new Date().toISOString().split('T')[0];
                        const from = new Date(); from.setDate(from.getDate() - 29);
                        const f = { ...stockFilters, fromDate: from.toISOString().split('T')[0], toDate: to, page: 1 };
                        setStockFilters(f); fetchStockStatus(f);
                      }}
                    >Last 30 days</Button>

                    {activeFiscalYear && (
                      <span className="ms-auto small text-muted">
                        Fiscal Year: <strong>{activeFiscalYear.name}</strong>
                      </span>
                    )}
                  </div>
                </Card.Body>
              </Card>

              {stockError && (
                <Alert variant="danger" dismissible onClose={() => setStockError('')}>
                  <ExclamationCircle className="me-2" size={16} /> {stockError}
                </Alert>
              )}

              {!activeFiscalYear && (
                <Alert variant="warning">
                  <ExclamationCircle className="me-2" size={16} />
                  No fiscal year configured for this client.
                </Alert>
              )}

              {stockLoading && (
                <div className="text-center py-5">
                  <Spinner animation="border" variant="primary" />
                  <p className="text-muted mt-2">Loading stock status...</p>
                </div>
              )}

              {!stockLoading && stockData && (
                <>
                  {/* Summary cards */}
                  <Row className="g-3 mb-3">
                    <Col md={3} sm={6}>
                      <Card className="border-0 shadow-sm h-100"><Card.Body>
                        <div className="text-muted small">Total Items</div>
                        <h3 className="mb-0">{stockData.pagination?.total ?? 0}</h3>
                      </Card.Body></Card>
                    </Col>
                    <Col md={3} sm={6}>
                      <Card className="border-0 shadow-sm h-100"><Card.Body>
                        <div className="text-muted small">Current Stock (units)</div>
                        <h3 className="mb-0 text-primary">
                          {stockData.items
                            ?.reduce((sum, it) => sum + Number(it.stock || 0), 0)
                            .toLocaleString(undefined, { maximumFractionDigits: 3 }) ?? 0}
                        </h3>
                      </Card.Body></Card>
                    </Col>
                    <Col md={3} sm={6}>
                      <Card className="border-0 shadow-sm h-100"><Card.Body>
                        <div className="text-muted small">Stock Value (Purchase)</div>
                        <h4 className="mb-0 text-success">
                          {stockData.items
                            ?.reduce((s, it) => s + Number(it.totalStockValuePurchase || 0), 0)
                            .toLocaleString(undefined, { minimumFractionDigits: 2 }) ?? '0.00'}
                        </h4>
                      </Card.Body></Card>
                    </Col>
                    <Col md={3} sm={6}>
                      <Card className="border-0 shadow-sm h-100"><Card.Body>
                        <div className="text-muted small">Stock Value (Sales)</div>
                        <h4 className="mb-0 text-warning">
                          {stockData.items
                            ?.reduce((s, it) => s + Number(it.totalStockValueSales || 0), 0)
                            .toLocaleString(undefined, { minimumFractionDigits: 2 }) ?? '0.00'}
                        </h4>
                      </Card.Body></Card>
                    </Col>
                  </Row>

                  {/* Table */}
                  <Card className="border-0 shadow-sm">
                    <Card.Header className="bg-white d-flex justify-content-between align-items-center">
                      <strong>
                        <FileText className="me-2" size={16} />
                        Stock Items
                      </strong>
                      <div className="small text-muted">
                        {stockData.fromDate && stockData.toDate && (
                          <>From <strong>{formatDate(stockData.fromDate)}</strong> to <strong>{formatDate(stockData.toDate)}</strong></>
                        )}
                      </div>
                    </Card.Header>
                    <Card.Body className="p-0">
                      {stockData.items?.length ? (
                        <div style={{ maxHeight: '520px', overflowY: 'auto' }}>
                          <Table responsive striped hover size="sm" className="mb-0">
                            <thead className="table-light" style={{ position: 'sticky', top: 0, zIndex: 1 }}>
                              <tr>
                                <th>Item</th>
                                <th>Code</th>
                                <th>Category</th>
                                <th>Unit</th>
                                <th className="text-end">Opening</th>
                                <th className="text-end">In</th>
                                <th className="text-end">Out</th>
                                <th className="text-end">Stock</th>
                                <th className="text-end">Avg P.Price</th>
                                {stockFilters.showPurchaseValue && <th className="text-end">Purchase Value</th>}
                                {stockFilters.showSalesValue && <th className="text-end">Sales Value</th>}
                              </tr>
                            </thead>
                            <tbody>
                              {stockData.items.map(it => {
                                const low = it.minStock != null && it.stock < it.minStock;
                                return (
                                  <tr key={it.id}>
                                    <td><strong>{it.name}</strong></td>
                                    <td>{it.code || '—'}</td>
                                    <td>{it.category || <span className="text-muted">—</span>}</td>
                                    <td>{it.unit || <span className="text-muted">—</span>}</td>
                                    <td className="text-end">{Number(it.openingStock).toFixed(3)}</td>
                                    <td className="text-end text-success">{Number(it.totalQtyIn).toFixed(3)}</td>
                                    <td className="text-end text-danger">{Number(it.totalQtyOut).toFixed(3)}</td>
                                    <td className="text-end fw-bold">
                                      <span className={low ? 'text-danger' : ''}>
                                        {Number(it.stock).toFixed(3)}
                                      </span>
                                      {low && <Badge bg="danger" className="ms-1">Low</Badge>}
                                    </td>
                                    <td className="text-end">{Number(it.avgPuPrice).toFixed(2)}</td>
                                    {stockFilters.showPurchaseValue && (
                                      <td className="text-end">{Number(it.totalStockValuePurchase).toFixed(2)}</td>
                                    )}
                                    {stockFilters.showSalesValue && (
                                      <td className="text-end">{Number(it.totalStockValueSales).toFixed(2)}</td>
                                    )}
                                  </tr>
                                );
                              })}
                            </tbody>
                          </Table>
                        </div>
                      ) : (
                        <div className="text-center py-5 text-muted">
                          <FileText size={40} className="mb-2" />
                          <p className="mb-0">No stock items found for the selected filters.</p>
                        </div>
                      )}
                    </Card.Body>
                  </Card>

                  {/* Pagination */}
                  {/* {stockData.pagination && stockData.pagination.pages > 1 && (
                    <div className="d-flex justify-content-between align-items-center mt-3">
                      <span className="small text-muted">
                        Page <strong>{stockData.pagination.current}</strong> of{' '}
                        <strong>{stockData.pagination.pages}</strong>
                      </span>
                      <div className="d-flex gap-2">
                        <Button
                          size="sm" variant="outline-secondary"
                          disabled={stockData.pagination.current <= 1 || stockLoading}
                          onClick={() => {
                            const f = { ...stockFilters, page: stockData.pagination.current - 1 };
                            setStockFilters(f); fetchStockStatus(f);
                          }}
                        >Previous</Button>
                        <Button
                          size="sm" variant="outline-secondary"
                          disabled={stockData.pagination.current >= stockData.pagination.pages || stockLoading}
                          onClick={() => {
                            const f = { ...stockFilters, page: stockData.pagination.current + 1 };
                            setStockFilters(f); fetchStockStatus(f);
                          }}
                        >Next</Button>
                      </div>
                    </div>
                  )} */}

                  {/* Row count label */}
                  {stockData.items?.length > 0 && (
                    <div className="small text-muted mt-2">
                      Showing <strong>{stockData.items.length}</strong>
                      {stockFilters.limit !== 'all' && stockData.pagination?.total
                        ? <> of <strong>{stockData.pagination.total}</strong></>
                        : null} item(s)
                    </div>
                  )}

                  {/* Pagination (hidden when "All" is selected) */}
                  {stockFilters.limit !== 'all'
                    && stockData.pagination
                    && stockData.pagination.pages > 1 && (
                      <div className="d-flex justify-content-between align-items-center mt-3">
                        <span className="small text-muted">
                          Page <strong>{stockData.pagination.current}</strong> of{' '}
                          <strong>{stockData.pagination.pages}</strong>
                        </span>
                        <div className="d-flex gap-2">
                          <Button
                            size="sm" variant="outline-secondary"
                            disabled={stockData.pagination.current <= 1 || stockLoading}
                            onClick={() => {
                              const f = { ...stockFilters, page: stockData.pagination.current - 1 };
                              setStockFilters(f); fetchStockStatus(f);
                            }}
                          >Previous</Button>
                          <Button
                            size="sm" variant="outline-secondary"
                            disabled={stockData.pagination.current >= stockData.pagination.pages || stockLoading}
                            onClick={() => {
                              const f = { ...stockFilters, page: stockData.pagination.current + 1 };
                              setStockFilters(f); fetchStockStatus(f);
                            }}
                          >Next</Button>
                        </div>
                      </div>
                    )}
                </>
              )}

              {!stockLoading && !stockData && !stockError && activeFiscalYear && (
                <div className="text-center py-5 text-muted">
                  <GraphUp size={40} className="mb-2" />
                  <p className="mb-0">Select a date range and click <strong>Apply</strong>.</p>
                </div>
              )}
            </Tab.Pane>
          </Tab.Content>
        </Card.Body>
      </Card>

      {/* Renewal Modal */}
      <Modal show={showRenewalModal} onHide={() => setShowRenewalModal(false)} centered size="lg">
        <Modal.Header closeButton>
          <Modal.Title>
            <ArrowRepeat className="me-2" size={20} />
            Renew Subscription - {client.name}
          </Modal.Title>
        </Modal.Header>
        <Modal.Body>
          <Alert variant="info">
            <InfoCircle className="me-2" size={16} />
            Current renewal date: <strong>{formatDisplayDate(client.renewalDate)}</strong>
            {client.dateFormat?.toLowerCase() === 'nepali' && (
              <div className="mt-1 small text-muted">
                (Nepali Calendar - Format: YYYY-MM-DD)
              </div>
            )}
          </Alert>

          <Form>
            <Form.Group className="mb-4">
              <Form.Label className="fw-bold">Renewal Type</Form.Label>
              <div className="d-flex gap-3 flex-wrap">
                <Form.Check
                  type="radio"
                  label="Add months to current date"
                  name="renewalType"
                  id="addMonths"
                  checked={!useCustomDate}
                  onChange={() => setUseCustomDate(false)}
                />
                <Form.Check
                  type="radio"
                  label="Set custom renewal date"
                  name="renewalType"
                  id="customDate"
                  checked={useCustomDate}
                  onChange={() => setUseCustomDate(true)}
                />
              </div>
            </Form.Group>

            {!useCustomDate ? (
              <Form.Group className="mb-3">
                <Form.Label className="fw-bold">Add Months</Form.Label>
                <Form.Select
                  value={renewalMonths}
                  onChange={(e) => setRenewalMonths(parseInt(e.target.value))}
                  ref={renewalMonthsRef}
                >
                  <option value={3}>3 months</option>
                  <option value={6}>6 months</option>
                  <option value={12}>12 months (1 year)</option>
                  <option value={18}>18 months</option>
                  <option value={24}>24 months (2 years)</option>
                  <option value={36}>36 months (3 years)</option>
                </Form.Select>
                <Form.Text className="text-muted">
                  Subscription will be extended by {renewalMonths} months from current {client.dateFormat?.toLowerCase() === 'nepali' ? 'Nepali' : 'English'} date
                </Form.Text>
              </Form.Group>
            ) : (
              <Form.Group className="mb-3">
                <Form.Label className="fw-bold">
                  Custom Renewal Date ({client.dateFormat?.toLowerCase() === 'nepali' ? 'Nepali Calendar' : 'English Calendar'})
                </Form.Label>
                <Form.Control
                  type={client.dateFormat?.toLowerCase() === 'nepali' ? 'text' : 'date'}
                  value={customRenewalDate}
                  onChange={(e) => setCustomRenewalDate(e.target.value)}
                  placeholder={client.dateFormat?.toLowerCase() === 'nepali' ? 'YYYY-MM-DD (e.g., 2084-04-12)' : 'YYYY-MM-DD'}
                  ref={customDateRef}
                />
                <Form.Text className="text-muted">
                  {client.dateFormat?.toLowerCase() === 'nepali'
                    ? 'Enter the new renewal date in Nepali calendar format (YYYY-MM-DD). Example: 2084-04-12'
                    : 'Enter the new renewal date in English calendar format (YYYY-MM-DD)'}
                </Form.Text>
              </Form.Group>
            )}

            <Alert variant="warning" className="mt-3">
              <ExclamationCircle className="me-2" size={16} />
              <strong>Note:</strong> Renewing the subscription will update the renewal date and affect the client's status calculation.
            </Alert>
          </Form>
        </Modal.Body>
        <Modal.Footer>
          <Button variant="secondary" onClick={() => setShowRenewalModal(false)}>
            Cancel
          </Button>
          <Button
            variant="success"
            onClick={handleRenew}
            disabled={isRenewing || (useCustomDate && !customRenewalDate)}
          >
            {isRenewing ? (
              <>
                <Spinner as="span" animation="border" size="sm" className="me-2" />
                Processing...
              </>
            ) : (
              <>
                <ArrowRepeat className="me-2" size={16} />
                Confirm Renewal
              </>
            )}
          </Button>
        </Modal.Footer>
      </Modal>
    </Container>
  );
};

export default ClientDetails;