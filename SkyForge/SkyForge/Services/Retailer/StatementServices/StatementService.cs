// using Microsoft.EntityFrameworkCore;
// using SkyForge.Data;
// using SkyForge.Dto.RetailerDto.TransactionDto;
// using SkyForge.Models.Retailer.TransactionModel;
// using SkyForge.Models.AccountModel;
// using System.Text.Json;

// namespace SkyForge.Services.Retailer.StatementServices
// {
//     public class StatementService : IStatementService
//     {
//         private readonly ApplicationDbContext _context;
//         private readonly ILogger<StatementService> _logger;

//         public StatementService(
//             ApplicationDbContext context,
//             ILogger<StatementService> logger)
//         {
//             _context = context;
//             _logger = logger;
//         }

//         public async Task<StatementResponseDTO> GetStatementAsync(Guid companyId, Guid fiscalYearId, Guid userId, StatementRequestDTO request)
//         {
//             try
//             {
//                 _logger.LogInformation("GetStatementAsync called for Company: {CompanyId}, Account: {AccountId}, DateFormat: {DateFormat}",
//                     companyId, request.AccountId, request.DateFormat);
//                 _logger.LogInformation("FromDate: {FromDate}, ToDate: {ToDate}", request.FromDate, request.ToDate);

//                 // Get company details
//                 var company = await _context.Companies
//                     .Where(c => c.Id == companyId)
//                     .Select(c => new CompanyStatementDTO
//                     {
//                         Id = c.Id,
//                         DateFormat = c.DateFormat.ToString(),
//                         Address = c.Address ?? string.Empty,
//                         Ward = c.Ward,
//                         Pan = c.Pan ?? string.Empty,
//                         City = c.City ?? string.Empty,
//                         Country = c.Country ?? string.Empty,
//                         Email = c.Email ?? string.Empty,
//                         Phone = c.Phone ?? string.Empty
//                     })
//                     .FirstOrDefaultAsync();

//                 if (company == null)
//                 {
//                     return new StatementResponseDTO
//                     {
//                         Success = false,
//                         Error = "Company not found"
//                     };
//                 }

//                 // Get current fiscal year
//                 var currentFiscalYear = await _context.FiscalYears
//                     .Where(f => f.Id == fiscalYearId && f.CompanyId == companyId)
//                     .Select(f => new FiscalYearStatementDTO
//                     {
//                         Id = f.Id,
//                         Name = f.Name,
//                         DateFormat = f.DateFormat.ToString(),
//                         IsActive = f.IsActive,
//                         StartDate = f.StartDate,           // Add this
//                         StartDateNepali = f.StartDateNepali, // Add this
//                     })
//                     .FirstOrDefaultAsync();

//                 if (currentFiscalYear == null)
//                 {
//                     return new StatementResponseDTO
//                     {
//                         Success = false,
//                         Error = "Fiscal year not found"
//                     };
//                 }

//                 string companyDateFormat = company.DateFormat?.ToLower() ?? "english";
//                 string nepaliDate = DateTime.UtcNow.ToString("yyyy-MM-dd");

//                 // Get user info
//                 var user = await _context.Users
//                     .Include(u => u.UserRoles)
//                         .ThenInclude(ur => ur.Role)
//                     .FirstOrDefaultAsync(u => u.Id == userId);

//                 bool isAdmin = user?.IsAdmin ?? false;
//                 string userRole = "User";

//                 if (isAdmin)
//                 {
//                     userRole = "Admin";
//                 }
//                 else if (user?.UserRoles != null)
//                 {
//                     var primaryRole = user.UserRoles.FirstOrDefault(ur => ur.IsPrimary);
//                     if (primaryRole?.Role != null)
//                     {
//                         userRole = primaryRole.Role.Name;
//                     }
//                 }

//                 // Get all accounts for the fiscal year
//                 var accounts = await GetAccountsAsync(companyId, fiscalYearId);

//                 // If no account selected, return basic data
//                 if (!request.AccountId.HasValue || request.AccountId.Value == Guid.Empty)
//                 {
//                     return new StatementResponseDTO
//                     {
//                         Success = true,
//                         Data = new StatementDataDTO
//                         {
//                             Company = company,
//                             CurrentFiscalYear = currentFiscalYear,
//                             Statement = new List<StatementEntryDTO>(),
//                             ItemwiseStatement = new List<ItemwiseStatementDTO>(),
//                             Accounts = accounts,
//                             SelectedCompany = null,
//                             FromDate = request.FromDate?.ToString("yyyy-MM-dd") ?? string.Empty,
//                             ToDate = request.ToDate?.ToString("yyyy-MM-dd") ?? string.Empty,
//                             PaymentMode = request.PaymentMode ?? "all",
//                             CompanyDateFormat = companyDateFormat,
//                             NepaliDate = nepaliDate,
//                             User = new UserStatementDTO
//                             {
//                                 Preferences = new UserPreferencesDTO
//                                 {
//                                     Theme = user?.Preferences?.Theme.ToString() ?? "light"
//                                 },
//                                 IsAdmin = isAdmin,
//                                 Role = userRole
//                             },
//                             TotalDebit = 0,
//                             TotalCredit = 0,
//                             OpeningBalance = 0
//                         }
//                     };
//                 }

//                 // Get selected account
//                 var account = await GetAccountDetailsAsync(companyId, fiscalYearId, request.AccountId.Value);
//                 if (account == null)
//                 {
//                     return new StatementResponseDTO
//                     {
//                         Success = false,
//                         Error = "Account not found for the current fiscal year"
//                     };
//                 }

//                 // Build transaction query - ALWAYS use Date field for filtering (AD dates)
//                 var query = BuildTransactionQuery(companyId, request);

//                 // Get filtered transactions (ordered correctly for calculations)
//                 var transactions = await GetFilteredTransactionsAsync(query);

//                 // Calculate opening balance - use AD dates for filtering
//                 var openingBalance = await CalculateOpeningBalanceAsync(
//                     companyId,
//                     request.AccountId.Value,
//                     request.FromDate,
//                     account.InitialOpeningBalance,
//                     request.PaymentMode);

//                 // Process transactions and prepare statement
//                 var (statement, totalDebit, totalCredit) = PrepareStatementWithOpeningBalanceAndTotals(
//                     openingBalance,
//                     transactions,
//                     request.FromDate,
//                     request.PaymentMode,
//                     request.DateFormat,
//                     request.AccountId,
//                     companyId);

//                 // Prepare itemwise statement if requested
//                 var itemwiseStatement = new List<ItemwiseStatementDTO>();
//                 if (request.IncludeItems)
//                 {
//                     itemwiseStatement = await PrepareItemwiseStatementAsync(
//                         companyId,
//                         request.AccountId.Value,
//                         request.FromDate,
//                         request.ToDate,
//                         request.PaymentMode,
//                         request.DateFormat);
//                 }

//                 var partyName = account.Name;

//                 // Get current company name
//                 var currentCompany = await _context.Companies
//                     .Where(c => c.Id == companyId)
//                     .Select(c => c.Name)
//                     .FirstOrDefaultAsync();

//                 return new StatementResponseDTO
//                 {
//                     Success = true,
//                     Data = new StatementDataDTO
//                     {
//                         CurrentFiscalYear = currentFiscalYear,
//                         Statement = statement,
//                         ItemwiseStatement = itemwiseStatement,
//                         Accounts = accounts,
//                         PartyName = partyName,
//                         SelectedCompany = request.AccountId,
//                         Account = account,
//                         FromDate = request.FromDate?.ToString("yyyy-MM-dd") ?? string.Empty,
//                         ToDate = request.ToDate?.ToString("yyyy-MM-dd") ?? string.Empty,
//                         PaymentMode = request.PaymentMode ?? "all",
//                         Company = company,
//                         TotalDebit = totalDebit,
//                         TotalCredit = totalCredit,
//                         OpeningBalance = openingBalance,
//                         CompanyDateFormat = companyDateFormat,
//                         NepaliDate = nepaliDate,
//                         CurrentCompanyName = currentCompany ?? string.Empty,
//                         User = new UserStatementDTO
//                         {
//                             Preferences = new UserPreferencesDTO
//                             {
//                                 Theme = user?.Preferences?.Theme.ToString() ?? "light"
//                             },
//                             IsAdmin = isAdmin,
//                             Role = userRole
//                         }
//                     }
//                 };
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, "Error in GetStatementAsync");
//                 return new StatementResponseDTO
//                 {
//                     Success = false,
//                     Error = "Error fetching statement"
//                 };
//             }
//         }

//         private async Task<List<AccountStatementDTO>> GetAccountsAsync(Guid companyId, Guid fiscalYearId)
//         {
//             return await _context.Accounts
//                 .Where(a => a.CompanyId == companyId &&
//                            a.IsActive)
//                 .OrderBy(a => a.Name)
//                 .Select(a => new AccountStatementDTO
//                 {
//                     Id = a.Id,
//                     Name = a.Name,
//                     UniqueNumber = a.UniqueNumber.ToString() ?? string.Empty,
//                     Address = a.Address,
//                     Phone = a.Phone,
//                     Pan = a.Pan,
//                     InitialOpeningBalance = new InitialOpeningBalanceDTO
//                     {
//                         Type = a.InitialOpeningBalance != null
//                 ? (a.InitialOpeningBalance.Type == "Dr" ? "Dr" : "Cr")
//                 : (a.OpeningBalanceType == "Dr" ? "Dr" : "Cr"),   // fallback only if no InitialOpeningBalance
//                         Amount = a.InitialOpeningBalance != null ? a.InitialOpeningBalance.Amount : 0
//                     }
//                 })
//                 .ToListAsync();
//         }

//         private async Task<AccountStatementDTO?> GetAccountDetailsAsync(Guid companyId, Guid fiscalYearId, Guid accountId)
//         {
//             var account = await _context.Accounts
//                 .Where(a => a.Id == accountId &&
//                            a.CompanyId == companyId &&
//                            a.IsActive)
//                 .Select(a => new AccountStatementDTO
//                 {
//                     Id = a.Id,
//                     Name = a.Name,
//                     UniqueNumber = a.UniqueNumber.ToString() ?? string.Empty,
//                     Address = a.Address,
//                     Phone = a.Phone,
//                     Pan = a.Pan,
//                     InitialOpeningBalance = new InitialOpeningBalanceDTO
//                     {
//                         Type = a.InitialOpeningBalance != null
//                 ? (a.InitialOpeningBalance.Type == "Dr" ? "Dr" : "Cr")
//                 : (a.OpeningBalanceType == "Dr" ? "Dr" : "Cr"),
//                         Amount = a.InitialOpeningBalance != null ? a.InitialOpeningBalance.Amount : 0
//                     },
//                     CompanyGroups = a.AccountGroup != null ? new List<CompanyGroupDTO>
//                     {
//                         new CompanyGroupDTO { Name = a.AccountGroup.Name }
//                     } : new List<CompanyGroupDTO>()
//                 })
//                 .FirstOrDefaultAsync();

//             return account;
//         }

//         private IQueryable<Transaction> BuildTransactionQuery(Guid companyId, StatementRequestDTO request)
//         {
//             var query = _context.Transactions
//                 .Where(t => t.CompanyId == companyId && t.IsActive);

//             _logger.LogInformation("Building query for statement");
//             _logger.LogInformation("FromDate value: {FromDate}, ToDate value: {ToDate}", request.FromDate, request.ToDate);

//             // Date filtering - ALWAYS use the Date field (AD date) for filtering
//             // The frontend sends dates as AD dates for API calls
//             if (request.FromDate.HasValue && request.ToDate.HasValue)
//             {
//                 var fromDateOnly = request.FromDate.Value.Date;
//                 var toDateOnly = request.ToDate.Value.Date;
//                 query = query.Where(t => t.Date.Date >= fromDateOnly && t.Date.Date <= toDateOnly);
//             }
//             else if (request.FromDate.HasValue)
//             {
//                 var fromDateOnly = request.FromDate.Value.Date;
//                 query = query.Where(t => t.Date.Date >= fromDateOnly);
//             }
//             else if (request.ToDate.HasValue)
//             {
//                 var toDateOnly = request.ToDate.Value.Date;
//                 query = query.Where(t => t.Date.Date <= toDateOnly);
//             }

//             // Account filtering
//             if (request.AccountId.HasValue)
//             {
//                 query = query.Where(t =>
//                     t.AccountId == request.AccountId.Value ||
//                     t.PaymentAccountId2 == request.AccountId.Value ||
//                     t.ReceiptAccountId2 == request.AccountId.Value ||
//                     t.DebitAccountId == request.AccountId.Value ||
//                     t.CreditAccountId == request.AccountId.Value);
//             }

//             // Payment mode filtering
//             if (!string.IsNullOrEmpty(request.PaymentMode))
//             {
//                 if (request.PaymentMode == "exclude-cash")
//                 {
//                     query = query.Where(t => t.PaymentMode != PaymentMode.Cash);
//                 }
//                 else if (request.PaymentMode != "all")
//                 {
//                     var paymentModeEnum = ParsePaymentMode(request.PaymentMode);
//                     query = query.Where(t => t.PaymentMode == paymentModeEnum);
//                 }
//             }

//             return query;
//         }


//         private static readonly HashSet<string> _realAccountGroups = new HashSet<string>
//     {
//     "Sundry Debtors",
//     "Sundry Creditors",
//     "Cash in Hand",
//     "Bank Accounts",
//     "Bank O/D Account",
//     "Stock in Hand",
//     "Fixed Assets",
//     "Capital Account",
//     "Current Liabilities",
//     "Investments",
//     "Loans(Liability)",
//     "Secured Loans",
//     "Unsecured Loans",
//     "Reserves & Surplus",
//     "Securities & Deposits",
//     "Loans & Advances",
//     "Provisions/Expenses Payable"
// };

//         /// <summary>
//         /// Account groups that should NOT have opening balances (Nominal Accounts)
//         /// These are Income Statement accounts that start from zero each fiscal year
//         /// </summary>
//         private static readonly HashSet<string> _nominalAccountGroups = new HashSet<string>
// {
//     "Purchase",
//     "Sale",
//     "Expenses (Direct/Mfg.)",
//     "Expenses (Indirect/Admn.)",
//     "Income (Direct/Opr.)",
//     "Income (Indirect)"
// };
//         private async Task<decimal> CalculateOpeningBalanceAsync(
//             Guid companyId,
//             Guid accountId,
//             DateTime? fromDate,
//             InitialOpeningBalanceDTO initialOpeningBalance,
//             string? paymentMode)
//         {
//             try
//             {
//                 // 1. Get the account with its account group
//                 var account = await _context.Accounts
//                     .Include(a => a.AccountGroup)
//                     .FirstOrDefaultAsync(a => a.Id == accountId && a.CompanyId == companyId);

