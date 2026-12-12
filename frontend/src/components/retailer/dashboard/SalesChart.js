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

import React, { useEffect, useState, useCallback, useRef } from 'react';
import axios from 'axios';
import ReactApexChart from 'react-apexcharts';
import { useAuth } from '../../../context/AuthContext';
import { usePageNotRefreshContext } from '../PageNotRefreshContext';
import './SalesChart.css';

// ────────────────────────────────────────────────────────────
// Ghost chart: renders the user's actual data as a faded
// "loading" state with a shimmer sweep. Real shape, not fake.
// ────────────────────────────────────────────────────────────
// const GhostChart = ({ categories = [], seriesData = [] }) => {
//   const safeCategories = categories.length ? categories : ['', '', '', '', '', ''];
//   const safeSeries = seriesData.length ? seriesData : [0, 0, 0, 0, 0, 0];

//   const options = {
//     chart: {
//       type: 'area',
//       height: '100%',
//       toolbar: { show: false },
//       zoom: { enabled: false },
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
//         opacityFrom: 0.22,
//         opacityTo: 0.02,
//         stops: [0, 90, 100],
//       },
//     },
//     xaxis: {
//       categories: safeCategories,
//       labels: {
//         style: { colors: '#c7d0db', fontSize: '10px', fontWeight: 400 },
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
//         style: { colors: '#c7d0db', fontSize: '9px', fontWeight: 400 },
//         offsetX: -5,
//       },
//       axisBorder: { show: false },
//       axisTicks: { show: false },
//     },
//     tooltip: { enabled: false },
//     grid: {
//       borderColor: '#eef1f5',
//       strokeDashArray: 4,
//       padding: { left: 0, right: 0, top: 5, bottom: 5 },
//     },
//     legend: { show: false },
//   };

//   return (
//     <div className="sc-ghost-chart" role="status" aria-live="polite">
//       <div className="sc-ghost-chart-inner">
//         <ReactApexChart
//           options={options}
//           series={[{ name: 'Net Sales', data: safeSeries }]}
//           type="area"
//           height={220}
//         />
//       </div>

//       {/* Shimmer sweep across the ghost */}
//       <div className="sc-ghost-shimmer" />

//       {/* Caption */}
//       <div className="sc-ghost-caption">
//         <span className="sc-placeholder-dot" />
//         <span>Updating your sales data…</span>
//       </div>
//     </div>
//   );
// };

