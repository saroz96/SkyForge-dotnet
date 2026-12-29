// import React, { useState, useEffect, useRef } from 'react';
// import { useNavigate } from 'react-router-dom';
// import { useSelector, useDispatch } from 'react-redux';
// import { useAuth } from '../../../context/AuthContext';
// import { useLoading } from '../../../context/LoadingContext';
// import { setCurrentCompany, setUserInfo, setUserCompanies } from '../../../auth/authSlice';
// import Header from '../Header';
// import RetailerSidebar from './RetailerSidebar';
// import StatsCards from './StatsCards';
// import SalesChart from './SalesChart';
// import QuickActions from './QuickActions';
// import ProductModal from './modals/ProductModal';
// import ContactModal from './modals/ContactModal';
// import PosCashSalesModal from '../sales/PosCashSalesModal';
// import axios from 'axios';
// import IncomeExpensePieChart from './IncomeExpensePieChart';
// import TopItemsCard from './TopItemsCard';
// import TopCustomersCard from './TopCustomersCard';

// const DashboardV1 = () => {
//     const navigate = useNavigate();
//     const dispatch = useDispatch();
//     const { currentUser: authContextUser, logout, loading: authLoading } = useAuth();
//     const { showLoading, hideLoading, updateProgress, isLoading: globalLoading } = useLoading();
//     const { userInfo, currentCompany, userCompanies } = useSelector((state) => state.auth);
//     const currentUser = authContextUser || userInfo;
//     const isAdminOrSupervisor = currentUser?.isAdmin || currentUser?.role === 'Supervisor';

//     const [isInitializing, setIsInitializing] = useState(true);
//     const [error, setError] = useState('');
//     const [showProductModal, setShowProductModal] = useState(false);
//     const [showContactsModal, setShowContactsModal] = useState(false);
//     const [showPosModal, setShowPosModal] = useState(false);

//     // ✅ StatsCards ref for manual refresh if needed
//     const statsCardsRef = useRef(null);

//     const api = axios.create({
//         baseURL: process.env.REACT_APP_API_BASE_URL || '',
//         withCredentials: true,
//     });

//     api.interceptors.request.use(config => {
//         const token = localStorage.getItem('token');
//         if (token) {
//             config.headers.Authorization = `Bearer ${token}`;
//         }
//         return config;
//     });

//     // ============================================
//     // Modern dashboard styles
//     // ✅ Layout: Sidebar | (Header + Content)
//     // ============================================
//     const styles = {
//         // Outer container — flex row: sidebar + right column
//         container: {
//             display: 'flex',
//             flexDirection: 'row',
//             minHeight: '100vh',
//             backgroundColor: '#f1f5f9',
//             fontFamily: "'Inter', -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif",
//         },

//         // ✅ Right side — header + content stacked vertically
//         rightSide: {
//             flex: 1,
//             display: 'flex',
//             flexDirection: 'column',
//             minWidth: 0, // prevents flex overflow
//             minHeight: '100vh',
//         },

//         headerWrapper: {
//             position: 'sticky',
//             top: 0,
//             zIndex: 100,
//             backgroundColor: '#ffffff',
//             borderBottom: '1px solid #e8ecf1',
//             boxShadow: '0 1px 3px rgba(0,0,0,0.04)',
//         },

//         contentArea: {
//             flex: 1,
//             padding: '24px',
//             overflowY: 'auto',
//         },

//         welcomeSection: {
//             marginBottom: '24px',
//         },
//         welcomeTitle: {
//             fontSize: '24px',
//             fontWeight: '600',
//             color: '#1a202c',
//             marginBottom: '4px',
//         },
//         welcomeSubtitle: {
//             fontSize: '14px',
//             color: '#718096',
//         },
//         statsGrid: {
//             marginBottom: '24px',
//         },
//         contentGrid: {
//             display: 'grid',
//             gridTemplateColumns: 'repeat(4, 1fr)',
//             gap: '20px',
//             marginBottom: '24px',
//             alignItems: 'stretch',
//         },
//         topItemsGrid: {
//             display: 'grid',
//             gridTemplateColumns: '1fr 1fr',
//             gap: '20px',
//             marginBottom: '24px',
//         },
//         loadingContainer: {
//             display: 'flex',
//             flexDirection: 'column',
//             justifyContent: 'center',
//             alignItems: 'center',
//             minHeight: '100vh',
//             backgroundColor: '#f1f5f9',
//         },
//         errorContainer: {
//             maxWidth: '500px',
//             margin: '40px auto',
//             padding: '30px',
//             backgroundColor: '#ffffff',
//             borderRadius: '12px',
//             boxShadow: '0 2px 8px rgba(0,0,0,0.06)',
//             border: '1px solid #e8ecf1',
//             textAlign: 'center',
//         },
//         '@media (max-width: 1200px)': {
//             contentGrid: {
//                 gridTemplateColumns: '1fr 1fr',
//             },
//         },
//         '@media (max-width: 992px)': {
//             contentGrid: {
//                 gridTemplateColumns: '1fr 1fr',
//             },
//         },
//         '@media (max-width: 768px)': {
//             contentArea: {
//                 padding: '16px',
//             },
//             welcomeTitle: {
//                 fontSize: '20px',
//             },
//             contentGrid: {
//                 gridTemplateColumns: '1fr',
//                 gap: '16px',
//             },
//             topItemsGrid: {
//                 gridTemplateColumns: '1fr',
//                 gap: '16px',
//             },
//         },
//         '@media (max-width: 576px)': {
//             contentArea: {
//                 padding: '12px',
//             },
//             welcomeTitle: {
//                 fontSize: '18px',
//             },
//             contentGrid: {
//                 gridTemplateColumns: '1fr',
//                 gap: '12px',
//             },
//             topItemsGrid: {
//                 gridTemplateColumns: '1fr',
//                 gap: '12px',
//             },
//         },
//     };

