// import React, { useEffect, useState, useCallback, useRef } from 'react';
// import axios from 'axios';
// import ReactApexChart from 'react-apexcharts';
// import { useAuth } from '../../../context/AuthContext';
// import { usePageNotRefreshContext } from '../PageNotRefreshContext';
// import './SalesChart.css';

// const SalesChart = ({ companyId, companyName, fiscalYearJson }) => {
//   const { salesChartDraftSave, setSalesChartDraftSave } = usePageNotRefreshContext();
//   const { currentCompany } = useAuth();

//   const API_BASE_URL = process.env.REACT_APP_API_BASE_URL || 'http://localhost:5142';

//   const [loading, setLoading] = useState(!salesChartDraftSave);
//   const [categories, setCategories] = useState(salesChartDraftSave?.categories || []);
//   const [seriesData, setSeriesData] = useState(salesChartDraftSave?.seriesData || []);

//   const abortControllerRef = useRef(null);

//   const fetchData = useCallback(async () => {
//     if (!companyId || !currentCompany) return;

//     abortControllerRef.current?.abort();
//     abortControllerRef.current = new AbortController();

//     try {
//       setLoading(true);

//       const params = new URLSearchParams();
//       if (companyId) params.append('companyId', companyId);
//       if (companyName) params.append('companyName', companyName);
//       if (fiscalYearJson) params.append('fiscalYearJson', fiscalYearJson);

//       const url = `${API_BASE_URL}/api/retailer/retailerDashboard/indexv1?${params.toString()}`;

//       const response = await axios.get(url, {
//         headers: {
//           'Content-Type': 'application/json',
//           Authorization: `Bearer ${localStorage.getItem('token')}`,
//         },
//         withCredentials: true,
//         signal: abortControllerRef.current.signal,
//       });

//       if (response.data.success) {
//         const { chartData } = response.data.data;
//         const newCategories = chartData.categories;
//         const newSeries = chartData.series[0].data;

//         setCategories(newCategories);
//         setSeriesData(newSeries);
//         setSalesChartDraftSave({ categories: newCategories, seriesData: newSeries });
//       }
//     } catch (err) {
//       if (err.name === 'AbortError') return;
//       console.error('Chart data error:', err);
//     } finally {
//       setLoading(false);
//     }
//   }, [companyId, companyName, fiscalYearJson, setSalesChartDraftSave, API_BASE_URL, currentCompany]);

//   // Fetch data on mount / company change
//   useEffect(() => {
//     fetchData();

//     return () => {
//       abortControllerRef.current?.abort();
//     };
//     // eslint-disable-next-line react-hooks/exhaustive-deps
//   }, [companyId, currentCompany]);

//   const options = {
//     chart: {
//       type: 'area',
//       height: '100%',
//       toolbar: {
//         show: true,
//         tools: {
//           download: true,
//           selection: false,
//           zoom: true,
//           zoomin: false,
//           zoomout: false,
//           reset: true,
//         },
//         offsetX: -5,
//         offsetY: -5,
//       },
//       zoom: { enabled: true },
//       animations: { enabled: false },
//       sparkline: { enabled: false },
//       background: 'transparent',
//     },
//     colors: ['#2563eb'],
//     dataLabels: { enabled: false },
//     stroke: { curve: 'smooth', width: 2.5, colors: ['#2563eb'] },
//     fill: {
//       type: 'gradient',
//       gradient: {
//         shadeIntensity: 1,
//         opacityFrom: 0.4,
//         opacityTo: 0.05,
//         stops: [0, 90, 100],
//       },
//     },
//     xaxis: {
//       categories,
//       labels: {
//         style: { colors: '#6b7280', fontSize: '10px', fontWeight: 400 },
//         offsetY: -3,
//       },
//       axisBorder: { show: false },
//       axisTicks: { show: false },
//     },
//     yaxis: {
//       labels: {
//         formatter: (val) => {
//           if (val >= 10000000) return 'Rs. ' + (val / 10000000).toFixed(1) + 'Cr';
//           if (val >= 100000) return 'Rs. ' + (val / 100000).toFixed(1) + 'L';
//           if (val >= 1000) return 'Rs. ' + (val / 1000).toFixed(1) + 'K';
//           return 'Rs. ' + val.toLocaleString();
//         },
//         style: { colors: '#6b7280', fontSize: '9px', fontWeight: 400 },
//         offsetX: -5,
//       },
//       axisBorder: { show: false },
//       axisTicks: { show: false },
//     },
//     tooltip: {
//       y: { formatter: (val) => 'Rs. ' + val.toLocaleString() },
//       style: { fontSize: '11px', fontFamily: 'Inter, system-ui, sans-serif' },
//       theme: 'light',
//     },
//     grid: {
//       borderColor: '#f1f1f1',
//       strokeDashArray: 4,
//       padding: { left: 0, right: 0, top: 5, bottom: 5 },
//     },
//     legend: { show: false },
//   };

