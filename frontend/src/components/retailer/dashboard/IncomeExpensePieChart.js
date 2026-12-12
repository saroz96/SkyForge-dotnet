// import React, { useEffect, useState, useCallback, useRef } from 'react';
// import axios from 'axios';
// import ReactApexChart from 'react-apexcharts';
// import { useAuth } from '../../../context/AuthContext';
// import { usePageNotRefreshContext } from '../PageNotRefreshContext';
// import './IncomeExpensePieChart.css';

// const IncomeExpensePieChart = ({ companyId, companyName, fiscalYearJson }) => {
//   const { pieChartDraftSave, setPieChartDraftSave } = usePageNotRefreshContext();
//   const { currentCompany } = useAuth();

//   const API_BASE_URL = process.env.REACT_APP_API_BASE_URL || 'http://localhost:5142';

//   const [loading, setLoading] = useState(!pieChartDraftSave);

//   // Declarative chart data — seeded from cache
//   const [labels, setLabels] = useState(pieChartDraftSave?.labels || []);
//   const [series, setSeries] = useState(pieChartDraftSave?.series || []);
//   const [colors, setColors] = useState(pieChartDraftSave?.colors || []);
//   const [summary, setSummary] = useState(
//     pieChartDraftSave?.summary || { totalIncome: 0, totalExpenses: 0 }
//   );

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

//       if (!response.data.success) {
//         throw new Error(response.data.error || 'Failed to load data');
//       }

//       const { pieChartData } = response.data.data;

//       let nextLabels, nextSeries, nextColors, nextSummary;

//       if (pieChartData && pieChartData.segments) {
//         nextLabels = pieChartData.segments.map((s) => s.label);
//         nextSeries = pieChartData.segments.map((s) => Number(s.value));
//         nextColors = pieChartData.segments.map((s) => s.color);
//         nextSummary = {
//           totalIncome: Number(pieChartData.totalIncome) || 0,
//           totalExpenses: Number(pieChartData.totalExpenses) || 0,
//         };
//       } else {
//         nextLabels = ['No Data'];
//         nextSeries = [1];
//         nextColors = ['#e5e7eb'];
//         nextSummary = { totalIncome: 0, totalExpenses: 0 };
//       }

//       setLabels(nextLabels);
//       setSeries(nextSeries);
//       setColors(nextColors);
//       setSummary(nextSummary);
//       setPieChartDraftSave({
//         labels: nextLabels,
//         series: nextSeries,
//         colors: nextColors,
//         summary: nextSummary,
//       });
//     } catch (err) {
//       if (err.name === 'AbortError') return;
//       console.error('Pie chart data error:', err);
//     } finally {
//       setLoading(false);
//     }
//   }, [
//     companyId,
//     companyName,
//     fiscalYearJson,
//     setPieChartDraftSave,
//     API_BASE_URL,
//     currentCompany,
//   ]);

//   // Fetch on mount / company change
//   useEffect(() => {
//     fetchData();

//     return () => {
//       abortControllerRef.current?.abort();
//     };
//     // eslint-disable-next-line react-hooks/exhaustive-deps
//   }, [companyId, currentCompany]);

//   // Profit/loss derived from summary
//   const profit = summary.totalIncome - summary.totalExpenses;
//   const isProfit = profit >= 0;
//   const netTotal = profit;

