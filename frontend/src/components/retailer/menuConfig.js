// One place for every menu entry. Add or move pages here; Header.jsx needs no change.
//
// Rule format: rule(permissionKey, extraRoles)
// ADMINISTRATOR, Supervisor and isAdmin users always pass.

const S = 'Sales';
const P = 'Purchase';
const A = 'Account';

const rule = (perm, roles = []) => ({ perm, roles });
const link = (label, to, r) => ({ label, to, rule: r });
const group = (title, r, links) => ({ title, rule: r, links });

const hasPermission = (permissions, key) => {
  if (!permissions) return false;
  // menuPermissions can be a Map or a plain object (JSON from the API)
  return typeof permissions.get === 'function' ? !!permissions.get(key) : !!permissions[key];
};

const can = (user, r) =>
  !r ||
  !!user?.isAdmin ||
  ['ADMINISTRATOR', 'Supervisor', ...r.roles].includes(user?.role) ||
  hasPermission(user?.menuPermissions, r.perm);

// Add / Edit / List block used by the voucher modules
const voucher = (title, path, key, roles) =>
  group(title, rule(key, roles), [
    link(`New ${title}`, path),
    link(`Edit ${title}`, `${path}/finds`, rule(`${key}Modify`, roles)),
    link(`${title} List`, `${path}/register`, rule(`${key}Register`, roles)),
  ]);

