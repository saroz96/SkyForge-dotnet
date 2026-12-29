// import React, { useState, useEffect } from 'react';
// import { Link, useNavigate } from 'react-router-dom';
// import { FaBars, FaTimes } from 'react-icons/fa';
// import { BiSun, BiMoon } from 'react-icons/bi';
// import '../../stylesheet/retailer/Header.css';
// import { useAuth } from '../../context/AuthContext';
// import { useSelector } from 'react-redux';
// import axios from 'axios';
// import Footer from './Footer';
// import { usePageNotRefreshContext } from './PageNotRefreshContext';
// import AccountsModal from './accounts/AccountModal';

// const Header = () => {
//   const { logout, currentUser } = useAuth();
//   const { headerDraftSave, setHeaderDraftSave, clearHeaderDraft } = usePageNotRefreshContext();
//   const [showAccountsModal, setShowAccountsModal] = useState(false);

//   const [mobileMenuOpen, setMobileMenuOpen] = useState(false);
//   const [theme, setTheme] = useState('light');
//   const navigate = useNavigate();
//   const [loading, setLoading] = useState(!headerDraftSave);
//   const [user, setUser] = useState(headerDraftSave?.user || null);
//   const [companyData, setCompanyData] = useState(headerDraftSave?.companyData || {
//     name: '',
//     renewalDate: null
//   });
//   const [fiscalYear, setFiscalYear] = useState(headerDraftSave?.fiscalYear || null);
//   const [isFresh, setIsFresh] = useState(false);
//   const [error, setError] = useState('');

//   // Get current company from Redux store
//   const { currentCompany, userInfo } = useSelector((state) => state.auth);

//   // Create axios instance with auth header
//   const api = axios.create({
//     baseURL: process.env.REACT_APP_API_BASE_URL || '',
//     withCredentials: true,
//   });

//   // Add Authorization header to all requests
//   api.interceptors.request.use(config => {
//     const token = localStorage.getItem('token');
//     if (token) {
//       config.headers.Authorization = `Bearer ${token}`;
//     }
//     return config;
//   });

//   // Function to build query parameters for dashboard API
//   const buildDashboardApiParams = () => {
//     if (!currentCompany) return '';

//     const params = new URLSearchParams();

//     // Add company ID (with multiple fallbacks)
//     const companyId = currentCompany.id || currentCompany.Id || currentCompany._id;
//     if (companyId) {
//       params.append('companyId', companyId);
//     }

//     // Add company name (with multiple fallbacks)
//     const companyName = currentCompany.name || currentCompany.Name;
//     if (companyName) {
//       params.append('companyName', companyName);
//     }

//     // Add fiscal year if available
//     if (currentCompany.fiscalYear) {
//       const fiscalYearJson = JSON.stringify({
//         id: currentCompany.fiscalYear.id || currentCompany.fiscalYear.Id || '',
//         name: currentCompany.fiscalYear.name || currentCompany.fiscalYear.Name || '',
//         startDate: currentCompany.fiscalYear.startDate || currentCompany.fiscalYear.StartDate || '',
//         endDate: currentCompany.fiscalYear.endDate || currentCompany.fiscalYear.EndDate || '',
//         isActive: currentCompany.fiscalYear.isActive || currentCompany.fiscalYear.IsActive || false
//       });
//       params.append('fiscalYearJson', fiscalYearJson);
//     }

//     return params.toString();
//   };

//   // Fetch data from the single dashboard API
//   const fetchDashboardData = async () => {
//     try {
//       // If we don't have a current company, we can't fetch dashboard data
//       if (!currentCompany) {
//         console.log('No current company, cannot fetch dashboard data');
//         setLoading(false);
//         return;
//       }

//       // Build query parameters
//       const params = buildDashboardApiParams();
//       if (!params) {
//         console.log('No parameters for dashboard API');
//         setLoading(false);
//         return;
//       }

//       console.log('Fetching dashboard data with params:', params);

//       // Call the single dashboard API
//       const response = await api.get(`/api/retailer/retailerDashboard/indexv1?${params}`);

//       if (response.data.success) {
//         const dashboardData = response.data.data;
//         console.log('Dashboard data received:', dashboardData);

//         // Extract user info from dashboard response
//         const userData = dashboardData.user || {};

//         // Extract company info from dashboard response
//         const companyDataFromApi = {
//           name: dashboardData.company?.name || currentCompany.name || currentCompany.Name || '',
//           renewalDate: dashboardData.company?.renewalDate || null,
//           dateFormat: dashboardData.company?.dateFormat || 'English',
//           vatEnabled: dashboardData.company?.vatEnabled || false
//         };

//         // Extract fiscal year from dashboard response
//         const fiscalYearFromApi = dashboardData.fiscalYear;

//         // Update state with fresh data
//         setUser(userData);
//         setCompanyData(companyDataFromApi);
//         setFiscalYear(fiscalYearFromApi);
//         setIsFresh(true);
//         setLoading(false);

//         // Save to draft
//         setHeaderDraftSave({
//           user: userData,
//           companyData: companyDataFromApi,
//           fiscalYear: fiscalYearFromApi
//         });
//       } else {
//         throw new Error(response.data.error || 'Failed to fetch dashboard data');
//       }
//     } catch (err) {
//       console.error('Dashboard data fetch failed:', err);

//       // If we have headerDraftSave, use it
//       if (headerDraftSave) {
//         console.log('Using cached header data');
//         setLoading(false);
//       } else {
//         setError(err.response?.data?.error || 'Failed to fetch data');
//         setLoading(false);
//       }
//     }
//   };

//   // Initial data fetch
//   useEffect(() => {
//     if (!currentUser || !currentCompany) {
//       console.log('Waiting for user or company data...');
//       setLoading(false);
//       return;
//     }

//     // If we have draft data, show it immediately and fetch fresh in background
//     if (headerDraftSave) {
//       console.log('Using cached header data, fetching fresh in background');
//       setLoading(false);
//       fetchDashboardData().catch(e => console.log('Background update failed:', e));
//     }
//     // If no draft data, fetch fresh data
//     else {
//       console.log('Fetching fresh header data');
//       fetchDashboardData();
//     }

//     // Set up auto-refresh every 5 minutes
//     const interval = setInterval(fetchDashboardData, 300000);
//     return () => clearInterval(interval);
//   }, [currentUser, currentCompany]);

//   // Determine which data to display (prefer fresh data if available)
//   const displayUser = isFresh ? user : headerDraftSave?.user || user;
//   const displayCompanyData = isFresh ? companyData : headerDraftSave?.companyData || companyData;
//   const displayFiscalYear = isFresh ? fiscalYear : headerDraftSave?.fiscalYear || fiscalYear;

//   // Fallback: If we still don't have user data, use Redux userInfo
//   // const finalUser = displayUser || userInfo || currentUser || {};

//   // AFTER (fixed)
//   const finalUser = {
//     ...(currentUser || {}),
//     ...(userInfo || {}),
//     ...(displayUser || {}),
//     // Explicitly prefer the first NON-EMPTY name
//     name:
//       (displayUser?.name && displayUser.name.trim()) ||
//       (userInfo?.name && userInfo.name.trim()) ||
//       (currentUser?.name && currentUser.name.trim()) ||
//       '',
//   };

//   useEffect(() => {
//     document.documentElement.setAttribute('data-theme', theme);
//   }, [theme]);

//   // Close mobile menu when route changes
//   useEffect(() => {
//     const unlisten = navigate.listen?.(() => setMobileMenuOpen(false));
//     return () => unlisten?.();
//   }, [navigate]);

//   const toggleMobileMenu = () => {
//     setMobileMenuOpen(!mobileMenuOpen);
//   };

//   const toggleTheme = () => {
//     setTheme(theme === 'light' ? 'dark' : 'light');
//   };

//   const isAdminOrSupervisor = currentUser?.isAdmin || currentUser?.role === 'Supervisor' || finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Admin';

//   if (loading && !headerDraftSave) {
//     return (
//       <div className="header-container">
//         <div className="header">
//           <div className="header-row container-fluid" role="navigation">
//             <div className="header-right">
//               <div className="placeholder-glow">
//                 <div style={{ height: '60px', width: '100%' }}></div>
//               </div>
//             </div>
//           </div>
//         </div>
//       </div>
//     );
//   }
//   console.log('=== HEADER DEBUG ===');
//   console.log('headerDraftSave:', headerDraftSave);
//   console.log('headerDraftSave?.user:', headerDraftSave?.user);
//   console.log('user (local state):', user);
//   console.log('userInfo (Redux):', userInfo);
//   console.log('currentUser (AuthContext):', currentUser);
//   console.log('finalUser:', finalUser);
//   console.log('displayUser:', displayUser);
//   console.log('displayUser.name:', JSON.stringify(displayUser?.name));

