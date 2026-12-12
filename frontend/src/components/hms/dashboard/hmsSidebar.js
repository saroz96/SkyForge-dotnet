import React, { useState, useEffect } from 'react';
import { useNavigate, useLocation } from 'react-router-dom';
import {
  FaHome,
  FaUserInjured,
  FaUserMd,
  FaHospital,
  FaBed,
  FaStethoscope,
  FaPrescriptionBottleAlt,
  FaFlask,
  FaFileInvoiceDollar,
  FaShieldAlt,
  FaChartBar,
  FaBook,
  FaClipboardList,
  FaCog,
  FaChevronDown,
  FaUserCircle,
  FaCalendarCheck,
  FaUsers,
  FaBoxes,
  FaTruck,
  FaWarehouse,
  FaMoneyBillWave,
  FaCreditCard,
  FaUndo,
  FaExchangeAlt,
  FaFileMedicalAlt,
  FaSyringe,
  FaMicroscope,
  FaXRay,
  FaPrint,
  FaHistory,
  FaBuilding,
  FaUserShield,
  FaCogs,
  FaPercent,
  FaIdCard,
  FaPhone,
  FaPlusSquare,
  FaSearch,
  FaClipboardCheck,
} from 'react-icons/fa';
import './hmsSidebar.css';

const HmsSidebar = ({ currentUser }) => {
  const navigate = useNavigate();
  const location = useLocation();

  const [isHovered, setIsHovered] = useState(false);
  const [expandedMenu, setExpandedMenu] = useState(null);

  // ─────────────────────────────────────────────────────────────
  // MENU DEFINITION
  // Each top-level item:
  //   { key, icon, label, path? , children?: [{label, path}] }
  // If it has children it acts as a group (expand/collapse).
  // If it has a path, clicking navigates directly.
  // ─────────────────────────────────────────────────────────────
  const menuGroups = [
    {
      title: 'Main',
      items: [
        {
          key: 'dashboard',
          icon: <FaHome size={16} />,
          label: 'Dashboard',
          path: '/hms/dashboard',
        },
        // {
        //   key: 'frontdesk',
        //   icon: <FaClipboardCheck size={16} />,
        //   label: 'Front Desk',
        //   children: [
        //     { label: 'Reception Queue', path: '/hms/frontdesk/queue' },
        //     { label: 'Appointments', path: '/hms/frontdesk/appointments' },
        //     { label: 'Walk-in Registration', path: '/hms/frontdesk/walkin' },
        //   ],
        // },
      ],
    },
    {
      title: 'Patients & Clinical',
      items: [
        {
          key: 'patients',
          icon: <FaUserInjured size={16} />,
          label: 'Patients',
          children: [
            { label: 'Register Patient', path: '/hms/patients/new' },
            { label: 'Patient Directory', path: '/hms/patients' },
          ],
        },
        {
          key: 'doctors',
          icon: <FaUserMd size={16} />,
          label: 'Doctors',
          children: [
            { label: 'Doctor Directory', path: '/hms/doctors' },
            { label: 'Add Doctor', path: '/hms/doctors/new' },
            { label: 'Schedules', path: '/hms/doctors/schedules' },
            { label: 'Commissions & Payouts', path: '/hms/doctors/commissions' },
          ],
        },
        {
          key: 'departments',
          icon: <FaHospital size={16} />,
          label: 'Departments',
          path: '/hms/departments',
        },
      ],
    },
    {
      title: 'OPD & IPD',
      items: [
        {
          key: 'opd',
          icon: <FaStethoscope size={16} />,
          label: 'OPD',
          children: [
            { label: 'New OPD Visit', path: '/hms/frontdesk/walkin' },
            { label: 'OPD Register', path: '/hms/frontdesk/appointments' },
            { label: 'Doctor Queue', path: '/hms/frontdesk/queue' },
          ],
        },
        {
          key: 'ipd',
          icon: <FaBed size={16} />,
          label: 'IPD',
          children: [
            { label: 'New Admission', path: '/hms/ipd/admission' },
            { label: 'Admitted Patients', path: '/hms/ipd/list' },
            { label: 'Bed Management', path: '/hms/ipd/beds' },
            { label: 'Ward Management', path: '/hms/ipd/wards' },
            { label: 'Discharge Summary', path: '/hms/ipd/discharge' },
            { label: 'Transfer Patient', path: '/hms/ipd/transfer' },
          ],
        },
        {
          key: 'nursing',
          icon: <FaSyringe size={16} />,
          label: 'Nursing Station',
          children: [
            { label: 'Patient Vitals', path: '/hms/nursing/vitals' },
            { label: 'Medication Chart', path: '/hms/nursing/medication' },
            { label: 'Nurse Handover', path: '/hms/nursing/handover' },
          ],
        },
      ],
    },
    {
      title: 'Diagnostics',
      items: [
        {
          key: 'lab',
          icon: <FaFlask size={16} />,
          label: 'Laboratory',
          children: [
            { label: 'Lab Orders', path: '/hms/lab/orders' },
            { label: 'Sample Collection', path: '/hms/lab/samples' },
            { label: 'Results Entry', path: '/hms/lab/results' },
            { label: 'Lab Reports', path: '/hms/lab/reports' },
            { label: 'Lab Billing', path: '/hms/lab/billing' },
          ],
        },
        {
          key: 'radiology',
          icon: <FaXRay size={16} />,
          label: 'Radiology',
          children: [
            { label: 'Imaging Orders', path: '/hms/radiology/orders' },
            { label: 'Imaging Reports', path: '/hms/radiology/reports' },
            { label: 'Radiology Billing', path: '/hms/radiology/billing' },
          ],
        },
      ],
    },
    {
      title: 'Pharmacy & Inventory',
      items: [
        {
          key: 'pharmacy',
          icon: <FaPrescriptionBottleAlt size={16} />,
          label: 'Pharmacy',
          children: [
            { label: 'Pharmacy Billing', path: '/hms/pharmacy/billing' },
            { label: 'Dispense Medicine', path: '/hms/pharmacy/dispense' },
            { label: 'Returns', path: '/hms/pharmacy/returns' },
            { label: 'Expiry Alerts', path: '/hms/pharmacy/expiry' },
          ],
        },
        {
          key: 'inventory',
          icon: <FaWarehouse size={16} />,
          label: 'Inventory',
          children: [
            { label: 'Item Master', path: '/hms/inventory/items' },
            { label: 'Stock Status', path: '/hms/inventory/stock' },
            { label: 'Stock Adjustment', path: '/hms/inventory/adjustments' },
            { label: 'Purchase Orders', path: '/hms/inventory/purchase' },
            { label: 'Suppliers', path: '/hms/inventory/suppliers' },
            { label: 'Reorder Level', path: '/hms/inventory/reorder' },
          ],
        },
      ],
    },
    {
      title: 'Billing & Finance',
      items: [
        {
          key: 'billing',
          icon: <FaFileInvoiceDollar size={16} />,
          label: 'Billing',
          children: [
            { label: 'New Invoice', path: '/hms/billing/new' },
            { label: 'Invoice Register', path: '/hms/billing/list' },
            { label: 'Advance Receipts', path: '/hms/billing/advance' },
            { label: 'Refunds', path: '/hms/billing/refund' },
          ],
        },
        {
          key: 'insurance',
          icon: <FaShieldAlt size={16} />,
          label: 'Insurance / TPA',
          children: [
            { label: 'TPA / Insurers', path: '/hms/insurance/insurers' },
            { label: 'Claims', path: '/hms/insurance/claims' },
            { label: 'Pre-Authorization', path: '/hms/insurance/preauth' },
            { label: 'Settlements', path: '/hms/insurance/settlements' },
          ],
        },
        {
          key: 'accounts',
          icon: <FaMoneyBillWave size={16} />,
          label: 'Accounts',
          children: [
            { label: 'Chart of Accounts', path: '/hms/accounts' },
            { label: 'Payments', path: '/hms/accounts/payments' },
            { label: 'Receipts', path: '/hms/accounts/receipts' },
            { label: 'Journal Vouchers', path: '/hms/accounts/journal' },
            { label: 'Day Book', path: '/hms/accounts/daybook' },
          ],
        },
      ],
    },
    {
      title: 'Reports',
      items: [
        {
          key: 'reports',
          icon: <FaChartBar size={16} />,
          label: 'Reports',
          children: [
            { label: 'Financial Reports', path: '/hms/reports/financial' },
            { label: 'Clinical Reports', path: '/hms/reports/clinical' },
            { label: 'Pharmacy Reports', path: '/hms/reports/pharmacy' },
            { label: 'Bed Occupancy', path: '/hms/reports/occupancy' },
            { label: 'Doctor Performance', path: '/hms/reports/doctors' },
            { label: 'GST / VAT Reports', path: '/hms/reports/tax' },
            { label: 'NABH Reports', path: '/hms/reports/nabh' },
          ],
        },
      ],
    },
    {
      title: 'Administration',
      items: [
        {
          key: 'hr',
          icon: <FaUsers size={16} />,
          label: 'HR & Staff',
          children: [
            { label: 'Staff Directory', path: '/hms/hr/staff' },
            { label: 'Attendance', path: '/hms/hr/attendance' },
            { label: 'Duty Rosters', path: '/hms/hr/rosters' },
            { label: 'Payroll', path: '/hms/hr/payroll' },
          ],
        },
        {
          key: 'audit',
          icon: <FaClipboardList size={16} />,
          label: 'Audit & Logs',
          children: [
            { label: 'Audit Reports', path: '/hms/audit/reports' },
            { label: 'User Activity', path: '/hms/audit/logs' },
            { label: 'Voucher Numbering', path: '/hms/audit/vouchers' },
          ],
        },
        {
          key: 'settings',
          icon: <FaCog size={16} />,
          label: 'Settings',
          children: [
            { label: 'Hospital Profile', path: '/hms/settings/hospital' },
            { label: 'Departments', path: '/hms/settings/departments' },
            { label: 'Wards & Beds', path: '/hms/settings/beds' },
            { label: 'Service Tariffs', path: '/hms/settings/tariffs' },
            { label: 'Tax Configuration', path: '/hms/settings/tax' },
            { label: 'Users & Roles', path: '/hms/settings/users' },
            { label: 'Permissions', path: '/hms/settings/permissions' },
          ],
        },
      ],
    },
  ];

  // ─────────────────────────────────────────────────────────────
  // Auto-expand the group matching the current URL & set active
  // ─────────────────────────────────────────────────────────────
  useEffect(() => {
    const path = location.pathname || '';
    for (const group of menuGroups) {
      for (const item of group.items) {
        if (item.children) {
          const match = item.children.find((c) => c.path && path.startsWith(c.path));
          if (match) {
            setExpandedMenu(item.key);
            return;
          }
        }
      }
    }
  }, [location.pathname]);

  const isPathActive = (itemPath, exact = false) => {
    if (!itemPath) return false;
    return exact ? location.pathname === itemPath : location.pathname.startsWith(itemPath);
  };

  const isItemActive = (item) => {
    if (item.path && isPathActive(item.path, true)) return true;
    if (item.children) {
      return item.children.some((c) => c.path && isPathActive(c.path));
    }
    return false;
  };

  const handleMenuItemClick = (item) => {
    if (item.children && item.children.length > 0) {
      setExpandedMenu(expandedMenu === item.key ? null : item.key);
      return;
    }
    if (item.path) navigate(item.path);
  };

  const handleChildClick = (child) => {
    if (child.path) navigate(child.path);
  };

  const renderMenuItem = (item) => {
    const active = isItemActive(item);
    const hasChildren = item.children && item.children.length > 0;
    const isExpanded = expandedMenu === item.key;

    return (
      <div key={item.key} className="wp-menu-item-wrapper">
        <div
          className={`wp-menu-item ${active ? 'active' : ''} ${hasChildren ? 'has-children' : ''} ${isExpanded ? 'expanded' : ''}`}
          onClick={() => handleMenuItemClick(item)}
          title={!isHovered ? item.label : undefined}
        >
          <span className="wp-menu-icon">{item.icon}</span>
          <span className="wp-menu-label">{item.label}</span>
          {hasChildren && (
            <span className={`wp-menu-chevron ${isExpanded ? 'rotated' : ''}`}>
              <FaChevronDown size={10} />
            </span>
          )}
        </div>

        {hasChildren && isExpanded && (
          <div className="wp-submenu">
            {item.children.map((child, ci) => {
              const childActive = child.path && isPathActive(child.path, true);
              return (
                <div
                  key={ci}
                  className={`wp-submenu-item ${childActive ? 'active' : ''}`}
                  onClick={(e) => {
                    e.stopPropagation();
                    handleChildClick(child);
                  }}
                >
                  <span className="wp-submenu-label">{child.label}</span>
                </div>
              );
            })}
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
        {/* Header / Brand */}
        <div className="dashboard-sidebar-header">
          <div className="dashboard-sidebar-logo">
            <img
              src="/logo/logo.png"
              alt="AMS HMS"
              className="dashboard-sidebar-logo-image"
              onError={(e) => { e.target.style.display = 'none'; }}
            />
            <span className="dashboard-sidebar-logo-text">HMS</span>
          </div>
        </div>

        {/* Menu */}
        <nav className="dashboard-sidebar-menu">
          {menuGroups.map((group, gi) => (
            <React.Fragment key={gi}>
              {gi > 0 && <hr className="dashboard-sidebar-divider" />}
              <div className="dashboard-sidebar-menu-label">{group.title}</div>
              {group.items.map(renderMenuItem)}
            </React.Fragment>
          ))}
        </nav>

        {/* User Footer */}
        <div className="dashboard-sidebar-user">
          <div className="dashboard-sidebar-user-avatar">
            <FaUserCircle size={18} />
          </div>
          <div className="dashboard-sidebar-user-info">
            <p className="dashboard-sidebar-user-name">{currentUser?.name || 'User'}</p>
            <p className="dashboard-sidebar-user-email">
              {currentUser?.email || 'user@hospital.com'}
            </p>
          </div>
        </div>
      </div>
    </aside>
  );
};

export default HmsSidebar;