//   const series = [{ name: 'Net Sales', data: seriesData }];

//   return (
//     <div className="sc-chart-container">
//       <div className="sc-chart-header">
//         <div className="sc-chart-header-left">
//           <div className="sc-chart-icon sc-chart-icon--sales">
//             <i className="bi bi-graph-up"></i>
//           </div>
//           <div>
//             <h6 className="sc-chart-title">Sales Overview</h6>
//             <small className="sc-chart-subtitle">Today's revenue trend</small>
//           </div>
//         </div>
//       </div>

//       <div className="sc-chart-body">
//         <div className="sc-chart-wrapper" style={{ height: 220 }}>
//           {loading && !salesChartDraftSave ? (
//             <div className="sc-chart-loading">
//               <div className="sc-spinner"></div>
//               <p className="sc-loading-text">Loading chart data...</p>
//             </div>
//           ) : (
//             <ReactApexChart options={options} series={series} type="area" height={220} />
//           )}
//         </div>
//       </div>
//     </div>
//   );
// };

// export default SalesChart;

//--------------------------------------------------------------end1

// import React, { useEffect, useState, useCallback, useRef } from 'react';
// import axios from 'axios';
// import ReactApexChart from 'react-apexcharts';
// import { useAuth } from '../../../context/AuthContext';
// import { usePageNotRefreshContext } from '../PageNotRefreshContext';
// import './SalesChart.css';

// // ────────────────────────────────────────────────────────────
// // Chart-shaped loading placeholder (draws itself in)
// // ────────────────────────────────────────────────────────────
// const ChartPlaceholder = () => {
//   // Two wavy lines so it reads as "sales trend", not "generic chart"
//   const pathA =
//     'M0,110 C40,95 70,120 110,100 C150,80 180,105 220,88 C260,72 290,95 330,78 C370,62 400,84 440,68 C480,52 510,70 550,58';
//   const pathB =
//     'M0,130 C40,120 70,140 110,125 C150,110 180,130 220,118 C260,106 290,124 330,112 C370,100 400,118 440,106 C480,94 510,108 550,98';

//   return (
//     <div className="sc-chart-placeholder" role="status" aria-live="polite">
//       <svg
//         className="sc-placeholder-svg"
//         viewBox="0 0 550 160"
//         preserveAspectRatio="none"
//       >
//         <defs>
//           <linearGradient id="scAreaFill" x1="0" y1="0" x2="0" y2="1">
//             <stop offset="0%" stopColor="#2563eb" stopOpacity="0.18" />
//             <stop offset="100%" stopColor="#2563eb" stopOpacity="0" />
//           </linearGradient>
//           <linearGradient id="scLineGrad" x1="0" y1="0" x2="1" y2="0">
//             <stop offset="0%" stopColor="#2563eb" stopOpacity="0.15" />
//             <stop offset="50%" stopColor="#2563eb" stopOpacity="1" />
//             <stop offset="100%" stopColor="#2563eb" stopOpacity="0.15" />
//             <animate
//               attributeName="x1"
//               values="-1;1"
//               dur="1.6s"
//               repeatCount="indefinite"
//             />
//             <animate
//               attributeName="x2"
//               values="0;2"
//               dur="1.6s"
//               repeatCount="indefinite"
//             />
//           </linearGradient>
//         </defs>

//         {/* faint grid lines — same rhythm as the real chart */}
//         {[40, 80, 120].map((y) => (
//           <line
//             key={y}
//             x1="0"
//             y1={y}
//             x2="550"
//             y2={y}
//             stroke="#e5e7eb"
//             strokeDasharray="4 6"
//             strokeWidth="1"
//           />
//         ))}

//         {/* area under the "line" — fades in */}
//         <path
//           d={`${pathA} L550,160 L0,160 Z`}
//           fill="url(#scAreaFill)"
//           className="sc-placeholder-area"
//         />