//                 if (account == null)
//                 {
//                     _logger.LogWarning($"Account {accountId} not found");
//                     return 0;
//                 }

//                 var accountGroupName = account.AccountGroup?.Name ?? string.Empty;

//                 // ✅ Check if this is Cash in Hand account
//                 bool isCashInHandAccount = accountGroupName == "Cash in Hand";

//                 // ✅ Check if this account should use OpeningBalanceByFiscalYear
//                 // These accounts have their opening balance stored in OpeningBalanceByFiscalYear table
//                 bool useOpeningBalanceFromTable = accountGroupName == "Capital Account" ||
//                                                   accountGroupName == "Reserves & Surplus" ||
//                                                   accountGroupName == "Profit & Loss" ||
//                                                   accountGroupName == "Current Liabilities" ||
//                                                   accountGroupName == "Loans(Liability)" ||
//                                                   accountGroupName == "Secured Loans" ||
//                                                   accountGroupName == "Unsecured Loans" ||
//                                                   accountGroupName == "Fixed Assets" ||
//                                                   accountGroupName == "Investments" ||
//                                                   accountGroupName == "Bank O/D Account";

//                 // ✅ If account uses OpeningBalanceByFiscalYear, get from table
//                 if (useOpeningBalanceFromTable)
//                 {
//                     // Get the current fiscal year
//                     var currentFiscalYear = await _context.FiscalYears
//                         .FirstOrDefaultAsync(f => f.CompanyId == companyId && f.IsActive);

//                     if (currentFiscalYear == null)
//                     {
//                         _logger.LogWarning($"No active fiscal year found for company {companyId}");
//                         return 0;
//                     }

//                     // Get opening balance from OpeningBalanceByFiscalYear table
//                     var openingBalanceRecord = await _context.OpeningBalanceByFiscalYear
//                         .FirstOrDefaultAsync(ob => ob.AccountId == accountId &&
//                                                   ob.CompanyId == companyId &&
//                                                   ob.FiscalYearId == currentFiscalYear.Id);

//                     if (openingBalanceRecord != null)
//                     {
//                         decimal openingBalances = openingBalanceRecord.Type == "Dr"
//                             ? openingBalanceRecord.Amount
//                             : -openingBalanceRecord.Amount;

//                         _logger.LogInformation($"Account {account.Name} uses OpeningBalanceByFiscalYear. Opening balance: {openingBalanceRecord.Type} {openingBalanceRecord.Amount}");
//                         return openingBalances;
//                     }
//                     else
//                     {
//                         // If no opening balance record found, return 0
//                         _logger.LogInformation($"No OpeningBalanceByFiscalYear record found for account {account.Name}. Returning 0.");
//                         return 0;
//                     }
//                 }

//                 // 2. Check if this is a nominal account (should NOT have opening balance from previous fiscal year)
//                 if (_nominalAccountGroups.Contains(accountGroupName))
//                 {
//                     _logger.LogInformation($"Account {account.Name} is a nominal account. Opening balance starts from 0.");

//                     if (fromDate.HasValue)
//                     {
//                         var currentFiscalYear = await _context.FiscalYears
//                             .FirstOrDefaultAsync(f => f.CompanyId == companyId && f.IsActive);

//                         if (currentFiscalYear != null)
//                         {
//                             var fiscalYearStart = currentFiscalYear.StartDate ?? DateTime.UtcNow;

//                             var openingBalanceQuery = _context.Transactions
//                                 .Where(t => t.CompanyId == companyId &&
//                                            t.IsActive &&
//                                            t.FiscalYearId == currentFiscalYear.Id &&
//                                            t.Date.Date >= fiscalYearStart.Date &&
//                                            t.Date.Date < fromDate.Value.Date &&
//                                            (t.AccountId == accountId ||
//                                             t.PaymentAccountId2 == accountId ||
//                                             t.ReceiptAccountId2 == accountId ||
//                                             t.DebitAccountId == accountId ||
//                                             t.CreditAccountId == accountId));

//                             // Apply payment mode filter
//                             if (!string.IsNullOrEmpty(paymentMode))
//                             {
//                                 if (paymentMode == "exclude-cash")
//                                 {
//                                     openingBalanceQuery = openingBalanceQuery.Where(t => t.PaymentMode != PaymentMode.Cash);
//                                 }
//                                 else if (paymentMode == "cash")
//                                 {
//                                     openingBalanceQuery = openingBalanceQuery.Where(t => t.PaymentMode == PaymentMode.Cash);
//                                 }
//                             }

//                             var transactions = await openingBalanceQuery.ToListAsync();

//                             decimal balance = 0;
//                             foreach (var tx in transactions)
//                             {
//                                 // For Cash in Hand account, include ALL cash transactions
//                                 bool shouldSkip = false;
//                                 if (!isCashInHandAccount)
//                                 {
//                                     if (tx.PaymentMode == PaymentMode.Cash &&
//                                         (tx.Type == TransactionType.Sale ||
//                                          tx.Type == TransactionType.SlRt ||
//                                          tx.Type == TransactionType.Purc ||
//                                          tx.Type == TransactionType.PrRt))
//                                     {
//                                         if (paymentMode != "cash")
//                                         {
//                                             shouldSkip = true;
//                                         }
//                                     }
//                                 }

//                                 if (shouldSkip)
//                                 {
//                                     continue;
//                                 }

//                                 if (tx.AccountId == accountId)
//                                 {
//                                     balance += tx.TotalDebit - tx.TotalCredit;
//                                 }
//                                 else if (tx.PaymentAccountId2 == accountId)
//                                 {
//                                     balance -= tx.TotalCredit;
//                                 }
//                                 else if (tx.ReceiptAccountId2 == accountId)
//                                 {
//                                     balance += tx.TotalDebit;
//                                 }
//                                 else if (tx.DebitAccountId == accountId)
//                                 {
//                                     balance += tx.TotalDebit;
//                                 }
//                                 else if (tx.CreditAccountId == accountId)
//                                 {
//                                     balance -= tx.TotalCredit;
//                                 }
//                             }

//                             return balance;
//                         }
//                     }

//                     return 0;
//                 }

//                 // 3. For REAL accounts (Balance Sheet accounts), calculate opening balance
//                 decimal openingBalance = initialOpeningBalance.Type == "Dr"
//                     ? initialOpeningBalance.Amount
//                     : -initialOpeningBalance.Amount;

//                 _logger.LogInformation($"Account {account.Name} is a real account. Initial opening balance: {openingBalance}");

//                 if (fromDate.HasValue)
//                 {
//                     var fromDateOnly = fromDate.Value.Date;

//                     var openingBalanceQuery = _context.Transactions
//                         .Where(t => t.CompanyId == companyId &&
//                                    t.IsActive &&
//                                    t.Date.Date < fromDateOnly &&
//                                    (t.AccountId == accountId ||
//                                     t.PaymentAccountId2 == accountId ||
//                                     t.ReceiptAccountId2 == accountId ||
//                                     t.DebitAccountId == accountId ||
//                                     t.CreditAccountId == accountId));

//                     // Apply payment mode filter
//                     if (!string.IsNullOrEmpty(paymentMode))
//                     {
//                         if (paymentMode == "exclude-cash")
//                         {
//                             openingBalanceQuery = openingBalanceQuery.Where(t => t.PaymentMode != PaymentMode.Cash);
//                         }
//                         else if (paymentMode == "cash")
//                         {
//                             openingBalanceQuery = openingBalanceQuery.Where(t => t.PaymentMode == PaymentMode.Cash);
//                         }
//                     }

//                     var transactionsBeforeFromDate = await openingBalanceQuery
//                         .OrderBy(t => t.Date)
//                         .ThenBy(t => t.CreatedAt)
//                         .ToListAsync();

//                     var processedTransactions = new HashSet<string>();

//                     foreach (var tx in transactionsBeforeFromDate)
//                     {
//                         var txIdentifier = $"{tx.Date}-{tx.Type}-{tx.BillNumber}-{tx.TotalDebit}-{tx.TotalCredit}";

//                         if (!processedTransactions.Contains(txIdentifier))
//                         {
//                             processedTransactions.Add(txIdentifier);

//                             // For Cash in Hand account, include ALL cash transactions
//                             bool shouldSkip = false;
//                             if (!isCashInHandAccount)
//                             {
//                                 if (tx.PaymentMode == PaymentMode.Cash &&
//                                     (tx.Type == TransactionType.Sale ||
//                                      tx.Type == TransactionType.SlRt ||
//                                      tx.Type == TransactionType.Purc ||
//                                      tx.Type == TransactionType.PrRt))
//                                 {
//                                     if (paymentMode != "cash")
//                                     {
//                                         shouldSkip = true;
//                                     }
//                                 }
//                             }

//                             if (shouldSkip)
//                             {
//                                 continue;
//                             }

//                             decimal amount = 0;

//                             if (tx.AccountId == accountId)
//                             {
//                                 amount = tx.TotalDebit - tx.TotalCredit;
//                             }
//                             else if (tx.PaymentAccountId2 == accountId)
//                             {
//                                 amount = -tx.TotalCredit;
//                             }
//                             else if (tx.ReceiptAccountId2 == accountId)
//                             {
//                                 amount = tx.TotalDebit;
//                             }
//                             else if (tx.DebitAccountId == accountId)
//                             {
//                                 amount = tx.TotalDebit;
//                             }
//                             else if (tx.CreditAccountId == accountId)
//                             {
//                                 amount = -tx.TotalCredit;
//                             }

//                             openingBalance += amount;
//                         }
//                     }
//                 }

//                 return openingBalance;
//             }
//             catch (Exception ex)
//             {
//                 _logger.LogError(ex, $"Error calculating opening balance for account {accountId}");
//                 return 0;
//             }
//         }

//         private async Task<List<Transaction>> GetFilteredTransactionsAsync(IQueryable<Transaction> query)
//         {
//             // Order by Date for correct calculation order
//             return await query
//                 .OrderBy(t => t.Date)
//                 .ThenBy(t => t.CreatedAt)
//                 .Include(t => t.PaymentAccount)
//                 .Include(t => t.ReceiptAccount)
//                 .Include(t => t.DebitAccount)
//                 .Include(t => t.CreditAccount)
//                 .Include(t => t.Account)
//                 .Include(t => t.CashSettlementUser)
//                 .Include(t => t.TransactionItems)
//                     .ThenInclude(ti => ti.Item)
//                 .Include(t => t.TransactionItems)
//                     .ThenInclude(ti => ti.Unit)
//                 .ToListAsync();
//         }


//         private (List<StatementEntryDTO> statement, decimal totalDebit, decimal totalCredit) PrepareStatementWithOpeningBalanceAndTotals(
//             decimal openingBalance,
//             List<Transaction> transactions,
//             DateTime? fromDate,
//             string? paymentMode,
//             string? dateFormat,
//             Guid? accountId,
//             Guid companyId)
//         {
//             decimal balance = openingBalance;
//             decimal totalDebit = 0;
//             decimal totalCredit = 0;

//             var statement = new List<StatementEntryDTO>();

//             // Check if the account is Sundry Debtor or Sundry Creditor
//             bool isSundryAccount = false;
//             if (accountId.HasValue)
//             {
//                 var account = _context.Accounts
//                     .Include(a => a.AccountGroup)
//                     .FirstOrDefault(a => a.Id == accountId.Value && a.CompanyId == companyId);

//                 if (account != null)
//                 {
//                     var accountGroupName = account.AccountGroup?.Name ?? string.Empty;
//                     isSundryAccount = accountGroupName == "Sundry Debtors" || accountGroupName == "Sundry Creditors";
//                 }
//             }

//             // Add opening balance entry if not cash mode
//             if (paymentMode != "cash")
//             {
//                 statement.Add(new StatementEntryDTO
//                 {
//                     Date = fromDate,
//                     Type = string.Empty,
//                     BillNumber = string.Empty,
//                     PaymentMode = string.Empty,
//                     AccountType = "Opening",
//                     Debit = 0,
//                     Credit = 0,
//                     Balance = openingBalance,
//                     NepaliDate = null,
//                     IsCashTransaction = false,
//                     PaymentDirection = null,
//                     IsCashEntry = false,
//                     IsSundryAccount = isSundryAccount,
//                     CashSettlementStatus = null,
//                     CashSettlementDate = null,
//                     CashSettlementUserName = null,
//                     CashSettlementRemarks = null,
//                     CashSettlementAmount = null,
//                 });
//             }

//             var transactionsByBill = new Dictionary<string, Transaction>();

//             // billId → unique counterparty account names for that journal voucher
//             var journalAccountNamesByBill = new Dictionary<string, List<string>>();

//             foreach (var tx in transactions)
//             {
//                 string billId = tx.PaymentAccountId?.ToString() ??
//                                tx.ReceiptAccountId?.ToString() ??
//                                tx.JournalBillId?.ToString() ??
//                                tx.DebitNoteId?.ToString() ??
//                                tx.PurchaseBillId?.ToString() ??
//                                tx.PurchaseReturnBillId?.ToString() ??
//                                tx.SalesBillId?.ToString() ??
//                                tx.SalesReturnBillId?.ToString() ??
//                                tx.CreditNoteId?.ToString() ??
//                                tx.Id.ToString();

//                 // ─────────────────────────────────────────────────────────
//                 // JOURNALS: keep ONE row per voucher, net the amounts,
//                 // accumulate the distinct counterparty account names.
//                 // ─────────────────────────────────────────────────────────
//                 if (tx.Type == TransactionType.Jrnl)
//                 {
//                     // 1. Collect counterparty names (skip the statement's party account)
//                     if (!journalAccountNamesByBill.TryGetValue(billId, out var names))
//                     {
//                         names = new List<string>();
//                         journalAccountNamesByBill[billId] = names;
//                     }

//                     void TryAddName(string? name, Guid? id)
//                     {
//                         if (string.IsNullOrEmpty(name)) return;
//                         if (id.HasValue && id.Value == accountId) return;    // skip party
//                         if (!names.Contains(name)) names.Add(name);
//                     }

//                     TryAddName(tx.DebitAccount?.Name, tx.DebitAccount?.Id);
//                     TryAddName(tx.CreditAccount?.Name, tx.CreditAccount?.Id);
//                     TryAddName(tx.PaymentAccount?.Name, tx.PaymentAccount?.Id);
//                     TryAddName(tx.ReceiptAccount?.Name, tx.ReceiptAccount?.Id);