//     // Load data from localStorage (NOT user — AuthContext owns user data)
//     useEffect(() => {
//         const loadPersistedData = () => {
//             try {
//                 const savedCurrentCompany = localStorage.getItem('currentCompany');
//                 if (savedCurrentCompany) {
//                     try {
//                         const parsedCurrentCompany = JSON.parse(savedCurrentCompany);
//                         if (parsedCurrentCompany?.company?.id) {
//                             dispatch(setCurrentCompany({
//                                 company: parsedCurrentCompany.company,
//                                 fiscalYear: parsedCurrentCompany.fiscalYear
//                             }));
//                         }
//                     } catch (e) {
//                         console.error('Error parsing currentCompany:', e);
//                     }
//                 }

//                 const savedUserCompanies = localStorage.getItem('userCompanies');
//                 if (savedUserCompanies) {
//                     try {
//                         const parsedUserCompanies = JSON.parse(savedUserCompanies);
//                         dispatch(setUserCompanies(parsedUserCompanies));
//                     } catch (e) {
//                         console.error('Error parsing userCompanies:', e);
//                     }
//                 }
//             } catch (error) {
//                 console.error('Error loading persisted data:', error);
//             }
//         };

//         loadPersistedData();
//     }, [dispatch]);

//     const initializeDashboard = async () => {
//         try {
//             setIsInitializing(true);
//             showLoading(8000);
//             updateProgress(10);

//             setError('');

//             const token = localStorage.getItem('token');
//             if (!token) {
//                 hideLoading();
//                 navigate('/auth/login');
//                 return;
//             }

//             updateProgress(30);

//             if (authLoading) {
//                 return;
//             }

//             updateProgress(40);

//             if (!currentUser) {
//                 await fetchUserData();
//                 return;
//             }

//             updateProgress(50);

//             if (!currentCompany) {
//                 const savedCompanyId = localStorage.getItem('currentCompanyId');
//                 const savedCompanyData = localStorage.getItem('currentCompany');

//                 if (savedCompanyId && savedCompanyData) {
//                     try {
//                         const parsedCompanyData = JSON.parse(savedCompanyData);
//                         updateProgress(60);
//                         dispatch(setCurrentCompany({
//                             company: parsedCompanyData.company,
//                             fiscalYear: parsedCompanyData.fiscalYear
//                         }));
//                         updateProgress(100);
//                         setTimeout(() => {
//                             hideLoading();
//                             setIsInitializing(false);
//                         }, 300);
//                         return;
//                     } catch (error) {
//                         console.error('Error parsing saved company data:', error);
//                     }
//                 }

//                 updateProgress(60);

//                 let availableCompanies = userCompanies;

//                 if (!availableCompanies || availableCompanies.length === 0) {
//                     const savedCompanies = localStorage.getItem('userCompanies');
//                     if (savedCompanies) {
//                         availableCompanies = JSON.parse(savedCompanies);
//                     }
//                 }

//                 updateProgress(70);

//                 if (!availableCompanies || availableCompanies.length === 0) {
//                     await fetchUserCompanies();
//                     return;
//                 }

//                 updateProgress(80);

//                 if (availableCompanies && availableCompanies.length > 0) {
//                     if (availableCompanies.length === 1) {
//                         const singleCompany = availableCompanies[0];
//                         await switchToCompany(singleCompany);
//                         return;
//                     } else {
//                         updateProgress(100);
//                         setTimeout(() => {
//                             hideLoading();
//                             setIsInitializing(false);
//                             navigate('/companies');
//                         }, 300);
//                         return;
//                     }
//                 } else {
//                     updateProgress(100);
//                     setTimeout(() => {
//                         hideLoading();
//                         setIsInitializing(false);
//                         setError('No companies found. Please create a company first.');
//                     }, 300);
//                     return;
//                 }
//             }

//             updateProgress(90);
//             updateProgress(100);
//             setTimeout(() => {
//                 hideLoading();
//                 setIsInitializing(false);
//             }, 300);

//         } catch (err) {
//             console.error('Dashboard initialization error:', err);
//             hideLoading();
//             setError('Failed to initialize dashboard: ' + err.message);
//             setIsInitializing(false);
//         }
//     };

//     const fetchUserData = async () => {
//         try {
//             updateProgress(45);
//             const response = await api.get('/api/auth/me');
//             if (response.data.user) {
//                 const userData = response.data.user;
//                 updateProgress(55);
//                 dispatch(setUserInfo(userData));
//                 localStorage.setItem('userInfo', JSON.stringify(userData));
//                 updateProgress(65);
//                 await fetchUserCompanies();
//             } else {
//                 throw new Error('No user data received');
//             }
//         } catch (err) {
//             console.error('Error fetching user data:', err);
//             hideLoading();
//             if (err.response?.status === 401) {
//                 localStorage.removeItem('token');
//                 localStorage.removeItem('userInfo');
//                 localStorage.removeItem('currentCompany');
//                 localStorage.removeItem('userCompanies');
//                 navigate('/auth/login');
//             } else {
//                 setError('Failed to load user data. Please try again.');
//                 setIsInitializing(false);
//             }
//         }
//     };