//   const options = {
//     chart: {
//       type: 'donut',
//       height: '100%',
//       toolbar: {
//         show: true,
//         tools: {
//           download: true,
//           selection: false,
//           zoom: false,
//           zoomin: false,
//           zoomout: false,
//           reset: false,
//         },
//         offsetX: -5,
//         offsetY: -5,
//       },
//       animations: { enabled: false },
//       background: 'transparent',
//     },
//     labels,
//     colors: colors.length > 0
//       ? colors
//       : ['#2563eb', '#3b82f6', '#60a5fa', '#ef4444', '#f87171', '#fca5a5'],
//     dataLabels: {
//       enabled: true,
//       formatter: (val, opts) =>
//         opts.w.globals.series[opts.seriesIndex] > 0 ? val.toFixed(1) + '%' : '',
//       style: {
//         fontSize: '10px',
//         fontWeight: 500,
//         colors: ['#1f2937'],
//       },
//       dropShadow: { enabled: false },
//     },
//     plotOptions: {
//       pie: {
//         donut: {
//           size: '55%',
//           labels: {
//             show: true,
//             name: {
//               show: true,
//               fontSize: '12px',
//               fontFamily: 'Inter, system-ui, sans-serif',
//               fontWeight: 500,
//               color: '#374151',
//               offsetY: -10,
//             },
//             value: {
//               show: true,
//               fontSize: '11px',
//               fontFamily: 'Inter, system-ui, sans-serif',
//               fontWeight: 600,
//               color: '#1f2937',
//               offsetY: 10,
//               formatter: (val) => 'Rs. ' + Number(val).toLocaleString(),
//             },
//             total: {
//               show: true,
//               label: 'Net Total',
//               fontSize: '11px',
//               fontFamily: 'Inter, system-ui, sans-serif',
//               fontWeight: 400,
//               color: '#6b7280',
//               formatter: () => 'Rs. ' + Number(netTotal).toLocaleString(),
//             },
//           },
//         },
//       },
//     },
//     tooltip: {
//       y: { formatter: (val) => 'Rs. ' + val.toLocaleString() },
//       style: { fontSize: '11px', fontFamily: 'Inter, system-ui, sans-serif' },
//       theme: 'light',
//     },
//     responsive: [
//       {
//         breakpoint: 480,
//         options: {
//           chart: { height: 250 },
//           legend: { fontSize: '10px' },
//         },
//       },
//     ],
//   };

//   // ----- Loading -----
//   if (loading && !pieChartDraftSave) {
//     return (
//       <div className="pie-chart-container">
//         <div className="pie-chart-header">
//           <div className="pie-chart-header-left">
//             <div className="pie-chart-icon">
//               <i className="bi bi-pie-chart"></i>
//             </div>
//             <div>
//               <h6 className="pie-chart-title">Income vs Expenses</h6>
//               <small className="pie-chart-subtitle">Cash flow breakdown</small>
//             </div>
//           </div>
//         </div>
//         <div className="pie-chart-loading">
//           <div className="pie-spinner"></div>
//           <p className="pie-loading-text">Loading chart data...</p>
//         </div>
//       </div>
//     );
//   }

//   // ----- Main render -----
//   return (
//     <div className="pie-chart-container">
//       <div className="pie-chart-header">
//         <div className="pie-chart-header-left">
//           <div className="pie-chart-icon">
//             <i className="bi bi-pie-chart"></i>
//           </div>
//           <div>
//             <h6 className="pie-chart-title">Income vs Expenses</h6>
//             <small className="pie-chart-subtitle">Cash flow breakdown</small>
//           </div>
//         </div>
//       </div>

//       {/* Summary Cards */}
//       <div className="pie-summary-grid">
//         <div className="pie-summary-card pie-summary-income">
//           <div className="pie-summary-label">Income</div>
//           <div className="pie-summary-value text-success">
//             Rs. {summary.totalIncome.toLocaleString()}
//           </div>
//         </div>
//         <div className="pie-summary-card pie-summary-expense">
//           <div className="pie-summary-label">Expenses</div>
//           <div className="pie-summary-value text-danger">
//             Rs. {summary.totalExpenses.toLocaleString()}
//           </div>
//         </div>
//         <div className={`pie-summary-card ${isProfit ? 'pie-summary-profit' : 'pie-summary-loss'}`}>
//           {/* <div className="pie-summary-label">Net {isProfit ? 'Profit' : 'Loss'}</div> */}
// <div className="pie-summary-label">
//   {isProfit ? 'Surplus' : 'Deficit'}
// </div>
//           <div className={`pie-summary-value ${isProfit ? 'text-success' : 'text-danger'}`}>
//             {isProfit ? '' : '-'} Rs. {Math.abs(profit).toLocaleString()}
//           </div>
//         </div>
//       </div>