//                     // 2. Merge / net the amounts into a single row keyed by billId
//                     if (!transactionsByBill.TryGetValue(billId, out var existing))
//                     {
//                         // first leg — clone so we don't mutate the tracked entity
//                         transactionsByBill[billId] = new Transaction
//                         {
//                             Id = tx.Id,
//                             CompanyId = tx.CompanyId,
//                             Date = tx.Date,
//                             NepaliDate = tx.NepaliDate,
//                             Type = tx.Type,
//                             BillNumber = tx.BillNumber,
//                             PartyBillNumber = tx.PartyBillNumber,
//                             PaymentMode = tx.PaymentMode,
//                             TotalDebit = tx.TotalDebit,
//                             TotalCredit = tx.TotalCredit,
//                             PaymentAccountId = tx.PaymentAccountId,
//                             ReceiptAccountId = tx.ReceiptAccountId,
//                             JournalBillId = tx.JournalBillId,
//                             DebitNoteId = tx.DebitNoteId,
//                             SalesBillId = tx.SalesBillId,
//                             SalesReturnBillId = tx.SalesReturnBillId,
//                             PurchaseBillId = tx.PurchaseBillId,
//                             PurchaseReturnBillId = tx.PurchaseReturnBillId,
//                             AccountId = tx.AccountId,
//                             DebitAccountId = tx.DebitAccountId,
//                             CreditAccountId = tx.CreditAccountId,
//                             Account = tx.Account,
//                             PaymentAccount = tx.PaymentAccount,
//                             ReceiptAccount = tx.ReceiptAccount,
//                             JournalAccountType = tx.JournalAccountType,
//                             DebitAccount = tx.DebitAccount,
//                             CreditAccount = tx.CreditAccount,
//                             CashSettlementStatus = tx.CashSettlementStatus,
//                             CashSettlementDate = tx.CashSettlementDate,
//                             CashSettlementUserId = tx.CashSettlementUserId,
//                             CashSettlementUser = tx.CashSettlementUser,
//                             CashSettlementRemarks = tx.CashSettlementRemarks,
//                             CashSettlementAmount = tx.CashSettlementAmount,
//                         };
//                     }
//                     else
//                     {
//                         // net this leg: +Dr / −Cr, then re-encode on a single side
//                         decimal rowNet = tx.TotalDebit - tx.TotalCredit;
//                         decimal combinedNet = (existing.TotalDebit - existing.TotalCredit) + rowNet;

//                         existing.TotalDebit = combinedNet > 0 ? combinedNet : 0;
//                         existing.TotalCredit = combinedNet < 0 ? -combinedNet : 0;

//                         if (!string.IsNullOrEmpty(tx.CashSettlementStatus))
//                         {
//                             existing.CashSettlementStatus = tx.CashSettlementStatus;
//                             existing.CashSettlementDate = tx.CashSettlementDate;
//                             existing.CashSettlementUserId = tx.CashSettlementUserId;
//                             existing.CashSettlementUser = tx.CashSettlementUser;
//                             existing.CashSettlementRemarks = tx.CashSettlementRemarks;
//                             existing.CashSettlementAmount = tx.CashSettlementAmount;
//                         }
//                     }

//                     continue;
//                 }

//                 // ─────────────────────────────────────────────────────────
//                 // NON-JOURNAL — original dedupe behaviour
//                 // ─────────────────────────────────────────────────────────
//                 if (!transactionsByBill.ContainsKey(billId))
//                 {
//                     transactionsByBill[billId] = tx;
//                 }
//                 else
//                 {
//                     var existing = transactionsByBill[billId];
//                     existing.TotalDebit = existing.TotalDebit + tx.TotalDebit;
//                     existing.TotalCredit = existing.TotalCredit + tx.TotalCredit;

//                     if (!string.IsNullOrEmpty(tx.CashSettlementStatus))
//                     {
//                         existing.CashSettlementStatus = tx.CashSettlementStatus;
//                         existing.CashSettlementDate = tx.CashSettlementDate;
//                         existing.CashSettlementUserId = tx.CashSettlementUserId;
//                         existing.CashSettlementUser = tx.CashSettlementUser;
//                         existing.CashSettlementRemarks = tx.CashSettlementRemarks;
//                         existing.CashSettlementAmount = tx.CashSettlementAmount;
//                     }
//                 }
//             }

//             // Process grouped transactions
//             foreach (var tx in transactionsByBill.Values)
//             {
//                 _logger.LogInformation($"Processing transaction {tx.Id}: Remarks='{tx.CashSettlementRemarks}', Status='{tx.CashSettlementStatus}'");

//                 // Log the cash settlement status for debugging
//                 if (!string.IsNullOrEmpty(tx.CashSettlementStatus))
//                 {
//                     _logger.LogInformation($"Processing transaction {tx.Id} - Type: {tx.Type}, CashSettlementStatus: {tx.CashSettlementStatus}, User: {tx.CashSettlementUser?.Name}");
//                 }

//                 string accountGroupName = string.Empty;

//                 // For Sale/Sales Return - get from the Account (Sundry Debtor)
//                 if (tx.Type == TransactionType.Sale || tx.Type == TransactionType.SlRt)
//                 {
//                     accountGroupName = tx.Account?.AccountGroup?.Name ?? string.Empty;
//                 }
//                 // For Purchase/Purchase Return - get from the Account (Sundry Creditor)
//                 else if (tx.Type == TransactionType.Purc || tx.Type == TransactionType.PrRt)
//                 {
//                     accountGroupName = tx.Account?.AccountGroup?.Name ?? string.Empty;
//                 }
//                 // For Payment - get from PaymentAccount
//                 else if (tx.Type == TransactionType.Pymt)
//                 {
//                     accountGroupName = tx.PaymentAccount?.AccountGroup?.Name ?? string.Empty;
//                 }
//                 // For Receipt - get from ReceiptAccount
//                 else if (tx.Type == TransactionType.Rcpt)
//                 {
//                     accountGroupName = tx.ReceiptAccount?.AccountGroup?.Name ?? string.Empty;
//                 }
//                 // Fallback for other types
//                 else
//                 {
//                     accountGroupName = tx.Account?.AccountGroup?.Name ??
//                                       tx.PaymentAccount?.AccountGroup?.Name ??
//                                       tx.ReceiptAccount?.AccountGroup?.Name ??
//                                       string.Empty;
//                 }

//                 bool isCashTransaction = tx.PaymentMode == PaymentMode.Cash;
//                 decimal debitAmount = tx.TotalDebit;
//                 decimal creditAmount = tx.TotalCredit;

//                 // Get cash settlement fields from the transaction
//                 string cashSettlementStatus = tx.CashSettlementStatus ?? string.Empty;
//                 DateTime? cashSettlementDate = tx.CashSettlementDate;
//                 string cashSettlementRemarks = tx.CashSettlementRemarks ?? string.Empty;
//                 string cashSettlementUserName = tx.CashSettlementUser?.Name ?? string.Empty;
//                 decimal? cashSettlementAmount = tx.CashSettlementAmount;

//                 // For cash transactions on Sundry Debtors/Creditors, create TWO entries
//                 if (isCashTransaction && isSundryAccount)
//                 {
//                     // ENTRY 1: The original transaction
//                     string accountType1 = string.Empty;
//                     string paymentDirection1 = string.Empty;
//                     decimal firstDebit = 0;
//                     decimal firstCredit = 0;

//                     if (tx.Type == TransactionType.Sale)
//                     {
//                         accountType1 = "Cash Sale";
//                         paymentDirection1 = "Sale";
//                         firstDebit = debitAmount;
//                         firstCredit = 0;
//                     }
//                     else if (tx.Type == TransactionType.Purc)
//                     {
//                         accountType1 = "Cash Purchase";
//                         paymentDirection1 = "Purchase";
//                         firstDebit = 0;
//                         firstCredit = creditAmount;
//                     }
//                     else if (tx.Type == TransactionType.SlRt)
//                     {
//                         accountType1 = "Cash Sales Rtn.";
//                         paymentDirection1 = "Return";
//                         firstDebit = 0;
//                         firstCredit = creditAmount;
//                     }
//                     else if (tx.Type == TransactionType.PrRt)
//                     {
//                         accountType1 = "Cash Purchase Rtn.";
//                         paymentDirection1 = "Return";
//                         firstDebit = debitAmount;
//                         firstCredit = 0;
//                     }

//                     balance += firstDebit - firstCredit;
//                     totalDebit += firstDebit;
//                     totalCredit += firstCredit;

//                     Guid? billId = tx.PaymentAccountId ?? tx.ReceiptAccountId2 ?? tx.JournalBillId ?? tx.DebitNoteId;
//                     Guid? salesBillId = tx.SalesBillId;
//                     Guid? salesReturnBillId = tx.SalesReturnBillId;
//                     Guid? purchaseBillId = tx.PurchaseBillId;
//                     Guid? purchaseReturnBillId = tx.PurchaseReturnBillId;

//                     statement.Add(new StatementEntryDTO
//                     {
//                         Date = tx.Date,
//                         Type = tx.Type.ToString(),
//                         BillNumber = tx.BillNumber,
//                         PaymentMode = tx.PaymentMode.ToString(),
//                         PartyBillNumber = tx.PartyBillNumber,
//                         AccountType = accountType1,
//                         AccountGroupName = accountGroupName,
//                         Debit = firstDebit,
//                         Credit = firstCredit,
//                         Balance = balance,
//                         BillId = billId,
//                         SalesBillId = salesBillId,
//                         SalesReturnBillId = salesReturnBillId,
//                         PurchaseBillId = purchaseBillId,
//                         PurchaseReturnBillId = purchaseReturnBillId,
//                         PaymentAccountId = tx.PaymentAccountId,
//                         ReceiptAccountId = tx.ReceiptAccountId,
//                         JournalBillId = tx.JournalBillId,
//                         DebitNoteId = tx.DebitNoteId,
//                         NepaliDate = tx.NepaliDate,
//                         IsCashTransaction = true,
//                         PaymentDirection = paymentDirection1,
//                         IsCashEntry = false,
//                         IsSundryAccount = isSundryAccount,
//                         // Cash settlement fields
//                         CashSettlementStatus = cashSettlementStatus,
//                         CashSettlementDate = cashSettlementDate,
//                         CashSettlementUserName = cashSettlementUserName,
//                         CashSettlementRemarks = cashSettlementRemarks,
//                         CashSettlementAmount = cashSettlementAmount,
//                     });

//                     // ─────────────────────────────────────────────────────────
//                     // ENTRY 2: The cash received/paid entry
//                     // SKIP if settlement is Pending OR if no actual cash has moved.
//                     // ─────────────────────────────────────────────────────────
//                     bool isPendingSettlement = string.Equals(
//                         cashSettlementStatus, "Pending", StringComparison.OrdinalIgnoreCase);

//                     decimal actualCashAmount = tx.CashSettlementAmount ?? 0m;

//                     // Render cash entry only if it's not pending and actual cash > 0
//                     bool shouldRenderCashEntry = !isPendingSettlement && actualCashAmount > 0m;

//                     if (shouldRenderCashEntry)
//                     {
//                         string accountType2 = string.Empty;
//                         string paymentDirection2 = string.Empty;
//                         decimal secondDebit = 0;
//                         decimal secondCredit = 0;

//                         if (tx.Type == TransactionType.Sale)
//                         {
//                             accountType2 = "Cash Received";
//                             paymentDirection2 = "Received";
//                             secondCredit = actualCashAmount;
//                         }
//                         else if (tx.Type == TransactionType.Purc)
//                         {
//                             accountType2 = "Cash Paid";
//                             paymentDirection2 = "Paid";
//                             secondDebit = actualCashAmount;
//                         }
//                         else if (tx.Type == TransactionType.SlRt)
//                         {
//                             accountType2 = "Cash Refund";
//                             paymentDirection2 = "Paid";
//                             secondDebit = actualCashAmount;
//                         }
//                         else if (tx.Type == TransactionType.PrRt)
//                         {
//                             accountType2 = "Cash Return";
//                             paymentDirection2 = "Received";
//                             secondCredit = actualCashAmount;
//                         }

//                         balance += secondDebit - secondCredit;
//                         totalDebit += secondDebit;
//                         totalCredit += secondCredit;

//                         statement.Add(new StatementEntryDTO
//                         {
//                             Date = tx.Date,
//                             Type = "Cash",
//                             BillNumber = tx.BillNumber,
//                             PaymentMode = tx.PaymentMode.ToString(),
//                             PartyBillNumber = tx.PartyBillNumber,
//                             AccountType = accountType2,
//                             AccountGroupName = accountGroupName,
//                             Debit = secondDebit,
//                             Credit = secondCredit,
//                             Balance = balance,
//                             BillId = billId,
//                             SalesBillId = salesBillId,
//                             SalesReturnBillId = salesReturnBillId,
//                             PurchaseBillId = purchaseBillId,
//                             PurchaseReturnBillId = purchaseReturnBillId,
//                             PaymentAccountId = tx.PaymentAccountId,
//                             ReceiptAccountId = tx.ReceiptAccountId,
//                             JournalBillId = tx.JournalBillId,
//                             DebitNoteId = tx.DebitNoteId,
//                             NepaliDate = tx.NepaliDate,
//                             IsCashTransaction = true,
//                             PaymentDirection = paymentDirection2,
//                             IsCashEntry = true,
//                             IsSundryAccount = isSundryAccount,
//                             CashSettlementStatus = cashSettlementStatus,
//                             CashSettlementDate = cashSettlementDate,
//                             CashSettlementUserName = cashSettlementUserName,
//                             CashSettlementRemarks = cashSettlementRemarks,
//                             CashSettlementAmount = cashSettlementAmount,
//                         });
//                     }
//                 }
//                 else
//                 {
//                     // Non-cash transactions OR cash transactions for non-sundry accounts
//                     string accountType = string.Empty;
//                     string instType = string.Empty;
//                     string instNo = string.Empty;
//                     string paymentDirection = string.Empty;

