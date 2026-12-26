using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using SkyForge.Models.AccountGroupModel;
using SkyForge.Models.AccountModel;
using SkyForge.Models.CompanyModel;
using SkyForge.Models.FiscalYearModel;
using SkyForge.Models.RackModel;
using SkyForge.Models;
using SkyForge.Models.Retailer.BarcodeModel;
using SkyForge.Models.Retailer.CategoryModel;
using SkyForge.Models.Retailer.CompositionModel;
using SkyForge.Models.Retailer.CreditNoteModel;
using SkyForge.Models.Retailer.DebitNoteModel;
using SkyForge.Models.Retailer.ItemCompanyModel;
using SkyForge.Models.Retailer.Items;
using SkyForge.Models.Retailer.JournalVoucherModel;
using SkyForge.Models.Retailer.MainUnitModel;
using SkyForge.Models.Retailer.PaymentModel;
using SkyForge.Models.Retailer.Purchase;
using SkyForge.Models.Retailer.PurchaseReturnModel;
using SkyForge.Models.Retailer.ReceiptModel;
using SkyForge.Models.Retailer.Sales;
using SkyForge.Models.Retailer.SalesReturnModel;
using SkyForge.Models.Retailer.SettingsModel;
using SkyForge.Models.Retailer.StoreModel;
using SkyForge.Models.Retailer.TransactionModel;
using SkyForge.Models.RoleModel;
using SkyForge.Models.UnitModel;
using SkyForge.Models.UserModel;
using SkyForge.Models.Retailer.StockAdjustmentModel;
using System.Text.Json;
using SkyForge.Models.Retailer.SalesQuotationModel;
using SkyForge.Models.Audit;
using SkyForge.Models.Retailer.CashCounterModel;
using SkyForge.Models.Hms.PatientModel;
using SkyForge.Models.Hms.DoctorModel;
using SkyForge.Models.Hms.AppointmentModel;
using SkyForge.Models.Hms.EncounterModel;
using SkyForge.Models.Hms.DiagnosisModel;
using SkyForge.Models.Hms.PrescriptionModel;