//   // --- NEW DIAGNOSTIC LOGS ---
//   console.log('FULL displayUser object:', JSON.stringify(displayUser, null, 2));
//   console.log('FULL headerDraftSave.user:', JSON.stringify(headerDraftSave?.user, null, 2));
//   console.log('FULL userInfo (Redux):', JSON.stringify(userInfo, null, 2));
//   console.log('FULL currentUser (AuthContext):', JSON.stringify(currentUser, null, 2));
//   console.log('FULL user (local state):', JSON.stringify(user, null, 2));

//   // --- KEY INSPECTION (this is the most important one) ---
//   console.log('KEYS in displayUser:', displayUser ? Object.keys(displayUser) : 'null');
//   console.log('KEYS in userInfo:', userInfo ? Object.keys(userInfo) : 'null');
//   console.log('KEYS in currentUser:', currentUser ? Object.keys(currentUser) : 'null');
//   console.log('KEYS in headerDraftSave?.user:', headerDraftSave?.user ? Object.keys(headerDraftSave.user) : 'null');

//   // --- Check specific name field candidates ---
//   const nameCandidates = ['name', 'Name', 'username', 'userName', 'fullName', 'full_name', 'user_name', 'displayName'];
//   console.log('Name field values in displayUser:');
//   nameCandidates.forEach(field => {
//     console.log(`  displayUser?.${field} =`, JSON.stringify(displayUser?.[field]));
//   });
//   console.log('Name field values in userInfo:');
//   nameCandidates.forEach(field => {
//     console.log(`  userInfo?.${field} =`, JSON.stringify(userInfo?.[field]));
//   });
//   console.log('Name field values in currentUser:');
//   nameCandidates.forEach(field => {
//     console.log(`  currentUser?.${field} =`, JSON.stringify(currentUser?.[field]));
//   });

//   if (error && !headerDraftSave) {
//     return (
//       <div className="header-container">
//         <div className="header">
//           <div className="header-row container-fluid" role="navigation">
//             <div className="header-right">
//               <div className="alert alert-danger m-2">
//                 <i className="bi bi-exclamation-triangle-fill me-2"></i>
//                 {error}
//                 <button
//                   className="btn btn-sm btn-outline-danger ms-3"
//                   onClick={() => {
//                     setError(null);
//                     setLoading(true);
//                     setHeaderDraftSave(null);
//                     fetchDashboardData();
//                   }}
//                 >
//                   Retry
//                 </button>
//               </div>
//             </div>
//           </div>
//         </div>
//       </div>
//     );
//   }

//   const mainMenuContent = (
//     <ul className="main-menu">
//       <li className="menu-item">
//         <Link to="/retailerDashboard/indexv1" className="active" id="home">
//           Home
//         </Link>
//       </li>
//       {/* Accounts Menu */}
//       {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Sales' ||
//         finalUser?.role === 'Purchase' || finalUser?.role === 'Account' || finalUser?.isAdmin ||
//         finalUser?.menuPermissions?.get('AccountsHeader')) && (
//           <li className="menu-item dropdown">
//             <Link to="#" className="active">
//               Accounts
//             </Link>
//             <div className="sub-menu-wrapper slideInUp">
//               <ul className="sub-menu">
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Sales' ||
//                   finalUser?.role === 'Purchase' || finalUser?.role === 'Account' || finalUser?.isAdmin ||
//                   finalUser?.menuPermissions?.get('Account')) && (
//                     <li className="menu-item">
//                       <Link to="/retailer/accounts">Account</Link>
//                     </li>
//                   )}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' || finalUser?.isAdmin ||
//                   finalUser?.menuPermissions?.get('AccountGroup')) && (
//                     <li className="menu-item">
//                       <Link to="/retailer/account-group">Account Group</Link>
//                     </li>
//                   )}
//               </ul>
//             </div>
//           </li>
//         )}

//       {/* Items Menu */}
//       {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Sales' ||
//         finalUser?.role === 'Purchase' || finalUser?.role === 'Account' || finalUser?.isAdmin ||
//         finalUser?.menuPermissions?.get('itemsHeader')) && (
//           <li className="menu-item dropdown">
//             <Link to="#" className="active">
//               Items
//             </Link>
//             <div className="sub-menu-wrapper slideInUp">
//               <ul className="sub-menu">
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Sales' ||
//                   finalUser?.role === 'Purchase' || finalUser?.role === 'Account' || finalUser?.isAdmin ||
//                   finalUser?.menuPermissions?.get('createItem')) && (
//                     <li className="menu-item">
//                       <Link to="/retailer/items">Item</Link>
//                     </li>
//                   )}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Sales' ||
//                   finalUser?.role === 'Purchase' || finalUser?.role === 'Account' || finalUser?.isAdmin ||
//                   finalUser?.menuPermissions?.get('category')) && (
//                     <li className="menu-item">
//                       <Link to="/retailer/categories">Category</Link>
//                     </li>
//                   )}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Sales' ||
//                   finalUser?.role === 'Purchase' || finalUser?.role === 'Account' || finalUser?.isAdmin ||
//                   finalUser?.menuPermissions?.get('company')) && (
//                     <li className="menu-item">
//                       <Link to="/retailer/items-company">Company</Link>
//                     </li>
//                   )}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Sales' ||
//                   finalUser?.role === 'Purchase' || finalUser?.role === 'Account' || finalUser?.isAdmin ||
//                   finalUser?.menuPermissions?.get('unit')) && (
//                     <li className="menu-item">
//                       <Link to="/retailer/units">Unit</Link>
//                     </li>
//                   )}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Sales' ||
//                   finalUser?.role === 'Purchase' || finalUser?.role === 'Account' || finalUser?.isAdmin ||
//                   finalUser?.menuPermissions?.get('mainUnit')) && (
//                     <li className="menu-item">
//                       <Link to="/retailer/mainUnits">Main Unit</Link>
//                     </li>
//                   )}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Sales' ||
//                   finalUser?.role === 'Purchase' || finalUser?.role === 'Account' || finalUser?.isAdmin ||
//                   finalUser?.menuPermissions?.get('composition')) && (
//                     <li className="menu-item">
//                       <Link to="/retailer/compositions">Composition</Link>
//                     </li>
//                   )}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Sales' ||
//                   finalUser?.role === 'Purchase' || finalUser?.role === 'Account' || finalUser?.isAdmin ||
//                   finalUser?.menuPermissions?.get('composition')) && (
//                     <li className="menu-item">
//                       <Link to="/retailer/items/bulk-delete">Bulk Update</Link>
//                     </li>
//                   )}
//               </ul>
//             </div>
//           </li>
//         )}

//       {/* Sales Department Menu */}
//       {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Sales' || finalUser?.isAdmin ||
//         finalUser?.menuPermissions?.get('salesDepartment')) && (
//           <li className="menu-item dropdown">
//             <Link to="#" className="active">
//               Sales Department
//             </Link>
//             <div className="sub-menu-wrapper slideInUp">
//               <ul className="sub-menu">
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Sales' || finalUser?.isAdmin ||
//                   finalUser?.menuPermissions?.get('salesQuotation')) && (
//                     <li className="menu-item dropdown">
//                       <Link to="#">Sales Quotation</Link>
//                       <ul className="sub-menu">
//                         <li className="menu-item">
//                           <Link to="/retailer/sales-quotation">Add</Link>
//                         </li>
//                         <li className="menu-item">
//                           <Link to="/retailer/sales-quotation/finds">Edit</Link>
//                         </li>
//                         <li className="menu-item">
//                           <Link to="/retailer/sales-quotation/register">List</Link>
//                         </li>
//                       </ul>
//                     </li>
//                   )}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Sales' || finalUser?.isAdmin ||
//                   finalUser?.menuPermissions?.get('creditSales')) && (
//                     <li className="menu-item dropdown">
//                       <Link to="#">Sales</Link>
//                       <ul className="sub-menu">
//                         <li className="menu-item">
//                           <Link to="/retailer/sales">Add Sales</Link>
//                         </li>
//                         <li className="menu-item">
//                           <Link to="/retailer/sales-open">Add Sales Open</Link>
//                         </li>
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Sales' || finalUser?.isAdmin ||
//                           finalUser?.menuPermissions?.get('creditSalesModify')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/sales/finds">Edit Sales</Link>
//                             </li>
//                           )}
//                       </ul>
//                     </li>
//                   )}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Sales' || finalUser?.isAdmin ||
//                   finalUser?.menuPermissions?.get('creditSalesRtn')) && (
//                     <li className="menu-item dropdown">
//                       <Link to="#">Credit Sales Rtn</Link>
//                       <ul className="sub-menu">
//                         <li className="menu-item">
//                           <Link to="/retailer/sales-return">Add</Link>
//                         </li>
//                         <li className="menu-item">
//                           <Link to="/retailer/sales-return/finds">Edit</Link>
//                         </li>
//                       </ul>
//                     </li>
//                   )}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Sales' || finalUser?.isAdmin ||
//                   finalUser?.menuPermissions?.get('cashSalesRtn')) && (
//                     <li className="menu-item dropdown">
//                       <Link to="#">Cash Sales Rtn</Link>
//                       <ul className="sub-menu">
//                         <li className="menu-item">
//                           <Link to="/retailer/cash/sales-return">Add</Link>
//                         </li>
//                         <li className="menu-item">
//                           <Link to="/retailer/cash/sales-return/finds">Edit</Link>
//                         </li>
//                       </ul>
//                     </li>
//                   )}