//                     if (tx.PaymentMode == PaymentMode.Cash)
//                     {
//                         if (tx.Type == TransactionType.Sale)
//                         {
//                             accountType = "Cash Sale";
//                         }
//                         else if (tx.Type == TransactionType.Purc)
//                         {
//                             accountType = "Cash Purchase";
//                         }
//                         else if (tx.Type == TransactionType.SlRt)
//                         {
//                             accountType = "Cash Sales Return";
//                         }
//                         else if (tx.Type == TransactionType.PrRt)
//                         {
//                             accountType = "Cash Purchase Return";
//                         }
//                     }
//                     else if (tx.Type == TransactionType.Purc)
//                     {
//                         if (!string.IsNullOrEmpty(tx.PartyBillNumber))
//                         {
//                             accountType = $"Purchase {tx.PartyBillNumber}";
//                         }
//                         else if (!string.IsNullOrEmpty(tx.PurchaseSalesType))
//                         {
//                             accountType = tx.PurchaseSalesType;
//                         }
//                     }
//                     else if (tx.Type == TransactionType.PrRt)
//                     {
//                         if (!string.IsNullOrEmpty(tx.PartyBillNumber))
//                         {
//                             accountType = $"Purchase Return {tx.PartyBillNumber}";
//                         }
//                         else if (!string.IsNullOrEmpty(tx.PurchaseSalesReturnType))
//                         {
//                             accountType = tx.PurchaseSalesReturnType;
//                         }
//                     }
//                     else if (tx.Type == TransactionType.Sale)
//                     {
//                         if (!string.IsNullOrEmpty(tx.PartyBillNumber))
//                         {
//                             accountType = $"Sale {tx.PartyBillNumber}";
//                         }
//                         else if (!string.IsNullOrEmpty(tx.PurchaseSalesType))
//                         {
//                             accountType = tx.PurchaseSalesType;
//                         }
//                         else
//                         {
//                             accountType = "Credit Sale";
//                         }
//                     }
//                     else if (tx.Type == TransactionType.SlRt)
//                     {
//                         if (!string.IsNullOrEmpty(tx.PartyBillNumber))
//                         {
//                             accountType = $"Sales Return {tx.PartyBillNumber}";
//                         }
//                         else if (!string.IsNullOrEmpty(tx.PurchaseSalesReturnType))
//                         {
//                             accountType = tx.PurchaseSalesReturnType;
//                         }
//                         else
//                         {
//                             accountType = "Sales Return";
//                         }
//                     }


//                     else if (tx.Type == TransactionType.Pymt)
//                     {
//                         accountType = $"{tx.PaymentReceiptType}";
//                         instType = $"{tx.InstType}";
//                         instNo = $"{tx.InstNo}";
//                         paymentDirection = "Paid";
//                     }
//                     else if (tx.Type == TransactionType.Rcpt)
//                     {
//                         accountType = $"{tx.PaymentReceiptType}";
//                         instType = $"{tx.InstType}";
//                         instNo = $"{tx.InstNo}";
//                         paymentDirection = "Received";
//                     }
//                     else if (!string.IsNullOrEmpty(tx.PurchaseSalesType))
//                         accountType = tx.PurchaseSalesType;
//                     else if (!string.IsNullOrEmpty(tx.PurchaseSalesReturnType))
//                         accountType = tx.PurchaseSalesReturnType;
//                     else if (!string.IsNullOrEmpty(tx.PaymentReceiptType))
//                         accountType = tx.PaymentReceiptType;
//                     else if (!string.IsNullOrEmpty(tx.JournalAccountType))
//                         accountType = tx.JournalAccountType;
//                     else if (!string.IsNullOrEmpty(tx.DrCrNoteAccountType))
//                         accountType = tx.DrCrNoteAccountType;
//                     else if (tx.PaymentAccount != null)
//                         accountType = tx.PaymentAccount.Name;
//                     else if (tx.ReceiptAccount != null)
//                         accountType = tx.ReceiptAccount.Name;
//                     else if (tx.DebitAccount != null)
//                         accountType = tx.DebitAccount.Name;
//                     else if (tx.CreditAccount != null)
//                         accountType = tx.CreditAccount.Name;

//                     balance += debitAmount - creditAmount;
//                     totalDebit += debitAmount;
//                     totalCredit += creditAmount;

//                     Guid? billId = tx.PaymentAccountId ?? tx.ReceiptAccountId2 ?? tx.JournalBillId ?? tx.DebitNoteId;
//                     Guid? salesBillId = tx.SalesBillId;
//                     Guid? salesReturnBillId = tx.SalesReturnBillId;
//                     Guid? purchaseBillId = tx.PurchaseBillId;
//                     Guid? purchaseReturnBillId = tx.PurchaseReturnBillId;

//                     statement.Add(new StatementEntryDTO
//                     {
//                         Date = tx.Date,
//                         Type = tx.Type.ToString(),
//                         BillNumber = tx.BillNumber,
//                         PaymentMode = tx.PaymentMode.ToString(),
//                         PartyBillNumber = tx.PartyBillNumber,
//                         AccountType = accountType,
//                         AccountGroupName = accountGroupName,
//                         InstType = instType,
//                         InstNo = instNo,
//                         Debit = debitAmount,
//                         Credit = creditAmount,
//                         Balance = balance,
//                         BillId = billId,
//                         SalesBillId = salesBillId,
//                         SalesReturnBillId = salesReturnBillId,
//                         PurchaseBillId = purchaseBillId,
//                         PurchaseReturnBillId = purchaseReturnBillId,
//                         PaymentAccountId = tx.PaymentAccountId,
//                         ReceiptAccountId = tx.ReceiptAccountId,
//                         JournalBillId = tx.JournalBillId,
//                         DebitNoteId = tx.DebitNoteId,
//                         NepaliDate = tx.NepaliDate,
//                         IsCashTransaction = tx.PaymentMode == PaymentMode.Cash,
//                         PaymentDirection = paymentDirection,
//                         IsCashEntry = false,
//                         IsSundryAccount = isSundryAccount,
//                         CashSettlementStatus = cashSettlementStatus,
//                         CashSettlementDate = cashSettlementDate,
//                         CashSettlementUserName = cashSettlementUserName,
//                         CashSettlementRemarks = cashSettlementRemarks
//                     });
//                 }
//             }

//             return (statement, totalDebit, totalCredit);
//         }

//         private async Task<List<ItemwiseStatementDTO>> PrepareItemwiseStatementAsync(
//             Guid companyId,
//             Guid accountId,
//             DateTime? fromDate,
//             DateTime? toDate,
//             string? paymentMode,
//             string? dateFormat)
//         {
//             // Build query for transactions with items via TransactionItems
//             var query = _context.Transactions
//                 .Where(t => t.CompanyId == companyId &&
//                            t.IsActive &&
//                            t.TransactionItems.Any());

//             // Date filtering - ALWAYS use Date field (AD dates)
//             if (fromDate.HasValue && toDate.HasValue)
//             {
//                 var fromDateOnly = fromDate.Value.Date;
//                 var toDateOnly = toDate.Value.Date;
//                 query = query.Where(t => t.Date.Date >= fromDateOnly && t.Date.Date <= toDateOnly);
//             }
//             else if (fromDate.HasValue)
//             {
//                 var fromDateOnly = fromDate.Value.Date;
//                 query = query.Where(t => t.Date.Date >= fromDateOnly);
//             }
//             else if (toDate.HasValue)
//             {
//                 var toDateOnly = toDate.Value.Date;
//                 query = query.Where(t => t.Date.Date <= toDateOnly);
//             }

//             // Include transactions where the party account is involved
//             query = query.Where(t => t.AccountId == accountId ||
//                                     t.PaymentAccountId2 == accountId ||
//                                     t.ReceiptAccountId2 == accountId ||
//                                     t.DebitAccountId == accountId ||
//                                     t.CreditAccountId == accountId);

//             // Payment mode filtering
//             if (!string.IsNullOrEmpty(paymentMode))
//             {
//                 if (paymentMode == "exclude-cash")
//                 {
//                     query = query.Where(t => t.PaymentMode != PaymentMode.Cash);
//                 }
//                 else if (paymentMode != "all")
//                 {
//                     var paymentModeEnum = ParsePaymentMode(paymentMode);
//                     query = query.Where(t => t.PaymentMode == paymentModeEnum);
//                 }
//             }

//             // Order by date
//             query = query.OrderBy(t => t.Date);

//             var transactions = await query
//                 .Include(t => t.TransactionItems)
//                     .ThenInclude(ti => ti.Item)
//                 .Include(t => t.TransactionItems)
//                     .ThenInclude(ti => ti.Unit)
//                 .Include(t => t.Account)
//                 .Include(t => t.PaymentAccount)
//                 .Include(t => t.ReceiptAccount)
//                 .ToListAsync();

//             // Get all related transactions for VAT and total amounts
//             var allRelatedTransactionsQuery = _context.Transactions
//                 .Where(t => t.CompanyId == companyId && t.IsActive);

//             // Apply same date filters using Date field (AD dates)
//             if (fromDate.HasValue && toDate.HasValue)
//             {
//                 var fromDateOnly = fromDate.Value.Date;
//                 var toDateOnly = toDate.Value.Date;
//                 allRelatedTransactionsQuery = allRelatedTransactionsQuery.Where(t => t.Date.Date >= fromDateOnly && t.Date.Date <= toDateOnly);
//             }
//             else if (fromDate.HasValue)
//             {
//                 var fromDateOnly = fromDate.Value.Date;
//                 allRelatedTransactionsQuery = allRelatedTransactionsQuery.Where(t => t.Date.Date >= fromDateOnly);
//             }
//             else if (toDate.HasValue)
//             {
//                 var toDateOnly = toDate.Value.Date;
//                 allRelatedTransactionsQuery = allRelatedTransactionsQuery.Where(t => t.Date.Date <= toDateOnly);
//             }

//             // Include transactions where the party account is involved
//             allRelatedTransactionsQuery = allRelatedTransactionsQuery.Where(t => t.AccountId == accountId ||
//                                                                                 t.PaymentAccountId2 == accountId ||
//                                                                                 t.ReceiptAccountId2 == accountId ||
//                                                                                 t.DebitAccountId == accountId ||
//                                                                                 t.CreditAccountId == accountId);

//             var allRelatedTransactions = await allRelatedTransactionsQuery.ToListAsync();

//             // Build maps for VAT and total amounts
//             var vatAmountMap = new Dictionary<string, decimal>();
//             var totalAmountMap = new Dictionary<string, decimal>();

//             // Process transactions for total amounts
//             foreach (var tx in allRelatedTransactions)
//             {
//                 if (!string.IsNullOrEmpty(tx.BillNumber))
//                 {
//                     // Calculate total amount based on transaction type using TotalDebit/TotalCredit
//                     decimal totalAmount = 0;
//                     switch (tx.Type)
//                     {
//                         case TransactionType.Purc:  // Purchase - Credit increases liability
//                             if (tx.AccountId == accountId)
//                                 totalAmount = tx.TotalCredit;
//                             else if (tx.PaymentAccountId2 == accountId)
//                                 totalAmount = tx.TotalDebit;
//                             break;
//                         case TransactionType.Sale:  // Sale - Debit increases asset/receivable
//                             if (tx.AccountId == accountId)
//                                 totalAmount = tx.TotalDebit;
//                             else if (tx.ReceiptAccountId2 == accountId)
//                                 totalAmount = tx.TotalCredit;
//                             break;
//                         case TransactionType.PrRt:  // Purchase Return - Debit decreases liability
//                             if (tx.AccountId == accountId)
//                                 totalAmount = tx.TotalDebit;
//                             break;
//                         case TransactionType.SlRt:  // Sales Return - Credit decreases asset
//                             if (tx.AccountId == accountId)
//                                 totalAmount = tx.TotalCredit;
//                             break;
//                         case TransactionType.Pymt:  // Payment - Debit for party account
//                             if (tx.AccountId == accountId)
//                                 totalAmount = tx.TotalDebit;
//                             break;
//                         case TransactionType.Rcpt:  // Receipt - Credit for party account
//                             if (tx.AccountId == accountId)
//                                 totalAmount = tx.TotalCredit;
//                             break;
//                     }

//                     if (totalAmount > 0)
//                     {
//                         totalAmountMap[tx.BillNumber] = totalAmount;
//                     }

//                     // Also capture VAT amounts
//                     if (tx.IsType == TransactionIsType.VAT)
//                     {
//                         decimal vatAmount = (tx.Type == TransactionType.Purc || tx.Type == TransactionType.SlRt)
//                             ? tx.TotalDebit
//                             : tx.TotalCredit;
//                         vatAmountMap[tx.BillNumber] = vatAmount;
//                     }
//                 }
//             }

//             // Group items by bill number from TransactionItems
//             var billItemsMap = new Dictionary<string, ItemwiseStatementDTO>();

//             foreach (var tx in transactions)
//             {
//                 if (string.IsNullOrEmpty(tx.BillNumber)) continue;
//                 if (!tx.TransactionItems.Any()) continue;

//                 if (!billItemsMap.ContainsKey(tx.BillNumber))
//                 {
//                     // Use AD date for the Date field, NepaliDate is separate
//                     DateTime displayDate = tx.Date;

//                     // Get party name
//                     string partyName = tx.Account?.Name ??
//                                       tx.PaymentAccount?.Name ??
//                                       tx.ReceiptAccount?.Name ??
//                                       "Unknown";

//                     billItemsMap[tx.BillNumber] = new ItemwiseStatementDTO
//                     {
//                         Date = displayDate,
//                         NepaliDate = tx.NepaliDate, // Include Nepali date for frontend
//                         BillNumber = tx.BillNumber,
//                         Type = tx.Type.ToString(),
//                         PaymentMode = tx.PaymentMode.ToString(),
//                         PartyBillNumber = tx.PartyBillNumber,
//                         PartyName = partyName,
//                         Items = new List<ItemDetailDTO>(),
//                         VatAmount = vatAmountMap.GetValueOrDefault(tx.BillNumber, 0),
//                         TotalAmount = totalAmountMap.GetValueOrDefault(tx.BillNumber, 0)
//                     };
//                 }

//                 // Add items from TransactionItems
//                 foreach (var ti in tx.TransactionItems)
//                 {
//                     billItemsMap[tx.BillNumber].Items.Add(new ItemDetailDTO
//                     {
//                         Item = ti.Item != null ? new ItemInfoDTO
//                         {
//                             Id = ti.Item.Id,
//                             Name = ti.Item.Name,
//                             Code = ti.Item.UniqueNumber,
//                             Hscode = ti.Item.Hscode
//                         } : null,
//                         Quantity = ti.Quantity,
//                         Unit = ti.Unit != null ? new UnitInfoDTO
//                         {
//                             Id = ti.Unit.Id,
//                             Name = ti.Unit.Name
//                         } : null,
//                         Price = ti.Price,
//                         PuPrice = ti.PuPrice,
//                         NetPrice = ti.NetPuPrice,
//                         DiscountPercentagePerItem = ti.DiscountPercentagePerItem,
//                         DiscountAmountPerItem = ti.DiscountAmountPerItem,
//                         NetPuPrice = ti.NetPuPrice,
//                         VatPercentage = ti.VatPercentage ?? 0,
//                         VatAmount = ti.VatAmount ?? 0,
//                         TaxableAmount = ti.TaxableAmount ?? 0,
//                         TotalAmount = ti.Debit > 0 ? ti.Debit : ti.Credit
//                     });
//                 }
//             }

