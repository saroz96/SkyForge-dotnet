import React, { useState, useEffect } from 'react';
import axios from 'axios';
import ReactApexChart from 'react-apexcharts';

const SalesVsPurchaseChart = ({ companyId, companyName, fiscalYearJson }) => {
    const [loading, setLoading] = useState(true);
    const [categories, setCategories] = useState([]);
    const [salesData, setSalesData] = useState([]);
    const [purchaseData, setPurchaseData] = useState([]);
    const [error, setError] = useState(null);

    const api = axios.create({
        baseURL: process.env.REACT_APP_API_BASE_URL || '',
        withCredentials: true,
    });
    api.interceptors.request.use(cfg => {
        const token = localStorage.getItem('token');
        if (token) cfg.headers.Authorization = `Bearer ${token}`;
        return cfg;
    });

    useEffect(() => {
        const fetchTrend = async () => {
            if (!companyId) return;
            setLoading(true);
            setError(null);
            try {
                const res = await api.get('/api/retailer/retailerDashboard/sales-vs-purchase-trend', {
                    params: { companyId, fiscalYearJson }
                });
                const data = res.data?.data;
                if (data) {
                    setCategories(data.categories || []);
                    const salesSeries = data.series?.find(s => s.name === 'Sales');
                    const purchaseSeries = data.series?.find(s => s.name === 'Purchase');
                    setSalesData(salesSeries?.data || []);
                    setPurchaseData(purchaseSeries?.data || []);
                }
            } catch (err) {
                console.error('Failed to load trend:', err);
                setError('Failed to load trend data');
            } finally {
                setLoading(false);
            }
        };
        fetchTrend();
    }, [companyId, fiscalYearJson]);

    const options = {
        chart: {
            type: 'area',
            height: '100%', // ✅ Changed to 100% to fill the flex container
            toolbar: { show: false },
            fontFamily: 'Inter, sans-serif',
            zoom: { enabled: false },
            animations: { enabled: false }
        },
        colors: ['#3b82f6', '#f97316'],
        dataLabels: { enabled: false },
        stroke: { curve: 'smooth', width: 3 },
        fill: {
            type: 'gradient',
            gradient: {
                shadeIntensity: 1,
                opacityFrom: 0.35,
                opacityTo: 0.05,
                stops: [0, 90, 100],
            },
        },
        markers: {
            size: 0,
            hover: { size: 5 },
        },
        xaxis: {
            categories,
            labels: { 
                style: { colors: '#94a3b8', fontSize: '12px' },
                rotate: -45,
                rotateAlways: false
            },
            axisBorder: { show: false },
            axisTicks: { show: false },
        },
        yaxis: {
            labels: {
                style: { colors: '#94a3b8', fontSize: '12px' },
                formatter: (val) => {
                    if (val >= 100000) return (val / 100000).toFixed(2) + 'L';
                    if (val >= 1000) return (val / 1000).toFixed(1) + 'K';
                    return val;
                },
            },
        },
        grid: {
            borderColor: '#e8ecf1',
            strokeDashArray: 4,
            padding: { left: 10, right: 10 },
        },
        legend: {
            position: 'top',
            horizontalAlign: 'right',
            markers: { radius: 3 },
            labels: { colors: '#475569' },
        },
        tooltip: {
            shared: true,
            y: { formatter: (v) => `Rs. ${v.toLocaleString()}` },
        },
    };

    const series = [
        { name: 'Sales', data: salesData },
        { name: 'Purchase', data: purchaseData },
    ];

    return (
        <div style={{
            background: '#fff', borderRadius: 12, padding: '20px',
            boxShadow: '0 1px 3px rgba(0,0,0,0.06)', border: '1px solid #e8ecf1',
            height: '100%', // ✅ Fills the grid row height
            display: 'flex', 
            flexDirection: 'column',
            minHeight: '350px' // ✅ Sets a good baseline height
        }}>
            <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 16 }}>
                <h3 style={{ margin: 0, fontSize: 15, fontWeight: 700, color: '#1a202c', textTransform: 'uppercase', letterSpacing: 0.5 }}>
                    Sales vs Purchase Trend
                </h3>
            </div>

            <div style={{ flex: 1, minHeight: 0, position: 'relative' }}>
                {loading ? (
                    <div style={{ position: 'absolute', inset: 0, display: 'flex', alignItems: 'center', justifyContent: 'center' }}>
                        <div className="spinner-border" style={{ color: '#2563eb' }} />
                    </div>
                ) : error ? (
                    <div style={{ position: 'absolute', inset: 0, display: 'flex', alignItems: 'center', justifyContent: 'center', color: '#ef4444' }}>
                        {error}
                    </div>
                ) : (
                    // ✅ Use height="100%" so it scales with the flex container
                    <ReactApexChart options={options} series={series} type="area" height="100%" />
                )}
            </div>
        </div>
    );
};

export default SalesVsPurchaseChart;