//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Sales' ||
//                   finalUser?.role === 'Account' || finalUser?.isAdmin ||
//                   finalUser?.menuPermissions?.get('salesRtnRegister')) && (
//                     <li className="menu-item dropdown">
//                       <Link to="#">Register</Link>
//                       <ul className="sub-menu">
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Sales' || finalUser?.isAdmin ||
//                           finalUser?.menuPermissions?.get('salesRegister')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/sales-register">Sales Register</Link>
//                             </li>
//                           )}
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Sales' || finalUser?.isAdmin ||
//                           finalUser?.menuPermissions?.get('salesRtnRegister')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/sales-return/register">Sales Rtn Register</Link>
//                             </li>
//                           )}
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Sales' || finalUser?.isAdmin ||
//                           finalUser?.menuPermissions?.get('salesSummary')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/sales-summary">Sales Summary</Link>
//                             </li>
//                           )}
//                       </ul>
//                     </li>
//                   )}
//               </ul>
//             </div>
//           </li>
//         )}

//       {/* Purchase Department Menu */}
//       {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Purchase' ||
//         finalUser?.role === 'Account' || finalUser?.isAdmin ||
//         finalUser?.menuPermissions?.get('purchaseDepartment')) && (
//           <li className="menu-item dropdown">
//             <Link to="#" className="active">
//               Purchase Department
//             </Link>
//             <div className="sub-menu-wrapper slideInUp">
//               <ul className="sub-menu">
//                 {/* {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Purchase' ||
//                   finalUser?.role === 'Account' || finalUser?.isAdmin ||
//                   finalUser?.menuPermissions?.get('createPurchase')) && (
//                     <li className="menu-item dropdown">
//                       <Link to="#">Import Purchase</Link>
//                       <ul className="sub-menu">
//                         <li className="menu-item">
//                           <Link to="/retailer/import-purchase">Add</Link>
//                         </li>
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Purchase' ||
//                           finalUser?.role === 'Account' || finalUser?.isAdmin ||
//                           finalUser?.menuPermissions?.get('purchaseModify')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/purchase/finds">Edit</Link>
//                             </li>
//                           )}
//                       </ul>
//                     </li>
//                   )} */}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Purchase' ||
//                   finalUser?.role === 'Account' || finalUser?.isAdmin ||
//                   finalUser?.menuPermissions?.get('createPurchase')) && (
//                     <li className="menu-item dropdown">
//                       <Link to="#">Purchase</Link>
//                       <ul className="sub-menu">
//                         <li className="menu-item">
//                           <Link to="/retailer/purchase">Add</Link>
//                         </li>
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Purchase' ||
//                           finalUser?.role === 'Account' || finalUser?.isAdmin ||
//                           finalUser?.menuPermissions?.get('purchaseModify')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/purchase/finds">Edit</Link>
//                             </li>
//                           )}
//                       </ul>
//                     </li>
//                   )}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Purchase' ||
//                   finalUser?.isAdmin || finalUser?.menuPermissions?.get('createPurchaseRtn')) && (
//                     <li className="menu-item dropdown">
//                       <Link to="#">Purchase Return</Link>
//                       <ul className="sub-menu">
//                         <li className="menu-item">
//                           <Link to="/retailer/purchase-return">Add</Link>
//                         </li>
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Purchase' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('purchaseRtnModify')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/purchase-return/finds">Edit</Link>
//                             </li>
//                           )}
//                       </ul>
//                     </li>
//                   )}

//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Purchase' ||
//                   finalUser?.role === 'Account' || finalUser?.isAdmin ||
//                   finalUser?.menuPermissions?.get('createPurchase')) && (
//                     <li className="menu-item dropdown">
//                       <Link to="#">Register</Link>
//                       <ul className="sub-menu">
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Purchase' ||
//                           finalUser?.role === 'Account' || finalUser?.isAdmin ||
//                           finalUser?.menuPermissions?.get('purchaseRegister')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/purchase-register">Purchase Register</Link>
//                             </li>
//                           )}
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Purchase' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('purchaseRtnRegister')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/purchase-return/register">Purchase Rtn Register</Link>
//                             </li>
//                           )}
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Purchase' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('purchaseSummary')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/purchase-summary">Purchase Summary</Link>
//                             </li>
//                           )}
//                       </ul>
//                     </li>
//                   )}
//               </ul>
//             </div>
//           </li>
//         )}

//       {/* Inventory Menu */}
//       {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Purchase'
//         || finalUser?.role === 'Sales' || finalUser?.role === 'Account' ||
//         finalUser?.isAdmin || finalUser?.menuPermissions?.get('inventoryHeader')) && (
//           <li className="menu-item dropdown">
//             <Link to="#" className="active">
//               Inventory
//             </Link>
//             <div className="sub-menu-wrapper slideInUp">
//               <ul className="sub-menu">
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Purchase'
//                   || finalUser?.role === 'Sales' || finalUser?.role === 'Account' ||
//                   finalUser?.isAdmin || finalUser?.menuPermissions?.get('itemLedger')) && (
//                     <li className="menu-item">
//                       <Link to="/retailer/items-ledger">Item Ledger</Link>
//                     </li>
//                   )}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' ||
//                   finalUser?.isAdmin || finalUser?.menuPermissions?.get('createStockAdj')) && (
//                     <li className="menu-item dropdown">
//                       <Link to="#">Stock Adjustment</Link>
//                       <ul className="sub-menu">
//                         <li className="menu-item">
//                           <Link to="/retailer/stockAdjustments/new">Add</Link>
//                         </li>
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('stockAdjRegister')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/stockAdjustments/register">Stock Adj. Register</Link>
//                             </li>
//                           )}
//                       </ul>
//                     </li>
//                   )}
//                 {/*
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' ||
//                   finalUser?.isAdmin || finalUser?.menuPermissions?.get('storeRackSubHeader')) && (
//                     <li className="menu-item dropdown">
//                       <Link to="#">Store/Rack</Link>
//                       <ul className="sub-menu">
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('store')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/store/management">Store</Link>
//                             </li>
//                           )}
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('rack')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/rack/management">Rack</Link>
//                             </li>
//                           )}
//                       </ul>
//                     </li>
//                   )}
//                     */}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' ||
//                   finalUser?.isAdmin || finalUser?.menuPermissions?.get('stockStatus')) && (
//                     <li className="menu-item">
//                       <Link to="/retailer/stock-status">Stock Status</Link>
//                     </li>
//                   )}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Purchase' ||
//                   finalUser?.isAdmin || finalUser?.menuPermissions?.get('reorderLevel')) && (
//                     <li className="menu-item">
//                       <Link to="/retailer/items/reorder">Re Order Level</Link>
//                     </li>
//                   )}
//                 {/* {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Purchase' ||
//                   finalUser?.isAdmin || finalUser?.menuPermissions?.get('itemSalesReport')) && (
//                     <li className="menu-item">
//                       <Link to="/sold-items">Item Sales Report</Link>
//                     </li>
//                   )} */}
//               </ul>
//             </div>
//           </li>
//         )}