//     const fetchUserCompanies = async () => {
//         try {
//             updateProgress(75);
//             const response = await api.get('/api/Companies/user-companies');
//             const companies = response.data || [];

//             updateProgress(85);

//             dispatch(setUserCompanies(companies));
//             localStorage.setItem('userCompanies', JSON.stringify(companies));

//             const savedCompanyId = localStorage.getItem('currentCompanyId');
//             if (savedCompanyId && companies.length > 0) {
//                 const company = companies.find(c =>
//                     (c.id || c.Id || c._id).toString() === savedCompanyId
//                 );

//                 if (company) {
//                     await switchToCompany(company);
//                 } else {
//                     updateProgress(100);
//                     setTimeout(() => {
//                         hideLoading();
//                         setIsInitializing(false);
//                         navigate('/user-dashboard');
//                     }, 300);
//                 }
//             } else if (companies.length > 0) {
//                 updateProgress(100);
//                 setTimeout(() => {
//                     hideLoading();
//                     setIsInitializing(false);
//                     navigate('/user-dashboard');
//                 }, 300);
//             } else {
//                 updateProgress(100);
//                 setTimeout(() => {
//                     hideLoading();
//                     setIsInitializing(false);
//                     setError('No companies found. Please create a company first.');
//                 }, 300);
//             }
//         } catch (err) {
//             console.error('Error fetching companies:', err);
//             hideLoading();
//             setError('Failed to load companies. Please try again.');
//             setIsInitializing(false);
//         }
//     };

//     const switchToCompany = async (company) => {
//         try {
//             updateProgress(85);
//             const companyId = company.id || company.Id || company._id;
//             const response = await api.get(`/api/companies/switch/${companyId}`);

//             updateProgress(92);

//             if (response.data.success) {
//                 const { sessionData } = response.data.data;

//                 dispatch(setCurrentCompany({
//                     company: sessionData.company,
//                     fiscalYear: sessionData.fiscalYear
//                 }));

//                 localStorage.setItem('currentCompany', JSON.stringify({
//                     company: sessionData.company,
//                     fiscalYear: sessionData.fiscalYear
//                 }));
//                 localStorage.setItem('currentCompanyId', companyId.toString());

//                 updateProgress(100);

//                 setTimeout(() => {
//                     hideLoading();
//                     setIsInitializing(false);
//                 }, 300);
//             } else {
//                 throw new Error(response.data.message || 'Failed to switch company');
//             }
//         } catch (err) {
//             console.error('Error switching company:', err);
//             hideLoading();
//             setError('Failed to switch company. Please try again.');
//             setIsInitializing(false);
//         }
//     };

//     useEffect(() => {
//         const timer = setTimeout(() => {
//             initializeDashboard();
//         }, 300);

//         return () => clearTimeout(timer);
//     }, [currentUser, currentCompany, userCompanies, authLoading]);

//     // Keydown handlers
//     useEffect(() => {
//         if (!isInitializing && currentUser && currentCompany) {
//             const handleKeyDown = (e) => {
//                 if (e.key === 'F9') {
//                     e.preventDefault();
//                     setShowProductModal(prev => !prev);
//                 }
//                 if (e.key === 'F10') {
//                     e.preventDefault();
//                     setShowPosModal(true);
//                 }
//                 if (e.key === 'F4') {
//                     e.preventDefault();
//                     setShowContactsModal(true);
//                 }
//             };

//             window.addEventListener('keydown', handleKeyDown);
//             return () => {
//                 window.removeEventListener('keydown', handleKeyDown);
//             };
//         }
//     }, [isInitializing, currentUser, currentCompany]);

//     const getCompanyId = () => {
//         return currentCompany?.id || currentCompany?._id || '';
//     };

//     const getFiscalYearForApi = () => {
//         if (currentCompany?.fiscalYear) {
//             return JSON.stringify({
//                 id: currentCompany.fiscalYear.id || currentCompany.fiscalYear.Id || '',
//                 name: currentCompany.fiscalYear.name || currentCompany.fiscalYear.Name || '',
//                 startDate: currentCompany.fiscalYear.startDate || currentCompany.fiscalYear.StartDate || '',
//                 endDate: currentCompany.fiscalYear.endDate || currentCompany.fiscalYear.EndDate || '',
//                 isActive: currentCompany.fiscalYear.isActive || currentCompany.fiscalYear.IsActive || false
//             });
//         }
//         return null;
//     };

//     const handleSaleComplete = (saleData) => {
//         console.log('Sale completed:', saleData);
//     };

//     const handlePosSaleClick = () => {
//         setShowPosModal(true);
//     };

//     // ✅ Get company ID and fiscal year for child components
//     const companyId = getCompanyId();
//     const companyName = currentCompany?.name || currentCompany?.Name;
//     const fiscalYearJson = getFiscalYearForApi();

//     if (authLoading && isInitializing) {
//         return (
//             <div style={styles.loadingContainer}>
//                 <div className="spinner-border" style={{ color: '#2563eb', width: '40px', height: '40px' }} role="status">
//                     <span className="visually-hidden">Loading...</span>
//                 </div>
//                 <p style={{ color: '#718096', marginTop: '16px', fontSize: '14px' }}>Loading your dashboard...</p>
//             </div>
//         );
//     }

//     if (isInitializing || globalLoading) {
//         return null;
//     }