export const MENU = [
  {
    id: 'sales',
    title: 'Sales',
    rule: rule('salesDepartment', [S]),
    groups: [
      group('Sales Invoice', rule('creditSales', [S]), [
        link('New Sales', '/retailer/sales'),
        link('New Sales (Open)', '/retailer/sales-open'),
        link('Edit Sales', '/retailer/sales/finds', rule('creditSalesModify', [S])),
      ]),
      group('Sales Quotation', rule('salesQuotation', [S]), [
        link('New Quotation', '/retailer/sales-quotation'),
        link('Edit Quotation', '/retailer/sales-quotation/finds'),
        link('Quotation List', '/retailer/sales-quotation/register'),
      ]),
      group('Credit Sales Return', rule('creditSalesRtn', [S]), [
        link('New Credit Return', '/retailer/sales-return'),
        link('Edit Credit Return', '/retailer/sales-return/finds'),
      ]),
      group('Cash Sales Return', rule('cashSalesRtn', [S]), [
        link('New Cash Return', '/retailer/cash/sales-return'),
        link('Edit Cash Return', '/retailer/cash/sales-return/finds'),
      ]),
      group('Sales Registers', rule('salesRtnRegister', [S, A]), [
        link('Sales Register', '/retailer/sales-register', rule('salesRegister', [S])),
        link('Sales Return Register', '/retailer/sales-return/register', rule('salesRtnRegister', [S])),
        link('Sales Summary', '/retailer/sales-summary', rule('salesSummary', [S])),
      ]),
    ],
  },
  {
    id: 'purchase',
    title: 'Purchase',
    rule: rule('purchaseDepartment', [P, A]),
    groups: [
      group('Purchase Invoice', rule('createPurchase', [P, A]), [
        link('New Purchase', '/retailer/purchase'),
        link('Edit Purchase', '/retailer/purchase/finds', rule('purchaseModify', [P, A])),
      ]),
      group('Purchase Return', rule('createPurchaseRtn', [P]), [
        link('New Purchase Return', '/retailer/purchase-return'),
        link('Edit Purchase Return', '/retailer/purchase-return/finds', rule('purchaseRtnModify', [P])),
      ]),
      group('Purchase Registers', rule('createPurchase', [P, A]), [
        link('Purchase Register', '/retailer/purchase-register', rule('purchaseRegister', [P, A])),
        link('Purchase Return Register', '/retailer/purchase-return/register', rule('purchaseRtnRegister', [P])),
        link('Purchase Summary', '/retailer/purchase-summary', rule('purchaseSummary', [P])),
      ]),
    ],
  },
  {
    id: 'vouchers',
    title: 'Vouchers',
    rule: rule('accountDepartment', [P, A]),
    groups: [
      voucher('Receipt', '/retailer/receipts', 'receipt', [A]),
      group('Payment', rule('payment', [P, A]), [
        link('New Payment', '/retailer/payments'),
        link('Edit Payment', '/retailer/payments/finds', rule('paymentModify', [P, A])),
        link('Payment List', '/retailer/payments/register', rule('paymentRegister', [P, A])),
      ]),
      voucher('Journal', '/retailer/journal', 'journal', [A]),
      voucher('Debit Note', '/retailer/debit-note', 'debitNote', [A]),
      voucher('Credit Note', '/retailer/credit-note', 'creditNote', [A]),
    ],
  },
  {
    id: 'inventory',
    title: 'Inventory',
    rule: rule('inventoryHeader', [P, S, A]),
    groups: [
      group('Stock Reports', null, [
        link('Stock Status', '/retailer/stock-status', rule('stockStatus')),
        link('Item Ledger', '/retailer/items-ledger', rule('itemLedger', [P, S, A])),
        link('Re-Order Level', '/retailer/items/reorder', rule('reorderLevel', [P])),
      ]),
      group('Stock Adjustment', rule('createStockAdj'), [
        link('New Adjustment', '/retailer/stockAdjustments/new'),
        link('Adjustment Register', '/retailer/stockAdjustments/register', rule('stockAdjRegister')),
      ]),
    ],
  },
  {
    id: 'items',
    title: 'Items',
    rule: rule('itemsHeader', [S, P, A]),
    groups: [
      group('Item Master', null, [
        link('Items', '/retailer/items', rule('createItem', [S, P, A])),
        link('Categories', '/retailer/categories', rule('category', [S, P, A])),
        link('Companies', '/retailer/items-company', rule('company', [S, P, A])),
        link('Bulk Update', '/retailer/items/bulk-delete', rule('composition', [S, P, A])),
      ]),
      group('Units & Composition', null, [
        link('Units', '/retailer/units', rule('unit', [S, P, A])),
        link('Main Units', '/retailer/mainUnits', rule('mainUnit', [S, P, A])),
        link('Compositions', '/retailer/compositions', rule('composition', [S, P, A])),
      ]),
    ],
  },
  {
    id: 'accounts',
    title: 'Accounts',
    rule: rule('AccountsHeader', [S, P, A]),
    groups: [
      group('Account Master', null, [
        link('Accounts', '/retailer/accounts', rule('Account', [S, P, A])),
        link('Account Groups', '/retailer/account-group', rule('AccountGroup', [A])),
      ]),
    ],
  },
  {
    id: 'reports',
    title: 'Reports',
    rule: rule('outstandingHeader', [A]),
    groups: [
      group('Financial', null, [
        link('Statements', '/retailer/statement', rule('statements', [A])),
        link('Day Book', '/retailer/day-book', rule('statements', [A])),
        link('Audit Reports', '/retailer/audit/reports', rule('statements', [A])),
      ]),
      group('Ageing', rule('ageingSubHeader', [A]), [
        link('All Party Ageing', '/retailer/ageing-report/all-accounts', rule('ageingAllParty', [A])),
        link('Day Wise Ageing', '/retailer/day-count-aging', rule('ageingDayWise', [A])),
      ]),
      group('VAT', rule('vatSummaryHeader', [A]), [
        link('Sales VAT Register', '/retailer/sales-vat-report', rule('salesVatRegister')),
        link('Sales Return VAT Register', '/retailer/salesReturn-vat-report', rule('salesRtnVatRegister')),
        link('Purchase VAT Register', '/retailer/purchase-vat-report', rule('purchaseVatRegister')),
        link('Purchase Return VAT Register', '/retailer/purchaseReturn-vat-report', rule('purchaseRtnVatRegister')),
        link('Monthly VAT Summary', '/retailer/monthly-vat-summary', rule('monthlyVatSummary')),
        link('Confirmation of VAT', '/retailer/confirmation-of-vat', rule('monthlyVatSummary')),
      ]),
      group('Profitability', rule('reportsSubHeader', [A]), [
        link('Daily Profit / Sales Analysis', '/retailer/daily-profit/sales-analysis', rule('dailyProfitSaleAnalysis', [A])),
        link('Invoice Wise Profit & Loss', '/retailer/invoicewise/profitloss', rule('invoiceWiseProfitLoss', [A])),
      ]),
      group('MIS', rule('reportsSubHeader', [A]), [
        link('Party Turnover Details', '/retailer/party-turnover-details', rule('partyTurnoverDetails', [A])),
      ]),
    ],
  },
  {
    id: 'settings',
    title: 'Settings',
    rule: rule('configurationHeader'),
    groups: [
      group('Configuration', null, [
        link('Voucher Configuration', '/retailer/voucherConfiguration', rule('voucherConfiguration')),
        link('Change Fiscal Year', '/change-fiscal-year', rule('changeFiscalYear')),
        link('Existing Fiscal Years', '/list-of-existing/fiscalYears', rule('existingFiscalYear')),
      ]),
      group('Import', rule('importExportSubHeader'), [
        link('Items Import', '/retailer/items-import', rule('itemsImport')),
        link('Accounts Import', '/retailer/accounts-import', rule('itemsImport')),
      ]),
    ],
  },
];

// Shortcut buttons on the top bar (shown only if the user can open that page)
export const QUICK_ACTIONS = [
  { label: 'Sales', to: '/retailer/sales' },
  { label: 'Purchase', to: '/retailer/purchase' },
  { label: 'Receipt', to: '/retailer/receipts' },
  { label: 'Payment', to: '/retailer/payments' },
];

export const getVisibleMenu = (user) =>
  MENU.filter((section) => can(user, section.rule))
    .map((section) => ({
      ...section,
      groups: section.groups
        .filter((g) => can(user, g.rule))
        .map((g) => ({ ...g, links: g.links.filter((l) => can(user, l.rule)) }))
        .filter((g) => g.links.length > 0),
    }))
    .filter((section) => section.groups.length > 0);