//       {/* Account Department Menu */}
//       {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Purchase' || finalUser?.role === 'Account' ||
//         finalUser?.isAdmin || finalUser?.menuPermissions?.get('accountDepartment')) && (
//           <li className="menu-item dropdown">
//             <Link to="#" className="active">
//               Account Department
//             </Link>
//             <div className="sub-menu-wrapper slideInUp">
//               <ul className="sub-menu">
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Purchase' || finalUser?.role === 'Account' ||
//                   finalUser?.isAdmin || finalUser?.menuPermissions?.get('payment')) && (
//                     <li className="menu-item dropdown">
//                       <Link to="#">Payment</Link>
//                       <ul className="sub-menu">
//                         <li className="menu-item">
//                           <Link to="/retailer/payments">Add</Link>
//                         </li>
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Purchase' || finalUser?.role === 'Account' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('paymentModify')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/payments/finds">Edit</Link>
//                             </li>
//                           )}
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Purchase' || finalUser?.role === 'Account' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('paymentRegister')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/payments/register">List</Link>
//                             </li>
//                           )}
//                       </ul>
//                     </li>
//                   )}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' ||
//                   finalUser?.isAdmin || finalUser?.menuPermissions?.get('receipt')) && (
//                     <li className="menu-item dropdown">
//                       <Link to="#">Receipt</Link>
//                       <ul className="sub-menu">
//                         <li className="menu-item">
//                           <Link to="/retailer/receipts">Add</Link>
//                         </li>
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('receiptModify')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/receipts/finds">Edit</Link>
//                             </li>
//                           )}
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('receiptRegister')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/receipts/register">List</Link>
//                             </li>
//                           )}
//                       </ul>
//                     </li>
//                   )}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' ||
//                   finalUser?.isAdmin || finalUser?.menuPermissions?.get('journal')) && (
//                     <li className="menu-item dropdown">
//                       <Link to="#">Journal</Link>
//                       <ul className="sub-menu">
//                         <li className="menu-item">
//                           <Link to="/retailer/journal">Add</Link>
//                         </li>
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('journalModify')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/journal/finds">Edit</Link>
//                             </li>
//                           )}
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('journalRegister')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/journal/register">List</Link>
//                             </li>
//                           )}
//                       </ul>
//                     </li>
//                   )}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' ||
//                   finalUser?.isAdmin || finalUser?.menuPermissions?.get('debitNote')) && (
//                     <li className="menu-item dropdown">
//                       <Link to="#">Debit Note</Link>
//                       <ul className="sub-menu">
//                         <li className="menu-item">
//                           <Link to="/retailer/debit-note">Add</Link>
//                         </li>
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('debitNoteModify')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/debit-note/finds">Edit</Link>
//                             </li>
//                           )}
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('debitNoteRegister')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/debit-note/register">List</Link>
//                             </li>
//                           )}
//                       </ul>
//                     </li>
//                   )}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' ||
//                   finalUser?.isAdmin || finalUser?.menuPermissions?.get('creditNote')) && (
//                     <li className="menu-item dropdown">
//                       <Link to="#">Credit Note</Link>
//                       <ul className="sub-menu">
//                         <li className="menu-item">
//                           <Link to="/retailer/credit-note">Add</Link>
//                         </li>
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('creditNoteModify')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/credit-note/finds">Edit</Link>
//                             </li>
//                           )}
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('creditNoteRegister')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/credit-note/register">List</Link>
//                             </li>
//                           )}
//                       </ul>
//                     </li>
//                   )}
//               </ul>
//             </div>
//           </li>
//         )}

//       {/* Outstanding Menu */}
//       {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' ||
//         finalUser?.isAdmin || finalUser?.menuPermissions?.get('outstandingHeader')) && (
//           <li className="menu-item dropdown">
//             <Link to="#" className="active">
//               Reports-Account
//             </Link>
//             <div className="sub-menu-wrapper slideInUp">
//               <ul className="sub-menu">
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' ||
//                   finalUser?.isAdmin || finalUser?.menuPermissions?.get('statements')) && (
//                     <li className="menu-item">
//                       <Link to="/retailer/audit/reports">Audit Reports</Link>
//                     </li>
//                   )}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' ||
//                   finalUser?.isAdmin || finalUser?.menuPermissions?.get('ageingSubHeader')) && (
//                     <li className="menu-item dropdown">
//                       <Link to="#">Ageing Reports</Link>
//                       <ul className="sub-menu">
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('ageingAllParty')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/ageing-report/all-accounts">All Party</Link>
//                             </li>
//                           )}
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('ageingDayWise')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/day-count-aging">Day Wise</Link>
//                             </li>
//                           )}
//                       </ul>
//                     </li>
//                   )}

//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' ||
//                   finalUser?.isAdmin || finalUser?.menuPermissions?.get('statements')) && (
//                     <li className="menu-item">
//                       <Link to="/retailer/statement">Statements</Link>
//                     </li>
//                   )}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' ||
//                   finalUser?.isAdmin || finalUser?.menuPermissions?.get('statements')) && (
//                     <li className="menu-item">
//                       <Link to="/retailer/day-book">Day Book</Link>
//                     </li>
//                   )}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' ||
//                   finalUser?.isAdmin || finalUser?.menuPermissions?.get('vatSummaryHeader')) && (
//                     <li className="menu-item dropdown">
//                       <Link to="#">VAT Reports</Link>
//                       <ul className="sub-menu">
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('salesVatRegister')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/sales-vat-report">Sales Vat Register</Link>
//                             </li>
//                           )}
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('salesRtnVatRegister')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/salesReturn-vat-report">Sales Return Register</Link>
//                             </li>
//                           )}
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('purchaseVatRegister')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/purchase-vat-report">Purchase Vat Register</Link>
//                             </li>
//                           )}
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('purchaseRtnVatRegister')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/purchaseReturn-vat-report">Purchase Return Register</Link>
//                             </li>
//                           )}
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('monthlyVatSummary')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/monthly-vat-summary">Monthly Vat Summary</Link>
//                             </li>
//                           )}
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('monthlyVatSummary')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/confirmation-of-vat">Confirmation of VAT</Link>
//                             </li>
//                           )}
//                       </ul>
//                     </li>
//                   )}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' ||
//                   finalUser?.isAdmin || finalUser?.menuPermissions?.get('reportsSubHeader')) && (
//                     <li className="menu-item dropdown">
//                       <Link to="#">Profitability Reports</Link>
//                       <ul className="sub-menu">
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('dailyProfitSaleAnalysis')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/daily-profit/sales-analysis">Daily Profit/Sale Analysis</Link>
//                             </li>
//                           )}
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('invoiceWiseProfitLoss')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/invoicewise/profitloss">Invoice Wise Profit & Loss</Link>
//                             </li>
//                           )}
//                       </ul>
//                     </li>
//                   )}

//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' ||
//                   finalUser?.isAdmin || finalUser?.menuPermissions?.get('reportsSubHeader')) && (
//                     <li className="menu-item dropdown">
//                       <Link to="#">MIS Reports</Link>
//                       <ul className="sub-menu">
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' || finalUser?.role === 'Account' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('partyTurnoverDetails')) && (
//                             <li className="menu-item">
//                               <Link to="/retailer/party-turnover-details">Party Turnover Details</Link>
//                             </li>
//                           )}
//                       </ul>
//                     </li>
//                   )}
//               </ul>
//             </div>
//           </li>
//         )}

//       {/* Configuration Menu */}
//       {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' ||
//         finalUser?.isAdmin || finalUser?.menuPermissions?.get('configurationHeader')) && (
//           <li className="menu-item dropdown">
//             <Link to="#" className="active">
//               Configuration
//             </Link>
//             <div className="sub-menu-wrapper slideInUp">
//               <ul className="sub-menu">
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' ||
//                   finalUser?.isAdmin || finalUser?.menuPermissions?.get('voucherConfiguration')) && (
//                     <li className="menu-item">
//                       <Link to="/retailer/voucherConfiguration">Voucher Configuration</Link>
//                     </li>
//                   )}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' ||
//                   finalUser?.isAdmin || finalUser?.menuPermissions?.get('changeFiscalYear')) && (
//                     <li className="menu-item">
//                       <Link to="/change-fiscal-year">Change Fiscal Year</Link>
//                     </li>
//                   )}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' ||
//                   finalUser?.isAdmin || finalUser?.menuPermissions?.get('existingFiscalYear')) && (
//                     <li className="menu-item">
//                       <Link to="/list-of-existing/fiscalYears">Existing Fiscal Year</Link>
//                     </li>
//                   )}
//                 {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' ||
//                   finalUser?.isAdmin || finalUser?.menuPermissions?.get('importExportSubHeader')) && (
//                     <li className="menu-item dropdown">
//                       <Link to="#">Import</Link>
//                       <ul className="sub-menu">
//                         {(finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Supervisor' ||
//                           finalUser?.isAdmin || finalUser?.menuPermissions?.get('itemsImport')) && (
//                             <>
//                               <li className="menu-item">
//                                 <Link to="/retailer/items-import">Items Import</Link>
//                               </li>
//                               <li className="menu-item">
//                                 <Link to="/retailer/accounts-import">Accounts Import</Link>
//                               </li>
//                             </>
//                           )}
//                       </ul>
//                     </li>
//                   )}
//               </ul>
//             </div>
//           </li>
//         )}