//       <div className="pie-chart-body">
//         <ReactApexChart
//           options={options}
//           series={series}
//           type="donut"
//           height="100%"
//         />
//       </div>
//     </div>
//   );
// };

// export default IncomeExpensePieChart;

//---------------------------------------------------------------------end1

import React, { useEffect, useState, useCallback, useRef, useMemo } from 'react';
import axios from 'axios';
import ReactApexChart from 'react-apexcharts';
import { useAuth } from '../../../context/AuthContext';
import { usePageNotRefreshContext } from '../PageNotRefreshContext';
import './IncomeExpensePieChart.css';

// ────────────────────────────────────────────────────────────
// Donut-shaped skeleton — arcs draw themselves in
// ────────────────────────────────────────────────────────────
const PieChartSkeleton = () => {
  // Ring geometry: outer R=42, inner r=28, center at (50, 50) in a 100×100 viewBox
  const R = 42;
  const r = 26;

  // Four arcs so it reads as a donut (income / expense / two more segments)
  const arcs = [
    { start: -90, sweep: 140, color: '#2563eb', opacity: 1.0, dur: '2.2s' },
    { start: 50, sweep: 90, color: '#3b82f6', opacity: 0.75, dur: '2.2s' },
    { start: 140, sweep: 60, color: '#60a5fa', opacity: 0.55, dur: '2.2s' },
    { start: 200, sweep: 70, color: '#93c5fd', opacity: 0.4, dur: '2.2s' },
  ];

  // Convert polar → SVG arc path
  const arcPath = (cx, cy, rOut, rIn, startDeg, sweepDeg) => {
    const rad = (deg) => (deg * Math.PI) / 180;
    const s = startDeg;
    const e = startDeg + sweepDeg;
    const large = sweepDeg > 180 ? 1 : 0;

    const p1 = [cx + rOut * Math.cos(rad(s)), cy + rOut * Math.sin(rad(s))];
    const p2 = [cx + rOut * Math.cos(rad(e)), cy + rOut * Math.sin(rad(e))];
    const p3 = [cx + rIn * Math.cos(rad(e)), cy + rIn * Math.sin(rad(e))];
    const p4 = [cx + rIn * Math.cos(rad(s)), cy + rIn * Math.sin(rad(s))];

    return [
      `M ${p1[0]},${p1[1]}`,
      `A ${rOut},${rOut} 0 ${large} 1 ${p2[0]},${p2[1]}`,
      `L ${p3[0]},${p3[1]}`,
      `A ${rIn},${rIn} 0 ${large} 0 ${p4[0]},${p4[1]}`,
      'Z',
    ].join(' ');
  };

  return (
    <div className="pie-skeleton" role="status" aria-live="polite">
      <svg className="pie-skeleton-svg" viewBox="0 0 100 100">
        {/* faint track ring behind arcs */}
        <circle
          cx="50"
          cy="50"
          r={(R + r) / 2}
          fill="none"
          stroke="#eef1f5"
          strokeWidth={R - r}
        />

        {/* animated segment arcs */}
        {arcs.map((a, i) => {
          const d = arcPath(50, 50, R, r, a.start, a.sweep);
          return (
            <path
              key={i}
              d={d}
              fill={a.color}
              opacity={a.opacity}
              className="pie-skeleton-arc"
              style={{
                animationDelay: `${i * 0.25}s`,
                animationDuration: a.dur,
              }}
            />
          );
        })}

        {/* center label placeholder text (faint) */}
        <text
          x="50"
          y="48"
          textAnchor="middle"
          fontSize="5"
          fill="#cbd5e1"
          fontWeight="600"
        >
          Loading
        </text>
        <text
          x="50"
          y="56"
          textAnchor="middle"
          fontSize="4"
          fill="#d1d5db"
          fontWeight="400"
        >
          chart…
        </text>
      </svg>

      {/* <div className="pie-skeleton-caption">
        <span className="pie-skeleton-dot" />
        <span>Preparing your breakdown…</span>
      </div> */}
    </div>
  );
};