//         {/* the animated line itself */}
//         <path
//           d={pathA}
//           fill="none"
//           stroke="url(#scLineGrad)"
//           strokeWidth="2.5"
//           strokeLinecap="round"
//           className="sc-placeholder-line"
//         />

//         {/* a lighter secondary line (feels richer) */}
//         <path
//           d={pathB}
//           fill="none"
//           stroke="#93c5fd"
//           strokeWidth="1.5"
//           strokeLinecap="round"
//           strokeDasharray="3 5"
//           className="sc-placeholder-line-secondary"
//         />

//         {/* sweeping cursor that draws the line */}
//         <circle r="4" fill="#2563eb" className="sc-placeholder-cursor">
//           <animateMotion dur="2.4s" repeatCount="indefinite" path={pathA} />
//         </circle>
//       </svg>

//       <div className="sc-placeholder-caption">
//         <span className="sc-placeholder-dot" />
//         <span>Preparing your sales data…</span>
//       </div>
//     </div>
//   );
// };

// const SalesChart = ({ companyId, companyName, fiscalYearJson }) => {
//   const { salesChartDraftSave, setSalesChartDraftSave } = usePageNotRefreshContext();
//   const { currentCompany } = useAuth();

//   const API_BASE_URL = process.env.REACT_APP_API_BASE_URL || 'http://localhost:5142';

//   const [loading, setLoading] = useState(!salesChartDraftSave);
//   const [categories, setCategories] = useState(salesChartDraftSave?.categories || []);
//   const [seriesData, setSeriesData] = useState(salesChartDraftSave?.seriesData || []);

//   const abortControllerRef = useRef(null);

//   const fetchData = useCallback(async () => {
//     if (!companyId || !currentCompany) return;

//     abortControllerRef.current?.abort();
//     abortControllerRef.current = new AbortController();

//     try {
//       setLoading(true);

//       const params = new URLSearchParams();
//       if (companyId) params.append('companyId', companyId);
//       if (companyName) params.append('companyName', companyName);
//       if (fiscalYearJson) params.append('fiscalYearJson', fiscalYearJson);

//       const url = `${API_BASE_URL}/api/retailer/retailerDashboard/indexv1?${params.toString()}`;

//       const response = await axios.get(url, {
//         headers: {
//           'Content-Type': 'application/json',
//           Authorization: `Bearer ${localStorage.getItem('token')}`,
//         },
//         withCredentials: true,
//         signal: abortControllerRef.current.signal,
//       });

//       if (response.data.success) {
//         const { chartData } = response.data.data;
//         const newCategories = chartData.categories;
//         const newSeries = chartData.series[0].data;

//         setCategories(newCategories);
//         setSeriesData(newSeries);
//         setSalesChartDraftSave({ categories: newCategories, seriesData: newSeries });
//       }
//     } catch (err) {
//       if (err.name === 'AbortError') return;
//       console.error('Chart data error:', err);
//     } finally {
//       setLoading(false);
//     }
//   }, [companyId, companyName, fiscalYearJson, setSalesChartDraftSave, API_BASE_URL, currentCompany]);

//   useEffect(() => {
//     fetchData();
//     return () => {
//       abortControllerRef.current?.abort();
//     };
//     // eslint-disable-next-line react-hooks/exhaustive-deps
//   }, [companyId, currentCompany]);