//       {/* User Profile Menu */}
//       <li className="menu-item dropdown">
//         <Link to="#" className="active">
//           <i className="bi bi-person" style={{ fontSize: '20px' }}></i>
//         </Link>
//         <div className="sub-menu-wrapper slideInUp">
//           <ul className="sub-menu">
//             {/* {isAdminOrSupervisor ? (
//               <li className="menu-item">
//                 <Link to={`/auth/users/view/${finalUser?._id || finalUser?.id}`}>
//                   {finalUser?.name || finalUser?.Name || 'User'}
//                 </Link>
//               </li>
//             ) : ( */}
//             <li className="menu-item">
//               <Link to={`/auth/users/view/${finalUser?._id || finalUser?.id}`}>
//                 {finalUser?.name || finalUser?.Name || 'User'}
//               </Link>
//             </li>
//             {/* )} */}
//             <li className="menu-item">
//               <Link to="/auth/user/change-password">Change Password</Link>
//             </li>
//             {isAdminOrSupervisor && (
//               <>
//                 <li className="menu-item">
//                   <Link to="/auth/admin/users/list">Users</Link>
//                 </li>

//                 <li className="menu-item">
//                   <Link to="/user-logs">Logs & Activity</Link>
//                 </li>
//               </>
//             )}
//             <li className="menu-item">
//               <Link to="/dashboard">My Company</Link>
//             </li>
//             <li className="menu-item">
//               <button
//                 onClick={logout}
//                 style={{ background: 'none', border: 'none', color: 'inherit', cursor: 'pointer' }}
//               >
//                 Logout
//               </button>
//             </li>
//           </ul>
//         </div>
//       </li>
//       {/* Theme Toggle */}
//       <li className="menu-item theme-toggle-container">
//         <div className="theme-toggle">
//           <button
//             id="theme-switcher"
//             className="btn btn-sm btn-outline-secondary"
//             onClick={toggleTheme}
//           >
//             {theme === 'light' ? <BiMoon /> : <BiSun />}
//           </button>
//         </div>
//       </li>
//     </ul>
//   );

//   return (
//     <div className='header-container'>
//       <Footer
//         currentCompanyName={displayCompanyData.name}
//         user={finalUser}
//         currentFiscalYear={displayFiscalYear}
//         company={displayCompanyData}
//       />
//       <header className="header">
//         <div className="header-row container-fluid" role="navigation">
//           <div className="header-right">
//             {/* Desktop Menu */}
//             <nav className="desktop-menu">
//               {mainMenuContent}
//             </nav>
//             {/* Mobile Menu Toggle */}
//             {/* Three dots (hamburger) */}
//             {!mobileMenuOpen && (
//               <button
//                 id="three-dots"
//                 className="mobile-toggler"
//                 onClick={toggleMobileMenu}
//                 aria-label="Open menu"
//               >
//                 <FaBars />
//               </button>
//             )}
//             {/* Cross (close) icon at the same place */}
//             {mobileMenuOpen && (
//               <button
//                 id="mobile-close"
//                 className="mobile-toggler"
//                 onClick={toggleMobileMenu}
//                 aria-label="Close menu"
//                 style={{
//                   position: 'absolute',
//                   top: 8, // match your .mobile-toggler margin
//                   right: 15,
//                   zIndex: 2003
//                 }}
//               >
//                 <FaTimes />
//               </button>
//             )}

//             {/* Accounts Modal */}
//             <AccountsModal
//               show={showAccountsModal}
//               onClose={() => setShowAccountsModal(false)}
//               onAccountCreated={(accountData) => {
//                 // Handle account creation if needed
//                 console.log('Account created:', accountData);
//               }}
//             />


//             {/* Mobile Menu */}
//             <nav className={`mobile-menu${mobileMenuOpen ? ' open' : ''}`}>
//               {mainMenuContent}
//             </nav>
//           </div>
//         </div>
//       </header>
//     </div>
//   );
// };

// export default Header;

//---------------------------------------------------------------end1

// import React, { useState, useEffect, useRef } from 'react';
// import { Link, useLocation } from 'react-router-dom';
// import {
//   FaBars, FaTimes, FaThLarge, FaSearch, FaPlus, FaUserCircle, FaChevronDown, FaHome,
// } from 'react-icons/fa';
// import { BiSun, BiMoon } from 'react-icons/bi';
// import '../../stylesheet/retailer/MegaMenu.css';
// import { useAuth } from '../../context/AuthContext';
// import { useSelector } from 'react-redux';
// import axios from 'axios';
// import Footer from './Footer';
// import { usePageNotRefreshContext } from './PageNotRefreshContext';
// import AccountsModal from './accounts/AccountModal';
// import { getVisibleMenu, QUICK_ACTIONS } from './menuConfig';

// // Created once, not on every render
// const api = axios.create({
//   baseURL: process.env.REACT_APP_API_BASE_URL || '',
//   withCredentials: true,
// });

// api.interceptors.request.use(config => {
//   const token = localStorage.getItem('token');
//   if (token) {
//     config.headers.Authorization = `Bearer ${token}`;
//   }
//   return config;
// });

// const readTheme = () => {
//   try {
//     return localStorage.getItem('theme') || 'light';
//   } catch {
//     return 'light';
//   }
// };

// const Header = () => {
//   const { logout, currentUser } = useAuth();
//   const { headerDraftSave, setHeaderDraftSave } = usePageNotRefreshContext();
//   const [showAccountsModal, setShowAccountsModal] = useState(false);

//   const [menuOpen, setMenuOpen] = useState(false);
//   const [userOpen, setUserOpen] = useState(false);
//   const [activeId, setActiveId] = useState(null);
//   const [query, setQuery] = useState('');
//   const [theme, setTheme] = useState(readTheme);
//   const { pathname } = useLocation();
//   const headerRef = useRef(null);
//   const searchRef = useRef(null);
//   const [loading, setLoading] = useState(!headerDraftSave);
//   const [user, setUser] = useState(headerDraftSave?.user || null);
//   const [companyData, setCompanyData] = useState(headerDraftSave?.companyData || {
//     name: '',
//     renewalDate: null
//   });
//   const [fiscalYear, setFiscalYear] = useState(headerDraftSave?.fiscalYear || null);
//   const [isFresh, setIsFresh] = useState(false);
//   const [error, setError] = useState('');

//   // Get current company from Redux store
//   const { currentCompany, userInfo } = useSelector((state) => state.auth);

//   // Function to build query parameters for dashboard API
//   const buildDashboardApiParams = () => {
//     if (!currentCompany) return '';

//     const params = new URLSearchParams();

//     // Add company ID (with multiple fallbacks)
//     const companyId = currentCompany.id || currentCompany.Id || currentCompany._id;
//     if (companyId) {
//       params.append('companyId', companyId);
//     }

//     // Add company name (with multiple fallbacks)
//     const companyName = currentCompany.name || currentCompany.Name;
//     if (companyName) {
//       params.append('companyName', companyName);
//     }

//     // Add fiscal year if available
//     if (currentCompany.fiscalYear) {
//       const fiscalYearJson = JSON.stringify({
//         id: currentCompany.fiscalYear.id || currentCompany.fiscalYear.Id || '',
//         name: currentCompany.fiscalYear.name || currentCompany.fiscalYear.Name || '',
//         startDate: currentCompany.fiscalYear.startDate || currentCompany.fiscalYear.StartDate || '',
//         endDate: currentCompany.fiscalYear.endDate || currentCompany.fiscalYear.EndDate || '',
//         isActive: currentCompany.fiscalYear.isActive || currentCompany.fiscalYear.IsActive || false
//       });
//       params.append('fiscalYearJson', fiscalYearJson);
//     }

//     return params.toString();
//   };

//   // Fetch data from the single dashboard API
//   const fetchDashboardData = async () => {
//     try {
//       // If we don't have a current company, we can't fetch dashboard data
//       if (!currentCompany) {
//         console.log('No current company, cannot fetch dashboard data');
//         setLoading(false);
//         return;
//       }

//       // Build query parameters
//       const params = buildDashboardApiParams();
//       if (!params) {
//         console.log('No parameters for dashboard API');
//         setLoading(false);
//         return;
//       }

//       console.log('Fetching dashboard data with params:', params);

//       // Call the single dashboard API
//       const response = await api.get(`/api/retailer/retailerDashboard/indexv1?${params}`);

//       if (response.data.success) {
//         const dashboardData = response.data.data;
//         console.log('Dashboard data received:', dashboardData);

//         // Extract user info from dashboard response
//         const userData = dashboardData.user || {};

//         // Extract company info from dashboard response
//         const companyDataFromApi = {
//           name: dashboardData.company?.name || currentCompany.name || currentCompany.Name || '',
//           renewalDate: dashboardData.company?.renewalDate || null,
//           dateFormat: dashboardData.company?.dateFormat || 'English',
//           vatEnabled: dashboardData.company?.vatEnabled || false
//         };