//             return billItemsMap.Values.OrderBy(b => b.Date).ToList();
//         }

//         private PaymentMode ParsePaymentMode(string? paymentMode)
//         {
//             return paymentMode?.ToLower() switch
//             {
//                 "cash" => PaymentMode.Cash,
//                 "credit" => PaymentMode.Credit,
//                 "payment" => PaymentMode.Payment,
//                 "receipt" => PaymentMode.Receipt,
//                 "journal" => PaymentMode.Journal,
//                 "drnote" => PaymentMode.DrNote,
//                 "crnote" => PaymentMode.CrNote,
//                 _ => PaymentMode.Credit
//             };
//         }


//         private static string ResolveCounterpartyName(Transaction tx, Guid? statementAccountId)
//         {
//             // 1. Row's own account is NOT the statement account → it IS the party
//             if (tx.AccountId.HasValue && tx.AccountId.Value != statementAccountId
//                 && !string.IsNullOrEmpty(tx.Account?.Name))
//                 return tx.Account!.Name;

//             // 2. Ledger row → get party from the bill
//             string? billParty =
//                 tx.PurchaseBill?.Account?.Name
//                 ?? tx.PurchaseReturn?.Account?.Name
//                 ?? tx.SalesBill?.Account?.Name
//                 ?? tx.SalesReturn?.Account?.Name;

//             if (!string.IsNullOrEmpty(billParty))
//                 return billParty!;

//             // 3. Secondary FKs (Payment/Receipt/Journal/Notes)
//             var candidates = new (Guid? id, string? name)[]
//             {
//         (tx.PaymentAccountId2, tx.PaymentAccount?.Name),
//         (tx.ReceiptAccountId2, tx.ReceiptAccount?.Name),
//         (tx.DebitAccountId,    tx.DebitAccount?.Name),
//         (tx.CreditAccountId,   tx.CreditAccount?.Name),
//             };
//             foreach (var (id, name) in candidates)
//                 if (!string.IsNullOrEmpty(name) && id.HasValue && id.Value != statementAccountId)
//                     return name!;

//             return tx.Account?.Name ?? string.Empty;
//         }
//     }
// }

//--------------------------------------------------------------------end1

using Microsoft.EntityFrameworkCore;
using SkyForge.Data;
using SkyForge.Dto.RetailerDto.TransactionDto;
using SkyForge.Models.Retailer.TransactionModel;
using SkyForge.Models.AccountModel;
using System.Text.Json;

namespace SkyForge.Services.Retailer.StatementServices
{
    public class StatementService : IStatementService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StatementService> _logger;