namespace SkyForge.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<UserDevice> UserDevices { get; set; }
        public DbSet<DeviceAuditLog> DeviceAuditLogs { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Settings> CompanySettings { get; set; }
        public DbSet<FiscalYear> FiscalYears { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<AccountGroup> AccountGroups { get; set; }
        public DbSet<OpeningBalanceByFiscalYear> OpeningBalanceByFiscalYear { get; set; }
        public DbSet<ClosingBalanceByFiscalYear> ClosingBalanceByFiscalYear { get; set; }
        public DbSet<InitialOpeningBalance> InitialOpeningBalances { get; set; }
        public DbSet<OpeningBalance> OpeningBalances { get; set; }
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<ItemCompany> ItemCompanies { get; set; } = null!;
        public DbSet<MainUnit> MainUnits { get; set; } = null!;
        public DbSet<Unit> Units { get; set; } = null!;
        public DbSet<Store> Stores { get; set; } = null!;
        public DbSet<Rack> Racks { get; set; } = null!;
        public DbSet<SalesBill> SalesBills { get; set; }
        public DbSet<SalesBillItem> SalesBillItems { get; set; }

        public DbSet<SalesQuotation> SalesQuotations { get; set; }
        public DbSet<SalesQuotationItem> SalesQuotationItems { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<StockEntry> StockEntries { get; set; }
        public DbSet<PurchaseBill> PurchaseBills { get; set; }
        public DbSet<PurchaseBillItem> PurchaseBillItems { get; set; }
        public DbSet<Composition> Compositions { get; set; }
        public DbSet<SalesReturn> SalesReturns { get; set; }
        public DbSet<SalesReturnItem> SalesReturnItems { get; set; }
        public DbSet<PurchaseReturn> PurchaseReturns { get; set; }
        public DbSet<PurchaseReturnItem> PurchaseReturnItems { get; set; }
        public DbSet<ItemComposition> ItemCompositions { get; set; }
        public DbSet<JournalVoucher> JournalVouchers { get; set; }
        public DbSet<JournalEntry> JournalEntries { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<TransactionItem> TransactionItems { get; set; }
        public DbSet<DebitNote> DebitNotes { get; set; }
        public DbSet<DebitNoteEntry> DebitNoteEntries { get; set; }
        public DbSet<CreditNote> CreditNotes { get; set; }
        public DbSet<CreditNoteEntry> CreditNoteEntries { get; set; }
        public DbSet<StockAdjustment> StockAdjustments { get; set; }
        public DbSet<StockAdjustmentItem> StockAdjustmentItems { get; set; }
        public DbSet<ItemInitialOpeningStock> ItemInitialOpeningStocks { get; set; }
        public DbSet<ItemOpeningStockByFiscalYear> ItemOpeningStockByFiscalYear { get; set; }
        public DbSet<ItemClosingStockByFiscalYear> ItemClosingStockByFiscalYear { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<PaymentEntry> PaymentEntries { get; set; }

        public DbSet<Receipt> Receipts { get; set; }
        public DbSet<ReceiptEntry> ReceiptEntries { get; set; }

        public DbSet<BarcodePreference> BarcodePreferences { get; set; }
        public DbSet<BillCounter> BillCounters { get; set; } = null!;

        public DbSet<BackupHistory> BackupHistories { get; set; }

        public DbSet<CashCounterSession> CashCounterSessions { get; set; }
        public DbSet<CashCounterTransaction> CashCounterTransactions { get; set; }
        public DbSet<CashCounterDenomination> CashCounterDenominations { get; set; }
        public DbSet<CashCounterSalesBill> CashCounterSalesBills { get; set; }
        public DbSet<CashCounterSalesReturn> CashCounterSalesReturns { get; set; }
        public DbSet<CashCounterPayment> CashCounterPayments { get; set; }
        public DbSet<CashCounterReceipt> CashCounterReceipts { get; set; }
        public DbSet<CashCounterJournalVoucher> CashCounterJournalVouchers { get; set; }
        public DbSet<CashCounterDebitNote> CashCounterDebitNotes { get; set; }
        public DbSet<CashCounterCreditNote> CashCounterCreditNotes { get; set; }
        public DbSet<CashCounterPurchaseBill> CashCounterPurchaseBills { get; set; }
        public DbSet<CashCounterPurchaseReturn> CashCounterPurchaseReturns { get; set; }

        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<DutySchedule> DutySchedules { get; set; }

        public DbSet<AccountShareToken> AccountShareTokens { get; set; }

        public DbSet<ImportCostComponent> ImportCostComponents { get; set; }
        public DbSet<PurchaseBillImportComponent> PurchaseBillImportComponents { get; set; }
        public DbSet<PurchaseBillItemImportComponent> PurchaseBillItemImportComponents { get; set; }


        // HMS — Patient
        public DbSet<Patient> Patients { get; set; }
        public DbSet<PatientContact> PatientContacts { get; set; }
        public DbSet<PatientAddress> PatientAddresses { get; set; }
        public DbSet<PatientEmergencyContact> PatientEmergencyContacts { get; set; }
        public DbSet<PatientGuardian> PatientGuardians { get; set; }
        public DbSet<PatientAllergy> PatientAllergies { get; set; }
        public DbSet<PatientAllergyComposition> PatientAllergyCompositions { get; set; }
        public DbSet<PatientChronicCondition> PatientChronicConditions { get; set; }
        public DbSet<PatientMedication> PatientMedications { get; set; }
        public DbSet<PatientDiagnosis> PatientDiagnoses { get; set; }
        public DbSet<PatientDocument> PatientDocuments { get; set; }
        public DbSet<PatientConsent> PatientConsents { get; set; }
        public DbSet<PatientIdentifier> PatientIdentifiers { get; set; }
        public DbSet<PatientMergeLog> PatientMergeLogs { get; set; }
        public DbSet<PatientAuditLog> PatientAuditLogs { get; set; }
        public DbSet<UhidSequence> UhidSequences { get; set; }


        // HMS — Doctors
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<DoctorSchedule> DoctorSchedules { get; set; }
        public DbSet<DoctorLeave> DoctorLeaves { get; set; }
        public DbSet<DoctorDepartment> DoctorDepartments { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<DoctorCommissionRule> DoctorCommissionRules { get; set; }
        public DbSet<DoctorDocument> DoctorDocuments { get; set; }

        // HMS — Appointments & Queue
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<QueueToken> QueueTokens { get; set; }
        public DbSet<AppointmentAuditLog> AppointmentAuditLogs { get; set; }

        public DbSet<Encounter> Encounters { get; set; }
        public DbSet<VitalSigns> VitalSigns { get; set; }

        public DbSet<DiagnosisCode> DiagnosisCodes { get; set; }
        public DbSet<EncounterDiagnosis> EncounterDiagnoses { get; set; }
        public DbSet<Medication> Medications { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }
        public DbSet<PrescriptionItem> PrescriptionItems { get; set; }
        public DbSet<PrescriptionSequence> PrescriptionSequences { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Create value comparers for JSON columns
            var listStringComparer = new ValueComparer<List<string>>(
                (c1, c2) => c1 != null && c2 != null && c1.SequenceEqual(c2),
                c => c == null ? 0 : c.Aggregate(0, (a, v) => HashCode.Combine(a, v == null ? 0 : v.GetHashCode())),
                c => c == null ? new List<string>() : c.ToList());

            var dictionaryStringBoolComparer = new ValueComparer<Dictionary<string, bool>>(
                (c1, c2) =>
                    c1 != null && c2 != null && c1.Count == c2.Count &&
                    c1.All(kvp => c2.ContainsKey(kvp.Key) && c2[kvp.Key] == kvp.Value),
                c => c != null ? c.Aggregate(0, (a, v) => HashCode.Combine(a, v.Key.GetHashCode(), v.Value.GetHashCode())) : 0,
                c => c != null ? c.ToDictionary(kvp => kvp.Key, kvp => kvp.Value) : new Dictionary<string, bool>());

            var stringComparer = new ValueComparer<string>(
                (c1, c2) => c1 == c2,
                c => c != null ? c.GetHashCode() : 0,
                c => c);

            // Configure BillCounter unique constraint
            modelBuilder.Entity<BillCounter>()
                .HasIndex(bc => new { bc.CompanyId, bc.FiscalYearId, bc.TransactionType })
                .IsUnique();

            modelBuilder.Entity<Receipt>(entity =>
            {
                // Table name
                entity.ToTable("Receipts");

                // Unique constraint
                entity.HasIndex(r => new { r.BillNumber, r.CompanyId, r.FiscalYearId })
                      .IsUnique();

                // Enum conversions
                entity.Property(r => r.Status)
                      .HasConversion<string>()
                      .HasMaxLength(20);

                // Relationships
                entity.HasOne(r => r.User)
                      .WithMany()
                      .HasForeignKey(r => r.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.Company)
                      .WithMany()
                      .HasForeignKey(r => r.CompanyId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(r => r.FiscalYear)
                      .WithMany()
                      .HasForeignKey(r => r.FiscalYearId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Property configurations
                entity.Property(r => r.BillNumber)
                      .HasMaxLength(50)
                      .IsRequired();

                entity.Property(r => r.Description)
                      .HasMaxLength(500);

                // Decimal precision
                entity.Property(r => r.TotalAmount)
                      .HasPrecision(18, 2)
                      .IsRequired();

                // Indexes for performance
                entity.HasIndex(r => r.BillNumber);
                entity.HasIndex(r => r.Date);
                entity.HasIndex(r => r.Status);
                entity.HasIndex(r => r.IsActive);
                entity.HasIndex(r => new { r.CompanyId, r.FiscalYearId, r.Date });
                entity.HasIndex(r => new { r.CompanyId, r.Status, r.IsActive });
                entity.HasIndex(r => new { r.CompanyId, r.FiscalYearId, r.BillNumber });
            });

            // ReceiptEntry configuration
            modelBuilder.Entity<ReceiptEntry>(entity =>
            {
                // Table name
                entity.ToTable("ReceiptEntries");

                // Primary key
                entity.HasKey(e => e.Id);

                // Relationships
                entity.HasOne(e => e.Receipt)
                      .WithMany(r => r.ReceiptEntries)
                      .HasForeignKey(e => e.ReceiptId)
                      .OnDelete(DeleteBehavior.Cascade); // When receipt is deleted, delete all entries

                entity.HasOne(e => e.Account)
                      .WithMany()
                      .HasForeignKey(e => e.AccountId)
                      .OnDelete(DeleteBehavior.Restrict); // Prevent deletion of account if it has entries

                // Property configurations
                entity.Property(e => e.EntryType)
                      .HasMaxLength(10)
                      .IsRequired()
                      .HasConversion<string>();

                entity.Property(e => e.Amount)
                      .HasPrecision(18, 2)
                      .IsRequired();

                entity.Property(e => e.Description)
                      .HasMaxLength(500);

                entity.Property(e => e.BankAcc)
                      .HasMaxLength(100);

                entity.Property(e => e.InstNo)
                      .HasMaxLength(100);

                entity.Property(e => e.ReferenceNumber)
                      .HasMaxLength(50);

                // Enum conversion for InstType (nullable)
                entity.Property(e => e.InstType)
                      .HasConversion<string>()
                      .HasMaxLength(20)
                      .IsRequired(false);

                // Indexes for performance
                entity.HasIndex(e => e.ReceiptId);
                entity.HasIndex(e => e.AccountId);
                entity.HasIndex(e => e.EntryType);
                entity.HasIndex(e => e.InstType);
                entity.HasIndex(e => e.ReferenceNumber);
                entity.HasIndex(e => new { e.ReceiptId, e.EntryType });
                entity.HasIndex(e => new { e.AccountId, e.EntryType });
                entity.HasIndex(e => new { e.EntryType, e.Amount });
                entity.HasIndex(e => new { e.InstType, e.BankAcc });

                // Composite index for common queries
                entity.HasIndex(e => new { e.ReceiptId, e.AccountId, e.EntryType });

                // Index for date range queries (using receipt date)
                entity.HasIndex(e => e.CreatedAt);
            });

            // Optional: Configure shadow properties for audit fields if needed
            modelBuilder.Entity<Receipt>(entity =>
            {
                // Shadow property for soft delete
                entity.Property<DateTime?>("DeletedAt");
                entity.HasQueryFilter(e => EF.Property<DateTime?>(e, "DeletedAt") == null);
            });

            modelBuilder.Entity<ReceiptEntry>(entity =>
            {
                // Shadow property for soft delete
                entity.Property<DateTime?>("DeletedAt");
                entity.HasQueryFilter(e => EF.Property<DateTime?>(e, "DeletedAt") == null);
            });

            // Payment configuration
            modelBuilder.Entity<Payment>(entity =>
            {
                // Table name
                entity.ToTable("Payments");

                // Unique constraint
                entity.HasIndex(p => new { p.BillNumber, p.CompanyId, p.FiscalYearId })
                      .IsUnique();

                // Enum conversions
                entity.Property(p => p.Status)
                      .HasConversion<string>()
                      .HasMaxLength(20);

                // Relationships
                entity.HasOne(p => p.User)
                      .WithMany()
                      .HasForeignKey(p => p.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.Company)
                      .WithMany()
                      .HasForeignKey(p => p.CompanyId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.FiscalYear)
                      .WithMany()
                      .HasForeignKey(p => p.FiscalYearId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Property configurations
                entity.Property(p => p.BillNumber)
                      .HasMaxLength(50)
                      .IsRequired();

                entity.Property(p => p.Description)
                      .HasMaxLength(500);

                // Decimal precision
                entity.Property(p => p.TotalAmount)
                      .HasPrecision(18, 2)
                      .IsRequired();

                // Indexes for performance
                entity.HasIndex(p => p.BillNumber);
                entity.HasIndex(p => p.Date);
                entity.HasIndex(p => p.Status);
                entity.HasIndex(p => p.IsActive);
                entity.HasIndex(p => new { p.CompanyId, p.FiscalYearId, p.Date });
                entity.HasIndex(p => new { p.CompanyId, p.Status, p.IsActive });
                entity.HasIndex(p => new { p.CompanyId, p.FiscalYearId, p.BillNumber });
            });

            // PaymentEntry configuration
            modelBuilder.Entity<PaymentEntry>(entity =>
            {
                // Table name
                entity.ToTable("PaymentEntries");

                // Primary key
                entity.HasKey(e => e.Id);

                // Relationships
                entity.HasOne(e => e.Payment)
                      .WithMany(p => p.PaymentEntries)
                      .HasForeignKey(e => e.PaymentId)
                      .OnDelete(DeleteBehavior.Cascade); // When payment is deleted, delete all entries

                entity.HasOne(e => e.Account)
                      .WithMany()
                      .HasForeignKey(e => e.AccountId)
                      .OnDelete(DeleteBehavior.Restrict); // Prevent deletion of account if it has entries

                entity.HasOne(e => e.AccountGroup)
                      .WithMany()
                      .HasForeignKey(e => e.AccountGroupId)
                      .OnDelete(DeleteBehavior.Restrict); // Optional relationship

                // Property configurations
                entity.Property(e => e.EntryType)
                      .HasMaxLength(10)
                      .IsRequired()
                      .HasConversion<string>();

                entity.Property(e => e.Amount)
                      .HasPrecision(18, 2)
                      .IsRequired();

                entity.Property(e => e.Description)
                      .HasMaxLength(500);

                entity.Property(e => e.BankAcc)
                      .HasMaxLength(100);

                entity.Property(e => e.InstNo)
                      .HasMaxLength(100);

                entity.Property(e => e.ReferenceNumber)
                      .HasMaxLength(50);

                // Enum conversion for InstType (nullable)
                entity.Property(e => e.InstType)
                      .HasConversion<string>()
                      .HasMaxLength(20)
                      .IsRequired(false);

                // Indexes for performance
                entity.HasIndex(e => e.PaymentId);
                entity.HasIndex(e => e.AccountId);
                entity.HasIndex(e => e.EntryType);
                entity.HasIndex(e => e.InstType);
                entity.HasIndex(e => e.ReferenceNumber);
                entity.HasIndex(e => e.AccountGroupId);
                entity.HasIndex(e => new { e.PaymentId, e.EntryType });
                entity.HasIndex(e => new { e.AccountId, e.EntryType });
                entity.HasIndex(e => new { e.EntryType, e.Amount });
                entity.HasIndex(e => new { e.InstType, e.BankAcc });

                // Composite index for common queries
                entity.HasIndex(e => new { e.PaymentId, e.AccountId, e.EntryType });

                // Index for date range queries (using payment date through navigation)
                entity.HasIndex(e => e.CreatedAt);
            });

            // Optional: Configure shadow properties for audit fields if needed
            modelBuilder.Entity<Payment>(entity =>
            {
                // Shadow property for soft delete
                entity.Property<DateTime?>("DeletedAt");
                entity.HasQueryFilter(e => EF.Property<DateTime?>(e, "DeletedAt") == null);
            });

            modelBuilder.Entity<PaymentEntry>(entity =>
            {
                // Shadow property for soft delete
                entity.Property<DateTime?>("DeletedAt");
                entity.HasQueryFilter(e => EF.Property<DateTime?>(e, "DeletedAt") == null);
            });

            // Credit Note configuration
            modelBuilder.Entity<CreditNote>(entity =>
            {
                entity.ToTable("CreditNotes");

                entity.HasIndex(cn => new { cn.BillNumber, cn.CompanyId, cn.FiscalYearId })
                      .IsUnique();

                entity.Property(cn => cn.Status)
                      .HasConversion<string>()
                      .HasMaxLength(20);

                // Total amount precision
                entity.Property(cn => cn.TotalAmount)
                      .HasPrecision(18, 2)
                      .IsRequired();

                // Relationships
                entity.HasOne(cn => cn.User)
                      .WithMany()
                      .HasForeignKey(cn => cn.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(cn => cn.Company)
                      .WithMany()
                      .HasForeignKey(cn => cn.CompanyId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(cn => cn.FiscalYear)
                      .WithMany()
                      .HasForeignKey(cn => cn.FiscalYearId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Properties
                entity.Property(cn => cn.BillNumber)
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(cn => cn.Description)
                      .HasMaxLength(1000);

                entity.Property(cn => cn.NepaliDate)
                      .IsRequired();

                // Indexes for performance
                entity.HasIndex(cn => cn.BillNumber);
                entity.HasIndex(cn => cn.Date);
                entity.HasIndex(cn => cn.NepaliDate);
                entity.HasIndex(cn => cn.Status);
                entity.HasIndex(cn => cn.IsActive);
                entity.HasIndex(cn => new { cn.CompanyId, cn.FiscalYearId, cn.Date });
                entity.HasIndex(cn => new { cn.CompanyId, cn.Status, cn.IsActive });
                entity.HasIndex(cn => new { cn.CompanyId, cn.FiscalYearId, cn.BillNumber });
            });

            // Credit Note Entry configuration (unified entries)
            modelBuilder.Entity<CreditNoteEntry>(entity =>
            {
                entity.ToTable("CreditNoteEntries");

                entity.HasKey(cne => cne.Id);

                entity.HasIndex(cne => new { cne.CreditNoteId, cne.EntryType })
                      .HasDatabaseName("IX_CreditNoteEntries_Note_Type");

                entity.HasIndex(cne => cne.AccountId)
                      .HasDatabaseName("IX_CreditNoteEntries_AccountId");

                entity.HasOne(cne => cne.CreditNote)
                      .WithMany(cn => cn.CreditNoteEntries)
                      .HasForeignKey(cne => cne.CreditNoteId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(cne => cne.Account)
                      .WithMany()
                      .HasForeignKey(cne => cne.AccountId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(cne => cne.EntryType)
                      .HasMaxLength(10)
                      .IsRequired()
                      .HasConversion<string>();

                entity.Property(cne => cne.Amount)
                      .HasPrecision(18, 2)
                      .IsRequired();

                entity.Property(cne => cne.Description)
                      .HasMaxLength(500);

                entity.Property(cne => cne.ReferenceNumber)
                      .HasMaxLength(100);

                // Indexes for performance
                entity.HasIndex(cne => cne.LineNumber);
                entity.HasIndex(cne => cne.CreatedAt);
                entity.HasIndex(cne => cne.UpdatedAt);
                entity.HasIndex(cne => new { cne.CreditNoteId, cne.AccountId, cne.EntryType });

                // Composite index for common queries
                entity.HasIndex(cne => new { cne.EntryType, cne.Amount });
            });

            // Debit Note configuration
            modelBuilder.Entity<DebitNote>(entity =>
            {
                entity.HasIndex(dn => new { dn.BillNumber, dn.CompanyId, dn.FiscalYearId })
                      .IsUnique();

                entity.Property(dn => dn.Status)
                      .HasConversion<string>()
                      .HasMaxLength(20);

                // Relationships
                entity.HasOne(dn => dn.User)
                      .WithMany()
                      .HasForeignKey(dn => dn.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(dn => dn.Company)
                      .WithMany()
                      .HasForeignKey(dn => dn.CompanyId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(dn => dn.FiscalYear)
                      .WithMany()
                      .HasForeignKey(dn => dn.FiscalYearId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Properties
                entity.Property(dn => dn.BillNumber)
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(dn => dn.Description)
                      .HasMaxLength(1000);

                entity.Property(dn => dn.TotalAmount)
                      .HasPrecision(18, 2)
                      .IsRequired();

                // Indexes for performance
                entity.HasIndex(dn => dn.Date);
                entity.HasIndex(dn => dn.NepaliDate);
                entity.HasIndex(dn => dn.Status);
                entity.HasIndex(dn => dn.IsActive);
                entity.HasIndex(dn => new { dn.CompanyId, dn.FiscalYearId, dn.Date });
            });

            // Debit Note Entry configuration (unified entries)
            modelBuilder.Entity<DebitNoteEntry>(entity =>
            {
                entity.HasKey(dne => dne.Id);

                entity.HasIndex(dne => new { dne.DebitNoteId, dne.EntryType })
                      .HasDatabaseName("IX_DebitNoteEntries_Note_Type");

                entity.HasIndex(dne => dne.AccountId)
                      .HasDatabaseName("IX_DebitNoteEntries_AccountId");

                entity.HasOne(dne => dne.DebitNote)
                      .WithMany(dn => dn.DebitNoteEntries)
                      .HasForeignKey(dne => dne.DebitNoteId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(dne => dne.Account)
                      .WithMany()
                      .HasForeignKey(dne => dne.AccountId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(dne => dne.EntryType)
                      .HasMaxLength(10)
                      .IsRequired()
                      .HasConversion<string>();

                entity.Property(dne => dne.Amount)
                      .HasPrecision(18, 2)
                      .IsRequired();

                entity.Property(dne => dne.Description)
                      .HasMaxLength(500);

                entity.Property(dne => dne.ReferenceNumber)
                      .HasMaxLength(100);

                // Indexes for performance
                entity.HasIndex(dne => dne.LineNumber);
                entity.HasIndex(dne => dne.CreatedAt);
                entity.HasIndex(dne => new { dne.DebitNoteId, dne.AccountId, dne.EntryType });
            });
            // Unique constraint for SalesQuotation
            modelBuilder.Entity<SalesQuotation>()
                .HasIndex(sq => new { sq.Date, sq.BillNumber, sq.CompanyId, sq.FiscalYearId })
                .IsUnique()
                .HasDatabaseName("IX_SalesQuotation_Date_BillNumber_Company_FiscalYear");

            // Transaction configuration
            modelBuilder.Entity<Transaction>(entity =>
            {
                // Primary Key
                entity.HasKey(t => t.Id);

                // Company relationship
                entity.HasOne(t => t.Company)
                      .WithMany()
                      .HasForeignKey(t => t.CompanyId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Account references
                entity.HasOne(t => t.Account)
                      .WithMany()
                      .HasForeignKey(t => t.AccountId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Bill references - each can be null
                entity.HasOne(t => t.SalesBill)
                      .WithMany()
                      .HasForeignKey(t => t.SalesBillId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.PurchaseBill)
                      .WithMany()
                      .HasForeignKey(t => t.PurchaseBillId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.PurchaseReturn)
                      .WithMany()
                      .HasForeignKey(t => t.PurchaseReturnBillId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.JournalVoucher)
                      .WithMany()
                      .HasForeignKey(t => t.JournalBillId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.DebitNote)
                      .WithMany()
                      .HasForeignKey(t => t.DebitNoteId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.CreditNote)
                      .WithMany()
                      .HasForeignKey(t => t.CreditNoteId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.SalesReturn)
                      .WithMany()
                      .HasForeignKey(t => t.SalesReturnBillId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.Payment)
                      .WithMany()
                      .HasForeignKey(t => t.PaymentAccountId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.Receipt)
                      .WithMany()
                      .HasForeignKey(t => t.ReceiptAccountId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Account references for payment modes
                entity.HasOne(t => t.PaymentAccount)
                      .WithMany()
                      .HasForeignKey(t => t.PaymentAccountId2)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.ReceiptAccount)
                      .WithMany()
                      .HasForeignKey(t => t.ReceiptAccountId2)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.DebitAccount)
                      .WithMany()
                      .HasForeignKey(t => t.DebitAccountId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.CreditAccount)
                      .WithMany()
                      .HasForeignKey(t => t.CreditAccountId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Fiscal Year relationship
                entity.HasOne(t => t.FiscalYear)
                      .WithMany()
                      .HasForeignKey(t => t.FiscalYearId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Navigation property for transaction items
                entity.HasMany(t => t.TransactionItems)
                      .WithOne(ti => ti.Transaction)
                      .HasForeignKey(ti => ti.TransactionId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Enum conversions to string
                entity.Property(t => t.Type)
                      .HasConversion<string>()
                      .HasMaxLength(50);

                entity.Property(t => t.IsType)
                      .HasConversion<string>()
                      .HasMaxLength(50);

                entity.Property(t => t.PaymentMode)
                      .HasConversion<string>()
                      .HasMaxLength(50);

                entity.Property(t => t.InstType)
                      .HasConversion<string>()
                      .HasMaxLength(50);

                entity.Property(t => t.Status)
                      .HasConversion<string>()
                      .HasMaxLength(20);

                // Column configurations
                entity.Property(t => t.BillNumber)
                      .HasMaxLength(100);

                entity.Property(t => t.PartyBillNumber)
                      .HasMaxLength(100);

                entity.Property(t => t.PurchaseSalesType)
                      .HasMaxLength(50);

                entity.Property(t => t.PurchaseSalesReturnType)
                      .HasMaxLength(50);

                entity.Property(t => t.PaymentReceiptType)
                      .HasMaxLength(50);

                entity.Property(t => t.JournalAccountType)
                      .HasMaxLength(2000);

                entity.Property(t => t.JournalAccountDrCrType)
                      .HasMaxLength(50);

                entity.Property(t => t.DrCrNoteAccountType)
                      .HasMaxLength(500);

                entity.Property(t => t.DrCrNoteAccountTypes)
                      .HasMaxLength(2000);

                entity.Property(t => t.BankAcc)
                      .HasMaxLength(100);

                entity.Property(t => t.InstNo)
                      .HasMaxLength(100);

                // Decimal precision configurations
                entity.Property(t => t.TotalDebit)
                      .HasPrecision(18, 2);

                entity.Property(t => t.TotalCredit)
                      .HasPrecision(18, 2);

                entity.Property(t => t.TaxableAmount)
                      .HasPrecision(18, 2);

                entity.Property(t => t.VatPercentage)
                      .HasPrecision(18, 2);

                entity.Property(t => t.VatAmount)
                      .HasPrecision(18, 2);

                // Indexes for better query performance
                entity.HasIndex(t => new { t.CompanyId, t.FiscalYearId, t.Date });
                entity.HasIndex(t => t.AccountId);
                entity.HasIndex(t => t.BillNumber);
                entity.HasIndex(t => t.Type);
                entity.HasIndex(t => t.Status);
                entity.HasIndex(t => t.IsActive);
                entity.HasIndex(t => t.PurchaseBillId);
                entity.HasIndex(t => t.SalesBillId);
            });

            // TransactionItem configuration
            modelBuilder.Entity<TransactionItem>(entity =>
            {
                // Primary Key
                entity.HasKey(ti => ti.Id);

                // Transaction relationship
                entity.HasOne(ti => ti.Transaction)
                      .WithMany(t => t.TransactionItems)
                      .HasForeignKey(ti => ti.TransactionId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Item relationships
                entity.HasOne(ti => ti.Item)
                      .WithMany()
                      .HasForeignKey(ti => ti.ItemId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(ti => ti.Unit)
                      .WithMany()
                      .HasForeignKey(ti => ti.UnitId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Decimal precision configurations
                entity.Property(ti => ti.Price)
                      .HasPrecision(18, 2);

                entity.Property(ti => ti.PuPrice)
                      .HasPrecision(18, 2);

                entity.Property(ti => ti.DiscountPercentagePerItem)
                      .HasPrecision(18, 2);

                entity.Property(ti => ti.DiscountAmountPerItem)
                      .HasPrecision(18, 2);

                entity.Property(ti => ti.NetPuPrice)
                      .HasPrecision(18, 2);

                entity.Property(ti => ti.TaxableAmount)
                      .HasPrecision(18, 2);

                entity.Property(ti => ti.VatPercentage)
                      .HasPrecision(18, 2);

                entity.Property(ti => ti.VatAmount)
                      .HasPrecision(18, 2);

                entity.Property(ti => ti.Debit)
                      .HasPrecision(18, 2);

                entity.Property(ti => ti.Credit)
                      .HasPrecision(18, 2);

                entity.Property(ti => ti.Quantity)
                      .HasPrecision(18, 4);

                entity.Property(ti => ti.Bonus)
                      .HasPrecision(18, 4);

                // Indexes for better query performance
                entity.HasIndex(ti => ti.TransactionId);
                entity.HasIndex(ti => ti.ItemId);
                entity.HasIndex(ti => ti.UnitId);
                entity.HasIndex(ti => new { ti.TransactionId, ti.ItemId });
                entity.HasIndex(ti => ti.CreatedAt);
            });

            // Journal Voucher configuration
            modelBuilder.Entity<JournalVoucher>(entity =>
            {
                entity.HasIndex(jv => new { jv.BillNumber, jv.CompanyId, jv.FiscalYearId })
                      .IsUnique();

                entity.Property(jv => jv.Status)
                      .HasConversion<string>()
                      .HasMaxLength(20);

                // Relationships
                entity.HasOne(jv => jv.User)
                      .WithMany()
                      .HasForeignKey(jv => jv.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(jv => jv.Company)
                      .WithMany()
                      .HasForeignKey(jv => jv.CompanyId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(jv => jv.FiscalYear)
                      .WithMany()
                      .HasForeignKey(jv => jv.FiscalYearId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Journal Entry configuration (unified entries)
            modelBuilder.Entity<JournalEntry>(entity =>
            {
                entity.HasKey(je => je.Id);

                entity.HasIndex(je => new { je.JournalVoucherId, je.EntryType })
                      .HasDatabaseName("IX_JournalEntries_Voucher_Type");

                entity.HasIndex(je => je.AccountId)
                      .HasDatabaseName("IX_JournalEntries_AccountId");

                entity.HasOne(je => je.JournalVoucher)
                      .WithMany(jv => jv.JournalEntries)
                      .HasForeignKey(je => je.JournalVoucherId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(je => je.Account)
                      .WithMany()
                      .HasForeignKey(je => je.AccountId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(je => je.EntryType)
                      .HasMaxLength(10)
                      .IsRequired();

                entity.Property(je => je.Amount)
                      .HasPrecision(18, 2);
            });

            modelBuilder.Entity<User>(entity =>
            {
                // Existing unique index on Email
                entity.HasIndex(e => e.Email).IsUnique();

                // Property configurations
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);

                // Configure refresh token and activity fields
                entity.Property(e => e.RefreshToken)
                    .HasMaxLength(512)
                    .IsRequired(false);

                entity.Property(e => e.RefreshTokenExpiry)
                    .IsRequired(false);

                entity.Property(e => e.LastActivityAt)
                    .IsRequired(false);

                // Configure MenuPermissions JSON with value comparer
                entity.Property(e => e.MenuPermissions)
                    .HasDefaultValueSql("'{}'::jsonb")
                    .HasConversion(
                        v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                        v => JsonSerializer.Deserialize<Dictionary<string, bool>>(v, (JsonSerializerOptions)null) ?? new Dictionary<string, bool>())
                    .Metadata.SetValueComparer(dictionaryStringBoolComparer);

                // Configure self-referencing relationship (GrantedBy)
                entity.HasOne(u => u.GrantedBy)
                    .WithMany()
                    .HasForeignKey(u => u.GrantedById)
                    .OnDelete(DeleteBehavior.Restrict);

                // Configure complex types
                entity.OwnsOne(u => u.Preferences);
                entity.OwnsOne(u => u.AttendanceSettings, attendance =>
                {
                    attendance.OwnsOne(a => a.LastKnownLocation);
                });

                // ADD INDEXES FOR NEW COLUMNS
                entity.HasIndex(e => e.RefreshToken)
                    .HasDatabaseName("IX_Users_RefreshToken");

                entity.HasIndex(e => e.LastActivityAt)
                    .HasDatabaseName("IX_Users_LastActivityAt");

                // Compound index for active users with activity tracking
                entity.HasIndex(e => new { e.IsActive, e.LastActivityAt })
                    .HasDatabaseName("IX_Users_Active_LastActivity");
            });

            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasIndex(e => e.Name).IsUnique();
                entity.Property(e => e.Name).IsRequired().HasMaxLength(50);

                // Default permissions JSON
                entity.Property(e => e.DefaultPermissions)
                    .HasConversion(
                        v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                        v => JsonSerializer.Deserialize<Dictionary<string, bool>>(v, (JsonSerializerOptions)null) ?? new Dictionary<string, bool>())
                    .HasColumnType("jsonb")
                    .Metadata.SetValueComparer(dictionaryStringBoolComparer);
            });

            // Configure UserRole entity (junction table)
            modelBuilder.Entity<UserRole>(entity =>
            {
                // Relationship with User
                entity.HasOne(ur => ur.User)
                    .WithMany(u => u.UserRoles)
                    .HasForeignKey(ur => ur.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Relationship with Role
                entity.HasOne(ur => ur.Role)
                    .WithMany(r => r.UserRoles)
                    .HasForeignKey(ur => ur.RoleId)
                    .OnDelete(DeleteBehavior.Restrict);

                // AssignedBy relationship
                entity.HasOne(ur => ur.AssignedBy)
                    .WithMany()
                    .HasForeignKey(ur => ur.AssignedById)
                    .OnDelete(DeleteBehavior.SetNull);

                // Unique constraint: one primary role per user
                entity.HasIndex(ur => new { ur.UserId, ur.IsPrimary })
                    .HasFilter("\"IsPrimary\" = true")
                    .IsUnique();

                // Custom permissions JSON
                entity.Property(ur => ur.CustomPermissions)
                    .HasConversion(
                        v => v != null ? JsonSerializer.Serialize(v, (JsonSerializerOptions)null) : null,
                        v => v != null ? JsonSerializer.Deserialize<Dictionary<string, bool>>(v, (JsonSerializerOptions)null) : null)
                    .HasColumnType("jsonb")
                    .Metadata.SetValueComparer(dictionaryStringBoolComparer);
            });

            // UserDevice configuration
            modelBuilder.Entity<UserDevice>(entity =>
            {
                entity.HasIndex(e => e.DeviceFingerprint);
                entity.HasIndex(e => new { e.UserId, e.DeviceFingerprint }).IsUnique();
                entity.HasIndex(e => e.Status);

                entity.HasOne(e => e.User)
                    .WithMany(u => u.Devices)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.ApprovedBy)
                    .WithMany()
                    .HasForeignKey(e => e.ApprovedById)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // DeviceAuditLog configuration
            modelBuilder.Entity<DeviceAuditLog>(entity =>
            {
                entity.HasIndex(e => e.DeviceId);
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.CreatedAt);
            });

            // Configure Company entity
            modelBuilder.Entity<Company>(entity =>
                    {
                        entity.HasIndex(e => e.Name).IsUnique();
                        entity.Property(e => e.Name).IsRequired().HasMaxLength(200);

                        // Owner relationship
                        entity.HasOne(c => c.Owner)
                            .WithMany(u => u.OwnedCompanies)
                            .HasForeignKey(c => c.OwnerId)
                            .OnDelete(DeleteBehavior.Restrict);

                        // Many-to-many with Users (AccessibleCompanies)
                        entity.HasMany(c => c.Users)
                            .WithMany(u => u.AccessibleCompanies)
                            .UsingEntity<Dictionary<string, object>>(
                                "CompanyUsers",
                                j => j.HasOne<User>().WithMany().HasForeignKey("UserId"),
                                j => j.HasOne<Company>().WithMany().HasForeignKey("CompanyId"),
                                j =>
                                {
                                    j.HasKey("UserId", "CompanyId");
                                    j.ToTable("CompanyUsers");
                                });

                        // One-to-many with FiscalYears
                        entity.HasMany(c => c.FiscalYears)
                            .WithOne(f => f.Company)
                            .HasForeignKey(f => f.CompanyId)
                            .OnDelete(DeleteBehavior.Cascade);

                        // NotificationEmails JSON array with value comparer
                        entity.Property(e => e.NotificationEmails)
                            .HasDefaultValueSql("'[]'::jsonb")
                            .HasConversion(
                                v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions)null) ?? new List<string>())
                            .Metadata.SetValueComparer(listStringComparer);

                        // Complex type configurations
                        entity.OwnsOne(c => c.AttendanceSettings, attendance =>
                        {
                            attendance.OwnsMany(a => a.OfficeLocations, location =>
                            {
                                location.OwnsOne(l => l.Coordinates);
                            });
                            attendance.OwnsOne(a => a.WorkingHours);
                            attendance.OwnsOne(a => a.AutoClockOut);
                        });
                    });

            // Configure FiscalYear entity
            modelBuilder.Entity<FiscalYear>(entity =>
            {
                entity.HasIndex(e => new { e.Name, e.CompanyId }).IsUnique();
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);

                // Company relationship
                entity.HasOne(f => f.Company)
                    .WithMany(c => c.FiscalYears)
                    .HasForeignKey(f => f.CompanyId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Complex type for BillPrefixes
                entity.OwnsOne(f => f.BillPrefixes, prefixes =>
                {
                    prefixes.Property(p => p.Sales)
                        .HasMaxLength(4)
                        .IsRequired(false);
                    prefixes.Property(p => p.SalesQuotation)
                        .HasMaxLength(4)
                        .IsRequired(false);
                    prefixes.Property(p => p.SalesReturn)
                        .HasMaxLength(4)
                        .IsRequired(false);
                    prefixes.Property(p => p.Purchase)
                        .HasMaxLength(4)
                        .IsRequired(false);
                    prefixes.Property(p => p.PurchaseReturn)
                        .HasMaxLength(4)
                        .IsRequired(false);
                    prefixes.Property(p => p.Payment)
                        .HasMaxLength(4)
                        .IsRequired(false);
                    prefixes.Property(p => p.Receipt)
                        .HasMaxLength(4)
                        .IsRequired(false);
                    prefixes.Property(p => p.StockAdjustment)
                        .HasMaxLength(4)
                        .IsRequired(false);
                    prefixes.Property(p => p.DebitNote)
                        .HasMaxLength(4)
                        .IsRequired(false);
                    prefixes.Property(p => p.CreditNote)
                        .HasMaxLength(4)
                        .IsRequired(false);
                    prefixes.Property(p => p.JournalVoucher)
                        .HasMaxLength(4)
                        .IsRequired(false);
                });

                // Index for active fiscal years
                entity.HasIndex(f => f.IsActive);
            });

            // Configure Settings entity
            modelBuilder.Entity<Settings>(entity =>
            {
                // Change to one-to-many relationship
                entity.HasOne(s => s.Company)
                    .WithMany(c => c.Settings)
                    .HasForeignKey(s => s.CompanyId)
                    .OnDelete(DeleteBehavior.Cascade);

                // User relationship
                entity.HasOne(s => s.User)
                    .WithMany()
                    .HasForeignKey(s => s.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                // FiscalYear relationship
                entity.HasOne(s => s.FiscalYear)
                    .WithMany()
                    .HasForeignKey(s => s.FiscalYearId)
                    .OnDelete(DeleteBehavior.SetNull);

                // ✅ Keep this unique constraint - it's correct
                entity.HasIndex(s => new { s.CompanyId, s.UserId, s.FiscalYearId })
                      .IsUnique();

                // Value JSON column with value comparer
                entity.Property(s => s.Value)
                    .HasColumnType("jsonb")
                    .Metadata.SetValueComparer(stringComparer);
            });

            // AccountGroup configuration
            modelBuilder.Entity<AccountGroup>(entity =>
            {
                entity.HasIndex(e => new { e.Name, e.CompanyId })
                      .IsUnique();

                entity.HasOne(e => e.Company)
                      .WithMany(c => c.AccountGroups)
                      .HasForeignKey(e => e.CompanyId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Account configuration
            modelBuilder.Entity<Account>(entity =>
            {
                // Unique index for name + company + fiscalYear (via junction)
                entity.HasIndex(e => new { e.Name, e.CompanyId })
                      .IsUnique();

                // Generate unique 4-digit number
                // entity.HasIndex(e => e.UniqueNumber)
                //       .IsUnique();

                entity.HasIndex(e => new { e.CompanyId, e.UniqueNumber }).IsUnique();

                // Relationships
                entity.HasOne(e => e.AccountGroup)
                      .WithMany(g => g.Accounts)
                      .HasForeignKey(e => e.AccountGroupsId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.OriginalFiscalYear)
                      .WithMany()
                      .HasForeignKey(e => e.OriginalFiscalYearId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Opening balance relationship
                entity.HasOne(e => e.OpeningBalance)
                      .WithOne(o => o.Account)
                      .HasForeignKey<OpeningBalance>(o => o.AccountId);

                // Initial opening balance relationship
                entity.HasOne(e => e.InitialOpeningBalance)
                      .WithOne(i => i.Account)
                      .HasForeignKey<InitialOpeningBalance>(i => i.AccountId);
            });

            // OpeningBalanceByFiscalYear configuration
            modelBuilder.Entity<OpeningBalanceByFiscalYear>(entity =>
            {
                entity.HasOne(e => e.Account)
                      .WithMany(a => a.OpeningBalanceByFiscalYear)
                      .HasForeignKey(e => e.AccountId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.FiscalYear)
                      .WithMany()
                      .HasForeignKey(e => e.FiscalYearId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ClosingBalanceByFiscalYear configuration
            modelBuilder.Entity<ClosingBalanceByFiscalYear>(entity =>
            {
                entity.HasOne(e => e.Account)
                      .WithMany(a => a.ClosingBalanceByFiscalYear)
                      .HasForeignKey(e => e.AccountId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.FiscalYear)
                      .WithMany()
                      .HasForeignKey(e => e.FiscalYearId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Category
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasIndex(e => new { e.Name, e.CompanyId })
                      .IsUnique();

                // ADD THIS: UniqueNumber is unique per company, not globally
                entity.HasIndex(e => new { e.CompanyId, e.UniqueNumber })
                      .IsUnique()
                      .HasDatabaseName("IX_Category_Company_UniqueNumber");

                entity.HasOne(e => e.Company)
                      .WithMany()
                      .HasForeignKey(e => e.CompanyId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("timezone('utc', now())");
            });

            // ItemCompany
            modelBuilder.Entity<ItemCompany>(entity =>
            {
                entity.HasIndex(e => new { e.Name, e.CompanyId }).IsUnique();

                // ADD THIS
                entity.HasIndex(e => new { e.CompanyId, e.UniqueNumber })
                      .IsUnique()
                      .HasDatabaseName("IX_ItemCompany_Company_UniqueNumber");

                entity.HasOne(e => e.Company)
                      .WithMany()
                      .HasForeignKey(e => e.CompanyId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("timezone('utc', now())");
            });

            // MainUnit
            modelBuilder.Entity<MainUnit>(entity =>
            {
                entity.HasIndex(e => new { e.Name, e.CompanyId }).IsUnique();

                // ADD THIS
                entity.HasIndex(e => new { e.CompanyId, e.UniqueNumber })
                      .IsUnique()
                      .HasDatabaseName("IX_MainUnit_Company_UniqueNumber");

                entity.HasOne(e => e.Company)
                      .WithMany()
                      .HasForeignKey(e => e.CompanyId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("timezone('utc', now())");
            });

            // Unit
            modelBuilder.Entity<Unit>(entity =>
            {
                entity.HasIndex(e => new { e.Name, e.CompanyId }).IsUnique();

                // ADD THIS
                entity.HasIndex(e => new { e.CompanyId, e.UniqueNumber })
                      .IsUnique()
                      .HasDatabaseName("IX_Unit_Company_UniqueNumber");

                entity.HasOne(e => e.Company)
                      .WithMany()
                      .HasForeignKey(e => e.CompanyId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("timezone('utc', now())");
            });

            // Composition
            modelBuilder.Entity<Composition>(entity =>
            {
                entity.HasIndex(e => new { e.Name, e.CompanyId }).IsUnique();

                // ADD THIS
                entity.HasIndex(e => new { e.CompanyId, e.UniqueNumber })
                      .IsUnique()
                      .HasDatabaseName("IX_Composition_Company_UniqueNumber");

                entity.HasOne(e => e.Company)
                      .WithMany()
                      .HasForeignKey(e => e.CompanyId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("timezone('utc', now())");
            });

            // Store configuration
            modelBuilder.Entity<Store>(entity =>
            {
                // Unique index for store name within company
                entity.HasIndex(e => new { e.Name, e.CompanyId })
                      .IsUnique();

                // Relationship with Company
                entity.HasOne(e => e.Company)
                      .WithMany()
                      .HasForeignKey(e => e.CompanyId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Relationship with Racks (one-to-many)
                entity.HasMany(e => e.Racks)
                      .WithOne(r => r.Store)
                      .HasForeignKey(r => r.StoreId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Default values
                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("timezone('utc', now())");

                entity.Property(e => e.IsActive)
                      .HasDefaultValue(true);
            });

            // Rack configuration
            modelBuilder.Entity<Rack>(entity =>
            {
                // Unique index for rack name within company
                entity.HasIndex(e => new { e.Name, e.CompanyId })
                      .IsUnique();

                // Relationship with Store
                entity.HasOne(e => e.Store)
                      .WithMany(s => s.Racks)
                      .HasForeignKey(e => e.StoreId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Relationship with Company
                entity.HasOne(e => e.Company)
                      .WithMany()
                      .HasForeignKey(e => e.CompanyId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Default values
                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("timezone('utc', now())");

                entity.Property(e => e.IsActive)
                      .HasDefaultValue(true);
            });

            // Configure SalesBill
            modelBuilder.Entity<SalesBill>(entity =>
            {
                entity.ToTable("sales_bills");

                // Composite unique index
                entity.HasIndex(e => new { e.BillNumber, e.CompanyId, e.FiscalYearId })
                    .IsUnique()
                    .HasDatabaseName("IX_SalesBill_BillNumber_Company_FiscalYear");

                // Relationships
                entity.HasOne(e => e.Company)
                    .WithMany()
                    .HasForeignKey(e => e.CompanyId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Account)
                    .WithMany()
                    .HasForeignKey(e => e.AccountId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Settings)
                    .WithMany()
                    .HasForeignKey(e => e.SettingsId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.FiscalYear)
                    .WithMany()
                    .HasForeignKey(e => e.FiscalYearId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Default values
                entity.Property(e => e.FirstPrinted).HasDefaultValue(false);
                entity.Property(e => e.PrintCount).HasDefaultValue(0);
                entity.Property(e => e.OriginalCopies).HasDefaultValue(1);
                entity.Property(e => e.VatPercentage).HasDefaultValue(13);
                entity.Property(e => e.IsVatExempt).HasDefaultValue(false);
                entity.Property(e => e.Date).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.TransactionDate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // Configure SalesBillItem
            modelBuilder.Entity<SalesBillItem>(entity =>
            {
                entity.ToTable("sales_bill_items");

                // Relationships
                entity.HasOne(e => e.SalesBill)
                    .WithMany(e => e.Items)
                    .HasForeignKey(e => e.SalesBillId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Item)
                    .WithMany()
                    .HasForeignKey(e => e.ItemId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Unit)
                    .WithMany()
                    .HasForeignKey(e => e.UnitId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Default values
                entity.Property(e => e.Date).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.TransactionDate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            modelBuilder.Entity<Item>(entity =>
            {
                entity.ToTable("items");

                // Composite unique index
                entity.HasIndex(e => new { e.Name, e.CompanyId })
                    .IsUnique()
                    .HasDatabaseName("IX_Item_Name_Company_FiscalYear");

                // Unique constraints
                entity.HasIndex(e => new { e.CompanyId, e.UniqueNumber })
                    .IsUnique()
                    .HasDatabaseName("IX_Item_Company_UniqueNumber");

                entity.HasIndex(e => new { e.CompanyId, e.BarcodeNumber })
                    .IsUnique()
                    .HasDatabaseName("IX_Item_Company_BarcodeNumber");

                // Text search index
                entity.HasIndex(e => e.Name)
                    .HasDatabaseName("IX_Item_Name");

                // Relationships
                entity.HasOne(e => e.Company)
                    .WithMany()
                    .HasForeignKey(e => e.CompanyId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.OriginalFiscalYear)
                    .WithMany()
                    .HasForeignKey(e => e.OriginalFiscalYearId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Category)
                    .WithMany()
                    .HasForeignKey(e => e.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.ItemCompany)
                    .WithMany()
                    .HasForeignKey(e => e.ItemsCompanyId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Unit)
                    .WithMany()
                    .HasForeignKey(e => e.UnitId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.MainUnit)
                    .WithMany()
                    .HasForeignKey(e => e.MainUnitId)
                    .OnDelete(DeleteBehavior.SetNull);

                // Default values
                entity.Property(e => e.WsUnit).HasDefaultValue(0);
                entity.Property(e => e.OpeningStock).HasDefaultValue(0);
                entity.Property(e => e.MinStock).HasDefaultValue(0);
                entity.Property(e => e.MaxStock).HasDefaultValue(100);
                entity.Property(e => e.ReorderLevel).HasDefaultValue(0);
                entity.Property(e => e.MainUnitPuPrice).HasDefaultValue(0);
                entity.Property(e => e.Status).HasDefaultValue("active");
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.Date).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            });

            // Configuration for ItemInitialOpeningStock
            modelBuilder.Entity<ItemInitialOpeningStock>(entity =>
            {
                entity.ToTable("item_initial_opening_stocks");

                // Primary key
                entity.HasKey(e => e.Id);

                // Unique index for one-to-one relationship
                entity.HasIndex(e => e.ItemId)
                    .IsUnique()
                    .HasDatabaseName("IX_ItemInitialOpeningStock_ItemId");

                // Relationships
                entity.HasOne(e => e.Item)
                    .WithOne(i => i.InitialOpeningStock)
                    .HasForeignKey<ItemInitialOpeningStock>(e => e.ItemId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.InitialFiscalYear)
                    .WithMany()
                    .HasForeignKey(e => e.InitialFiscalYearId)
                    .OnDelete(DeleteBehavior.SetNull);

                // Default values
                entity.Property(e => e.OpeningStock).HasDefaultValue(0);
                entity.Property(e => e.OpeningStockValue).HasDefaultValue(0);
                entity.Property(e => e.PurchasePrice).HasDefaultValue(0);
                entity.Property(e => e.SalesPrice).HasDefaultValue(0);
                entity.Property(e => e.Date).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // Configuration for ItemOpeningStockByFiscalYear
            modelBuilder.Entity<ItemOpeningStockByFiscalYear>(entity =>
            {
                entity.ToTable("item_opening_stock_by_fiscal_year");

                // Primary key
                entity.HasKey(e => e.Id);

                // Composite unique index - each item can have only one opening stock per fiscal year
                entity.HasIndex(e => new { e.ItemId, e.FiscalYearId })
                    .IsUnique()
                    .HasDatabaseName("IX_ItemOpeningStockByFiscalYear_ItemId_FiscalYearId");

                // Relationships
                entity.HasOne(e => e.Item)
                    .WithMany(i => i.OpeningStocksByFiscalYear)
                    .HasForeignKey(e => e.ItemId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.FiscalYear)
                    .WithMany()
                    .HasForeignKey(e => e.FiscalYearId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Default values
                entity.Property(e => e.OpeningStock).HasDefaultValue(0);
                entity.Property(e => e.OpeningStockValue).HasDefaultValue(0);
                entity.Property(e => e.PurchasePrice).HasDefaultValue(0);
                entity.Property(e => e.SalesPrice).HasDefaultValue(0);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // Configuration for ItemClosingStockByFiscalYear
            modelBuilder.Entity<ItemClosingStockByFiscalYear>(entity =>
            {
                entity.ToTable("item_closing_stock_by_fiscal_year");

                // Primary key
                entity.HasKey(e => e.Id);

                // Composite unique index - each item can have only one closing stock per fiscal year
                entity.HasIndex(e => new { e.ItemId, e.FiscalYearId })
                    .IsUnique()
                    .HasDatabaseName("IX_ItemClosingStockByFiscalYear_ItemId_FiscalYearId");

                // Relationships
                entity.HasOne(e => e.Item)
                    .WithMany(i => i.ClosingStocksByFiscalYear)
                    .HasForeignKey(e => e.ItemId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.FiscalYear)
                    .WithMany()
                    .HasForeignKey(e => e.FiscalYearId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Default values
                entity.Property(e => e.ClosingStock).HasDefaultValue(0);
                entity.Property(e => e.ClosingStockValue).HasDefaultValue(0);
                entity.Property(e => e.PurchasePrice).HasDefaultValue(0);
                entity.Property(e => e.SalesPrice).HasDefaultValue(0);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // Configuration for StockEntry
            modelBuilder.Entity<StockEntry>(entity =>
            {
                entity.ToTable("stock_entries");

                // Primary key
                entity.HasKey(e => e.Id);

                // Relationships
                entity.HasOne(e => e.Item)
                    .WithMany(i => i.StockEntries)
                    .HasForeignKey(e => e.ItemId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.FiscalYear)
                    .WithMany()
                    .HasForeignKey(e => e.FiscalYearId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.PurchaseBill)
                    .WithMany()
                    .HasForeignKey(e => e.PurchaseBillId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Store)
                    .WithMany()
                    .HasForeignKey(e => e.StoreId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Rack)
                    .WithMany()
                    .HasForeignKey(e => e.RackId)
                    .OnDelete(DeleteBehavior.SetNull);

                // Indexes
                entity.HasIndex(e => e.ItemId).HasDatabaseName("IX_StockEntry_ItemId");
                entity.HasIndex(e => e.BatchNumber).HasDatabaseName("IX_StockEntry_BatchNumber");
                entity.HasIndex(e => e.ExpiryDate).HasDatabaseName("IX_StockEntry_ExpiryDate");
                entity.HasIndex(e => new { e.ItemId, e.ExpiryDate }).HasDatabaseName("IX_StockEntry_ItemId_ExpiryDate");

                // Default values
                entity.Property(e => e.BatchNumber).HasDefaultValue("XXX");
                entity.Property(e => e.Price).HasDefaultValue(0);
                entity.Property(e => e.NetPrice).HasDefaultValue(0);
                entity.Property(e => e.PuPrice).HasDefaultValue(0);
                entity.Property(e => e.ItemCcAmount).HasDefaultValue(0);
                entity.Property(e => e.DiscountPercentagePerItem).HasDefaultValue(0);
                entity.Property(e => e.DiscountAmountPerItem).HasDefaultValue(0);
                entity.Property(e => e.MainUnitPuPrice).HasDefaultValue(0);
                entity.Property(e => e.Mrp).HasDefaultValue(0);
                entity.Property(e => e.MarginPercentage).HasDefaultValue(0);
                entity.Property(e => e.ExpiryStatus).HasDefaultValue("safe");
                entity.Property(e => e.DaysUntilExpiry).HasDefaultValue(730);
                entity.Property(e => e.Date).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });


            // Add indexes for performance
            modelBuilder.Entity<Item>()
                .HasIndex(i => new { i.CompanyId, i.Name })
                .HasDatabaseName("IX_Item_Company_Name");

            modelBuilder.Entity<Item>()
                .HasIndex(i => new { i.CompanyId, i.UniqueNumber })
                .HasDatabaseName("IX_Item_Company_UniqueNumber");

            modelBuilder.Entity<Item>()
                .HasIndex(i => new { i.CompanyId, i.Hscode })
                .HasDatabaseName("IX_Item_Company_Hscode");

            modelBuilder.Entity<Item>()
                .HasIndex(i => new { i.CompanyId, i.VatStatus })
                .HasDatabaseName("IX_Item_Company_VatStatus");

            modelBuilder.Entity<Item>()
                .HasIndex(i => new { i.CompanyId, i.CategoryId })
                .HasDatabaseName("IX_Item_Company_Category");

            modelBuilder.Entity<StockEntry>()
                .HasIndex(se => se.ExpiryDate)
                .HasDatabaseName("IX_StockEntry_ExpiryDate");

            modelBuilder.Entity<StockEntry>()
                .HasIndex(se => new { se.ItemId, se.ExpiryDate })
                .HasDatabaseName("IX_StockEntry_Item_ExpiryDate");

            // Configure decimal precision for PostgreSQL
            //modelBuilder.HasPostgresExtension("postgis"); // Remove if not needed

            // Configure PurchaseBill
            modelBuilder.Entity<PurchaseBill>(entity =>
            {
                entity.ToTable("purchase_bills");

                // Composite unique index
                entity.HasIndex(e => new { e.BillNumber, e.CompanyId, e.FiscalYearId })
                    .IsUnique()
                    .HasDatabaseName("IX_PurchaseBill_BillNumber_Company_FiscalYear");

                // Relationships
                entity.HasOne(e => e.Company)
                    .WithMany()
                    .HasForeignKey(e => e.CompanyId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Account)
                    .WithMany()
                    .HasForeignKey(e => e.AccountId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.VatAccount)
                    .WithMany()
                    .HasForeignKey(e => e.VatAccountId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.PurchaseAccount)
                    .WithMany()
                    .HasForeignKey(e => e.PurchaseAccountId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.RoundOffAccount)
                    .WithMany()
                    .HasForeignKey(e => e.RoundOffAccountId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Unit)
                    .WithMany()
                    .HasForeignKey(e => e.UnitId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Settings)
                    .WithMany()
                    .HasForeignKey(e => e.SettingsId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.FiscalYear)
                    .WithMany()
                    .HasForeignKey(e => e.FiscalYearId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Default values
                entity.Property(e => e.FirstPrinted).HasDefaultValue(false);
                entity.Property(e => e.PrintCount).HasDefaultValue(0);
                entity.Property(e => e.OriginalCopies).HasDefaultValue(1);
                entity.Property(e => e.VatPercentage).HasDefaultValue(13);
                entity.Property(e => e.IsVatExempt).HasDefaultValue(false);
                entity.Property(e => e.Date).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.TransactionDate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // Configure PurchaseBillItem
            modelBuilder.Entity<PurchaseBillItem>(entity =>
            {
                entity.ToTable("purchase_bill_items");

                // Relationships
                entity.HasOne(e => e.PurchaseBill)
                    .WithMany(e => e.Items)
                    .HasForeignKey(e => e.PurchaseBillId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Item)
                    .WithMany()
                    .HasForeignKey(e => e.ItemId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Unit)
                    .WithMany()
                    .HasForeignKey(e => e.UnitId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Check constraint for vat_status
                entity.HasCheckConstraint("CK_PurchaseBillItem_VatStatus",
                    "vat_status IN ('13', 'vatExempt')");

                // Default values
                entity.Property(e => e.DiscountPercentagePerItem).HasDefaultValue(0);
                entity.Property(e => e.DiscountAmountPerItem).HasDefaultValue(0);
                entity.Property(e => e.CcPercentage).HasDefaultValue(0);
                entity.Property(e => e.ItemCcAmount).HasDefaultValue(0);
                entity.Property(e => e.Mrp).HasDefaultValue(0);
                entity.Property(e => e.MarginPercentage).HasDefaultValue(0);
                entity.Property(e => e.Date).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.TransactionDate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // Add indexes for performance
            modelBuilder.Entity<PurchaseBill>()
                .HasIndex(pb => pb.CompanyId)
                .HasDatabaseName("IX_PurchaseBill_Company");

            modelBuilder.Entity<PurchaseBill>()
                .HasIndex(pb => pb.UserId)
                .HasDatabaseName("IX_PurchaseBill_User");

            modelBuilder.Entity<PurchaseBill>()
                .HasIndex(pb => pb.FiscalYearId)
                .HasDatabaseName("IX_PurchaseBill_FiscalYear");

            modelBuilder.Entity<PurchaseBill>()
                .HasIndex(pb => pb.Date)
                .HasDatabaseName("IX_PurchaseBill_Date");

            modelBuilder.Entity<PurchaseBillItem>()
                .HasIndex(pbi => pbi.PurchaseBillId)
                .HasDatabaseName("IX_PurchaseBillItem_PurchaseBill");

            modelBuilder.Entity<PurchaseBillItem>()
                .HasIndex(pbi => pbi.ItemId)
                .HasDatabaseName("IX_PurchaseBillItem_Item");

            // Configure Composition
            // Configure ItemComposition entity
            modelBuilder.Entity<ItemComposition>(entity =>
            {
                // Composite key
                entity.HasKey(e => new { e.ItemId, e.CompositionId });

                // Configure properties
                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                // Configure relationships
                entity.HasOne(e => e.Item)
                      .WithMany(i => i.ItemCompositions)
                      .HasForeignKey(e => e.ItemId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Composition)
                      .WithMany(c => c.ItemCompositions)
                      .HasForeignKey(e => e.CompositionId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Indexes
                entity.HasIndex(e => e.ItemId)
                      .HasDatabaseName("IX_ItemCompositions_Item");

                entity.HasIndex(e => e.CompositionId)
                      .HasDatabaseName("IX_ItemCompositions_Composition");

                entity.HasIndex(e => e.CreatedAt)
                      .HasDatabaseName("IX_ItemCompositions_CreatedAt");
            });

            // Add indexes for performance
            modelBuilder.Entity<Composition>()
                .HasIndex(c => c.CompanyId)
                .HasDatabaseName("IX_Composition_Company");


            // Configure SalesReturn
            modelBuilder.Entity<SalesReturn>(entity =>
            {
                entity.ToTable("sales_returns");

                // Composite unique index
                entity.HasIndex(e => new { e.BillNumber, e.CompanyId, e.FiscalYearId })
                    .IsUnique()
                    .HasDatabaseName("IX_SalesReturn_BillNumber_Company_FiscalYear");

                // Relationships
                entity.HasOne(e => e.Company)
                    .WithMany()
                    .HasForeignKey(e => e.CompanyId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.OriginalSalesBill)
                    .WithMany()
                    .HasForeignKey(e => e.OriginalSalesBillId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Account)
                    .WithMany()
                    .HasForeignKey(e => e.AccountId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Unit)
                    .WithMany()
                    .HasForeignKey(e => e.UnitId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Settings)
                    .WithMany()
                    .HasForeignKey(e => e.SettingsId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.FiscalYear)
                    .WithMany()
                    .HasForeignKey(e => e.FiscalYearId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Default values
                entity.Property(e => e.FirstPrinted).HasDefaultValue(false);
                entity.Property(e => e.PrintCount).HasDefaultValue(0);
                entity.Property(e => e.OriginalCopies).HasDefaultValue(1);
                entity.Property(e => e.VatPercentage).HasDefaultValue(13);
                entity.Property(e => e.IsVatExempt).HasDefaultValue(false);
                entity.Property(e => e.Date).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.TransactionDate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // Configure SalesReturnItem
            modelBuilder.Entity<SalesReturnItem>(entity =>
            {
                entity.ToTable("sales_return_items");

                // Relationships
                entity.HasOne(e => e.SalesReturn)
                    .WithMany(e => e.Items)
                    .HasForeignKey(e => e.SalesReturnId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Item)
                    .WithMany()
                    .HasForeignKey(e => e.ItemId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Unit)
                    .WithMany()
                    .HasForeignKey(e => e.UnitId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Check constraint for vat_status
                entity.HasCheckConstraint("CK_SalesReturnItem_VatStatus",
                    "vat_status IN ('13', 'vatExempt')");

                // Default values
                entity.Property(e => e.DiscountPercentagePerItem).HasDefaultValue(0);
                entity.Property(e => e.DiscountAmountPerItem).HasDefaultValue(0);
                entity.Property(e => e.NetPuPrice).HasDefaultValue(0);
                entity.Property(e => e.Date).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.TransactionDate).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // Add indexes for performance
            modelBuilder.Entity<SalesReturn>()
                .HasIndex(sr => sr.CompanyId)
                .HasDatabaseName("IX_SalesReturn_Company");

            modelBuilder.Entity<SalesReturn>()
                .HasIndex(sr => sr.UserId)
                .HasDatabaseName("IX_SalesReturn_User");

            modelBuilder.Entity<SalesReturn>()
                .HasIndex(sr => sr.FiscalYearId)
                .HasDatabaseName("IX_SalesReturn_FiscalYear");

            modelBuilder.Entity<SalesReturn>()
                .HasIndex(sr => sr.Date)
                .HasDatabaseName("IX_SalesReturn_Date");

            modelBuilder.Entity<SalesReturn>()
                .HasIndex(sr => sr.OriginalSalesBillId)
                .HasDatabaseName("IX_SalesReturn_OriginalSalesBill");

            modelBuilder.Entity<SalesReturnItem>()
                .HasIndex(sri => sri.SalesReturnId)
                .HasDatabaseName("IX_SalesReturnItem_SalesReturn");

            modelBuilder.Entity<SalesReturnItem>()
                .HasIndex(sri => sri.ItemId)
                .HasDatabaseName("IX_SalesReturnItem_Item");

            modelBuilder.Entity<SalesReturnItem>()
                .HasIndex(sri => sri.BatchNumber)
                .HasDatabaseName("IX_SalesReturnItem_BatchNumber");

            // Configure PurchaseReturn
            modelBuilder.Entity<PurchaseReturn>(entity =>
            {
                entity.ToTable("purchase_returns");

                // Composite unique index
                entity.HasIndex(e => new { e.BillNumber, e.CompanyId, e.FiscalYearId })
                    .IsUnique()
                    .HasDatabaseName("IX_PurchaseReturn_BillNumber_Company_FiscalYear");

                // Relationships
                entity.HasOne(e => e.Company)
                    .WithMany()
                    .HasForeignKey(e => e.CompanyId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Account)
                    .WithMany()
                    .HasForeignKey(e => e.AccountId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Settings)
                    .WithMany()
                    .HasForeignKey(e => e.SettingsId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.FiscalYear)
                    .WithMany()
                    .HasForeignKey(e => e.FiscalYearId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Default values
                entity.Property(e => e.FirstPrinted).HasDefaultValue(false);
                entity.Property(e => e.PrintCount).HasDefaultValue(0);
                entity.Property(e => e.OriginalCopies).HasDefaultValue(1);
                entity.Property(e => e.VatPercentage).HasDefaultValue(13);
                entity.Property(e => e.IsVatExempt).HasDefaultValue(false);
                entity.Property(e => e.Date).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.TransactionDate).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // StockAdjustment configurations
            modelBuilder.Entity<StockAdjustment>(entity =>
            {
                entity.HasIndex(sa => new { sa.BillNumber, sa.CompanyId, sa.FiscalYearId })
                      .IsUnique()
                      .HasDatabaseName("IX_stock_adjustments_billnumber_company_fiscalyear");

                entity.Property(sa => sa.AdjustmentType)
                      .HasMaxLength(10)
                      .IsRequired();

                entity.Property(sa => sa.Status)
                      .HasMaxLength(20)
                      .HasDefaultValue("active");

                entity.Property(sa => sa.IsActive)
                      .HasDefaultValue(true);

                entity.Property(sa => sa.VatPercentage)
                      .HasDefaultValue(13);

                entity.HasOne(sa => sa.Company)
                      .WithMany()
                      .HasForeignKey(sa => sa.CompanyId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(sa => sa.User)
                      .WithMany()
                      .HasForeignKey(sa => sa.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(sa => sa.FiscalYear)
                      .WithMany()
                      .HasForeignKey(sa => sa.FiscalYearId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(sa => sa.Items)
                      .WithOne(sai => sai.StockAdjustment)
                      .HasForeignKey(sai => sai.StockAdjustmentId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // StockAdjustmentItem configurations
            modelBuilder.Entity<StockAdjustmentItem>(entity =>
            {
                entity.Property(sai => sai.VatStatus)
                      .HasMaxLength(20)
                      .IsRequired();

                // Configure array property for PostgreSQL
                entity.Property(sai => sai.Reason)
                      .HasColumnType("text[]");

                entity.HasOne(sai => sai.Item)
                      .WithMany()
                      .HasForeignKey(sai => sai.ItemId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(sai => sai.Unit)
                      .WithMany()
                      .HasForeignKey(sai => sai.UnitId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure PurchaseReturnItem
            modelBuilder.Entity<PurchaseReturnItem>(entity =>
            {
                entity.ToTable("purchase_return_items");

                // Relationships
                entity.HasOne(e => e.PurchaseReturn)
                    .WithMany(e => e.Items)
                    .HasForeignKey(e => e.PurchaseReturnId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Item)
                    .WithMany()
                    .HasForeignKey(e => e.ItemId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Unit)
                    .WithMany()
                    .HasForeignKey(e => e.UnitId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.PurchaseBill)
                    .WithMany()
                    .HasForeignKey(e => e.PurchaseBillId)
                    .OnDelete(DeleteBehavior.SetNull);

                // Check constraint for vat_status
                entity.HasCheckConstraint("CK_PurchaseReturnItem_VatStatus",
                    "vat_status IN ('13', 'vatExempt')");

                // Default values
                entity.Property(e => e.Mrp).HasDefaultValue(0);
                entity.Property(e => e.MarginPercentage).HasDefaultValue(0);
                entity.Property(e => e.Date).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.TransactionDate).HasDefaultValueSql("CURRENT_TIMESTAMP");

            });


            // Add indexes for performance
            modelBuilder.Entity<PurchaseReturn>()
                .HasIndex(pr => pr.CompanyId)
                .HasDatabaseName("IX_PurchaseReturn_Company");

            modelBuilder.Entity<PurchaseReturn>()
                .HasIndex(pr => pr.UserId)
                .HasDatabaseName("IX_PurchaseReturn_User");

            modelBuilder.Entity<PurchaseReturn>()
                .HasIndex(pr => pr.FiscalYearId)
                .HasDatabaseName("IX_PurchaseReturn_FiscalYear");

            modelBuilder.Entity<PurchaseReturn>()
                .HasIndex(pr => pr.Date)
                .HasDatabaseName("IX_PurchaseReturn_Date");

            modelBuilder.Entity<PurchaseReturnItem>()
                .HasIndex(pri => pri.PurchaseReturnId)
                .HasDatabaseName("IX_PurchaseReturnItem_PurchaseReturn");

            modelBuilder.Entity<PurchaseReturnItem>()
                .HasIndex(pri => pri.ItemId)
                .HasDatabaseName("IX_PurchaseReturnItem_Item");

            modelBuilder.Entity<PurchaseReturnItem>()
                .HasIndex(pri => pri.BatchNumber)
                .HasDatabaseName("IX_PurchaseReturnItem_BatchNumber");

            modelBuilder.Entity<PurchaseReturnItem>()
                .HasIndex(pri => pri.PurchaseBillId)
                .HasDatabaseName("IX_PurchaseReturnItem_PurchaseBill");


            // Configure BackupHistory table
            modelBuilder.Entity<BackupHistory>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.UserId).IsRequired().HasMaxLength(255);
                entity.Property(e => e.GoogleDriveFileId).HasMaxLength(500);
                entity.Property(e => e.FileName).HasMaxLength(500);
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.BackupDate);

                entity.HasOne(e => e.Company)
                      .WithMany()
                      .HasForeignKey(e => e.CompanyId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // AuditLog configuration
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.CompanyId);
                entity.HasIndex(e => e.Action);
                entity.HasIndex(e => e.EntityType);
                entity.HasIndex(e => e.EntityId);
                entity.HasIndex(e => e.CreatedAt);
                entity.HasIndex(e => e.BillNumber);
                entity.HasIndex(e => new { e.CreatedAt, e.CompanyId });
                entity.HasIndex(e => new { e.UserId, e.CreatedAt });
            });

            // Configure CashCounterSession
            modelBuilder.Entity<CashCounterSession>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.OpeningBalance).HasPrecision(18, 2);
                entity.Property(e => e.ClosingBalance).HasPrecision(18, 2);
                entity.Property(e => e.ExpectedClosingBalance).HasPrecision(18, 2);
                entity.Property(e => e.TotalSales).HasPrecision(18, 2);
                entity.Property(e => e.TotalReturns).HasPrecision(18, 2);
                entity.Property(e => e.TotalPayments).HasPrecision(18, 2);
                entity.Property(e => e.TotalReceipts).HasPrecision(18, 2);
                entity.Property(e => e.CashDifference).HasPrecision(18, 2);

                entity.HasOne(e => e.Company)
                    .WithMany()
                    .HasForeignKey(e => e.CompanyId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.FiscalYear)
                    .WithMany()
                    .HasForeignKey(e => e.FiscalYearId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure CashCounterTransaction
            modelBuilder.Entity<CashCounterTransaction>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Amount).HasPrecision(18, 2);

                entity.HasOne(e => e.Session)
                    .WithMany(s => s.Transactions)
                    .HasForeignKey(e => e.SessionId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure CashCounterDenomination
            modelBuilder.Entity<CashCounterDenomination>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TotalValue).HasPrecision(18, 2);

                entity.HasOne(e => e.Session)
                    .WithMany(s => s.Denominations)
                    .HasForeignKey(e => e.SessionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure CashCounterSalesBill
            modelBuilder.Entity<CashCounterSalesBill>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.ToTable("cash_counter_sales_bills");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.SessionId).HasColumnName("session_id");
                entity.Property(e => e.SalesBillId).HasColumnName("sales_bill_id");
                entity.Property(e => e.Amount).HasColumnName("amount").HasPrecision(18, 2);
                entity.Property(e => e.PaymentMode).HasColumnName("payment_mode").HasMaxLength(20);
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");

                // ONLY ONE relationship - remove any duplicate
                entity.HasOne(e => e.Session)
                    .WithMany(s => s.SalesBills)
                    .HasForeignKey(e => e.SessionId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Indexes
                entity.HasIndex(e => e.SessionId).HasDatabaseName("IX_CashCounterSalesBill_SessionId");
                entity.HasIndex(e => e.SalesBillId).HasDatabaseName("IX_CashCounterSalesBill_SalesBillId");
                entity.HasIndex(e => new { e.SessionId, e.SalesBillId })
                    .IsUnique()
                    .HasDatabaseName("IX_CashCounterSalesBill_Session_SalesBill");
            });

            // Configure CashCounterSalesReturn
            modelBuilder.Entity<CashCounterSalesReturn>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.ToTable("cash_counter_sales_returns");

                entity.Property(e => e.Id).HasColumnName("id");
                entity.Property(e => e.SessionId).HasColumnName("session_id");
                entity.Property(e => e.SalesReturnId).HasColumnName("sales_return_id");
                entity.Property(e => e.Amount).HasColumnName("amount").HasPrecision(18, 2);
                entity.Property(e => e.PaymentMode).HasColumnName("payment_mode").HasMaxLength(20);
                entity.Property(e => e.CreatedAt).HasColumnName("created_at");

                // ONLY ONE relationship - remove any duplicate
                entity.HasOne(e => e.Session)
                    .WithMany(s => s.SalesReturns)
                    .HasForeignKey(e => e.SessionId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => e.SessionId).HasDatabaseName("IX_CashCounterSalesReturn_SessionId");
                entity.HasIndex(e => e.SalesReturnId).HasDatabaseName("IX_CashCounterSalesReturn_SalesReturnId");
                entity.HasIndex(e => new { e.SessionId, e.SalesReturnId })
                    .IsUnique()
                    .HasDatabaseName("IX_CashCounterSalesReturn_Session_SalesReturn");
            });


            // Configure CashCounterPayment
            modelBuilder.Entity<CashCounterPayment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Amount).HasPrecision(18, 2);
                entity.Property(e => e.PaymentMode).HasMaxLength(20);

                entity.HasOne(e => e.Session)
                    .WithMany(s => s.Payments)  // Navigation property
                    .HasForeignKey(e => e.SessionId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Indexes for performance
                entity.HasIndex(e => e.SessionId)
                    .HasDatabaseName("IX_CashCounterPayment_SessionId");

                entity.HasIndex(e => e.PaymentId)
                    .HasDatabaseName("IX_CashCounterPayment_PaymentId");

                // Unique constraint to prevent duplicate payments in the same session
                entity.HasIndex(e => new { e.SessionId, e.PaymentId })
                    .IsUnique()
                    .HasDatabaseName("IX_CashCounterPayment_Session_Payment");
            });

            // Configure CashCounterReceipt
            modelBuilder.Entity<CashCounterReceipt>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Amount).HasPrecision(18, 2);
                entity.Property(e => e.ReceiptMode).HasMaxLength(20);

                entity.HasOne(e => e.Session)
                    .WithMany(s => s.Receipts)  // Navigation property
                    .HasForeignKey(e => e.SessionId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Indexes for performance
                entity.HasIndex(e => e.SessionId)
                    .HasDatabaseName("IX_CashCounterReceipt_SessionId");

                entity.HasIndex(e => e.ReceiptId)
                    .HasDatabaseName("IX_CashCounterReceipt_ReceiptId");

                // Unique constraint to prevent duplicate receipts in the same session
                entity.HasIndex(e => new { e.SessionId, e.ReceiptId })
                    .IsUnique()
                    .HasDatabaseName("IX_CashCounterReceipt_Session_Receipt");
            });

            // Configure CashCounterJournalVoucher - NEW
            modelBuilder.Entity<CashCounterJournalVoucher>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Amount).HasPrecision(18, 2);
                entity.Property(e => e.EntryType).HasMaxLength(10);
                entity.Property(e => e.AccountName).HasMaxLength(255);

                entity.HasOne(e => e.Session)
                    .WithMany(s => s.JournalVouchers)
                    .HasForeignKey(e => e.SessionId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Indexes for performance
                entity.HasIndex(e => e.SessionId)
                    .HasDatabaseName("IX_CashCounterJournalVoucher_SessionId");

                entity.HasIndex(e => e.JournalVoucherId)
                    .HasDatabaseName("IX_CashCounterJournalVoucher_JournalVoucherId");

                // Unique constraint to prevent duplicate journal vouchers in the same session
                entity.HasIndex(e => new { e.SessionId, e.JournalVoucherId })
                    .IsUnique()
                    .HasDatabaseName("IX_CashCounterJournalVoucher_Session_JournalVoucher");
            });

            // Configure CashCounterDebitNote - NEW
            modelBuilder.Entity<CashCounterDebitNote>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Amount).HasPrecision(18, 2);
                entity.Property(e => e.EntryType).HasMaxLength(10);
                entity.Property(e => e.AccountName).HasMaxLength(255);

                entity.HasOne(e => e.Session)
                    .WithMany(s => s.DebitNotes)
                    .HasForeignKey(e => e.SessionId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Indexes for performance
                entity.HasIndex(e => e.SessionId)
                    .HasDatabaseName("IX_CashCounterDebitNote_SessionId");

                entity.HasIndex(e => e.DebitNoteId)
                    .HasDatabaseName("IX_CashCounterDebitNote_DebitNoteId");

                // Unique constraint to prevent duplicate debit notes in the same session
                entity.HasIndex(e => new { e.SessionId, e.DebitNoteId })
                    .IsUnique()
                    .HasDatabaseName("IX_CashCounterDebitNote_Session_DebitNote");
            });

            // Configure CashCounterCreditNote - NEW
            modelBuilder.Entity<CashCounterCreditNote>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Amount).HasPrecision(18, 2);
                entity.Property(e => e.EntryType).HasMaxLength(10);
                entity.Property(e => e.AccountName).HasMaxLength(255);

                entity.HasOne(e => e.Session)
                    .WithMany(s => s.CreditNotes)
                    .HasForeignKey(e => e.SessionId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Indexes for performance
                entity.HasIndex(e => e.SessionId)
                    .HasDatabaseName("IX_CashCounterCreditNote_SessionId");

                entity.HasIndex(e => e.CreditNoteId)
                    .HasDatabaseName("IX_CashCounterCreditNote_CreditNoteId");

                // Unique constraint to prevent duplicate credit notes in the same session
                entity.HasIndex(e => new { e.SessionId, e.CreditNoteId })
                    .IsUnique()
                    .HasDatabaseName("IX_CashCounterCreditNote_Session_CreditNote");
            });

            // Configure CashCounterPurchaseBill - NEW
            modelBuilder.Entity<CashCounterPurchaseBill>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Amount).HasPrecision(18, 2);
                entity.Property(e => e.PaymentMode).HasMaxLength(20);

                entity.HasOne(e => e.Session)
                    .WithMany(s => s.PurchaseBills)
                    .HasForeignKey(e => e.SessionId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Indexes for performance
                entity.HasIndex(e => e.SessionId)
                    .HasDatabaseName("IX_CashCounterPurchaseBill_SessionId");

                entity.HasIndex(e => e.PurchaseBillId)
                    .HasDatabaseName("IX_CashCounterPurchaseBill_PurchaseBillId");

                // Unique constraint to prevent duplicate purchase bills in the same session
                entity.HasIndex(e => new { e.SessionId, e.PurchaseBillId })
                    .IsUnique()
                    .HasDatabaseName("IX_CashCounterPurchaseBill_Session_PurchaseBill");
            });

            // Configure CashCounterPurchaseReturn - NEW
            modelBuilder.Entity<CashCounterPurchaseReturn>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Amount).HasPrecision(18, 2);
                entity.Property(e => e.PaymentMode).HasMaxLength(20);

                entity.HasOne(e => e.Session)
                    .WithMany(s => s.PurchaseReturns)
                    .HasForeignKey(e => e.SessionId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Indexes for performance
                entity.HasIndex(e => e.SessionId)
                    .HasDatabaseName("IX_CashCounterPurchaseReturn_SessionId");

                entity.HasIndex(e => e.PurchaseReturnId)
                    .HasDatabaseName("IX_CashCounterPurchaseReturn_PurchaseReturnId");

                // Unique constraint to prevent duplicate purchase returns in the same session
                entity.HasIndex(e => new { e.SessionId, e.PurchaseReturnId })
                    .IsUnique()
                    .HasDatabaseName("IX_CashCounterPurchaseReturn_Session_PurchaseReturn");
            });

            modelBuilder.Entity<AccountShareToken>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasIndex(e => e.Token)
                .IsUnique()
                .HasDatabaseName("IX_AccountShareToken_Token");

                entity.HasIndex(e => e.AccountId)
                .HasDatabaseName("IX_AccountShareToken_AccountId");

                entity.HasIndex(e => new { e.AccountId, e.IsActive })
                .HasDatabaseName("IX_AccountShareToken_Account_Active");

                entity.HasOne(e => e.Account)
                .WithMany()
                .HasForeignKey(e => e.AccountId)
                .OnDelete(DeleteBehavior.Cascade);

                entity.Property(e => e.Token)
                .IsRequired()
                .HasMaxLength(100);

                entity.Property(e => e.CreatedBy)
                .HasMaxLength(100);
            });

            modelBuilder.Entity<ImportCostComponent>(e =>
            {
                e.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique();
                e.HasOne(x => x.DefaultAccount)
                 .WithMany()
                 .HasForeignKey(x => x.DefaultAccountId)
                 .OnDelete(DeleteBehavior.SetNull);
                e.HasOne(x => x.PayableAccount)
                 .WithMany()
                 .HasForeignKey(x => x.PayableAccountId)
                 .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<PurchaseBillImportComponent>(e =>
            {
                e.HasOne(x => x.PurchaseBill)
                 .WithMany(p => p.ImportComponents)
                 .HasForeignKey(x => x.PurchaseBillId)
                 .OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Component)
                 .WithMany()
                 .HasForeignKey(x => x.ComponentId)
                 .OnDelete(DeleteBehavior.Restrict);
                e.HasIndex(x => new { x.PurchaseBillId, x.ComponentId }).IsUnique();
            });

            modelBuilder.Entity<PurchaseBillItemImportComponent>(e =>
            {
                e.HasOne(x => x.PurchaseBillItem)
                 .WithMany(i => i.ImportComponents)
                 .HasForeignKey(x => x.PurchaseBillItemId)
                 .OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Component)
                 .WithMany()
                 .HasForeignKey(x => x.ComponentId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ============ HMS: Patient ============
            modelBuilder.HasPostgresExtension("pg_trgm");   // for trigram indexes; remove if not on Postgres

            // modelBuilder.Entity<Patient>(e =>
            // {
            //     e.ToTable("patients");
            //     e.HasIndex(p => new { p.CompanyId, p.Uhid }).IsUnique()
            //      .HasDatabaseName("IX_Patient_Company_Uhid");
            //     e.HasIndex(p => new { p.CompanyId, p.LastName, p.FirstName })
            //      .HasDatabaseName("IX_Patient_Company_Name");
            //     e.HasIndex(p => p.PrimaryPhone).HasDatabaseName("IX_Patient_PrimaryPhone");
            //     e.HasIndex(p => p.PrimaryEmail).HasDatabaseName("IX_Patient_PrimaryEmail");

            //     e.Property(p => p.Uhid).HasMaxLength(40).IsRequired();
            //     e.Property(p => p.FirstName).HasMaxLength(150).IsRequired();
            //     e.Property(p => p.LastName).HasMaxLength(150).IsRequired();
            //     e.Property(p => p.Gender).HasConversion<string>().HasMaxLength(20);
            //     e.Property(p => p.MaritalStatus).HasConversion<string>().HasMaxLength(20);
            //     e.Property(p => p.BloodGroup).HasConversion<string>().HasMaxLength(20);
            //     e.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);

            //     e.HasOne(p => p.Company).WithMany()
            //      .HasForeignKey(p => p.CompanyId).OnDelete(DeleteBehavior.Restrict);
            //     e.HasOne(p => p.MergedIntoPatient).WithMany()
            //      .HasForeignKey(p => p.MergedIntoPatientId).OnDelete(DeleteBehavior.SetNull);

            //     e.HasQueryFilter(p => !p.IsDeleted);
            //     e.Property(p => p.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            //     e.Property(p => p.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            // });

            modelBuilder.Entity<Patient>(e =>
            {
                e.ToTable("patients");

                e.HasIndex(p => new { p.CompanyId, p.Uhid }).IsUnique()
                 .HasDatabaseName("IX_Patient_Company_Uhid");
                e.HasIndex(p => new { p.CompanyId, p.LastName, p.FirstName })
                 .HasDatabaseName("IX_Patient_Company_Name");
                e.HasIndex(p => p.PrimaryPhone).HasDatabaseName("IX_Patient_PrimaryPhone");
                e.HasIndex(p => p.PrimaryEmail).HasDatabaseName("IX_Patient_PrimaryEmail");

                e.Property(p => p.Uhid).HasMaxLength(40).IsRequired();
                e.Property(p => p.FirstName).HasMaxLength(150).IsRequired();
                e.Property(p => p.LastName).HasMaxLength(150).IsRequired();
                e.Property(p => p.Gender).HasConversion<string>().HasMaxLength(20);
                e.Property(p => p.MaritalStatus).HasConversion<string>().HasMaxLength(20);
                e.Property(p => p.BloodGroup).HasConversion<string>().HasMaxLength(20);
                e.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);

                // ─── FK to Companies (capital C, quoted — DO NOT rename) ──────────
                // Explicit constraint name + explicit principal table match the
                // existing "Companies" table exactly, so Postgres sees the FK
                // resolve against the correct physical table.
                e.HasOne(p => p.Company)
                 .WithMany()
                 .HasForeignKey(p => p.CompanyId)
                 .HasConstraintName("FK_patients_Companies_CompanyId")
                 .OnDelete(DeleteBehavior.Restrict);

                // ─── Self-referencing FK for patient merge ────────────────────────
                e.HasOne(p => p.MergedIntoPatient)
                 .WithMany()
                 .HasForeignKey(p => p.MergedIntoPatientId)
                 .HasConstraintName("FK_patients_patients_MergedIntoPatientId")
                 .OnDelete(DeleteBehavior.SetNull);

                e.HasQueryFilter(p => !p.IsDeleted);
                e.Property(p => p.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.Property(p => p.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            modelBuilder.Entity<PatientContact>(e =>
            {
                e.ToTable("patient_contacts");
                e.HasIndex(c => new { c.PatientId, c.Type });
                e.HasOne(c => c.Patient).WithMany(p => p.Contacts)
                 .HasForeignKey(c => c.PatientId).OnDelete(DeleteBehavior.Cascade);
                e.Property(c => c.Type).HasConversion<string>().HasMaxLength(20);
            });

            modelBuilder.Entity<PatientAddress>(e =>
            {
                e.ToTable("patient_addresses");
                e.HasOne(a => a.Patient).WithMany(p => p.Addresses)
                 .HasForeignKey(a => a.PatientId).OnDelete(DeleteBehavior.Cascade);
                e.Property(a => a.Type).HasConversion<string>().HasMaxLength(20);
            });

            modelBuilder.Entity<PatientEmergencyContact>(e =>
            {
                e.ToTable("patient_emergency_contacts");
                e.HasOne(a => a.Patient).WithMany(p => p.EmergencyContacts)
                 .HasForeignKey(a => a.PatientId).OnDelete(DeleteBehavior.Cascade);
                e.Property(a => a.Relationship).HasConversion<string>().HasMaxLength(20);
            });

            modelBuilder.Entity<PatientGuardian>(e =>
            {
                e.ToTable("patient_guardians");
                e.HasOne(a => a.Patient).WithMany(p => p.Guardians)
                 .HasForeignKey(a => a.PatientId).OnDelete(DeleteBehavior.Cascade);
                e.Property(a => a.Relationship).HasConversion<string>().HasMaxLength(20);
            });

            modelBuilder.Entity<PatientAllergy>(e =>
            {
                e.ToTable("patient_allergies");
                e.HasIndex(a => new { a.PatientId, a.IsActive });
                e.HasOne(a => a.Patient).WithMany(p => p.Allergies)
                 .HasForeignKey(a => a.PatientId).OnDelete(DeleteBehavior.Cascade);
                e.Property(a => a.Type).HasConversion<string>().HasMaxLength(20);
                e.Property(a => a.Severity).HasConversion<string>().HasMaxLength(20);
            });

            // Many-to-many: PatientAllergy <-> Composition
            modelBuilder.Entity<PatientAllergyComposition>(e =>
            {
                e.ToTable("patient_allergy_compositions");
                e.HasIndex(x => new { x.PatientAllergyId, x.CompositionId })
                 .IsUnique()
                 .HasDatabaseName("IX_PatientAllergyComposition_Allergy_Composition");
                e.HasOne(x => x.PatientAllergy).WithMany(a => a.Compositions)
                 .HasForeignKey(x => x.PatientAllergyId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Composition).WithMany()
                 .HasForeignKey(x => x.CompositionId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<PatientChronicCondition>(e =>
            {
                e.ToTable("patient_chronic_conditions");
                e.HasOne(a => a.Patient).WithMany(p => p.ChronicConditions)
                 .HasForeignKey(a => a.PatientId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PatientMedication>(e =>
            {
                e.ToTable("patient_medications");
                e.HasOne(a => a.Patient).WithMany(p => p.Medications)
                 .HasForeignKey(a => a.PatientId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PatientDiagnosis>(e =>
            {
                e.ToTable("patient_diagnoses");
                e.HasOne(a => a.Patient).WithMany(p => p.Diagnoses)
                 .HasForeignKey(a => a.PatientId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PatientDocument>(e =>
            {
                e.ToTable("patient_documents");
                e.HasOne(a => a.Patient).WithMany(p => p.Documents)
                 .HasForeignKey(a => a.PatientId).OnDelete(DeleteBehavior.Cascade);
                e.Property(a => a.DocumentType).HasConversion<string>().HasMaxLength(40);
            });

            modelBuilder.Entity<PatientConsent>(e =>
            {
                e.ToTable("patient_consents");
                e.HasOne(a => a.Patient).WithMany(p => p.Consents)
                 .HasForeignKey(a => a.PatientId).OnDelete(DeleteBehavior.Cascade);
                e.Property(a => a.ConsentType).HasConversion<string>().HasMaxLength(40);
                e.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);
            });

            modelBuilder.Entity<PatientIdentifier>(e =>
            {
                e.ToTable("patient_identifiers");
                e.HasIndex(a => new { a.Type, a.Value }).IsUnique()
                 .HasDatabaseName("IX_PatientIdentifier_Type_Value");
                e.HasOne(a => a.Patient).WithMany(p => p.Identifiers)
                 .HasForeignKey(a => a.PatientId).OnDelete(DeleteBehavior.Cascade);
                e.Property(a => a.Type).HasConversion<string>().HasMaxLength(40);
            });

            modelBuilder.Entity<PatientMergeLog>(e =>
            {
                e.ToTable("patient_merge_logs");
                e.HasOne(m => m.SourcePatient).WithMany()
                 .HasForeignKey(m => m.SourcePatientId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(m => m.TargetPatient).WithMany()
                 .HasForeignKey(m => m.TargetPatientId).OnDelete(DeleteBehavior.Restrict);
                e.Property(m => m.Status).HasConversion<string>().HasMaxLength(20);
            });

            modelBuilder.Entity<PatientAuditLog>(e =>
            {
                e.ToTable("patient_audit_logs");
                e.HasIndex(a => new { a.PatientId, a.CreatedAt });
                e.HasIndex(a => a.Action);
                e.HasOne(a => a.Patient).WithMany(p => p.AuditLogs)
                 .HasForeignKey(a => a.PatientId).OnDelete(DeleteBehavior.Cascade);
                e.Property(a => a.Action).HasConversion<string>().HasMaxLength(40);
            });

            modelBuilder.Entity<UhidSequence>(e =>
            {
                e.ToTable("uhid_sequences");
                e.HasIndex(s => s.CompanyId).IsUnique();
            });

            // ============ HMS: Doctor ============
            modelBuilder.Entity<Doctor>(e =>
            {
                e.ToTable("hms_doctors");

                e.HasIndex(x => new { x.CompanyId, x.DoctorCode }).IsUnique()
                 .HasDatabaseName("IX_Doctor_Company_DoctorCode");

                e.HasIndex(x => new { x.CompanyId, x.LastName, x.FirstName })
                 .HasDatabaseName("IX_Doctor_Company_Name");

                e.HasIndex(x => x.PrimaryPhone).HasDatabaseName("IX_Doctor_PrimaryPhone");
                e.HasIndex(x => x.Email).HasDatabaseName("IX_Doctor_Email");
                e.HasIndex(x => new { x.CompanyId, x.IsActive });

                e.Property(x => x.DoctorCode).HasMaxLength(100).IsRequired();
                e.Property(x => x.FirstName).HasMaxLength(150).IsRequired();
                e.Property(x => x.LastName).HasMaxLength(150).IsRequired();
                e.Property(x => x.Gender).HasConversion<string>().HasMaxLength(20);
                e.Property(x => x.DoctorType).HasConversion<string>().HasMaxLength(20);

                e.Property(x => x.ConsultationFee).HasPrecision(18, 2);
                e.Property(x => x.FollowUpFee).HasPrecision(18, 2);
                e.Property(x => x.EmergencyFee).HasPrecision(18, 2);
                e.Property(x => x.TeleconsultFee).HasPrecision(18, 2);
                e.Property(x => x.DefaultCommissionPercent).HasPrecision(18, 2);

                e.HasOne(x => x.Company).WithMany()
                 .HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<DoctorSchedule>(e =>
            {
                e.ToTable("hms_doctor_schedules");
                e.HasIndex(x => new { x.DoctorId, x.DayOfWeek, x.Status });
                e.HasOne(x => x.Doctor).WithMany(d => d.Schedules)
                 .HasForeignKey(x => x.DoctorId).OnDelete(DeleteBehavior.Cascade);
                e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            });

            modelBuilder.Entity<DoctorLeave>(e =>
            {
                e.ToTable("hms_doctor_leaves");
                e.HasIndex(x => new { x.DoctorId, x.Status, x.StartDate, x.EndDate });
                e.HasOne(x => x.Doctor).WithMany(d => d.Leaves)
                 .HasForeignKey(x => x.DoctorId).OnDelete(DeleteBehavior.Cascade);
                e.Property(x => x.LeaveType).HasConversion<string>().HasMaxLength(20);
                e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            });

            modelBuilder.Entity<Department>(e =>
            {
                e.ToTable("hms_departments");
                e.HasIndex(x => new { x.CompanyId, x.Code }).IsUnique();
                e.Property(x => x.Code).HasMaxLength(20).IsRequired();
                e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            });

            modelBuilder.Entity<DoctorDepartment>(e =>
            {
                e.ToTable("hms_doctor_departments");
                e.HasIndex(x => new { x.DoctorId, x.DepartmentId }).IsUnique();
                e.HasOne(x => x.Doctor).WithMany(d => d.Departments)
                 .HasForeignKey(x => x.DoctorId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Department).WithMany(d => d.Doctors)
                 .HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<DoctorCommissionRule>(e =>
            {
                e.ToTable("hms_doctor_commission_rules");
                e.HasIndex(x => new { x.DoctorId, x.IsActive });
                e.HasOne(x => x.Doctor).WithMany(d => d.CommissionRules)
                 .HasForeignKey(x => x.DoctorId).OnDelete(DeleteBehavior.Cascade);
                e.Property(x => x.Type).HasConversion<string>().HasMaxLength(20);
                e.Property(x => x.Value).HasPrecision(18, 2);
            });

            modelBuilder.Entity<DoctorDocument>(e =>
            {
                e.ToTable("hms_doctor_documents");
                e.HasIndex(x => x.DoctorId);
                e.HasOne(x => x.Doctor).WithMany(d => d.Documents)
                 .HasForeignKey(x => x.DoctorId).OnDelete(DeleteBehavior.Cascade);
            });

            // ============ HMS: Appointment & Queue ============
            modelBuilder.Entity<Appointment>(e =>
            {
                e.ToTable("hms_appointments");

                // A doctor cannot have two active appointments in the same slot
                e.HasIndex(x => new { x.DoctorId, x.AppointmentDate, x.SlotStart })
                 .IsUnique()
                 .HasFilter("\"Status\" NOT IN ('Cancelled','NoShow','Rescheduled')")
                 .HasDatabaseName("UX_Appointment_Doctor_Date_Slot_Active");

                e.HasIndex(x => new { x.CompanyId, x.AppointmentDate });
                e.HasIndex(x => new { x.CompanyId, x.PatientId, x.AppointmentDate });
                e.HasIndex(x => new { x.CompanyId, x.Status });
                e.HasIndex(x => x.DoctorId);
                e.HasIndex(x => x.PatientId);

                e.Property(x => x.Type).HasConversion<string>().HasMaxLength(20);
                e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
                e.Property(x => x.ConsultationFee).HasPrecision(18, 2);

                e.HasOne(x => x.Patient).WithMany()
                 .HasForeignKey(x => x.PatientId).OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Doctor).WithMany()
                 .HasForeignKey(x => x.DoctorId).OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Department).WithMany()
                 .HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.SetNull);

                e.HasOne(x => x.ParentAppointment).WithMany()
                 .HasForeignKey(x => x.ParentAppointmentId).OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<QueueToken>(e =>
            {
                e.ToTable("hms_queue_tokens");

                // One token per appointment
                e.HasIndex(x => x.AppointmentId).IsUnique();

                // One token number per doctor per day
                e.HasIndex(x => new { x.CompanyId, x.DoctorId, x.QueueDate, x.TokenNumber })
                 .IsUnique();

                e.HasIndex(x => new { x.CompanyId, x.QueueDate, x.Status });
                e.HasIndex(x => new { x.CompanyId, x.DoctorId, x.QueueDate });

                e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
                e.Property(x => x.Priority).HasConversion<string>().HasMaxLength(20);
                e.Property(x => x.TokenDisplay).HasMaxLength(20).IsRequired();

                e.HasOne(x => x.Appointment).WithOne(a => a.QueueToken)
                 .HasForeignKey<QueueToken>(x => x.AppointmentId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<AppointmentAuditLog>(e =>
            {
                e.ToTable("hms_appointment_audit_logs");
                e.HasIndex(x => x.AppointmentId);
                e.HasIndex(x => x.CreatedAt);
                e.Property(x => x.Action).HasMaxLength(50).IsRequired();
            });

            modelBuilder.Entity<Encounter>(e =>
            {
                e.ToTable("hms_encounters");
                e.HasIndex(x => new { x.CompanyId, x.PatientId, x.EncounterDate });
                e.HasIndex(x => new { x.CompanyId, x.DoctorId, x.EncounterDate });
                e.HasIndex(x => x.AppointmentId).IsUnique(); // 1 encounter per appointment

                e.Property(x => x.Type).HasConversion<string>().HasMaxLength(20);
                e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);

                e.HasOne(x => x.Patient).WithMany().HasForeignKey(x => x.PatientId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Doctor).WithMany().HasForeignKey(x => x.DoctorId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Appointment).WithMany().HasForeignKey(x => x.AppointmentId).OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<VitalSigns>(e =>
            {
                e.ToTable("hms_vital_signs");
                e.HasIndex(x => x.EncounterId).IsUnique();
                e.HasOne(x => x.Encounter).WithOne(x => x.Vitals).HasForeignKey<VitalSigns>(x => x.EncounterId).OnDelete(DeleteBehavior.Cascade);
            });


            // ─── Diagnoses ─────────────────────────────────────────────
            modelBuilder.Entity<DiagnosisCode>(e =>
            {
                e.ToTable("hms_diagnosis_codes");
                e.HasIndex(c => new { c.System, c.Code }).IsUnique();
                e.HasIndex(c => c.Display);   // for search
                e.HasQueryFilter(c => c.IsActive);
            });

            modelBuilder.Entity<EncounterDiagnosis>(e =>
            {
                e.ToTable("hms_encounter_diagnoses");
                e.HasOne(d => d.Encounter).WithMany()
                 .HasForeignKey(d => d.EncounterId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(d => d.DiagnosisCode).WithMany()
                 .HasForeignKey(d => d.DiagnosisCodeId).OnDelete(DeleteBehavior.SetNull);
                e.HasIndex(d => new { d.EncounterId, d.Type });
                e.Property(d => d.Type).HasConversion<string>().HasMaxLength(20);
                e.Property(d => d.Certainty).HasConversion<string>().HasMaxLength(20);
            });

            // ─── Medications ───────────────────────────────────────────
            // modelBuilder.Entity<Medication>(e =>
            // {
            //     e.ToTable("hms_medications");
            //     e.HasIndex(m => m.Name);
            //     e.HasIndex(m => m.GenericName);
            //     e.HasIndex(m => m.RxNormCui);
            //     e.Property(m => m.Form).HasConversion<string>().HasMaxLength(30);
            //     e.HasQueryFilter(m => m.IsActive);

            //     e.HasIndex(m => m.CompositionId);
            //     e.HasIndex(m => m.ItemId);
            //     e.HasIndex(m => new { m.CompositionId, m.ItemId }).IsUnique()
            //         .HasFilter("composition_id IS NOT NULL OR item_id IS NOT NULL");

            //     e.HasOne(m => m.Composition)
            //         .WithMany()
            //         .HasForeignKey(m => m.CompositionId)
            //         .OnDelete(DeleteBehavior.SetNull);

            //     e.HasOne(m => m.Item)
            //         .WithMany()
            //         .HasForeignKey(m => m.ItemId)
            //         .OnDelete(DeleteBehavior.SetNull);

            // });

            modelBuilder.Entity<Medication>(e =>
{
    e.ToTable("hms_medications");
    e.HasIndex(m => m.Name);
    e.HasIndex(m => m.GenericName);
    e.HasIndex(m => m.RxNormCui);
    e.Property(m => m.Form).HasConversion<string>().HasMaxLength(30);
    e.HasQueryFilter(m => m.IsActive);

    e.HasIndex(m => m.CompositionId);
    e.HasIndex(m => m.ItemId);
    e.HasIndex(m => new { m.CompositionId, m.ItemId })
        .IsUnique()
        .HasFilter("\"CompositionId\" IS NOT NULL OR \"ItemId\" IS NOT NULL");

    e.HasOne(m => m.Composition)
        .WithMany()
        .HasForeignKey(m => m.CompositionId)
        .OnDelete(DeleteBehavior.SetNull);

    e.HasOne(m => m.Item)
        .WithMany()
        .HasForeignKey(m => m.ItemId)
        .OnDelete(DeleteBehavior.SetNull);
});

            // ─── Prescriptions ─────────────────────────────────────────
            modelBuilder.Entity<Prescription>(e =>
            {
                e.ToTable("hms_prescriptions");
                e.HasIndex(p => new { p.CompanyId, p.PrescriptionNumber }).IsUnique();
                e.HasIndex(p => p.EncounterId);

                e.HasOne(p => p.Encounter).WithMany()
                 .HasForeignKey(p => p.EncounterId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(p => p.Patient).WithMany()
                 .HasForeignKey(p => p.PatientId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(p => p.Doctor).WithMany()
                 .HasForeignKey(p => p.DoctorId).OnDelete(DeleteBehavior.Restrict);

                e.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
            });

            modelBuilder.Entity<PrescriptionItem>(e =>
            {
                e.ToTable("hms_prescription_items");
                e.HasOne(i => i.Prescription).WithMany(p => p.Items)
                 .HasForeignKey(i => i.PrescriptionId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(i => i.Medication).WithMany()
                 .HasForeignKey(i => i.MedicationId).OnDelete(DeleteBehavior.Restrict);
                e.HasIndex(i => new { i.PrescriptionId, i.SortOrder });
            });

            modelBuilder.Entity<PrescriptionSequence>(e =>
            {
                e.ToTable("hms_prescription_sequences");
                e.HasIndex(s => s.CompanyId).IsUnique();
            });

        }



        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker
                .Entries()
                .Where(e => e.Entity is SalesBill || e.Entity is SalesBillItem);

            foreach (var entityEntry in entries)
            {
                if (entityEntry.State == EntityState.Modified)
                {
                    ((dynamic)entityEntry.Entity).UpdatedAt = DateTime.UtcNow;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }

    }
}