//     if (error) {
//         return (
//             <div style={styles.loadingContainer}>
//                 <div style={styles.errorContainer}>
//                     <h4 style={{ fontSize: '18px', fontWeight: '600', color: '#1a202c', marginBottom: '8px' }}>
//                         <i className="bi bi-exclamation-triangle me-2" style={{ color: '#dc2626' }}></i>
//                         Error Loading Dashboard
//                     </h4>
//                     <p style={{ color: '#718096', marginBottom: '20px' }}>{error}</p>
//                     <button
//                         style={{
//                             padding: '8px 24px',
//                             backgroundColor: '#2563eb',
//                             color: '#ffffff',
//                             border: 'none',
//                             borderRadius: '6px',
//                             fontSize: '14px',
//                             fontWeight: '500',
//                             cursor: 'pointer',
//                         }}
//                         onClick={() => window.location.reload()}
//                         onMouseEnter={(e) => e.target.style.backgroundColor = '#1d4ed8'}
//                         onMouseLeave={(e) => e.target.style.backgroundColor = '#2563eb'}
//                     >
//                         Refresh
//                     </button>
//                 </div>
//             </div>
//         );
//     }

//     if (!currentUser) {
//         return (
//             <div style={styles.loadingContainer}>
//                 <div style={styles.errorContainer}>
//                     <h4 style={{ fontSize: '18px', fontWeight: '600', color: '#1a202c', marginBottom: '8px' }}>
//                         <i className="bi bi-shield-exclamation me-2" style={{ color: '#ed8936' }}></i>
//                         Authentication Required
//                     </h4>
//                     <p style={{ color: '#718096', marginBottom: '20px' }}>Please login to access the dashboard.</p>
//                     <button
//                         style={{
//                             padding: '8px 24px',
//                             backgroundColor: '#2563eb',
//                             color: '#ffffff',
//                             border: 'none',
//                             borderRadius: '6px',
//                             fontSize: '14px',
//                             fontWeight: '500',
//                             cursor: 'pointer',
//                         }}
//                         onClick={() => navigate('/auth/login')}
//                         onMouseEnter={(e) => e.target.style.backgroundColor = '#1d4ed8'}
//                         onMouseLeave={(e) => e.target.style.backgroundColor = '#2563eb'}
//                     >
//                         <i className="bi bi-box-arrow-in-right me-2"></i>
//                         Login
//                     </button>
//                 </div>
//             </div>
//         );
//     }

//     return (
//         <div style={styles.container}>
//             {/* ✅ Sidebar — full height, sits on the LEFT of everything */}
//             <RetailerSidebar currentUser={currentUser} />

//             {/* ✅ Right side — header + content stacked vertically */}
//             <div style={styles.rightSide}>
//                 {/* Header — now starts to the RIGHT of the sidebar */}
//                 <div style={styles.headerWrapper}>
//                     <Header />
//                 </div>

//                 {/* Content Area */}
//                 <div style={styles.contentArea}>
//                     {/* Stats Cards - Only for cash, sales, bank, inventory */}
//                     <div style={styles.statsGrid}>
//                         <StatsCards
//                             ref={statsCardsRef}
//                             companyId={companyId}
//                             companyName={companyName}
//                             fiscalYearJson={fiscalYearJson}
//                             onRefreshComplete={() => {
//                                 console.log('✅ StatsCards refresh complete');
//                             }}
//                         />
//                     </div>

//                     {/* Chart, Pie Chart and Quick Actions in same row */}
//                     <div style={styles.contentGrid}>
//                         <div style={{ display: 'flex', flexDirection: 'column', gridColumn: 'span 2' }}>
//                             <SalesChart
//                                 companyId={companyId}
//                                 companyName={companyName}
//                                 fiscalYearJson={fiscalYearJson}
//                             />
//                         </div>

//                         <div style={{ display: 'flex', flexDirection: 'column', gridColumn: 'span 1' }}>
//                             <IncomeExpensePieChart
//                                 companyId={companyId}
//                                 companyName={companyName}
//                                 fiscalYearJson={fiscalYearJson}
//                             />
//                         </div>

//                         <div style={{ display: 'flex', flexDirection: 'column', gridColumn: 'span 1' }}>
//                             <QuickActions
//                                 onPosSaleClick={handlePosSaleClick}
//                                 companyId={companyId}
//                             />
//                         </div>
//                     </div>

//                     {/* ✅ Top Items & Top Customers Cards - Fetch their own data independently */}
//                     <div style={styles.topItemsGrid}>
//                         {/* Left: Top Items Card - Self-contained data fetching */}
//                         <div style={{ height: '100%' }}>
//                             <TopItemsCard
//                                 companyId={companyId}
//                                 companyName={companyName}
//                                 fiscalYearJson={fiscalYearJson}
//                             />
//                         </div>

//                         {/* Right: Top Customers Card - Self-contained data fetching */}
//                         <div style={{ height: '100%' }}>
//                             <TopCustomersCard
//                                 companyId={companyId}
//                                 companyName={companyName}
//                                 fiscalYearJson={fiscalYearJson}
//                             />
//                         </div>
//                     </div>
//                 </div>
//             </div>

//             {/* Modals */}
//             <PosCashSalesModal
//                 show={showPosModal}
//                 onClose={() => setShowPosModal(false)}
//                 onSaleComplete={handleSaleComplete}
//                 companyId={companyId}
//             />

//             {showProductModal && (
//                 <ProductModal
//                     onClose={() => setShowProductModal(false)}
//                     companyId={companyId}
//                 />
//             )}

//             <ContactModal
//                 show={showContactsModal}
//                 onHide={() => setShowContactsModal(false)}
//                 companyId={companyId}
//             />

//             {/* Global Styles */}
//             <style>{`
//                 * {
//                     box-sizing: border-box;
//                 }
                