        public StatementService(
            ApplicationDbContext context,
            ILogger<StatementService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<StatementResponseDTO> GetStatementAsync(Guid companyId, Guid fiscalYearId, Guid userId, StatementRequestDTO request)
        {
            try
            {
                _logger.LogInformation("GetStatementAsync called for Company: {CompanyId}, Account: {AccountId}, DateFormat: {DateFormat}",
                    companyId, request.AccountId, request.DateFormat);
                _logger.LogInformation("FromDate: {FromDate}, ToDate: {ToDate}", request.FromDate, request.ToDate);

                // Get company details
                var company = await _context.Companies
                    .Where(c => c.Id == companyId)
                    .Select(c => new CompanyStatementDTO
                    {
                        Id = c.Id,
                        DateFormat = c.DateFormat.ToString(),
                        Address = c.Address ?? string.Empty,
                        Ward = c.Ward,
                        Pan = c.Pan ?? string.Empty,
                        City = c.City ?? string.Empty,
                        Country = c.Country ?? string.Empty,
                        Email = c.Email ?? string.Empty,
                        Phone = c.Phone ?? string.Empty
                    })
                    .FirstOrDefaultAsync();

                if (company == null)
                {
                    return new StatementResponseDTO
                    {
                        Success = false,
                        Error = "Company not found"
                    };
                }

                // Get current fiscal year
                var currentFiscalYear = await _context.FiscalYears
                    .Where(f => f.Id == fiscalYearId && f.CompanyId == companyId)
                    .Select(f => new FiscalYearStatementDTO
                    {
                        Id = f.Id,
                        Name = f.Name,
                        DateFormat = f.DateFormat.ToString(),
                        IsActive = f.IsActive,
                        StartDate = f.StartDate,
                        StartDateNepali = f.StartDateNepali,
                    })
                    .FirstOrDefaultAsync();

                if (currentFiscalYear == null)
                {
                    return new StatementResponseDTO
                    {
                        Success = false,
                        Error = "Fiscal year not found"
                    };
                }

                string companyDateFormat = company.DateFormat?.ToLower() ?? "english";
                string nepaliDate = DateTime.UtcNow.ToString("yyyy-MM-dd");

                // Get user info
                var user = await _context.Users
                    .Include(u => u.UserRoles)
                        .ThenInclude(ur => ur.Role)
                    .FirstOrDefaultAsync(u => u.Id == userId);

                bool isAdmin = user?.IsAdmin ?? false;
                string userRole = "User";

                if (isAdmin)
                {
                    userRole = "Admin";
                }
                else if (user?.UserRoles != null)
                {
                    var primaryRole = user.UserRoles.FirstOrDefault(ur => ur.IsPrimary);
                    if (primaryRole?.Role != null)
                    {
                        userRole = primaryRole.Role.Name;
                    }
                }

                // Get all accounts for the fiscal year
                var accounts = await GetAccountsAsync(companyId, fiscalYearId);

                // If no account selected, return basic data
                if (!request.AccountId.HasValue || request.AccountId.Value == Guid.Empty)
                {
                    return new StatementResponseDTO
                    {
                        Success = true,
                        Data = new StatementDataDTO
                        {
                            Company = company,
                            CurrentFiscalYear = currentFiscalYear,
                            Statement = new List<StatementEntryDTO>(),
                            ItemwiseStatement = new List<ItemwiseStatementDTO>(),
                            Accounts = accounts,
                            SelectedCompany = null,
                            FromDate = request.FromDate?.ToString("yyyy-MM-dd") ?? string.Empty,
                            ToDate = request.ToDate?.ToString("yyyy-MM-dd") ?? string.Empty,
                            PaymentMode = request.PaymentMode ?? "all",
                            CompanyDateFormat = companyDateFormat,
                            NepaliDate = nepaliDate,
                            User = new UserStatementDTO
                            {
                                Preferences = new UserPreferencesDTO
                                {
                                    Theme = user?.Preferences?.Theme.ToString() ?? "light"
                                },
                                IsAdmin = isAdmin,
                                Role = userRole
                            },
                            TotalDebit = 0,
                            TotalCredit = 0,
                            OpeningBalance = 0
                        }
                    };
                }

                // Get selected account
                var account = await GetAccountDetailsAsync(companyId, fiscalYearId, request.AccountId.Value);
                if (account == null)
                {
                    return new StatementResponseDTO
                    {
                        Success = false,
                        Error = "Account not found for the current fiscal year"
                    };
                }

                // Build transaction query - ALWAYS use Date field for filtering (AD dates)
                var query = BuildTransactionQuery(companyId, request);

                // Get filtered transactions (ordered correctly for calculations)
                var transactions = await GetFilteredTransactionsAsync(query);

                // Calculate opening balance - use AD dates for filtering
                var openingBalance = await CalculateOpeningBalanceAsync(
                    companyId,
                    request.AccountId.Value,
                    request.FromDate,
                    account.InitialOpeningBalance,
                    request.PaymentMode);

                // Process transactions and prepare statement
                var (statement, totalDebit, totalCredit) = PrepareStatementWithOpeningBalanceAndTotals(
                    openingBalance,
                    transactions,
                    request.FromDate,
                    request.PaymentMode,
                    request.DateFormat,
                    request.AccountId,
                    companyId);

                // Prepare itemwise statement if requested
                var itemwiseStatement = new List<ItemwiseStatementDTO>();
                if (request.IncludeItems)
                {
                    itemwiseStatement = await PrepareItemwiseStatementAsync(
                        companyId,
                        request.AccountId.Value,
                        request.FromDate,
                        request.ToDate,
                        request.PaymentMode,
                        request.DateFormat);
                }

                var partyName = account.Name;

                // Get current company name
                var currentCompany = await _context.Companies
                    .Where(c => c.Id == companyId)
                    .Select(c => c.Name)
                    .FirstOrDefaultAsync();

                return new StatementResponseDTO
                {
                    Success = true,
                    Data = new StatementDataDTO
                    {
                        CurrentFiscalYear = currentFiscalYear,
                        Statement = statement,
                        ItemwiseStatement = itemwiseStatement,
                        Accounts = accounts,
                        PartyName = partyName,
                        SelectedCompany = request.AccountId,
                        Account = account,
                        FromDate = request.FromDate?.ToString("yyyy-MM-dd") ?? string.Empty,
                        ToDate = request.ToDate?.ToString("yyyy-MM-dd") ?? string.Empty,
                        PaymentMode = request.PaymentMode ?? "all",
                        Company = company,
                        TotalDebit = totalDebit,
                        TotalCredit = totalCredit,
                        OpeningBalance = openingBalance,
                        CompanyDateFormat = companyDateFormat,
                        NepaliDate = nepaliDate,
                        CurrentCompanyName = currentCompany ?? string.Empty,
                        User = new UserStatementDTO
                        {
                            Preferences = new UserPreferencesDTO
                            {
                                Theme = user?.Preferences?.Theme.ToString() ?? "light"
                            },
                            IsAdmin = isAdmin,
                            Role = userRole
                        }
                    }
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetStatementAsync");
                return new StatementResponseDTO
                {
                    Success = false,
                    Error = "Error fetching statement"
                };
            }
        }

        private async Task<List<AccountStatementDTO>> GetAccountsAsync(Guid companyId, Guid fiscalYearId)
        {
            return await _context.Accounts
                .Where(a => a.CompanyId == companyId &&
                           a.IsActive)
                .OrderBy(a => a.Name)
                .Select(a => new AccountStatementDTO
                {
                    Id = a.Id,
                    Name = a.Name,
                    UniqueNumber = a.UniqueNumber.ToString() ?? string.Empty,
                    Address = a.Address,
                    Phone = a.Phone,
                    Pan = a.Pan,
                    InitialOpeningBalance = new InitialOpeningBalanceDTO
                    {
                        Type = a.InitialOpeningBalance != null
                            ? (a.InitialOpeningBalance.Type == "Dr" ? "Dr" : "Cr")
                            : (a.OpeningBalanceType == "Dr" ? "Dr" : "Cr"),
                        Amount = a.InitialOpeningBalance != null ? a.InitialOpeningBalance.Amount : 0
                    }
                })
                .ToListAsync();
        }

        private async Task<AccountStatementDTO?> GetAccountDetailsAsync(Guid companyId, Guid fiscalYearId, Guid accountId)
        {
            var account = await _context.Accounts
                .Where(a => a.Id == accountId &&
                           a.CompanyId == companyId &&
                           a.IsActive)
                .Select(a => new AccountStatementDTO
                {
                    Id = a.Id,
                    Name = a.Name,
                    UniqueNumber = a.UniqueNumber.ToString() ?? string.Empty,
                    Address = a.Address,
                    Phone = a.Phone,
                    Pan = a.Pan,
                    InitialOpeningBalance = new InitialOpeningBalanceDTO
                    {
                        Type = a.InitialOpeningBalance != null
                            ? (a.InitialOpeningBalance.Type == "Dr" ? "Dr" : "Cr")
                            : (a.OpeningBalanceType == "Dr" ? "Dr" : "Cr"),
                        Amount = a.InitialOpeningBalance != null ? a.InitialOpeningBalance.Amount : 0
                    },
                    CompanyGroups = a.AccountGroup != null ? new List<CompanyGroupDTO>
                    {
                        new CompanyGroupDTO { Name = a.AccountGroup.Name }
                    } : new List<CompanyGroupDTO>()
                })
                .FirstOrDefaultAsync();

            return account;
        }

        private IQueryable<Transaction> BuildTransactionQuery(Guid companyId, StatementRequestDTO request)
        {
            var query = _context.Transactions
                .Where(t => t.CompanyId == companyId && t.IsActive);

            _logger.LogInformation("Building query for statement");
            _logger.LogInformation("FromDate value: {FromDate}, ToDate value: {ToDate}", request.FromDate, request.ToDate);

            if (request.FromDate.HasValue && request.ToDate.HasValue)
            {
                var fromDateOnly = request.FromDate.Value.Date;
                var toDateOnly = request.ToDate.Value.Date;
                query = query.Where(t => t.Date.Date >= fromDateOnly && t.Date.Date <= toDateOnly);
            }
            else if (request.FromDate.HasValue)
            {
                var fromDateOnly = request.FromDate.Value.Date;
                query = query.Where(t => t.Date.Date >= fromDateOnly);
            }
            else if (request.ToDate.HasValue)
            {
                var toDateOnly = request.ToDate.Value.Date;
                query = query.Where(t => t.Date.Date <= toDateOnly);
            }

            if (request.AccountId.HasValue)
            {
                query = query.Where(t =>
                    t.AccountId == request.AccountId.Value ||
                    t.PaymentAccountId2 == request.AccountId.Value ||
                    t.ReceiptAccountId2 == request.AccountId.Value ||
                    t.DebitAccountId == request.AccountId.Value ||
                    t.CreditAccountId == request.AccountId.Value);
            }

            if (!string.IsNullOrEmpty(request.PaymentMode))
            {
                if (request.PaymentMode == "exclude-cash")
                {
                    query = query.Where(t => t.PaymentMode != PaymentMode.Cash);
                }
                else if (request.PaymentMode != "all")
                {
                    var paymentModeEnum = ParsePaymentMode(request.PaymentMode);
                    query = query.Where(t => t.PaymentMode == paymentModeEnum);
                }
            }

            return query;
        }

        private static readonly HashSet<string> _realAccountGroups = new HashSet<string>
        {
            "Sundry Debtors",
            "Sundry Creditors",
            "Cash in Hand",
            "Bank Accounts",
            "Bank O/D Account",
            "Stock in Hand",
            "Fixed Assets",
            "Capital Account",
            "Current Liabilities",
            "Investments",
            "Loans(Liability)",
            "Secured Loans",
            "Unsecured Loans",
            "Reserves & Surplus",
            "Securities & Deposits",
            "Loans & Advances",
            "Provisions/Expenses Payable"
        };

        private static readonly HashSet<string> _nominalAccountGroups = new HashSet<string>
        {
            "Purchase",
            "Sale",
            "Expenses (Direct/Mfg.)",
            "Expenses (Indirect/Admn.)",
            "Income (Direct/Opr.)",
            "Income (Indirect)"
        };

        private async Task<decimal> CalculateOpeningBalanceAsync(
            Guid companyId,
            Guid accountId,
            DateTime? fromDate,
            InitialOpeningBalanceDTO initialOpeningBalance,
            string? paymentMode)
        {
            try
            {
                var account = await _context.Accounts
                    .Include(a => a.AccountGroup)
                    .FirstOrDefaultAsync(a => a.Id == accountId && a.CompanyId == companyId);

                if (account == null)
                {
                    _logger.LogWarning($"Account {accountId} not found");
                    return 0;
                }

                var accountGroupName = account.AccountGroup?.Name ?? string.Empty;

                bool isCashInHandAccount = accountGroupName == "Cash in Hand";

                bool useOpeningBalanceFromTable = accountGroupName == "Capital Account" ||
                                                  accountGroupName == "Reserves & Surplus" ||
                                                  accountGroupName == "Profit & Loss" ||
                                                  accountGroupName == "Current Liabilities" ||
                                                  accountGroupName == "Loans(Liability)" ||
                                                  accountGroupName == "Secured Loans" ||
                                                  accountGroupName == "Unsecured Loans" ||
                                                  accountGroupName == "Fixed Assets" ||
                                                  accountGroupName == "Investments" ||
                                                  accountGroupName == "Bank O/D Account";

                if (useOpeningBalanceFromTable)
                {
                    var currentFiscalYear = await _context.FiscalYears
                        .FirstOrDefaultAsync(f => f.CompanyId == companyId && f.IsActive);

                    if (currentFiscalYear == null)
                    {
                        _logger.LogWarning($"No active fiscal year found for company {companyId}");
                        return 0;
                    }

                    var openingBalanceRecord = await _context.OpeningBalanceByFiscalYear
                        .FirstOrDefaultAsync(ob => ob.AccountId == accountId &&
                                                  ob.CompanyId == companyId &&
                                                  ob.FiscalYearId == currentFiscalYear.Id);

                    if (openingBalanceRecord != null)
                    {
                        decimal openingBalances = openingBalanceRecord.Type == "Dr"
                            ? openingBalanceRecord.Amount
                            : -openingBalanceRecord.Amount;

                        _logger.LogInformation($"Account {account.Name} uses OpeningBalanceByFiscalYear. Opening balance: {openingBalanceRecord.Type} {openingBalanceRecord.Amount}");
                        return openingBalances;
                    }
                    else
                    {
                        _logger.LogInformation($"No OpeningBalanceByFiscalYear record found for account {account.Name}. Returning 0.");
                        return 0;
                    }
                }

                if (_nominalAccountGroups.Contains(accountGroupName))
                {
                    _logger.LogInformation($"Account {account.Name} is a nominal account. Opening balance starts from 0.");

                    if (fromDate.HasValue)
                    {
                        var currentFiscalYear = await _context.FiscalYears
                            .FirstOrDefaultAsync(f => f.CompanyId == companyId && f.IsActive);

                        if (currentFiscalYear != null)
                        {
                            var fiscalYearStart = currentFiscalYear.StartDate ?? DateTime.UtcNow;

                            var openingBalanceQuery = _context.Transactions
                                .Where(t => t.CompanyId == companyId &&
                                           t.IsActive &&
                                           t.FiscalYearId == currentFiscalYear.Id &&
                                           t.Date.Date >= fiscalYearStart.Date &&
                                           t.Date.Date < fromDate.Value.Date &&
                                           (t.AccountId == accountId ||
                                            t.PaymentAccountId2 == accountId ||
                                            t.ReceiptAccountId2 == accountId ||
                                            t.DebitAccountId == accountId ||
                                            t.CreditAccountId == accountId));

                            if (!string.IsNullOrEmpty(paymentMode))
                            {
                                if (paymentMode == "exclude-cash")
                                {
                                    openingBalanceQuery = openingBalanceQuery.Where(t => t.PaymentMode != PaymentMode.Cash);
                                }
                                else if (paymentMode == "cash")
                                {
                                    openingBalanceQuery = openingBalanceQuery.Where(t => t.PaymentMode == PaymentMode.Cash);
                                }
                            }

                            var transactions = await openingBalanceQuery.ToListAsync();

                            decimal balance = 0;
                            foreach (var tx in transactions)
                            {
                                bool shouldSkip = false;
                                if (!isCashInHandAccount)
                                {
                                    if (tx.PaymentMode == PaymentMode.Cash &&
                                        (tx.Type == TransactionType.Sale ||
                                         tx.Type == TransactionType.SlRt ||
                                         tx.Type == TransactionType.Purc ||
                                         tx.Type == TransactionType.PrRt))
                                    {
                                        if (paymentMode != "cash")
                                        {
                                            shouldSkip = true;
                                        }
                                    }
                                }

                                if (shouldSkip)
                                {
                                    continue;
                                }

                                if (tx.AccountId == accountId)
                                {
                                    balance += tx.TotalDebit - tx.TotalCredit;
                                }
                                else if (tx.PaymentAccountId2 == accountId)
                                {
                                    balance -= tx.TotalCredit;
                                }
                                else if (tx.ReceiptAccountId2 == accountId)
                                {
                                    balance += tx.TotalDebit;
                                }
                                else if (tx.DebitAccountId == accountId)
                                {
                                    balance += tx.TotalDebit;
                                }
                                else if (tx.CreditAccountId == accountId)
                                {
                                    balance -= tx.TotalCredit;
                                }
                            }

                            return balance;
                        }
                    }

                    return 0;
                }

                decimal openingBalance = initialOpeningBalance.Type == "Dr"
                    ? initialOpeningBalance.Amount
                    : -initialOpeningBalance.Amount;

                _logger.LogInformation($"Account {account.Name} is a real account. Initial opening balance: {openingBalance}");

                if (fromDate.HasValue)
                {
                    var fromDateOnly = fromDate.Value.Date;

                    var openingBalanceQuery = _context.Transactions
                        .Where(t => t.CompanyId == companyId &&
                                   t.IsActive &&
                                   t.Date.Date < fromDateOnly &&
                                   (t.AccountId == accountId ||
                                    t.PaymentAccountId2 == accountId ||
                                    t.ReceiptAccountId2 == accountId ||
                                    t.DebitAccountId == accountId ||
                                    t.CreditAccountId == accountId));

                    if (!string.IsNullOrEmpty(paymentMode))
                    {
                        if (paymentMode == "exclude-cash")
                        {
                            openingBalanceQuery = openingBalanceQuery.Where(t => t.PaymentMode != PaymentMode.Cash);
                        }
                        else if (paymentMode == "cash")
                        {
                            openingBalanceQuery = openingBalanceQuery.Where(t => t.PaymentMode == PaymentMode.Cash);
                        }
                    }

                    var transactionsBeforeFromDate = await openingBalanceQuery
                        .OrderBy(t => t.Date)
                        .ThenBy(t => t.CreatedAt)
                        .ToListAsync();

                    var processedTransactions = new HashSet<string>();

                    foreach (var tx in transactionsBeforeFromDate)
                    {
                        var txIdentifier = $"{tx.Date}-{tx.Type}-{tx.BillNumber}-{tx.TotalDebit}-{tx.TotalCredit}";

                        if (!processedTransactions.Contains(txIdentifier))
                        {
                            processedTransactions.Add(txIdentifier);

                            bool shouldSkip = false;
                            if (!isCashInHandAccount)
                            {
                                if (tx.PaymentMode == PaymentMode.Cash &&
                                    (tx.Type == TransactionType.Sale ||
                                     tx.Type == TransactionType.SlRt ||
                                     tx.Type == TransactionType.Purc ||
                                     tx.Type == TransactionType.PrRt))
                                {
                                    if (paymentMode != "cash")
                                    {
                                        shouldSkip = true;
                                    }
                                }
                            }

                            if (shouldSkip)
                            {
                                continue;
                            }

                            decimal amount = 0;

                            if (tx.AccountId == accountId)
                            {
                                amount = tx.TotalDebit - tx.TotalCredit;
                            }
                            else if (tx.PaymentAccountId2 == accountId)
                            {
                                amount = -tx.TotalCredit;
                            }
                            else if (tx.ReceiptAccountId2 == accountId)
                            {
                                amount = tx.TotalDebit;
                            }
                            else if (tx.DebitAccountId == accountId)
                            {
                                amount = tx.TotalDebit;
                            }
                            else if (tx.CreditAccountId == accountId)
                            {
                                amount = -tx.TotalCredit;
                            }

                            openingBalance += amount;
                        }
                    }
                }

                return openingBalance;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error calculating opening balance for account {accountId}");
                return 0;
            }
        }

        private async Task<List<Transaction>> GetFilteredTransactionsAsync(IQueryable<Transaction> query)
        {
            return await query
                .OrderBy(t => t.Date)
                .ThenBy(t => t.CreatedAt)
                // ✅ Bill + bill's party account, so the Purchase/Sales ledger row can resolve the party
                .Include(t => t.PurchaseBill).ThenInclude(pb => pb!.Account)
                .Include(t => t.PurchaseReturn).ThenInclude(pr => pr!.Account)
                .Include(t => t.SalesBill).ThenInclude(sb => sb!.Account)
                .Include(t => t.SalesReturn).ThenInclude(sr => sr!.Account)
                // ✅ Account + its group (so AccountGroupName is populated)
                .Include(t => t.Account).ThenInclude(a => a!.AccountGroup)
                .Include(t => t.PaymentAccount).ThenInclude(a => a!.AccountGroup)
                .Include(t => t.ReceiptAccount).ThenInclude(a => a!.AccountGroup)
                .Include(t => t.DebitAccount).ThenInclude(a => a!.AccountGroup)
                .Include(t => t.CreditAccount).ThenInclude(a => a!.AccountGroup)
                .Include(t => t.CashSettlementUser)
                .Include(t => t.TransactionItems).ThenInclude(ti => ti.Item)
                .Include(t => t.TransactionItems).ThenInclude(ti => ti.Unit)
                .ToListAsync();
        }

        private (List<StatementEntryDTO> statement, decimal totalDebit, decimal totalCredit) PrepareStatementWithOpeningBalanceAndTotals(
            decimal openingBalance,
            List<Transaction> transactions,
            DateTime? fromDate,
            string? paymentMode,
            string? dateFormat,
            Guid? accountId,
            Guid companyId)
        {
            decimal balance = openingBalance;
            decimal totalDebit = 0;
            decimal totalCredit = 0;

            var statement = new List<StatementEntryDTO>();

            // ─────────────────────────────────────────────────────────────
            // Detect the statement account's group ONCE.
            // Party-name substitution is gated to the Purchase / Purchase Return
            // ledger statements only.
            // ─────────────────────────────────────────────────────────────
            bool isSundryAccount = false;
            bool isPurchaseLedgerStatement = false;
            bool isPurchaseReturnLedgerStatement = false;

            bool isSaleLedgerStatement = false;
            bool isSalesReturnLedgerStatement = false;


            if (accountId.HasValue)
            {
                var account = _context.Accounts
                    .Include(a => a.AccountGroup)
                    .FirstOrDefault(a => a.Id == accountId.Value && a.CompanyId == companyId);

                if (account != null)
                {
                    var groupName = account.AccountGroup?.Name ?? string.Empty;
                    isSundryAccount = groupName == "Sundry Debtors" || groupName == "Sundry Creditors";
                    isPurchaseLedgerStatement = groupName == "Purchase";
                    isPurchaseReturnLedgerStatement = groupName == "Purchase Return";
                    isSaleLedgerStatement = groupName == "Sale";                 // ✅ new
                    isSalesReturnLedgerStatement = groupName == "Sales Return";  // ✅ new (if you have that group)
                }
            }

            if (paymentMode != "cash")
            {
                statement.Add(new StatementEntryDTO
                {
                    Date = fromDate,
                    Type = string.Empty,
                    BillNumber = string.Empty,
                    PaymentMode = string.Empty,
                    AccountType = "Opening",
                    Debit = 0,
                    Credit = 0,
                    Balance = openingBalance,
                    NepaliDate = null,
                    IsCashTransaction = false,
                    PaymentDirection = null,
                    IsCashEntry = false,
                    IsSundryAccount = isSundryAccount,
                    CashSettlementStatus = null,
                    CashSettlementDate = null,
                    CashSettlementUserName = null,
                    CashSettlementRemarks = null,
                    CashSettlementAmount = null,
                });
            }

            var transactionsByBill = new Dictionary<string, Transaction>();
            var journalAccountNamesByBill = new Dictionary<string, List<string>>();

            foreach (var tx in transactions)
            {
                string billId = tx.PaymentAccountId?.ToString() ??
                               tx.ReceiptAccountId?.ToString() ??
                               tx.JournalBillId?.ToString() ??
                               tx.DebitNoteId?.ToString() ??
                               tx.PurchaseBillId?.ToString() ??
                               tx.PurchaseReturnBillId?.ToString() ??
                               tx.SalesBillId?.ToString() ??
                               tx.SalesReturnBillId?.ToString() ??
                               tx.CreditNoteId?.ToString() ??
                               tx.Id.ToString();

                if (tx.Type == TransactionType.Jrnl)
                {
                    if (!journalAccountNamesByBill.TryGetValue(billId, out var names))
                    {
                        names = new List<string>();
                        journalAccountNamesByBill[billId] = names;
                    }

                    void TryAddName(string? name, Guid? id)
                    {
                        if (string.IsNullOrEmpty(name)) return;
                        if (id.HasValue && id.Value == accountId) return;
                        if (!names.Contains(name)) names.Add(name);
                    }

                    TryAddName(tx.DebitAccount?.Name, tx.DebitAccount?.Id);
                    TryAddName(tx.CreditAccount?.Name, tx.CreditAccount?.Id);
                    TryAddName(tx.PaymentAccount?.Name, tx.PaymentAccount?.Id);
                    TryAddName(tx.ReceiptAccount?.Name, tx.ReceiptAccount?.Id);

                    if (!transactionsByBill.TryGetValue(billId, out var existing))
                    {
                        transactionsByBill[billId] = new Transaction
                        {
                            Id = tx.Id,
                            CompanyId = tx.CompanyId,
                            Date = tx.Date,
                            NepaliDate = tx.NepaliDate,
                            Type = tx.Type,
                            BillNumber = tx.BillNumber,
                            PartyBillNumber = tx.PartyBillNumber,
                            PaymentMode = tx.PaymentMode,
                            TotalDebit = tx.TotalDebit,
                            TotalCredit = tx.TotalCredit,
                            PaymentAccountId = tx.PaymentAccountId,
                            ReceiptAccountId = tx.ReceiptAccountId,
                            JournalBillId = tx.JournalBillId,
                            DebitNoteId = tx.DebitNoteId,
                            SalesBillId = tx.SalesBillId,
                            SalesReturnBillId = tx.SalesReturnBillId,
                            PurchaseBillId = tx.PurchaseBillId,
                            PurchaseReturnBillId = tx.PurchaseReturnBillId,
                            AccountId = tx.AccountId,
                            DebitAccountId = tx.DebitAccountId,
                            CreditAccountId = tx.CreditAccountId,
                            Account = tx.Account,
                            PaymentAccount = tx.PaymentAccount,
                            ReceiptAccount = tx.ReceiptAccount,
                            JournalAccountType = tx.JournalAccountType,
                            DebitAccount = tx.DebitAccount,
                            CreditAccount = tx.CreditAccount,
                            CashSettlementStatus = tx.CashSettlementStatus,
                            CashSettlementDate = tx.CashSettlementDate,
                            CashSettlementUserId = tx.CashSettlementUserId,
                            CashSettlementUser = tx.CashSettlementUser,
                            CashSettlementRemarks = tx.CashSettlementRemarks,
                            CashSettlementAmount = tx.CashSettlementAmount,
                        };
                    }
                    else
                    {
                        decimal rowNet = tx.TotalDebit - tx.TotalCredit;
                        decimal combinedNet = (existing.TotalDebit - existing.TotalCredit) + rowNet;

                        existing.TotalDebit = combinedNet > 0 ? combinedNet : 0;
                        existing.TotalCredit = combinedNet < 0 ? -combinedNet : 0;

                        if (!string.IsNullOrEmpty(tx.CashSettlementStatus))
                        {
                            existing.CashSettlementStatus = tx.CashSettlementStatus;
                            existing.CashSettlementDate = tx.CashSettlementDate;
                            existing.CashSettlementUserId = tx.CashSettlementUserId;
                            existing.CashSettlementUser = tx.CashSettlementUser;
                            existing.CashSettlementRemarks = tx.CashSettlementRemarks;
                            existing.CashSettlementAmount = tx.CashSettlementAmount;
                        }
                    }

                    continue;
                }

                // ─────────────────────────────────────────────────────────
                // NON-JOURNAL — dedupe by bill; prefer the party row over the ledger row
                // ─────────────────────────────────────────────────────────
                if (!transactionsByBill.ContainsKey(billId))
                {
                    transactionsByBill[billId] = tx;
                }
                else
                {
                    var existing = transactionsByBill[billId];
                    existing.TotalDebit = existing.TotalDebit + tx.TotalDebit;
                    existing.TotalCredit = existing.TotalCredit + tx.TotalCredit;

                    // ✅ Prefer the party row (AccountId != statement account) as the display account
                    bool existingIsParty = existing.AccountId.HasValue &&
                                           existing.AccountId.Value != accountId;
                    bool txIsParty = tx.AccountId.HasValue &&
                                     tx.AccountId.Value != accountId;

                    if (!existingIsParty && txIsParty)
                    {
                        existing.AccountId = tx.AccountId;
                        existing.Account = tx.Account;
                        existing.PurchaseBill = tx.PurchaseBill;
                        existing.PurchaseReturn = tx.PurchaseReturn;
                        existing.SalesBill = tx.SalesBill;
                        existing.SalesReturn = tx.SalesReturn;
                    }

                    if (!string.IsNullOrEmpty(tx.CashSettlementStatus))
                    {
                        existing.CashSettlementStatus = tx.CashSettlementStatus;
                        existing.CashSettlementDate = tx.CashSettlementDate;
                        existing.CashSettlementUserId = tx.CashSettlementUserId;
                        existing.CashSettlementUser = tx.CashSettlementUser;
                        existing.CashSettlementRemarks = tx.CashSettlementRemarks;
                        existing.CashSettlementAmount = tx.CashSettlementAmount;
                    }
                }
            }

            // Process grouped transactions
            foreach (var tx in transactionsByBill.Values)
            {
                _logger.LogInformation($"Processing transaction {tx.Id}: Remarks='{tx.CashSettlementRemarks}', Status='{tx.CashSettlementStatus}'");

                if (!string.IsNullOrEmpty(tx.CashSettlementStatus))
                {
                    _logger.LogInformation($"Processing transaction {tx.Id} - Type: {tx.Type}, CashSettlementStatus: {tx.CashSettlementStatus}, User: {tx.CashSettlementUser?.Name}");
                }

                string accountGroupName = string.Empty;

                if (tx.Type == TransactionType.Sale || tx.Type == TransactionType.SlRt)
                {
                    accountGroupName = tx.Account?.AccountGroup?.Name ?? string.Empty;
                }
                else if (tx.Type == TransactionType.Purc || tx.Type == TransactionType.PrRt)
                {
                    accountGroupName = tx.Account?.AccountGroup?.Name ?? string.Empty;
                }
                else if (tx.Type == TransactionType.Pymt)
                {
                    accountGroupName = tx.PaymentAccount?.AccountGroup?.Name ?? string.Empty;
                }
                else if (tx.Type == TransactionType.Rcpt)
                {
                    accountGroupName = tx.ReceiptAccount?.AccountGroup?.Name ?? string.Empty;
                }
                else
                {
                    accountGroupName = tx.Account?.AccountGroup?.Name ??
                                      tx.PaymentAccount?.AccountGroup?.Name ??
                                      tx.ReceiptAccount?.AccountGroup?.Name ??
                                      string.Empty;
                }

                bool isCashTransaction = tx.PaymentMode == PaymentMode.Cash;
                decimal debitAmount = tx.TotalDebit;
                decimal creditAmount = tx.TotalCredit;

                string cashSettlementStatus = tx.CashSettlementStatus ?? string.Empty;
                DateTime? cashSettlementDate = tx.CashSettlementDate;
                string cashSettlementRemarks = tx.CashSettlementRemarks ?? string.Empty;
                string cashSettlementUserName = tx.CashSettlementUser?.Name ?? string.Empty;
                decimal? cashSettlementAmount = tx.CashSettlementAmount;

                if (isCashTransaction && isSundryAccount)
                {
                    // ── ENTRY 1: party leg ─────────────────────────────
                    string accountType1 = string.Empty;
                    string paymentDirection1 = string.Empty;
                    decimal firstDebit = 0;
                    decimal firstCredit = 0;

                    if (tx.Type == TransactionType.Sale)
                    {
                        accountType1 = "Cash Sale";
                        paymentDirection1 = "Sale";
                        firstDebit = debitAmount;
                        firstCredit = 0;
                    }
                    else if (tx.Type == TransactionType.Purc)
                    {
                        accountType1 = "Cash Purchase";
                        paymentDirection1 = "Purchase";
                        firstDebit = 0;
                        firstCredit = creditAmount;
                    }
                    else if (tx.Type == TransactionType.SlRt)
                    {
                        accountType1 = "Cash Sales Rtn.";
                        paymentDirection1 = "Return";
                        firstDebit = 0;
                        firstCredit = creditAmount;
                    }
                    else if (tx.Type == TransactionType.PrRt)
                    {
                        accountType1 = "Cash Purchase Rtn.";
                        paymentDirection1 = "Return";
                        firstDebit = debitAmount;
                        firstCredit = 0;
                    }

                    balance += firstDebit - firstCredit;
                    totalDebit += firstDebit;
                    totalCredit += firstCredit;

                    Guid? billId = tx.PaymentAccountId ?? tx.ReceiptAccountId2 ?? tx.JournalBillId ?? tx.DebitNoteId;
                    Guid? salesBillId = tx.SalesBillId;
                    Guid? salesReturnBillId = tx.SalesReturnBillId;
                    Guid? purchaseBillId = tx.PurchaseBillId;
                    Guid? purchaseReturnBillId = tx.PurchaseReturnBillId;

                    statement.Add(new StatementEntryDTO
                    {
                        Date = tx.Date,
                        Type = tx.Type.ToString(),
                        BillNumber = tx.BillNumber,
                        PaymentMode = tx.PaymentMode.ToString(),
                        PartyBillNumber = tx.PartyBillNumber,
                        AccountType = accountType1,
                        AccountGroupName = accountGroupName,
                        Debit = firstDebit,
                        Credit = firstCredit,
                        Balance = balance,
                        BillId = billId,
                        SalesBillId = salesBillId,
                        SalesReturnBillId = salesReturnBillId,
                        PurchaseBillId = purchaseBillId,
                        PurchaseReturnBillId = purchaseReturnBillId,
                        PaymentAccountId = tx.PaymentAccountId,
                        ReceiptAccountId = tx.ReceiptAccountId,
                        JournalBillId = tx.JournalBillId,
                        DebitNoteId = tx.DebitNoteId,
                        NepaliDate = tx.NepaliDate,
                        IsCashTransaction = true,
                        PaymentDirection = paymentDirection1,
                        IsCashEntry = false,
                        IsSundryAccount = isSundryAccount,
                        CashSettlementStatus = cashSettlementStatus,
                        CashSettlementDate = cashSettlementDate,
                        CashSettlementUserName = cashSettlementUserName,
                        CashSettlementRemarks = cashSettlementRemarks,
                        CashSettlementAmount = cashSettlementAmount,
                    });

                    // ── ENTRY 2: cash leg ──────────────────────────────
                    bool isPendingSettlement = string.Equals(
                        cashSettlementStatus, "Pending", StringComparison.OrdinalIgnoreCase);

                    decimal actualCashAmount = tx.CashSettlementAmount ?? 0m;
                    bool shouldRenderCashEntry = !isPendingSettlement && actualCashAmount > 0m;

                    if (shouldRenderCashEntry)
                    {
                        string accountType2 = string.Empty;
                        string paymentDirection2 = string.Empty;
                        decimal secondDebit = 0;
                        decimal secondCredit = 0;

                        if (tx.Type == TransactionType.Sale)
                        {
                            accountType2 = "Cash Received";
                            paymentDirection2 = "Received";
                            secondCredit = actualCashAmount;
                        }
                        else if (tx.Type == TransactionType.Purc)
                        {
                            accountType2 = "Cash Paid";
                            paymentDirection2 = "Paid";
                            secondDebit = actualCashAmount;
                        }
                        else if (tx.Type == TransactionType.SlRt)
                        {
                            accountType2 = "Cash Refund";
                            paymentDirection2 = "Paid";
                            secondDebit = actualCashAmount;
                        }
                        else if (tx.Type == TransactionType.PrRt)
                        {
                            accountType2 = "Cash Return";
                            paymentDirection2 = "Received";
                            secondCredit = actualCashAmount;
                        }

                        balance += secondDebit - secondCredit;
                        totalDebit += secondDebit;
                        totalCredit += secondCredit;

                        statement.Add(new StatementEntryDTO
                        {
                            Date = tx.Date,
                            Type = "Cash",
                            BillNumber = tx.BillNumber,
                            PaymentMode = tx.PaymentMode.ToString(),
                            PartyBillNumber = tx.PartyBillNumber,
                            AccountType = accountType2,
                            AccountGroupName = accountGroupName,
                            Debit = secondDebit,
                            Credit = secondCredit,
                            Balance = balance,
                            BillId = billId,
                            SalesBillId = salesBillId,
                            SalesReturnBillId = salesReturnBillId,
                            PurchaseBillId = purchaseBillId,
                            PurchaseReturnBillId = purchaseReturnBillId,
                            PaymentAccountId = tx.PaymentAccountId,
                            ReceiptAccountId = tx.ReceiptAccountId,
                            JournalBillId = tx.JournalBillId,
                            DebitNoteId = tx.DebitNoteId,
                            NepaliDate = tx.NepaliDate,
                            IsCashTransaction = true,
                            PaymentDirection = paymentDirection2,
                            IsCashEntry = true,
                            IsSundryAccount = isSundryAccount,
                            CashSettlementStatus = cashSettlementStatus,
                            CashSettlementDate = cashSettlementDate,
                            CashSettlementUserName = cashSettlementUserName,
                            CashSettlementRemarks = cashSettlementRemarks,
                            CashSettlementAmount = cashSettlementAmount,
                        });
                    }
                }
                else
                {
                    // ── Non-cash / non-sundry branch ───────────────────
                    string accountType = string.Empty;
                    string instType = string.Empty;
                    string instNo = string.Empty;
                    string paymentDirection = string.Empty;

                    if (tx.PaymentMode == PaymentMode.Cash)
                    {
                        if (tx.Type == TransactionType.Sale)
                        {
                            accountType = "Cash Sale";
                        }
                        else if (tx.Type == TransactionType.Purc)
                        {
                            accountType = "Cash Purchase";
                        }
                        else if (tx.Type == TransactionType.SlRt)
                        {
                            accountType = "Cash Sales Return";
                        }
                        else if (tx.Type == TransactionType.PrRt)
                        {
                            accountType = "Cash Purchase Return";
                        }
                    }
                    else if (tx.Type == TransactionType.Purc)
                    {
                        // ✅ Party name ONLY for the Purchase ledger statement
                        if (isPurchaseLedgerStatement)
                        {
                            accountType = ResolveCounterpartyName(tx, accountId);
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(tx.PartyBillNumber))
                                accountType = $"Purchase {tx.PartyBillNumber}";
                            else if (!string.IsNullOrEmpty(tx.PurchaseSalesType))
                                accountType = tx.PurchaseSalesType;
                            else
                                accountType = "Purchase";
                        }
                    }
                    else if (tx.Type == TransactionType.PrRt)
                    {
                        // ✅ Party name ONLY for the Purchase Return ledger statement
                        if (isPurchaseReturnLedgerStatement)
                        {
                            accountType = ResolveCounterpartyName(tx, accountId);
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(tx.PartyBillNumber))
                                accountType = $"Purchase Return {tx.PartyBillNumber}";
                            else if (!string.IsNullOrEmpty(tx.PurchaseSalesReturnType))
                                accountType = tx.PurchaseSalesReturnType;
                            else
                                accountType = "Purchase Return";
                        }
                    }
                    // else if (tx.Type == TransactionType.Sale)
                    // {
                    //     if (!string.IsNullOrEmpty(tx.PartyBillNumber))
                    //         accountType = $"Sale {tx.PartyBillNumber}";
                    //     else if (!string.IsNullOrEmpty(tx.PurchaseSalesType))
                    //         accountType = tx.PurchaseSalesType;
                    //     else
                    //         accountType = "Credit Sale";
                    // }
                    // else if (tx.Type == TransactionType.SlRt)
                    // {
                    //     if (!string.IsNullOrEmpty(tx.PartyBillNumber))
                    //         accountType = $"Sales Return {tx.PartyBillNumber}";
                    //     else if (!string.IsNullOrEmpty(tx.PurchaseSalesReturnType))
                    //         accountType = tx.PurchaseSalesReturnType;
                    //     else
                    //         accountType = "Sales Return";
                    // }

                    else if (tx.Type == TransactionType.Sale)
                    {
                        // ✅ Party name ONLY for the Sale ledger statement
                        if (isSaleLedgerStatement)
                        {
                            accountType = ResolveCounterpartyName(tx, accountId);
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(tx.PartyBillNumber))
                                accountType = $"Sale {tx.PartyBillNumber}";
                            else if (!string.IsNullOrEmpty(tx.PurchaseSalesType))
                                accountType = tx.PurchaseSalesType;
                            else
                                accountType = "Credit Sale";
                        }
                    }
                    else if (tx.Type == TransactionType.SlRt)
                    {
                        // ✅ Party name ONLY for the Sales Return ledger statement
                        if (isSalesReturnLedgerStatement)
                        {
                            accountType = ResolveCounterpartyName(tx, accountId);
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(tx.PartyBillNumber))
                                accountType = $"Sales Return {tx.PartyBillNumber}";
                            else if (!string.IsNullOrEmpty(tx.PurchaseSalesReturnType))
                                accountType = tx.PurchaseSalesReturnType;
                            else
                                accountType = "Sales Return";
                        }
                    }

                    else if (tx.Type == TransactionType.Pymt)
                    {
                        accountType = $"{tx.PaymentReceiptType}";
                        instType = $"{tx.InstType}";
                        instNo = $"{tx.InstNo}";
                        paymentDirection = "Paid";
                    }
                    else if (tx.Type == TransactionType.Rcpt)
                    {
                        accountType = $"{tx.PaymentReceiptType}";
                        instType = $"{tx.InstType}";
                        instNo = $"{tx.InstNo}";
                        paymentDirection = "Received";
                    }
                    else if (!string.IsNullOrEmpty(tx.PurchaseSalesType))
                        accountType = tx.PurchaseSalesType;
                    else if (!string.IsNullOrEmpty(tx.PurchaseSalesReturnType))
                        accountType = tx.PurchaseSalesReturnType;
                    else if (!string.IsNullOrEmpty(tx.PaymentReceiptType))
                        accountType = tx.PaymentReceiptType;
                    else if (!string.IsNullOrEmpty(tx.JournalAccountType))
                        accountType = tx.JournalAccountType;
                    else if (!string.IsNullOrEmpty(tx.DrCrNoteAccountType))
                        accountType = tx.DrCrNoteAccountType;
                    else if (tx.PaymentAccount != null)
                        accountType = tx.PaymentAccount.Name;
                    else if (tx.ReceiptAccount != null)
                        accountType = tx.ReceiptAccount.Name;
                    else if (tx.DebitAccount != null)
                        accountType = tx.DebitAccount.Name;
                    else if (tx.CreditAccount != null)
                        accountType = tx.CreditAccount.Name;

                    balance += debitAmount - creditAmount;
                    totalDebit += debitAmount;
                    totalCredit += creditAmount;

                    Guid? billId = tx.PaymentAccountId ?? tx.ReceiptAccountId2 ?? tx.JournalBillId ?? tx.DebitNoteId;
                    Guid? salesBillId = tx.SalesBillId;
                    Guid? salesReturnBillId = tx.SalesReturnBillId;
                    Guid? purchaseBillId = tx.PurchaseBillId;
                    Guid? purchaseReturnBillId = tx.PurchaseReturnBillId;

                    statement.Add(new StatementEntryDTO
                    {
                        Date = tx.Date,
                        Type = tx.Type.ToString(),
                        BillNumber = tx.BillNumber,
                        PaymentMode = tx.PaymentMode.ToString(),
                        PartyBillNumber = tx.PartyBillNumber,
                        AccountType = accountType,
                        AccountGroupName = accountGroupName,
                        InstType = instType,
                        InstNo = instNo,
                        Debit = debitAmount,
                        Credit = creditAmount,
                        Balance = balance,
                        BillId = billId,
                        SalesBillId = salesBillId,
                        SalesReturnBillId = salesReturnBillId,
                        PurchaseBillId = purchaseBillId,
                        PurchaseReturnBillId = purchaseReturnBillId,
                        PaymentAccountId = tx.PaymentAccountId,
                        ReceiptAccountId = tx.ReceiptAccountId,
                        JournalBillId = tx.JournalBillId,
                        DebitNoteId = tx.DebitNoteId,
                        NepaliDate = tx.NepaliDate,
                        IsCashTransaction = tx.PaymentMode == PaymentMode.Cash,
                        PaymentDirection = paymentDirection,
                        IsCashEntry = false,
                        IsSundryAccount = isSundryAccount,
                        CashSettlementStatus = cashSettlementStatus,
                        CashSettlementDate = cashSettlementDate,
                        CashSettlementUserName = cashSettlementUserName,
                        CashSettlementRemarks = cashSettlementRemarks
                    });
                }
            }

            return (statement, totalDebit, totalCredit);
        }

        private async Task<List<ItemwiseStatementDTO>> PrepareItemwiseStatementAsync(
            Guid companyId,
            Guid accountId,
            DateTime? fromDate,
            DateTime? toDate,
            string? paymentMode,
            string? dateFormat)
        {
            var query = _context.Transactions
                .Where(t => t.CompanyId == companyId &&
                           t.IsActive &&
                           t.TransactionItems.Any());

            if (fromDate.HasValue && toDate.HasValue)
            {
                var fromDateOnly = fromDate.Value.Date;
                var toDateOnly = toDate.Value.Date;
                query = query.Where(t => t.Date.Date >= fromDateOnly && t.Date.Date <= toDateOnly);
            }
            else if (fromDate.HasValue)
            {
                var fromDateOnly = fromDate.Value.Date;
                query = query.Where(t => t.Date.Date >= fromDateOnly);
            }
            else if (toDate.HasValue)
            {
                var toDateOnly = toDate.Value.Date;
                query = query.Where(t => t.Date.Date <= toDateOnly);
            }

            query = query.Where(t => t.AccountId == accountId ||
                                    t.PaymentAccountId2 == accountId ||
                                    t.ReceiptAccountId2 == accountId ||
                                    t.DebitAccountId == accountId ||
                                    t.CreditAccountId == accountId);

            if (!string.IsNullOrEmpty(paymentMode))
            {
                if (paymentMode == "exclude-cash")
                {
                    query = query.Where(t => t.PaymentMode != PaymentMode.Cash);
                }
                else if (paymentMode != "all")
                {
                    var paymentModeEnum = ParsePaymentMode(paymentMode);
                    query = query.Where(t => t.PaymentMode == paymentModeEnum);
                }
            }

            query = query.OrderBy(t => t.Date);

            var transactions = await query
                .Include(t => t.TransactionItems).ThenInclude(ti => ti.Item)
                .Include(t => t.TransactionItems).ThenInclude(ti => ti.Unit)
                .Include(t => t.Account)
                .Include(t => t.PaymentAccount)
                .Include(t => t.ReceiptAccount)
                .ToListAsync();

            var allRelatedTransactionsQuery = _context.Transactions
                .Where(t => t.CompanyId == companyId && t.IsActive);

            if (fromDate.HasValue && toDate.HasValue)
            {
                var fromDateOnly = fromDate.Value.Date;
                var toDateOnly = toDate.Value.Date;
                allRelatedTransactionsQuery = allRelatedTransactionsQuery.Where(t => t.Date.Date >= fromDateOnly && t.Date.Date <= toDateOnly);
            }
            else if (fromDate.HasValue)
            {
                var fromDateOnly = fromDate.Value.Date;
                allRelatedTransactionsQuery = allRelatedTransactionsQuery.Where(t => t.Date.Date >= fromDateOnly);
            }
            else if (toDate.HasValue)
            {
                var toDateOnly = toDate.Value.Date;
                allRelatedTransactionsQuery = allRelatedTransactionsQuery.Where(t => t.Date.Date <= toDateOnly);
            }

            allRelatedTransactionsQuery = allRelatedTransactionsQuery.Where(t => t.AccountId == accountId ||
                                                                                t.PaymentAccountId2 == accountId ||
                                                                                t.ReceiptAccountId2 == accountId ||
                                                                                t.DebitAccountId == accountId ||
                                                                                t.CreditAccountId == accountId);

            var allRelatedTransactions = await allRelatedTransactionsQuery.ToListAsync();

            var vatAmountMap = new Dictionary<string, decimal>();
            var totalAmountMap = new Dictionary<string, decimal>();

            foreach (var tx in allRelatedTransactions)
            {
                if (!string.IsNullOrEmpty(tx.BillNumber))
                {
                    decimal totalAmount = 0;
                    switch (tx.Type)
                    {
                        case TransactionType.Purc:
                            if (tx.AccountId == accountId)
                                totalAmount = tx.TotalCredit;
                            else if (tx.PaymentAccountId2 == accountId)
                                totalAmount = tx.TotalDebit;
                            break;
                        case TransactionType.Sale:
                            if (tx.AccountId == accountId)
                                totalAmount = tx.TotalDebit;
                            else if (tx.ReceiptAccountId2 == accountId)
                                totalAmount = tx.TotalCredit;
                            break;
                        case TransactionType.PrRt:
                            if (tx.AccountId == accountId)
                                totalAmount = tx.TotalDebit;
                            break;
                        case TransactionType.SlRt:
                            if (tx.AccountId == accountId)
                                totalAmount = tx.TotalCredit;
                            break;
                        case TransactionType.Pymt:
                            if (tx.AccountId == accountId)
                                totalAmount = tx.TotalDebit;
                            break;
                        case TransactionType.Rcpt:
                            if (tx.AccountId == accountId)
                                totalAmount = tx.TotalCredit;
                            break;
                    }

                    if (totalAmount > 0)
                    {
                        totalAmountMap[tx.BillNumber] = totalAmount;
                    }

                    if (tx.IsType == TransactionIsType.VAT)
                    {
                        decimal vatAmount = (tx.Type == TransactionType.Purc || tx.Type == TransactionType.SlRt)
                            ? tx.TotalDebit
                            : tx.TotalCredit;
                        vatAmountMap[tx.BillNumber] = vatAmount;
                    }
                }
            }

            var billItemsMap = new Dictionary<string, ItemwiseStatementDTO>();

            foreach (var tx in transactions)
            {
                if (string.IsNullOrEmpty(tx.BillNumber)) continue;
                if (!tx.TransactionItems.Any()) continue;

                if (!billItemsMap.ContainsKey(tx.BillNumber))
                {
                    DateTime displayDate = tx.Date;

                    string partyName = tx.Account?.Name ??
                                      tx.PaymentAccount?.Name ??
                                      tx.ReceiptAccount?.Name ??
                                      "Unknown";

                    billItemsMap[tx.BillNumber] = new ItemwiseStatementDTO
                    {
                        Date = displayDate,
                        NepaliDate = tx.NepaliDate,
                        BillNumber = tx.BillNumber,
                        Type = tx.Type.ToString(),
                        PaymentMode = tx.PaymentMode.ToString(),
                        PartyBillNumber = tx.PartyBillNumber,
                        PartyName = partyName,
                        Items = new List<ItemDetailDTO>(),
                        VatAmount = vatAmountMap.GetValueOrDefault(tx.BillNumber, 0),
                        TotalAmount = totalAmountMap.GetValueOrDefault(tx.BillNumber, 0)
                    };
                }

                foreach (var ti in tx.TransactionItems)
                {
                    billItemsMap[tx.BillNumber].Items.Add(new ItemDetailDTO
                    {
                        Item = ti.Item != null ? new ItemInfoDTO
                        {
                            Id = ti.Item.Id,
                            Name = ti.Item.Name,
                            Code = ti.Item.UniqueNumber,
                            Hscode = ti.Item.Hscode
                        } : null,
                        Quantity = ti.Quantity,
                        Unit = ti.Unit != null ? new UnitInfoDTO
                        {
                            Id = ti.Unit.Id,
                            Name = ti.Unit.Name
                        } : null,
                        Price = ti.Price,
                        PuPrice = ti.PuPrice,
                        NetPrice = ti.NetPuPrice,
                        DiscountPercentagePerItem = ti.DiscountPercentagePerItem,
                        DiscountAmountPerItem = ti.DiscountAmountPerItem,
                        NetPuPrice = ti.NetPuPrice,
                        VatPercentage = ti.VatPercentage ?? 0,
                        VatAmount = ti.VatAmount ?? 0,
                        TaxableAmount = ti.TaxableAmount ?? 0,
                        TotalAmount = ti.Debit > 0 ? ti.Debit : ti.Credit
                    });
                }
            }

            return billItemsMap.Values.OrderBy(b => b.Date).ToList();
        }

        private PaymentMode ParsePaymentMode(string? paymentMode)
        {
            return paymentMode?.ToLower() switch
            {
                "cash" => PaymentMode.Cash,
                "credit" => PaymentMode.Credit,
                "payment" => PaymentMode.Payment,
                "receipt" => PaymentMode.Receipt,
                "journal" => PaymentMode.Journal,
                "drnote" => PaymentMode.DrNote,
                "crnote" => PaymentMode.CrNote,
                _ => PaymentMode.Credit
            };
        }

        /// <summary>
        /// Resolve the counterparty (party) name for a transaction.
        /// Used only when the statement account is the Purchase / Purchase Return ledger.
        /// </summary>
        private static string ResolveCounterpartyName(Transaction tx, Guid? statementAccountId)
        {
            // 1. Row's own account is NOT the statement account → it IS the party
            if (tx.AccountId.HasValue && tx.AccountId.Value != statementAccountId
                && !string.IsNullOrEmpty(tx.Account?.Name))
                return tx.Account!.Name;

            // 2. Ledger row → get the party from the linked bill
            string? billParty =
                tx.PurchaseBill?.Account?.Name
                ?? tx.PurchaseReturn?.Account?.Name
                ?? tx.SalesBill?.Account?.Name
                ?? tx.SalesReturn?.Account?.Name;

            if (!string.IsNullOrEmpty(billParty))
                return billParty!;

            // 3. Secondary FKs (Payment/Receipt/Journal/Notes)
            var candidates = new (Guid? id, string? name)[]
            {
                (tx.PaymentAccountId2, tx.PaymentAccount?.Name),
                (tx.ReceiptAccountId2, tx.ReceiptAccount?.Name),
                (tx.DebitAccountId,    tx.DebitAccount?.Name),
                (tx.CreditAccountId,   tx.CreditAccount?.Name),
            };
            foreach (var (id, name) in candidates)
                if (!string.IsNullOrEmpty(name) && id.HasValue && id.Value != statementAccountId)
                    return name!;

            // 4. Last resort: the statement account itself
            return tx.Account?.Name ?? string.Empty;
        }
    }
}