//         // Extract fiscal year from dashboard response
//         const fiscalYearFromApi = dashboardData.fiscalYear;

//         // Update state with fresh data
//         setUser(userData);
//         setCompanyData(companyDataFromApi);
//         setFiscalYear(fiscalYearFromApi);
//         setIsFresh(true);
//         setLoading(false);

//         // Save to draft
//         setHeaderDraftSave({
//           user: userData,
//           companyData: companyDataFromApi,
//           fiscalYear: fiscalYearFromApi
//         });
//       } else {
//         throw new Error(response.data.error || 'Failed to fetch dashboard data');
//       }
//     } catch (err) {
//       console.error('Dashboard data fetch failed:', err);

//       // If we have headerDraftSave, use it
//       if (headerDraftSave) {
//         console.log('Using cached header data');
//         setLoading(false);
//       } else {
//         setError(err.response?.data?.error || 'Failed to fetch data');
//         setLoading(false);
//       }
//     }
//   };

//   // Initial data fetch
//   useEffect(() => {
//     if (!currentUser || !currentCompany) {
//       console.log('Waiting for user or company data...');
//       setLoading(false);
//       return;
//     }

//     // If we have draft data, show it immediately and fetch fresh in background
//     if (headerDraftSave) {
//       console.log('Using cached header data, fetching fresh in background');
//       setLoading(false);
//       fetchDashboardData().catch(e => console.log('Background update failed:', e));
//     }
//     // If no draft data, fetch fresh data
//     else {
//       console.log('Fetching fresh header data');
//       fetchDashboardData();
//     }

//     // Set up auto-refresh every 5 minutes
//     const interval = setInterval(fetchDashboardData, 300000);
//     return () => clearInterval(interval);
//   }, [currentUser, currentCompany]);

//   // Determine which data to display (prefer fresh data if available)
//   const displayUser = isFresh ? user : headerDraftSave?.user || user;
//   const displayCompanyData = isFresh ? companyData : headerDraftSave?.companyData || companyData;
//   const displayFiscalYear = isFresh ? fiscalYear : headerDraftSave?.fiscalYear || fiscalYear;

//   // Fallback: If we still don't have user data, use Redux userInfo
//   // const finalUser = displayUser || userInfo || currentUser || {};

//   // AFTER (fixed)
//   const finalUser = {
//     ...(currentUser || {}),
//     ...(userInfo || {}),
//     ...(displayUser || {}),
//     // Explicitly prefer the first NON-EMPTY name
//     name:
//       (displayUser?.name && displayUser.name.trim()) ||
//       (userInfo?.name && userInfo.name.trim()) ||
//       (currentUser?.name && currentUser.name.trim()) ||
//       '',
//   };

//   useEffect(() => {
//     document.documentElement.setAttribute('data-theme', theme);
//     try {
//       localStorage.setItem('theme', theme);
//     } catch {
//       // storage blocked: theme just won't be remembered
//     }
//   }, [theme]);

//   // Close menus when the route changes
//   useEffect(() => {
//     setMenuOpen(false);
//     setUserOpen(false);
//     setQuery('');
//   }, [pathname]);

//   // Ctrl/Cmd + K opens menu search, Esc closes, click outside closes
//   useEffect(() => {
//     const onKeyDown = (e) => {
//       if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
//         e.preventDefault();
//         setMenuOpen(true);
//         setUserOpen(false);
//         setTimeout(() => searchRef.current?.focus(), 0);
//       }
//       if (e.key === 'Escape') {
//         setMenuOpen(false);
//         setUserOpen(false);
//       }
//     };
//     const onMouseDown = (e) => {
//       if (headerRef.current && !headerRef.current.contains(e.target)) {
//         setMenuOpen(false);
//         setUserOpen(false);
//       }
//     };
//     document.addEventListener('keydown', onKeyDown);
//     document.addEventListener('mousedown', onMouseDown);
//     return () => {
//       document.removeEventListener('keydown', onKeyDown);
//       document.removeEventListener('mousedown', onMouseDown);
//     };
//   }, []);

//   const isAdminOrSupervisor = currentUser?.isAdmin || currentUser?.role === 'Supervisor' || finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Admin';

//   if (loading && !headerDraftSave) {
//     return (
//       <div className="mm-header">
//         <div className="mm-bar" aria-busy="true" />
//       </div>
//     );
//   }

//   if (error && !headerDraftSave) {
//     return (
//       <div className="mm-header">
//         <div className="mm-bar">
//           <span className="mm-error">{error}</span>
//           <button
//             type="button"
//             className="mm-btn"
//             onClick={() => {
//               setError(null);
//               setLoading(true);
//               setHeaderDraftSave(null);
//               fetchDashboardData();
//             }}
//           >
//             Retry
//           </button>
//         </div>
//       </div>
//     );
//   }

//   const menu = getVisibleMenu(finalUser);
//   const active = menu.find((s) => s.id === activeId) || menu[0];

//   const allowedPaths = new Set(menu.flatMap((s) => s.groups.flatMap((g) => g.links.map((l) => l.to))));
//   const quickActions = QUICK_ACTIONS.filter((a) => allowedPaths.has(a.to));

//   const term = query.trim().toLowerCase();
//   const results = term
//     ? menu.flatMap((s) =>
//         s.groups.flatMap((g) =>
//           g.links
//             .filter((l) => `${s.title} ${g.title} ${l.label}`.toLowerCase().includes(term))
//             .map((l) => ({ ...l, context: `${s.title} / ${g.title}` }))
//         )
//       )
//     : [];

//   const closeAll = () => {
//     setMenuOpen(false);
//     setUserOpen(false);
//     setQuery('');
//   };

//   const openSearch = () => {
//     setMenuOpen(true);
//     setUserOpen(false);
//     setTimeout(() => searchRef.current?.focus(), 0);
//   };

//   const linkProps = (to) => ({
//     to,
//     onClick: closeAll,
//     className: `mm-link${pathname === to ? ' is-current' : ''}`,
//   });

//   return (
//     <div className="mm-header" ref={headerRef}>
//       {/* <Footer
//         currentCompanyName={displayCompanyData.name}
//         user={finalUser}
//         currentFiscalYear={displayFiscalYear}
//         company={displayCompanyData}
//       /> */}

//       <header className="mm-bar">
//         <Link to="/retailerDashboard/indexv1" className="mm-brand" onClick={closeAll}>
//           {displayCompanyData.name || 'Dashboard'}
//         </Link>

//         <Link
//           to="/retailerDashboard/indexv1"
//           onClick={closeAll}
//           className={`mm-btn mm-home${pathname === '/retailerDashboard/indexv1' ? ' is-active' : ''}`}
//         >
//           <FaHome /> <span>Home</span>
//         </Link>

//         <button
//           type="button"
//           className={`mm-btn mm-trigger${menuOpen ? ' is-active' : ''}`}
//           onClick={() => {
//             setMenuOpen(!menuOpen);
//             setUserOpen(false);
//           }}
//           aria-expanded={menuOpen}
//           aria-controls="mm-panel"
//         >
//           <span className="mm-desktop-icon"><FaThLarge /></span>
//           <span className="mm-mobile-icon">{menuOpen ? <FaTimes /> : <FaBars />}</span>
//           <span>Menu</span>
//         </button>

//         <nav className="mm-quick" aria-label="Quick actions">
//           {quickActions.map((a) => (
//             <Link key={a.to} to={a.to} onClick={closeAll} className="mm-chip">
//               <FaPlus /> {a.label}
//             </Link>
//           ))}
//         </nav>

//         <div className="mm-right">
//           <button type="button" className="mm-search-btn" onClick={openSearch} aria-label="Search menu">
//             <FaSearch /> <span>Search menu</span> <kbd>Ctrl K</kbd>
//           </button>

//           <button
//             type="button"
//             className="mm-btn"
//             onClick={() => setTheme(theme === 'light' ? 'dark' : 'light')}
//             aria-label="Toggle theme"
//           >
//             {theme === 'light' ? <BiMoon /> : <BiSun />}
//           </button>

//           <div className="mm-user">
//             <button
//               type="button"
//               className={`mm-btn${userOpen ? ' is-active' : ''}`}
//               onClick={() => {
//                 setUserOpen(!userOpen);
//                 setMenuOpen(false);
//               }}
//               aria-expanded={userOpen}
//             >
//               <FaUserCircle />
//               <span className="mm-user-name">{finalUser.name || finalUser.Name || 'User'}</span>
//               <FaChevronDown className="mm-caret" />
//             </button>