//                 ::-webkit-scrollbar {
//                     width: 4px;
//                 }
                
//                 ::-webkit-scrollbar-track {
//                     background: transparent;
//                 }
                
//                 ::-webkit-scrollbar-thumb {
//                     background: #cbd5e1;
//                     border-radius: 4px;
//                 }
                
//                 ::-webkit-scrollbar-thumb:hover {
//                     background: #94a3b8;
//                 }
                
//                 @media (max-width: 768px) {
//                     .sidebar-overlay {
//                         position: fixed;
//                         top: 0;
//                         left: 0;
//                         right: 0;
//                         bottom: 0;
//                         background: rgba(0,0,0,0.3);
//                         z-index: 98;
//                     }
//                 }
//             `}</style>
//         </div>
//     );
// };

// export default DashboardV1;

//-----------------------------------------------------------end1

import React, { useState, useEffect, useRef } from 'react';
import { useNavigate } from 'react-router-dom';
import { useSelector, useDispatch } from 'react-redux';
import { useAuth } from '../../../context/AuthContext';
import { useLoading } from '../../../context/LoadingContext';
import { setCurrentCompany, setUserInfo, setUserCompanies } from '../../../auth/authSlice';
import Header from '../Header';
import RetailerSidebar from './RetailerSidebar';
import StatsCards from './StatsCards';
import SalesChart from './SalesChart';
import QuickActions from './QuickActions';
import ProductModal from './modals/ProductModal';
import ContactModal from './modals/ContactModal';
import PosCashSalesModal from '../sales/PosCashSalesModal';
import axios from 'axios';
import IncomeExpensePieChart from './IncomeExpensePieChart';
import TopItemsCard from './TopItemsCard';
import TopCustomersCard from './TopCustomersCard';
import SalesVsPurchaseChart from './SalesVsPurchaseChart';