const IncomeExpensePieChart = ({ companyId, companyName, fiscalYearJson }) => {
  const { pieChartDraftSave, setPieChartDraftSave } = usePageNotRefreshContext();
  const { currentCompany } = useAuth();

  const API_BASE_URL = process.env.REACT_APP_API_BASE_URL || 'http://localhost:5142';

  // Seeded from cache so page-refresh shows last-known data instantly
  const [labels, setLabels] = useState(pieChartDraftSave?.labels || []);
  const [series, setSeries] = useState(pieChartDraftSave?.series || []);
  const [colors, setColors] = useState(pieChartDraftSave?.colors || []);
  const [summary, setSummary] = useState(
    pieChartDraftSave?.summary || { totalIncome: 0, totalExpenses: 0 }
  );

  // True once any real data has ever been rendered
  const [hasLoadedOnce, setHasLoadedOnce] = useState(
    Boolean(pieChartDraftSave?.series && pieChartDraftSave.series.length > 0)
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

      if (!response.data.success) {
        throw new Error(response.data.error || 'Failed to load data');
      }

      const { pieChartData } = response.data.data;

      let nextLabels, nextSeries, nextColors, nextSummary;

      if (pieChartData && pieChartData.segments && pieChartData.segments.length > 0) {
        nextLabels = pieChartData.segments.map((s) => s.label);
        nextSeries = pieChartData.segments.map((s) => Number(s.value));
        nextColors = pieChartData.segments.map((s) => s.color);
        nextSummary = {
          totalIncome: Number(pieChartData.totalIncome) || 0,
          totalExpenses: Number(pieChartData.totalExpenses) || 0,
        };
      } else {
        nextLabels = ['No Data'];
        nextSeries = [1];
        nextColors = ['#e5e7eb'];
        nextSummary = { totalIncome: 0, totalExpenses: 0 };
      }

      // Update React state — Apex animates the donut to the new segments
      setLabels(nextLabels);
      setSeries(nextSeries);
      setColors(nextColors);
      setSummary(nextSummary);
      setPieChartDraftSave({
        labels: nextLabels,
        series: nextSeries,
        colors: nextColors,
        summary: nextSummary,
      });
      setHasLoadedOnce(true);
    } catch (err) {
      if (err.name === 'AbortError') return;
      console.error('Pie chart data error:', err);
    }
  }, [
    companyId,
    companyName,
    fiscalYearJson,
    setPieChartDraftSave,
    API_BASE_URL,
    currentCompany,
  ]);

  // Fetch on mount / company change
  useEffect(() => {
    fetchData();
    return () => {
      abortControllerRef.current?.abort();
    };
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [companyId, currentCompany]);

  // Profit/loss derived from summary
  const profit = summary.totalIncome - summary.totalExpenses;
  const isProfit = profit >= 0;
  const netTotal = profit;

  // Memoize options so re-renders don't replay animation.
  // Reactive inputs: labels, colors, summary (netTotal).
  const options = useMemo(
    () => ({
      chart: {
        type: 'donut',
        height: '100%',
        toolbar: {
          show: true,
          tools: {
            download: true,
            selection: false,
            zoom: false,
            zoomin: false,
            zoomout: false,
            reset: false,
          },
          offsetX: -5,
          offsetY: -5,
        },
        // ✨ Real data animates in smoothly and morphs on refetch
        animations: {
          enabled: true,
          easing: 'easeinout',
          speed: 900,
          animateGradually: { enabled: true, delay: 150 },
          dynamicAnimation: { enabled: true, speed: 600 },
        },
        background: 'transparent',
      },
      labels,
      colors:
        colors.length > 0
          ? colors
          : ['#2563eb', '#3b82f6', '#60a5fa', '#ef4444', '#f87171', '#fca5a5'],
      dataLabels: {
        enabled: true,
        formatter: (val, opts) =>
          opts.w.globals.series[opts.seriesIndex] > 0 ? val.toFixed(1) + '%' : '',
        style: {
          fontSize: '10px',
          fontWeight: 500,
          colors: ['#1f2937'],
        },
        dropShadow: { enabled: false },
      },
      plotOptions: {
        pie: {
          donut: {
            size: '55%',
            labels: {
              show: true,
              name: {
                show: true,
                fontSize: '12px',
                fontFamily: 'Inter, system-ui, sans-serif',
                fontWeight: 500,
                color: '#374151',
                offsetY: -10,
              },
              value: {
                show: true,
                fontSize: '11px',
                fontFamily: 'Inter, system-ui, sans-serif',
                fontWeight: 600,
                color: '#1f2937',
                offsetY: 10,
                formatter: (val) => 'Rs. ' + Number(val).toLocaleString(),
              },
              total: {
                show: true,
                label: 'Net Total',
                fontSize: '11px',
                fontFamily: 'Inter, system-ui, sans-serif',
                fontWeight: 400,
                color: '#6b7280',
                formatter: () => 'Rs. ' + Number(netTotal).toLocaleString(),
              },
            },
          },
        },
      },
      tooltip: {
        y: { formatter: (val) => 'Rs. ' + val.toLocaleString() },
        style: { fontSize: '11px', fontFamily: 'Inter, system-ui, sans-serif' },
        theme: 'light',
      },
      responsive: [
        {
          breakpoint: 480,
          options: {
            chart: { height: 250 },
            legend: { fontSize: '10px' },
          },
        },
      ],
    }),
    [labels, colors, netTotal]
  );

  const apexSeries = useMemo(() => series, [series]);

  // Skeleton only on first-ever load
  const showFirstLoadSkeleton = !hasLoadedOnce && series.length === 0;

  return (
    <div className="pie-chart-container">
      <div className="pie-chart-header">
        <div className="pie-chart-header-left">
          <div className="pie-chart-icon">
            <i className="bi bi-pie-chart"></i>
          </div>
          <div>
            <h6 className="pie-chart-title">Income vs Expenses</h6>
            <small className="pie-chart-subtitle">Cash flow breakdown</small>
          </div>
        </div>
      </div>

      {/* Summary cards — always rendered once data exists */}
      {!showFirstLoadSkeleton && (
        <div className="pie-summary-grid">
          <div className="pie-summary-card pie-summary-income">
            <div className="pie-summary-label">Income</div>
            <div className="pie-summary-value text-success">
              Rs. {summary.totalIncome.toLocaleString()}
            </div>
          </div>
          <div className="pie-summary-card pie-summary-expense">
            <div className="pie-summary-label">Expenses</div>
            <div className="pie-summary-value text-danger">
              Rs. {summary.totalExpenses.toLocaleString()}
            </div>
          </div>
          <div
            className={`pie-summary-card ${
              isProfit ? 'pie-summary-profit' : 'pie-summary-loss'
            }`}
          >
            <div className="pie-summary-label">
              {isProfit ? 'Surplus' : 'Deficit'}
            </div>
            <div
              className={`pie-summary-value ${
                isProfit ? 'text-success' : 'text-danger'
              }`}
            >
              {isProfit ? '' : '-'} Rs. {Math.abs(profit).toLocaleString()}
            </div>
          </div>
        </div>
      )}

      <div className="pie-chart-body">
        {showFirstLoadSkeleton ? (
          <PieChartSkeleton />
        ) : (
          <ReactApexChart
            options={options}
            series={apexSeries}
            type="donut"
            height="100%"
          />
        )}
      </div>
    </div>
  );
};

export default IncomeExpensePieChart;