// ────────────────────────────────────────────────────────────
// Animated GhostChart — the user's real line draws itself,
// a cursor dot traces the actual data path.
// ────────────────────────────────────────────────────────────
const GhostChart = ({ categories = [], seriesData = [] }) => {
  const safeCategories = categories.length ? categories : ['', '', '', '', '', ''];
  const safeSeries = seriesData.length ? seriesData : [0, 0, 0, 0, 0, 0];

  // ── Build the SVG path that matches the real data ──
  // We map data points onto a 1000×220 viewBox (same aspect as chart).
  const W = 1000;
  const H = 220;
  const PAD_X = 20;
  const PAD_Y = 20;
  const chartW = W - PAD_X * 2;
  const chartH = H - PAD_Y * 2;

  const maxVal = Math.max(...safeSeries, 1);
  const minVal = 0;
  const stepX = safeSeries.length > 1 ? chartW / (safeSeries.length - 1) : 0;

  const points = safeSeries.map((v, i) => {
    const x = PAD_X + i * stepX;
    const y = PAD_Y + chartH - ((v - minVal) / (maxVal - minVal)) * chartH;
    return [x, y];
  });

  // Smooth path (Catmull-Rom → cubic Bezier approximation)
  const buildSmoothPath = (pts) => {
    if (pts.length < 2) return '';
    let d = `M ${pts[0][0]},${pts[0][1]}`;
    for (let i = 0; i < pts.length - 1; i++) {
      const p0 = pts[i - 1] || pts[i];
      const p1 = pts[i];
      const p2 = pts[i + 1];
      const p3 = pts[i + 2] || p2;
      const cp1x = p1[0] + (p2[0] - p0[0]) / 6;
      const cp1y = p1[1] + (p2[1] - p0[1]) / 6;
      const cp2x = p2[0] - (p3[0] - p1[0]) / 6;
      const cp2y = p2[1] - (p3[1] - p1[1]) / 6;
      d += ` C ${cp1x},${cp1y} ${cp2x},${cp2y} ${p2[0]},${p2[1]}`;
    }
    return d;
  };

  const linePath = buildSmoothPath(points);
  const areaPath = linePath
    ? `${linePath} L ${points[points.length - 1][0]},${H - PAD_Y} L ${points[0][0]},${H - PAD_Y} Z`
    : '';

  return (
    <div className="sc-ghost-chart" role="status" aria-live="polite">
      <svg
        className="sc-ghost-svg"
        viewBox={`0 0 ${W} ${H}`}
        preserveAspectRatio="none"
        aria-hidden="true"
      >
        <defs>
          {/* Area fill under the line */}
          <linearGradient id="scGhostArea" x1="0" y1="0" x2="0" y2="1">
            <stop offset="0%" stopColor="#2563eb" stopOpacity="0.20" />
            <stop offset="100%" stopColor="#2563eb" stopOpacity="0" />
          </linearGradient>

          {/* Gradient for the moving stroke so the "draw head" glows */}
          <linearGradient id="scGhostStroke" x1="0" y1="0" x2="1" y2="0">
            <stop offset="0%" stopColor="#2563eb" stopOpacity="0.15" />
            <stop offset="45%" stopColor="#2563eb" stopOpacity="0.55" />
            <stop offset="55%" stopColor="#2563eb" stopOpacity="1" />
            <stop offset="100%" stopColor="#2563eb" stopOpacity="0.15" />
            <animate
              attributeName="x1"
              values="-1;1"
              dur="2.2s"
              repeatCount="indefinite"
            />
            <animate
              attributeName="x2"
              values="0;2"
              dur="2.2s"
              repeatCount="indefinite"
            />
          </linearGradient>
        </defs>

        {/* Faint grid lines — matches the real chart's feel */}
        {[0.25, 0.5, 0.75].map((ratio) => (
          <line
            key={ratio}
            x1={PAD_X}
            y1={PAD_Y + chartH * ratio}
            x2={W - PAD_X}
            y2={PAD_Y + chartH * ratio}
            stroke="#eef1f5"
            strokeDasharray="4 6"
            strokeWidth="1"
          />
        ))}

        {/* Area fill (fades in softly, stays static behind the drawing line) */}
        {areaPath && (
          <path
            d={areaPath}
            fill="url(#scGhostArea)"
            className="sc-ghost-area"
          />
        )}

        {/* The animated line: draws itself left→right, loops */}
        {linePath && (
          <path
            d={linePath}
            fill="none"
            stroke="url(#scGhostStroke)"
            strokeWidth="2.5"
            strokeLinecap="round"
            strokeLinejoin="round"
            className="sc-ghost-line"
          />
        )}

        {/* Data points: small circles, pop in after the line passes */}
        {points.map(([x, y], i) => (
          <circle
            key={i}
            cx={x}
            cy={y}
            r="2.5"
            fill="#fff"
            stroke="#2563eb"
            strokeWidth="1.5"
            className="sc-ghost-dot"
            style={{ animationDelay: `${(i / points.length) * 2.2}s` }}
          />
        ))}

        {/* Travelling cursor: a glowing dot that runs along the actual path */}
        {linePath && (
          <g className="sc-ghost-cursor-group">
            <circle r="7" fill="#2563eb" opacity="0.18" />
            <circle r="4" fill="#2563eb" />
            <circle r="4" fill="#2563eb" opacity="0.9">
              <animateMotion
                dur="2.2s"
                repeatCount="indefinite"
                path={linePath}
                rotate="auto"
              />
            </circle>
          </g>
        )}
      </svg>

      <div className="sc-ghost-caption">
        <span className="sc-placeholder-dot" />
        <span>Updating your sales data…</span>
      </div>
    </div>
  );
};