//   const options = {
//     chart: {
//       type: 'area',
//       height: '100%',
//       toolbar: {
//         show: true,
//         tools: {
//           download: true,
//           selection: false,
//           zoom: true,
//           zoomin: false,
//           zoomout: false,
//           reset: true,
//         },
//         offsetX: -5,
//         offsetY: -5,
//       },
//       zoom: { enabled: true },
//       animations: { enabled: false },
//       sparkline: { enabled: false },
//       background: 'transparent',
//     },
//     colors: ['#2563eb'],
//     dataLabels: { enabled: false },
//     stroke: { curve: 'smooth', width: 2.5, colors: ['#2563eb'] },
//     fill: {
//       type: 'gradient',
//       gradient: {
//         shadeIntensity: 1,
//         opacityFrom: 0.4,
//         opacityTo: 0.05,
//         stops: [0, 90, 100],
//       },
//     },
//     xaxis: {
//       categories,
//       labels: {
//         style: { colors: '#6b7280', fontSize: '10px', fontWeight: 400 },
//         offsetY: -3,
//       },
//       axisBorder: { show: false },
//       axisTicks: { show: false },
//     },
//     yaxis: {
//       labels: {
//         formatter: (val) => {
//           if (val >= 10000000) return 'Rs. ' + (val / 10000000).toFixed(1) + 'Cr';
//           if (val >= 100000) return 'Rs. ' + (val / 100000).toFixed(1) + 'L';
//           if (val >= 1000) return 'Rs. ' + (val / 1000).toFixed(1) + 'K';
//           return 'Rs. ' + val.toLocaleString();
//         },
//         style: { colors: '#6b7280', fontSize: '9px', fontWeight: 400 },
//         offsetX: -5,
//       },
//       axisBorder: { show: false },
//       axisTicks: { show: false },
//     },
//     tooltip: {
//       y: { formatter: (val) => 'Rs. ' + val.toLocaleString() },
//       style: { fontSize: '11px', fontFamily: 'Inter, system-ui, sans-serif' },
//       theme: 'light',
//     },
//     grid: {
//       borderColor: '#f1f1f1',
//       strokeDashArray: 4,
//       padding: { left: 0, right: 0, top: 5, bottom: 5 },
//     },
//     legend: { show: false },
//   };

//   const series = [{ name: 'Net Sales', data: seriesData }];

//   return (
//     <div className="sc-chart-container">
//       <div className="sc-chart-header">
//         <div className="sc-chart-header-left">
//           <div className="sc-chart-icon sc-chart-icon--sales">
//             <i className="bi bi-graph-up"></i>
//           </div>
//           <div>
//             <h6 className="sc-chart-title">Sales Overview</h6>
//             <small className="sc-chart-subtitle">Today's revenue trend</small>
//           </div>
//         </div>
//       </div>

//       <div className="sc-chart-body">
//         <div className="sc-chart-wrapper" style={{ height: 220 }}>
//           {loading && !salesChartDraftSave ? (
//             <ChartPlaceholder />
//           ) : (
//             <ReactApexChart options={options} series={series} type="area" height={220} />
//           )}
//         </div>
//       </div>
//     </div>
//   );
// };

// export default SalesChart;

//--------------------------------------------------------------end2

import React, { useEffect, useState, useCallback, useRef, useMemo } from 'react';
import axios from 'axios';
import ReactApexChart from 'react-apexcharts';
import { useAuth } from '../../../context/AuthContext';
import { usePageNotRefreshContext } from '../PageNotRefreshContext';
import './SalesChart.css';