const DashboardV1 = () => {
    const navigate = useNavigate();
    const dispatch = useDispatch();
    const { currentUser: authContextUser, logout, loading: authLoading } = useAuth();
    const { showLoading, hideLoading, updateProgress, isLoading: globalLoading } = useLoading();
    const { userInfo, currentCompany, userCompanies } = useSelector((state) => state.auth);
    const currentUser = authContextUser || userInfo;
    const isAdminOrSupervisor = currentUser?.isAdmin || currentUser?.role === 'Supervisor';

    const [isInitializing, setIsInitializing] = useState(true);
    const [error, setError] = useState('');
    const [showProductModal, setShowProductModal] = useState(false);
    const [showContactsModal, setShowContactsModal] = useState(false);
    const [showPosModal, setShowPosModal] = useState(false);

    // ✅ StatsCards ref for manual refresh if needed
    const statsCardsRef = useRef(null);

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

    // ============================================
    // Modern dashboard styles
    // ✅ Layout: Sidebar | (Header + Content)
    // ============================================
    const styles = {
        // Outer container — flex row: sidebar + right column
        container: {
            display: 'flex',
            flexDirection: 'row',
            minHeight: '100vh',
            backgroundColor: '#f1f5f9',
            fontFamily: "'Inter', -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif",
        },

        // ✅ Right side — header + content stacked vertically
        rightSide: {
            flex: 1,
            display: 'flex',
            flexDirection: 'column',
            minWidth: 0, // prevents flex overflow
            minHeight: '100vh',
        },

        headerWrapper: {
            position: 'sticky',
            top: 0,
            zIndex: 100,
            backgroundColor: '#ffffff',
            borderBottom: '1px solid #e8ecf1',
            boxShadow: '0 1px 3px rgba(0,0,0,0.04)',
        },

        contentArea: {
            flex: 1,
            padding: '24px',
            overflowY: 'auto',
        },

        welcomeSection: {
            marginBottom: '24px',
        },
        welcomeTitle: {
            fontSize: '24px',
            fontWeight: '600',
            color: '#1a202c',
            marginBottom: '4px',
        },
        welcomeSubtitle: {
            fontSize: '14px',
            color: '#718096',
        },
        statsGrid: {
            marginBottom: '24px',
        },
        contentGrid: {
            display: 'grid',
            gridTemplateColumns: 'repeat(4, 1fr)',
            gap: '20px',
            marginBottom: '24px',
            alignItems: 'stretch',
        },
        // ✅ NEW: full-width row for the Sales vs Purchase trend chart
        trendGrid: {
            display: 'grid',
            gridTemplateColumns: '1fr',
            gap: '20px',
            marginBottom: '24px',
        },
        topItemsGrid: {
            display: 'grid',
            gridTemplateColumns: '1fr 1fr',
            gap: '20px',
            marginBottom: '24px',
        },
        loadingContainer: {
            display: 'flex',
            flexDirection: 'column',
            justifyContent: 'center',
            alignItems: 'center',
            minHeight: '100vh',
            backgroundColor: '#f1f5f9',
        },
        errorContainer: {
            maxWidth: '500px',
            margin: '40px auto',
            padding: '30px',
            backgroundColor: '#ffffff',
            borderRadius: '12px',
            boxShadow: '0 2px 8px rgba(0,0,0,0.06)',
            border: '1px solid #e8ecf1',
            textAlign: 'center',
        },
        '@media (max-width: 1200px)': {
            contentGrid: {
                gridTemplateColumns: '1fr 1fr',
            },
        },
        '@media (max-width: 992px)': {
            contentGrid: {
                gridTemplateColumns: '1fr 1fr',
            },
        },
        '@media (max-width: 768px)': {
            contentArea: {
                padding: '16px',
            },
            welcomeTitle: {
                fontSize: '20px',
            },
            contentGrid: {
                gridTemplateColumns: '1fr',
                gap: '16px',
            },
            topItemsGrid: {
                gridTemplateColumns: '1fr',
                gap: '16px',
            },
        },
        '@media (max-width: 576px)': {
            contentArea: {
                padding: '12px',
            },
            welcomeTitle: {
                fontSize: '18px',
            },
            contentGrid: {
                gridTemplateColumns: '1fr',
                gap: '12px',
            },
            topItemsGrid: {
                gridTemplateColumns: '1fr',
                gap: '12px',
            },
        },
    };

    // Load data from localStorage (NOT user — AuthContext owns user data)
    useEffect(() => {
        const loadPersistedData = () => {
            try {
                const savedCurrentCompany = localStorage.getItem('currentCompany');
                if (savedCurrentCompany) {
                    try {
                        const parsedCurrentCompany = JSON.parse(savedCurrentCompany);
                        if (parsedCurrentCompany?.company?.id) {
                            dispatch(setCurrentCompany({
                                company: parsedCurrentCompany.company,
                                fiscalYear: parsedCurrentCompany.fiscalYear
                            }));
                        }
                    } catch (e) {
                        console.error('Error parsing currentCompany:', e);
                    }
                }

                const savedUserCompanies = localStorage.getItem('userCompanies');
                if (savedUserCompanies) {
                    try {
                        const parsedUserCompanies = JSON.parse(savedUserCompanies);
                        dispatch(setUserCompanies(parsedUserCompanies));
                    } catch (e) {
                        console.error('Error parsing userCompanies:', e);
                    }
                }
            } catch (error) {
                console.error('Error loading persisted data:', error);
            }
        };

        loadPersistedData();
    }, [dispatch]);

    const initializeDashboard = async () => {
        try {
            setIsInitializing(true);
            showLoading(8000);
            updateProgress(10);

            setError('');

            const token = localStorage.getItem('token');
            if (!token) {
                hideLoading();
                navigate('/auth/login');
                return;
            }

            updateProgress(30);

            if (authLoading) {
                return;
            }

            updateProgress(40);

            if (!currentUser) {
                await fetchUserData();
                return;
            }

            updateProgress(50);

            if (!currentCompany) {
                const savedCompanyId = localStorage.getItem('currentCompanyId');
                const savedCompanyData = localStorage.getItem('currentCompany');

                if (savedCompanyId && savedCompanyData) {
                    try {
                        const parsedCompanyData = JSON.parse(savedCompanyData);
                        updateProgress(60);
                        dispatch(setCurrentCompany({
                            company: parsedCompanyData.company,
                            fiscalYear: parsedCompanyData.fiscalYear
                        }));
                        updateProgress(100);
                        setTimeout(() => {
                            hideLoading();
                            setIsInitializing(false);
                        }, 300);
                        return;
                    } catch (error) {
                        console.error('Error parsing saved company data:', error);
                    }
                }

                updateProgress(60);

                let availableCompanies = userCompanies;

                if (!availableCompanies || availableCompanies.length === 0) {
                    const savedCompanies = localStorage.getItem('userCompanies');
                    if (savedCompanies) {
                        availableCompanies = JSON.parse(savedCompanies);
                    }
                }

                updateProgress(70);

                if (!availableCompanies || availableCompanies.length === 0) {
                    await fetchUserCompanies();
                    return;
                }

                updateProgress(80);

                if (availableCompanies && availableCompanies.length > 0) {
                    if (availableCompanies.length === 1) {
                        const singleCompany = availableCompanies[0];
                        await switchToCompany(singleCompany);
                        return;
                    } else {
                        updateProgress(100);
                        setTimeout(() => {
                            hideLoading();
                            setIsInitializing(false);
                            navigate('/companies');
                        }, 300);
                        return;
                    }
                } else {
                    updateProgress(100);
                    setTimeout(() => {
                        hideLoading();
                        setIsInitializing(false);
                        setError('No companies found. Please create a company first.');
                    }, 300);
                    return;
                }
            }

            updateProgress(90);
            updateProgress(100);
            setTimeout(() => {
                hideLoading();
                setIsInitializing(false);
            }, 300);

        } catch (err) {
            console.error('Dashboard initialization error:', err);
            hideLoading();
            setError('Failed to initialize dashboard: ' + err.message);
            setIsInitializing(false);
        }
    };

    const fetchUserData = async () => {
        try {
            updateProgress(45);
            const response = await api.get('/api/auth/me');
            if (response.data.user) {
                const userData = response.data.user;
                updateProgress(55);
                dispatch(setUserInfo(userData));
                localStorage.setItem('userInfo', JSON.stringify(userData));
                updateProgress(65);
                await fetchUserCompanies();
            } else {
                throw new Error('No user data received');
            }
        } catch (err) {
            console.error('Error fetching user data:', err);
            hideLoading();
            if (err.response?.status === 401) {
                localStorage.removeItem('token');
                localStorage.removeItem('userInfo');
                localStorage.removeItem('currentCompany');
                localStorage.removeItem('userCompanies');
                navigate('/auth/login');
            } else {
                setError('Failed to load user data. Please try again.');
                setIsInitializing(false);
            }
        }
    };

    const fetchUserCompanies = async () => {
        try {
            updateProgress(75);
            const response = await api.get('/api/Companies/user-companies');
            const companies = response.data || [];

            updateProgress(85);

            dispatch(setUserCompanies(companies));
            localStorage.setItem('userCompanies', JSON.stringify(companies));

            const savedCompanyId = localStorage.getItem('currentCompanyId');
            if (savedCompanyId && companies.length > 0) {
                const company = companies.find(c =>
                    (c.id || c.Id || c._id).toString() === savedCompanyId
                );

                if (company) {
                    await switchToCompany(company);
                } else {
                    updateProgress(100);
                    setTimeout(() => {
                        hideLoading();
                        setIsInitializing(false);
                        navigate('/user-dashboard');
                    }, 300);
                }
            } else if (companies.length > 0) {
                updateProgress(100);
                setTimeout(() => {
                    hideLoading();
                    setIsInitializing(false);
                    navigate('/user-dashboard');
                }, 300);
            } else {
                updateProgress(100);
                setTimeout(() => {
                    hideLoading();
                    setIsInitializing(false);
                    setError('No companies found. Please create a company first.');
                }, 300);
            }
        } catch (err) {
            console.error('Error fetching companies:', err);
            hideLoading();
            setError('Failed to load companies. Please try again.');
            setIsInitializing(false);
        }
    };

    const switchToCompany = async (company) => {
        try {
            updateProgress(85);
            const companyId = company.id || company.Id || company._id;
            const response = await api.get(`/api/companies/switch/${companyId}`);

            updateProgress(92);

            if (response.data.success) {
                const { sessionData } = response.data.data;

                dispatch(setCurrentCompany({
                    company: sessionData.company,
                    fiscalYear: sessionData.fiscalYear
                }));

                localStorage.setItem('currentCompany', JSON.stringify({
                    company: sessionData.company,
                    fiscalYear: sessionData.fiscalYear
                }));
                localStorage.setItem('currentCompanyId', companyId.toString());

                updateProgress(100);

                setTimeout(() => {
                    hideLoading();
                    setIsInitializing(false);
                }, 300);
            } else {
                throw new Error(response.data.message || 'Failed to switch company');
            }
        } catch (err) {
            console.error('Error switching company:', err);
            hideLoading();
            setError('Failed to switch company. Please try again.');
            setIsInitializing(false);
        }
    };

    useEffect(() => {
        const timer = setTimeout(() => {
            initializeDashboard();
        }, 300);

        return () => clearTimeout(timer);
    }, [currentUser, currentCompany, userCompanies, authLoading]);

    // Keydown handlers
    useEffect(() => {
        if (!isInitializing && currentUser && currentCompany) {
            const handleKeyDown = (e) => {
                if (e.key === 'F9') {
                    e.preventDefault();
                    setShowProductModal(prev => !prev);
                }
                if (e.key === 'F10') {
                    e.preventDefault();
                    setShowPosModal(true);
                }
                if (e.key === 'F4') {
                    e.preventDefault();
                    setShowContactsModal(true);
                }
            };

            window.addEventListener('keydown', handleKeyDown);
            return () => {
                window.removeEventListener('keydown', handleKeyDown);
            };
        }
    }, [isInitializing, currentUser, currentCompany]);

    const getCompanyId = () => {
        return currentCompany?.id || currentCompany?._id || '';
    };

    const getFiscalYearForApi = () => {
        if (currentCompany?.fiscalYear) {
            return JSON.stringify({
                id: currentCompany.fiscalYear.id || currentCompany.fiscalYear.Id || '',
                name: currentCompany.fiscalYear.name || currentCompany.fiscalYear.Name || '',
                startDate: currentCompany.fiscalYear.startDate || currentCompany.fiscalYear.StartDate || '',
                endDate: currentCompany.fiscalYear.endDate || currentCompany.fiscalYear.EndDate || '',
                isActive: currentCompany.fiscalYear.isActive || currentCompany.fiscalYear.IsActive || false
            });
        }
        return null;
    };

    const handleSaleComplete = (saleData) => {
        console.log('Sale completed:', saleData);
    };

    const handlePosSaleClick = () => {
        setShowPosModal(true);
    };

    // ✅ Get company ID and fiscal year for child components
    const companyId = getCompanyId();
    const companyName = currentCompany?.name || currentCompany?.Name;
    const fiscalYearJson = getFiscalYearForApi();

    if (authLoading && isInitializing) {
        return (
            <div style={styles.loadingContainer}>
                <div className="spinner-border" style={{ color: '#2563eb', width: '40px', height: '40px' }} role="status">
                    <span className="visually-hidden">Loading...</span>
                </div>
                <p style={{ color: '#718096', marginTop: '16px', fontSize: '14px' }}>Loading your dashboard...</p>
            </div>
        );
    }

    if (isInitializing || globalLoading) {
        return null;
    }

    if (error) {
        return (
            <div style={styles.loadingContainer}>
                <div style={styles.errorContainer}>
                    <h4 style={{ fontSize: '18px', fontWeight: '600', color: '#1a202c', marginBottom: '8px' }}>
                        <i className="bi bi-exclamation-triangle me-2" style={{ color: '#dc2626' }}></i>
                        Error Loading Dashboard
                    </h4>
                    <p style={{ color: '#718096', marginBottom: '20px' }}>{error}</p>
                    <button
                        style={{
                            padding: '8px 24px',
                            backgroundColor: '#2563eb',
                            color: '#ffffff',
                            border: 'none',
                            borderRadius: '6px',
                            fontSize: '14px',
                            fontWeight: '500',
                            cursor: 'pointer',
                        }}
                        onClick={() => window.location.reload()}
                        onMouseEnter={(e) => e.target.style.backgroundColor = '#1d4ed8'}
                        onMouseLeave={(e) => e.target.style.backgroundColor = '#2563eb'}
                    >
                        Refresh
                    </button>
                </div>
            </div>
        );
    }

    if (!currentUser) {
        return (
            <div style={styles.loadingContainer}>
                <div style={styles.errorContainer}>
                    <h4 style={{ fontSize: '18px', fontWeight: '600', color: '#1a202c', marginBottom: '8px' }}>
                        <i className="bi bi-shield-exclamation me-2" style={{ color: '#ed8936' }}></i>
                        Authentication Required
                    </h4>
                    <p style={{ color: '#718096', marginBottom: '20px' }}>Please login to access the dashboard.</p>
                    <button
                        style={{
                            padding: '8px 24px',
                            backgroundColor: '#2563eb',
                            color: '#ffffff',
                            border: 'none',
                            borderRadius: '6px',
                            fontSize: '14px',
                            fontWeight: '500',
                            cursor: 'pointer',
                        }}
                        onClick={() => navigate('/auth/login')}
                        onMouseEnter={(e) => e.target.style.backgroundColor = '#1d4ed8'}
                        onMouseLeave={(e) => e.target.style.backgroundColor = '#2563eb'}
                    >
                        <i className="bi bi-box-arrow-in-right me-2"></i>
                        Login
                    </button>
                </div>
            </div>
        );
    }

    return (
        <div style={styles.container}>
            {/* ✅ Sidebar — full height, sits on the LEFT of everything */}
            {/* <RetailerSidebar currentUser={currentUser} /> */}

            {/* ✅ Right side — header + content stacked vertically */}
            <div style={styles.rightSide}>
                {/* Header — now starts to the RIGHT of the sidebar */}
                <div style={styles.headerWrapper}>
                    <Header />
                </div>

                {/* Content Area */}
                <div style={styles.contentArea}>
                    {/* Stats Cards - Only for cash, sales, bank, inventory */}
                    <div style={styles.statsGrid}>
                        <StatsCards
                            ref={statsCardsRef}
                            companyId={companyId}
                            companyName={companyName}
                            fiscalYearJson={fiscalYearJson}
                            onRefreshComplete={() => {
                                console.log('✅ StatsCards refresh complete');
                            }}
                        />
                    </div>

                    {/* Sales Overview, Income vs Expense, and Quick Actions in same row */}
                    <div style={styles.contentGrid}>
                        <div style={{ display: 'flex', flexDirection: 'column', gridColumn: 'span 2' }}>
                            <SalesChart
                                companyId={companyId}
                                companyName={companyName}
                                fiscalYearJson={fiscalYearJson}
                            />
                        </div>

                        <div style={{ display: 'flex', flexDirection: 'column', gridColumn: 'span 1' }}>
                            <IncomeExpensePieChart
                                companyId={companyId}
                                companyName={companyName}
                                fiscalYearJson={fiscalYearJson}
                            />
                        </div>

                        <div style={{ display: 'flex', flexDirection: 'column', gridColumn: 'span 1' }}>
                            <QuickActions
                                onPosSaleClick={handlePosSaleClick}
                                companyId={companyId}
                            />
                        </div>
                    </div>

                    {/* ✅ NEW: Sales vs Purchase Trend — full width, below Sales Overview / Pie / Quick Actions */}
                    <div style={styles.trendGrid}>
                        <SalesVsPurchaseChart
                            companyId={companyId}
                            companyName={companyName}
                            fiscalYearJson={fiscalYearJson}
                        />
                    </div>

                    {/* ✅ Top Items & Top Customers Cards - Fetch their own data independently */}
                    <div style={styles.topItemsGrid}>
                        {/* Left: Top Items Card - Self-contained data fetching */}
                        <div style={{ height: '100%' }}>
                            <TopItemsCard
                                companyId={companyId}
                                companyName={companyName}
                                fiscalYearJson={fiscalYearJson}
                            />
                        </div>

                        {/* Right: Top Customers Card - Self-contained data fetching */}
                        <div style={{ height: '100%' }}>
                            <TopCustomersCard
                                companyId={companyId}
                                companyName={companyName}
                                fiscalYearJson={fiscalYearJson}
                            />
                        </div>
                    </div>
                </div>
            </div>

            {/* Modals */}
            <PosCashSalesModal
                show={showPosModal}
                onClose={() => setShowPosModal(false)}
                onSaleComplete={handleSaleComplete}
                companyId={companyId}
            />

            {showProductModal && (
                <ProductModal
                    onClose={() => setShowProductModal(false)}
                    companyId={companyId}
                />
            )}

            <ContactModal
                show={showContactsModal}
                onHide={() => setShowContactsModal(false)}
                companyId={companyId}
            />

            {/* Global Styles */}
            <style>{`
                * {
                    box-sizing: border-box;
                }
                
                ::-webkit-scrollbar {
                    width: 4px;
                }
                
                ::-webkit-scrollbar-track {
                    background: transparent;
                }
                
                ::-webkit-scrollbar-thumb {
                    background: #cbd5e1;
                    border-radius: 4px;
                }
                
                ::-webkit-scrollbar-thumb:hover {
                    background: #94a3b8;
                }
                
                @media (max-width: 768px) {
                    .sidebar-overlay {
                        position: fixed;
                        top: 0;
                        left: 0;
                        right: 0;
                        bottom: 0;
                        background: rgba(0,0,0,0.3);
                        z-index: 98;
                    }
                }
            `}</style>
        </div>
    );
};

export default DashboardV1;