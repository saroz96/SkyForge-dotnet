import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import {
  FaHome,
  FaShoppingCart,
  FaUsers,
  FaBox,
  FaChartLine,
  FaUserCircle,
  FaCalendarCheck,
  FaStore,
  FaTruck,
  FaThLarge,
  FaLayerGroup,
  FaChevronDown,
  FaBook,
  FaClipboardList,
} from 'react-icons/fa';
import './RetailerSidebar.css';

const RetailerSidebar = ({ currentUser }) => {
  const navigate = useNavigate();
  const [isHovered, setIsHovered] = useState(false);
  const [activeMenu, setActiveMenu] = useState('Dashboard');
  const [expandedMenu, setExpandedMenu] = useState(null);

  // Sidebar menu items with icons
  const menuItems = [
    { key: 'dashboard', icon: <FaHome size={18} />, label: 'Dashboard', path: '/retailerDashboard/indexv1' },
    { key: 'daybook', icon: <FaBook size={18} />, label: 'Day Book', path: '/retailer/day-book' },
    { key: 'bulk', icon: <FaLayerGroup size={18} />, label: 'Bulk Update', path: '/retailer/items/bulk-delete' },
    // {
    //   key: 'ecommerce',
    //   icon: <FaThLarge size={18} />,
    //   label: 'Ecommerce',
    //   badge: 'New',
    //   children: [
    //     { label: 'Products', path: '/retailer/ecommerce/products' },
    //     { label: 'Orders', path: '/retailer/ecommerce/orders' },
    //     { label: 'Customers', path: '/retailer/ecommerce/customers' },
    //   ],
    // },
    // { key: 'customers', icon: <FaUsers size={18} />, label: 'Customers' },
    // { key: 'products', icon: <FaBox size={18} />, label: 'Products' },
    // { key: 'sales', icon: <FaShoppingCart size={18} />, label: 'Sales' },
    // { key: 'analytics', icon: <FaChartLine size={18} />, label: 'Analytics' },
  ];

  const managementItems = [
    { key: 'attendance', icon: <FaCalendarCheck size={18} />, label: 'Attendance', path: '/attendance' },
    // { key: 'store', icon: <FaStore size={18} />, label: 'Store' },
    // { key: 'suppliers', icon: <FaTruck size={18} />, label: 'Suppliers' },
    { key: 'audit', icon: <FaClipboardList size={18} />, label: 'Audit Reports', path: '/retailer/audit/reports' },
  ];

  const handleMenuItemClick = (item) => {
    // If item has children → toggle expand instead of navigating
    if (item.children && item.children.length > 0) {
      setExpandedMenu(expandedMenu === item.key ? null : item.key);
      return;
    }
    if (item.path) {
      setActiveMenu(item.label);
      navigate(item.path);
    }
  };

  const handleChildClick = (parentKey, child) => {
    setActiveMenu(child.label);
    if (child.path) navigate(child.path);
  };

  const renderMenuItem = (item, index) => {
    const isActive = activeMenu === item.label;
    const hasChildren = item.children && item.children.length > 0;
    const isExpanded = expandedMenu === item.key;

    return (
      <div key={item.key || index} className="wp-menu-item-wrapper">
        <div
          className={`wp-menu-item ${isActive ? 'active' : ''} ${hasChildren ? 'has-children' : ''} ${isExpanded ? 'expanded' : ''}`}
          onClick={() => handleMenuItemClick(item)}
        >
          <span className="wp-menu-icon">{item.icon}</span>
          <span className="wp-menu-label">{item.label}</span>

          {item.badge && (
            <span className={`wp-menu-badge ${item.badge === 'New' ? 'badge-new' : ''}`}>
              {item.badge}
            </span>
          )}

          {hasChildren && (
            <span className={`wp-menu-chevron ${isExpanded ? 'rotated' : ''}`}>
              <FaChevronDown size={10} />
            </span>
          )}
        </div>

        {/* Submenu */}
        {hasChildren && isExpanded && (
          <div className="wp-submenu">
            {item.children.map((child, ci) => (
              <div
                key={ci}
                className={`wp-submenu-item ${activeMenu === child.label ? 'active' : ''}`}
                onClick={(e) => {
                  e.stopPropagation();
                  handleChildClick(item.key, child);
                }}
              >
                <span className="wp-submenu-label">{child.label}</span>
              </div>
            ))}
          </div>
        )}
      </div>
    );
  };

  return (
    <aside
      className={`dashboard-sidebar ${isHovered ? 'expanded' : 'collapsed'}`}
      onMouseEnter={() => setIsHovered(true)}
      onMouseLeave={() => setIsHovered(false)}
    >
      <div className="dashboard-sidebar-inner">
        {/* Logo / Brand */}
        <div className="dashboard-sidebar-header">
          <div className="dashboard-sidebar-logo">
            <img
              src="/logo/logo.png"
              alt="Ams Logo"
              className="dashboard-sidebar-logo-image"
              onError={(e) => {
                e.target.style.display = 'none';
              }}
            />
            <span className="dashboard-sidebar-logo-text">Ams</span>
          </div>
        </div>

        {/* Menu */}
        <nav className="dashboard-sidebar-menu">
          <div className="dashboard-sidebar-menu-label">Main</div>
          {menuItems.map((item, index) => renderMenuItem(item, index))}

          <hr className="dashboard-sidebar-divider" />
          <div className="dashboard-sidebar-menu-label">Management</div>
          {managementItems.map((item, index) => renderMenuItem(item, index))}
        </nav>

        {/* User Footer */}
        <div className="dashboard-sidebar-user">
          <div className="dashboard-sidebar-user-avatar">
            <FaUserCircle size={18} />
          </div>
          <div className="dashboard-sidebar-user-info">
            <p className="dashboard-sidebar-user-name">{currentUser?.name || 'User'}</p>
            <p className="dashboard-sidebar-user-email">
              {currentUser?.email || 'user@company.com'}
            </p>
          </div>
        </div>
      </div>
    </aside>
  );
};

export default RetailerSidebar;