const SalesChart = ({ companyId, companyName, fiscalYearJson }) => {
  const { salesChartDraftSave, setSalesChartDraftSave } = usePageNotRefreshContext();
  const { currentCompany } = useAuth();

  const API_BASE_URL = process.env.REACT_APP_API_BASE_URL || 'http://localhost:5142';

  // Seeded from draft if present, so a page refresh shows last-known data instantly
  const [categories, setCategories] = useState(salesChartDraftSave?.categories || []);
  const [seriesData, setSeriesData] = useState(salesChartDraftSave?.seriesData || []);

  // True only until the very first successful fetch (or if draft was pre-seeded)
  const [hasLoadedOnce, setHasLoadedOnce] = useState(
    Boolean(
      salesChartDraftSave?.seriesData && salesChartDraftSave.seriesData.length > 0
    )
  );

  const abortControllerRef = useRef(null);

  const fetchData = useCallback(async () => {
    if (!companyId || !currentCompany) return;

    abortControllerRef.current?.abort();
    abortControllerRef.current = new AbortController();

    try {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId);
      if (companyName) params.append('companyName', companyName);
      if (fiscalYearJson) params.append('fiscalYearJson', fiscalYearJson);

      const url = `${API_BASE_URL}/api/retailer/retailerDashboard/indexv1?${params.toString()}`;

      const response = await axios.get(url, {
        headers: {
          'Content-Type': 'application/json',
          Authorization: `Bearer ${localStorage.getItem('token')}`,
        },
        withCredentials: true,
        signal: abortControllerRef.current.signal,
      });

      if (response.data.success) {
        const { chartData } = response.data.data;
        const newCategories = chartData?.categories ?? [];
        const newSeries = chartData?.series?.[0]?.data ?? [];

        // Update React state — Apex will animate from the old series to the new
        setCategories(newCategories);
        setSeriesData(newSeries);
        setSalesChartDraftSave({ categories: newCategories, seriesData: newSeries });
        setHasLoadedOnce(true);
      }
    } catch (err) {
      if (err.name === 'AbortError') return;
      console.error('Chart data error:', err);
    }
  }, [
    companyId,
    companyName,
    fiscalYearJson,
    setSalesChartDraftSave,
    API_BASE_URL,
    currentCompany,
  ]);

  // Fetch on mount and whenever the company changes
  useEffect(() => {
    fetchData();
    return () => {
      abortControllerRef.current?.abort();
    };
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [companyId, currentCompany]);

  // Memoize options so parent re-renders don't re-trigger animations.
  // Only `categories` is reactive inside options.
  const options = useMemo(
    () => ({
      chart: {
        type: 'area',
        height: '100%',
        toolbar: {
          show: true,
          tools: {
            download: true,
            selection: false,
            zoom: true,
            zoomin: false,
            zoomout: false,
            reset: true,
          },
          offsetX: -5,
          offsetY: -5,
        },
        zoom: { enabled: true },
        // ✨ Real data draws itself in smoothly.
        animations: {
          enabled: true,
          easing: 'easeinout',
          speed: 900,             // draw-in speed on first paint
          animateGradually: {
            enabled: true,
            delay: 120,
          },
          dynamicAnimation: {
            enabled: true,
            speed: 600,           // cross-fade speed when data changes on refetch
          },
        },
        sparkline: { enabled: false },
        background: 'transparent',
      },
      colors: ['#2563eb'],
      dataLabels: { enabled: false },
      stroke: {
        curve: 'smooth',
        width: 2.5,
        colors: ['#2563eb'],
        dashArray: 4,             // subtle "drawn" feel on the stroke
      },
      fill: {
        type: 'gradient',
        gradient: {
          shadeIntensity: 1,
          opacityFrom: 0.4,
          opacityTo: 0.05,
          stops: [0, 90, 100],
        },
      },
      xaxis: {
        categories,
        labels: {
          style: { colors: '#6b7280', fontSize: '10px', fontWeight: 400 },
          offsetY: -3,
        },
        axisBorder: { show: false },
        axisTicks: { show: false },
      },
      yaxis: {
        labels: {
          formatter: (val) => {
            if (val >= 10000000) return 'Rs. ' + (val / 10000000).toFixed(1) + 'Cr';
            if (val >= 100000) return 'Rs. ' + (val / 100000).toFixed(1) + 'L';
            if (val >= 1000) return 'Rs. ' + (val / 1000).toFixed(1) + 'K';
            return 'Rs. ' + val.toLocaleString();
          },
          style: { colors: '#6b7280', fontSize: '9px', fontWeight: 400 },
          offsetX: -5,
        },
        axisBorder: { show: false },
        axisTicks: { show: false },
      },
      tooltip: {
        y: { formatter: (val) => 'Rs. ' + val.toLocaleString() },
        style: { fontSize: '11px', fontFamily: 'Inter, system-ui, sans-serif' },
        theme: 'light',
      },
      grid: {
        borderColor: '#f1f1f1',
        strokeDashArray: 4,
        padding: { left: 0, right: 0, top: 5, bottom: 5 },
      },
      legend: { show: false },
    }),
    [categories]
  );

  const series = useMemo(
    () => [{ name: 'Net Sales', data: seriesData }],
    [seriesData]
  );

  // Only show a spinner on the very first load with zero data.
  // Every refetch after that leaves the chart mounted and animates the update.
  const showFirstLoadSpinner = !hasLoadedOnce && seriesData.length === 0;

  return (
    <div className="sc-chart-container">
      <div className="sc-chart-header">
        <div className="sc-chart-header-left">
          <div className="sc-chart-icon sc-chart-icon--sales">
            <i className="bi bi-graph-up"></i>
          </div>
          <div>
            <h6 className="sc-chart-title">Sales Overview</h6>
            <small className="sc-chart-subtitle">Today's revenue trend</small>
          </div>
        </div>
      </div>

      <div className="sc-chart-body">
        <div className="sc-chart-wrapper" style={{ height: 220 }}>
          {showFirstLoadSpinner ? (
            <div className="sc-chart-loading">
              <div className="sc-spinner" />
              <p className="sc-loading-text">Loading chart data...</p>
            </div>
          ) : (
            <ReactApexChart
              options={options}
              series={series}
              type="area"
              height={220}
            />
          )}
        </div>
      </div>
    </div>
  );
};

export default SalesChart;