//             {userOpen && (
//               <div className="mm-dropdown">
//                 <Link {...linkProps(`/auth/users/view/${finalUser._id || finalUser.id}`)}>My Profile</Link>
//                 <Link {...linkProps('/auth/user/change-password')}>Change Password</Link>
//                 {isAdminOrSupervisor && (
//                   <>
//                     <Link {...linkProps('/auth/admin/users/list')}>Users</Link>
//                     <Link {...linkProps('/user-logs')}>Logs & Activity</Link>
//                   </>
//                 )}
//                 <Link {...linkProps('/dashboard')}>My Company</Link>
//                 <button type="button" className="mm-link mm-logout" onClick={logout}>
//                   Logout
//                 </button>
//               </div>
//             )}
//           </div>
//         </div>
//       </header>

//       {menuOpen && (
//         <div id="mm-panel" className="mm-panel">
//           <div className="mm-search">
//             <FaSearch />
//             <input
//               ref={searchRef}
//               type="search"
//               value={query}
//               onChange={(e) => setQuery(e.target.value)}
//               placeholder="Type to find a page, e.g. day book"
//               aria-label="Search menu"
//             />
//           </div>

//           {term ? (
//             <div className="mm-results">
//               {results.length === 0 && <p className="mm-empty">No page matches "{query}".</p>}
//               {results.map((l) => (
//                 <Link key={l.to} {...linkProps(l.to)}>
//                   {l.label}
//                   <small>{l.context}</small>
//                 </Link>
//               ))}
//             </div>
//           ) : (
//             <div className="mm-body">
//               <ul className="mm-rail">
//                 {menu.map((s) => (
//                   <li key={s.id}>
//                     <button
//                       type="button"
//                       className={active?.id === s.id ? 'is-active' : ''}
//                       onClick={() => setActiveId(s.id)}
//                       onMouseEnter={() => setActiveId(s.id)}
//                     >
//                       {s.title}
//                     </button>
//                   </li>
//                 ))}
//               </ul>

//               <div className="mm-columns">
//                 {active?.groups.map((g) => (
//                   <section key={g.title} className="mm-group">
//                     <h6>{g.title}</h6>
//                     {g.links.map((l) => (
//                       <Link key={l.to} {...linkProps(l.to)}>{l.label}</Link>
//                     ))}
//                   </section>
//                 ))}
//               </div>
//             </div>
//           )}
//         </div>
//       )}

//       <AccountsModal
//         show={showAccountsModal}
//         onClose={() => setShowAccountsModal(false)}
//         onAccountCreated={(accountData) => {
//           console.log('Account created:', accountData);
//         }}
//       />
//     </div>
//   );
// };

// export default Header;

//---------------------------------------------------------------end2

import React, { useState, useEffect, useRef } from 'react';
import { Link, useLocation } from 'react-router-dom';
import {
  FaBars, FaTimes, FaThLarge, FaSearch, FaPlus, FaUserCircle, FaChevronDown, FaHome,
} from 'react-icons/fa';
import { BiSun, BiMoon } from 'react-icons/bi';
import '../../stylesheet/retailer/MegaMenu.css';
import { useAuth } from '../../context/AuthContext';
import { useSelector } from 'react-redux';
import axios from 'axios';
import Footer from './Footer';
import { usePageNotRefreshContext } from './PageNotRefreshContext';
import AccountsModal from './accounts/AccountModal';
import { getVisibleMenu, QUICK_ACTIONS } from './menuConfig';

// Created once, not on every render
const api = axios.create({
  baseURL: process.env.REACT_APP_API_BASE_URL || '',
  withCredentials: true,
});