// ────────────────────────────────────────────────────────────
// First-load placeholder: no prior data exists yet.
// Still keeps chart shape (grid + axes), draws the line in.
// ────────────────────────────────────────────────────────────
const FirstLoadPlaceholder = () => {
  const path =
    'M0,110 C40,95 70,120 110,100 C150,80 180,105 220,88 C260,72 290,95 330,78 C370,62 400,84 440,68 C480,52 510,70 550,58';

  return (
    <div className="sc-chart-placeholder" role="status" aria-live="polite">
      <svg className="sc-placeholder-svg" viewBox="0 0 550 160" preserveAspectRatio="none">
        <defs>
          <linearGradient id="scAreaFill" x1="0" y1="0" x2="0" y2="1">
            <stop offset="0%" stopColor="#2563eb" stopOpacity="0.14" />
            <stop offset="100%" stopColor="#2563eb" stopOpacity="0" />
          </linearGradient>
          <linearGradient id="scLineGrad" x1="0" y1="0" x2="1" y2="0">
            <stop offset="0%" stopColor="#2563eb" stopOpacity="0.15" />
            <stop offset="50%" stopColor="#2563eb" stopOpacity="1" />
            <stop offset="100%" stopColor="#2563eb" stopOpacity="0.15" />
            <animate attributeName="x1" values="-1;1" dur="1.6s" repeatCount="indefinite" />
            <animate attributeName="x2" values="0;2" dur="1.6s" repeatCount="indefinite" />
          </linearGradient>
        </defs>

        {[40, 80, 120].map((y) => (
          <line
            key={y}
            x1="0"
            y1={y}
            x2="550"
            y2={y}
            stroke="#e5e7eb"
            strokeDasharray="4 6"
            strokeWidth="1"
          />
        ))}

        <path
          d={`${path} L550,160 L0,160 Z`}
          fill="url(#scAreaFill)"
          className="sc-placeholder-area"
        />
        <path
          d={path}
          fill="none"
          stroke="url(#scLineGrad)"
          strokeWidth="2.5"
          strokeLinecap="round"
          className="sc-placeholder-line"
        />
        <circle r="4" fill="#2563eb" className="sc-placeholder-cursor">
          <animateMotion dur="2.4s" repeatCount="indefinite" path={path} />
        </circle>
      </svg>

      <div className="sc-placeholder-caption">
        <span className="sc-placeholder-dot" />
        <span>Preparing your sales data…</span>
      </div>
    </div>
  );
};

const SalesChart = ({ companyId, companyName, fiscalYearJson }) => {
  const { salesChartDraftSave, setSalesChartDraftSave } = usePageNotRefreshContext();
  const { currentCompany } = useAuth();

  const API_BASE_URL = process.env.REACT_APP_API_BASE_URL || 'http://localhost:5142';

  const [loading, setLoading] = useState(!salesChartDraftSave);
  const [categories, setCategories] = useState(salesChartDraftSave?.categories || []);
  const [seriesData, setSeriesData] = useState(salesChartDraftSave?.seriesData || []);

  // Keep the last successful shape so refetches never blank out
  const lastShapeRef = useRef(
    salesChartDraftSave
      ? { categories: salesChartDraftSave.categories, seriesData: salesChartDraftSave.seriesData }
      : null
  );

  const abortControllerRef = useRef(null);

  const fetchData = useCallback(async () => {
    if (!companyId || !currentCompany) return;

    abortControllerRef.current?.abort();
    abortControllerRef.current = new AbortController();

    try {
      setLoading(true);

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
        const newCategories = chartData.categories;
        const newSeries = chartData.series[0].data;

        lastShapeRef.current = { categories: newCategories, seriesData: newSeries };

        setCategories(newCategories);
        setSeriesData(newSeries);
        setSalesChartDraftSave({ categories: newCategories, seriesData: newSeries });
      }
    } catch (err) {
      if (err.name === 'AbortError') return;
      console.error('Chart data error:', err);
    } finally {
      setLoading(false);
    }
  }, [companyId, companyName, fiscalYearJson, setSalesChartDraftSave, API_BASE_URL, currentCompany]);

  useEffect(() => {
    fetchData();
    return () => {
      abortControllerRef.current?.abort();
    };
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [companyId, currentCompany]);

  const options = {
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
      animations: { enabled: false },
      sparkline: { enabled: false },
      background: 'transparent',
    },
    colors: ['#2563eb'],
    dataLabels: { enabled: false },
    stroke: { curve: 'smooth', width: 2.5, colors: ['#2563eb'] },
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
  };

  const series = [{ name: 'Net Sales', data: seriesData }];

  // ──────────────────────────────────────────────────
  // Decide what to render
  // ──────────────────────────────────────────────────
  const hasAnyShape =
    lastShapeRef.current &&
    lastShapeRef.current.seriesData &&
    lastShapeRef.current.seriesData.length > 0;

  const showGhost = loading && hasAnyShape;
  const showFirstLoad = loading && !hasAnyShape;
  const showReal = !loading;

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
          {showFirstLoad && <FirstLoadPlaceholder />}

          {showGhost && (
            <GhostChart
              categories={lastShapeRef.current.categories}
              seriesData={lastShapeRef.current.seriesData}
            />
          )}

          {/* Keep the real chart mounted once we have data, so it never re-mounts.
              Hide it visually while loading — ghost overlays it. */}
          {hasAnyShape && (
            <div
              style={{
                position: 'relative',
                height: 220,
                visibility: showGhost ? 'hidden' : 'visible',
              }}
            >
              <ReactApexChart
                options={options}
                series={series}
                type="area"
                height={220}
              />
            </div>
          )}

          {showReal && !hasAnyShape && (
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