api.interceptors.request.use(config => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

const readTheme = () => {
  try {
    return localStorage.getItem('theme') || 'light';
  } catch {
    return 'light';
  }
};

const Header = () => {
  const { logout, currentUser } = useAuth();
  const { headerDraftSave, setHeaderDraftSave } = usePageNotRefreshContext();
  const [showAccountsModal, setShowAccountsModal] = useState(false);

  const [menuOpen, setMenuOpen] = useState(false);
  const [userOpen, setUserOpen] = useState(false);
  const [activeId, setActiveId] = useState(null);
  const [query, setQuery] = useState('');
  const [theme, setTheme] = useState(readTheme);
  const { pathname } = useLocation();
  const headerRef = useRef(null);
  const searchRef = useRef(null);
  const [loading, setLoading] = useState(!headerDraftSave);
  const [user, setUser] = useState(headerDraftSave?.user || null);
  const [companyData, setCompanyData] = useState(headerDraftSave?.companyData || {
    name: '',
    renewalDate: null
  });
  const [fiscalYear, setFiscalYear] = useState(headerDraftSave?.fiscalYear || null);
  const [isFresh, setIsFresh] = useState(false);
  const [error, setError] = useState('');

  // Get current company from Redux store
  const { currentCompany, userInfo } = useSelector((state) => state.auth);

  // Function to build query parameters for dashboard API
  const buildDashboardApiParams = () => {
    if (!currentCompany) return '';

    const params = new URLSearchParams();

    // Add company ID (with multiple fallbacks)
    const companyId = currentCompany.id || currentCompany.Id || currentCompany._id;
    if (companyId) {
      params.append('companyId', companyId);
    }

    // Add company name (with multiple fallbacks)
    const companyName = currentCompany.name || currentCompany.Name;
    if (companyName) {
      params.append('companyName', companyName);
    }

    // Add fiscal year if available
    if (currentCompany.fiscalYear) {
      const fiscalYearJson = JSON.stringify({
        id: currentCompany.fiscalYear.id || currentCompany.fiscalYear.Id || '',
        name: currentCompany.fiscalYear.name || currentCompany.fiscalYear.Name || '',
        startDate: currentCompany.fiscalYear.startDate || currentCompany.fiscalYear.StartDate || '',
        endDate: currentCompany.fiscalYear.endDate || currentCompany.fiscalYear.EndDate || '',
        isActive: currentCompany.fiscalYear.isActive || currentCompany.fiscalYear.IsActive || false
      });
      params.append('fiscalYearJson', fiscalYearJson);
    }

    return params.toString();
  };

  // Fetch data from the single dashboard API
  const fetchDashboardData = async () => {
    try {
      // If we don't have a current company, we can't fetch dashboard data
      if (!currentCompany) {
        console.log('No current company, cannot fetch dashboard data');
        setLoading(false);
        return;
      }

      // Build query parameters
      const params = buildDashboardApiParams();
      if (!params) {
        console.log('No parameters for dashboard API');
        setLoading(false);
        return;
      }

      console.log('Fetching dashboard data with params:', params);

      // Call the single dashboard API
      const response = await api.get(`/api/retailer/retailerDashboard/indexv1?${params}`);

      if (response.data.success) {
        const dashboardData = response.data.data;
        console.log('Dashboard data received:', dashboardData);

        // Extract user info from dashboard response
        const userData = dashboardData.user || {};

        // Extract company info from dashboard response
        const companyDataFromApi = {
          name: dashboardData.company?.name || currentCompany.name || currentCompany.Name || '',
          renewalDate: dashboardData.company?.renewalDate || null,
          dateFormat: dashboardData.company?.dateFormat || 'English',
          vatEnabled: dashboardData.company?.vatEnabled || false
        };

        // Extract fiscal year from dashboard response
        const fiscalYearFromApi = dashboardData.fiscalYear;

        // Update state with fresh data
        setUser(userData);
        setCompanyData(companyDataFromApi);
        setFiscalYear(fiscalYearFromApi);
        setIsFresh(true);
        setLoading(false);

        // Save to draft
        setHeaderDraftSave({
          user: userData,
          companyData: companyDataFromApi,
          fiscalYear: fiscalYearFromApi
        });
      } else {
        throw new Error(response.data.error || 'Failed to fetch dashboard data');
      }
    } catch (err) {
      console.error('Dashboard data fetch failed:', err);

      // If we have headerDraftSave, use it
      if (headerDraftSave) {
        console.log('Using cached header data');
        setLoading(false);
      } else {
        setError(err.response?.data?.error || 'Failed to fetch data');
        setLoading(false);
      }
    }
  };

  // Initial data fetch
  useEffect(() => {
    if (!currentUser || !currentCompany) {
      console.log('Waiting for user or company data...');
      setLoading(false);
      return;
    }

    // If we have draft data, show it immediately and fetch fresh in background
    if (headerDraftSave) {
      console.log('Using cached header data, fetching fresh in background');
      setLoading(false);
      fetchDashboardData().catch(e => console.log('Background update failed:', e));
    }
    // If no draft data, fetch fresh data
    else {
      console.log('Fetching fresh header data');
      fetchDashboardData();
    }

    // Set up auto-refresh every 5 minutes
    const interval = setInterval(fetchDashboardData, 300000);
    return () => clearInterval(interval);
  }, [currentUser, currentCompany]);

  // Determine which data to display (prefer fresh data if available)
  const displayUser = isFresh ? user : headerDraftSave?.user || user;
  const displayCompanyData = isFresh ? companyData : headerDraftSave?.companyData || companyData;
  const displayFiscalYear = isFresh ? fiscalYear : headerDraftSave?.fiscalYear || fiscalYear;

  // Fallback: If we still don't have user data, use Redux userInfo
  // const finalUser = displayUser || userInfo || currentUser || {};

  // AFTER (fixed)
  const finalUser = {
    ...(currentUser || {}),
    ...(userInfo || {}),
    ...(displayUser || {}),
    // Explicitly prefer the first NON-EMPTY name
    name:
      (displayUser?.name && displayUser.name.trim()) ||
      (userInfo?.name && userInfo.name.trim()) ||
      (currentUser?.name && currentUser.name.trim()) ||
      '',
  };

  useEffect(() => {
    document.documentElement.setAttribute('data-theme', theme);
    try {
      localStorage.setItem('theme', theme);
    } catch {
      // storage blocked: theme just won't be remembered
    }
  }, [theme]);

  // Close menus when the route changes
  useEffect(() => {
    setMenuOpen(false);
    setUserOpen(false);
    setQuery('');
  }, [pathname]);

  // Ctrl/Cmd + K opens menu search, Esc closes, click outside closes
  useEffect(() => {
    const onKeyDown = (e) => {
      if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
        e.preventDefault();
        setMenuOpen(true);
        setUserOpen(false);
        setTimeout(() => searchRef.current?.focus(), 0);
      }
      if (e.key === 'Escape') {
        setMenuOpen(false);
        setUserOpen(false);
      }
    };
    const onMouseDown = (e) => {
      if (headerRef.current && !headerRef.current.contains(e.target)) {
        setMenuOpen(false);
        setUserOpen(false);
      }
    };
    document.addEventListener('keydown', onKeyDown);
    document.addEventListener('mousedown', onMouseDown);
    return () => {
      document.removeEventListener('keydown', onKeyDown);
      document.removeEventListener('mousedown', onMouseDown);
    };
  }, []);

  const isAdminOrSupervisor = currentUser?.isAdmin || currentUser?.role === 'Supervisor' || finalUser?.role === 'ADMINISTRATOR' || finalUser?.role === 'Admin';

  if (loading && !headerDraftSave) {
    return (
      <div className="mm-header">
        <div className="mm-bar" aria-busy="true" />
      </div>
    );
  }

  if (error && !headerDraftSave) {
    return (
      <div className="mm-header">
        <div className="mm-bar">
          <span className="mm-error">{error}</span>
          <button
            type="button"
            className="mm-btn"
            onClick={() => {
              setError(null);
              setLoading(true);
              setHeaderDraftSave(null);
              fetchDashboardData();
            }}
          >
            Retry
          </button>
        </div>
      </div>
    );
  }

  const menu = getVisibleMenu(finalUser);
  const active = menu.find((s) => s.id === activeId) || menu[0];

  const allowedPaths = new Set(menu.flatMap((s) => s.groups.flatMap((g) => g.links.map((l) => l.to))));
  const quickActions = QUICK_ACTIONS.filter((a) => allowedPaths.has(a.to));

  const term = query.trim().toLowerCase();
  const results = term
    ? menu.flatMap((s) =>
        s.groups.flatMap((g) =>
          g.links
            .filter((l) => `${s.title} ${g.title} ${l.label}`.toLowerCase().includes(term))
            .map((l) => ({ ...l, context: `${s.title} / ${g.title}` }))
        )
      )
    : [];

  const closeAll = () => {
    setMenuOpen(false);
    setUserOpen(false);
    setQuery('');
  };

  const openSearch = () => {
    setMenuOpen(true);
    setUserOpen(false);
    setTimeout(() => searchRef.current?.focus(), 0);
  };

  const linkProps = (to) => ({
    to,
    onClick: closeAll,
    className: `mm-link${pathname === to ? ' is-current' : ''}`,
  });

  return (
    <div className="header-container" ref={headerRef}>
      <Footer
        currentCompanyName={displayCompanyData.name}
        user={finalUser}
        currentFiscalYear={displayFiscalYear}
        company={displayCompanyData}
      />

      <div className="mm-header">
        <header className="mm-bar">
          <Link to="/retailerDashboard/indexv1" className="mm-brand" onClick={closeAll}>
            {displayCompanyData.name || 'Dashboard'}
          </Link>

          <Link
            to="/retailerDashboard/indexv1"
            onClick={closeAll}
            className={`mm-btn mm-home${pathname === '/retailerDashboard/indexv1' ? ' is-active' : ''}`}
          >
            <FaHome /> <span>Home</span>
          </Link>

          <button
            type="button"
            className={`mm-btn mm-trigger${menuOpen ? ' is-active' : ''}`}
            onClick={() => {
              setMenuOpen(!menuOpen);
              setUserOpen(false);
            }}
            aria-expanded={menuOpen}
            aria-controls="mm-panel"
          >
            <span className="mm-desktop-icon"><FaThLarge /></span>
            <span className="mm-mobile-icon">{menuOpen ? <FaTimes /> : <FaBars />}</span>
            <span>Menu</span>
          </button>

          <nav className="mm-quick" aria-label="Quick actions">
            {quickActions.map((a) => (
              <Link key={a.to} to={a.to} onClick={closeAll} className="mm-chip">
                <FaPlus /> {a.label}
              </Link>
            ))}
          </nav>

          <div className="mm-right">
            <button type="button" className="mm-search-btn" onClick={openSearch} aria-label="Search menu">
              <FaSearch /> <span>Search menu</span> <kbd>Ctrl K</kbd>
            </button>

            <button
              type="button"
              className="mm-btn"
              onClick={() => setTheme(theme === 'light' ? 'dark' : 'light')}
              aria-label="Toggle theme"
            >
              {theme === 'light' ? <BiMoon /> : <BiSun />}
            </button>

            <div className="mm-user">
              <button
                type="button"
                className={`mm-btn${userOpen ? ' is-active' : ''}`}
                onClick={() => {
                  setUserOpen(!userOpen);
                  setMenuOpen(false);
                }}
                aria-expanded={userOpen}
              >
                <FaUserCircle />
                <span className="mm-user-name">{finalUser.name || finalUser.Name || 'User'}</span>
                <FaChevronDown className="mm-caret" />
              </button>

              {userOpen && (
                <div className="mm-dropdown">
                  <Link {...linkProps(`/auth/users/view/${finalUser._id || finalUser.id}`)}>My Profile</Link>
                  <Link {...linkProps('/auth/user/change-password')}>Change Password</Link>
                  {isAdminOrSupervisor && (
                    <>
                      <Link {...linkProps('/auth/admin/users/list')}>Users</Link>
                      <Link {...linkProps('/user-logs')}>Logs & Activity</Link>
                    </>
                  )}
                  <Link {...linkProps('/dashboard')}>My Company</Link>
                  <button type="button" className="mm-link mm-logout" onClick={logout}>
                    Logout
                  </button>
                </div>
              )}
            </div>
          </div>
        </header>

        {menuOpen && (
          <div id="mm-panel" className="mm-panel">
            <div className="mm-search">
              <FaSearch />
              <input
                ref={searchRef}
                type="search"
                value={query}
                onChange={(e) => setQuery(e.target.value)}
                placeholder="Type to find a page, e.g. day book"
                aria-label="Search menu"
              />
            </div>

            {term ? (
              <div className="mm-results">
                {results.length === 0 && <p className="mm-empty">No page matches "{query}".</p>}
                {results.map((l) => (
                  <Link key={l.to} {...linkProps(l.to)}>
                    {l.label}
                    <small>{l.context}</small>
                  </Link>
                ))}
              </div>
            ) : (
              <div className="mm-body">
                <ul className="mm-rail">
                  {menu.map((s) => (
                    <li key={s.id}>
                      <button
                        type="button"
                        className={active?.id === s.id ? 'is-active' : ''}
                        onClick={() => setActiveId(s.id)}
                        onMouseEnter={() => setActiveId(s.id)}
                      >
                        {s.title}
                      </button>
                    </li>
                  ))}
                </ul>

                <div className="mm-columns">
                  {active?.groups.map((g) => (
                    <section key={g.title} className="mm-group">
                      <h6>{g.title}</h6>
                      {g.links.map((l) => (
                        <Link key={l.to} {...linkProps(l.to)}>{l.label}</Link>
                      ))}
                    </section>
                  ))}
                </div>
              </div>
            )}
          </div>
        )}

      </div>

      <AccountsModal
        show={showAccountsModal}
        onClose={() => setShowAccountsModal(false)}
        onAccountCreated={(accountData) => {
          console.log('Account created:', accountData);
        }}
      />
    </div>
  );
};

export default Header;