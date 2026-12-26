using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using SkyForge.Models;

#nullable disable

namespace SkyForge.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:pg_trgm", ",,");

            migrationBuilder.CreateTable(
                name: "hms_appointment_audit_logs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AppointmentId = table.Column<int>(type: "integer", nullable: false),
                    Action = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Details = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    UserId = table.Column<Guid>(type: "uuid", nullable: true),
                    UserName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hms_appointment_audit_logs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "hms_departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    BranchId = table.Column<int>(type: "integer", nullable: true),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsClinical = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hms_departments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "hms_diagnosis_codes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    System = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Display = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hms_diagnosis_codes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "hms_medications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RxNormCui = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    GenericName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    AtcCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Form = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Strength = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Route = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    IsControlled = table.Column<bool>(type: "boolean", nullable: false),
                    IsAvailableLocally = table.Column<bool>(type: "boolean", nullable: false),
                    IsPregnancyRisk = table.Column<bool>(type: "boolean", nullable: false),
                    IsPediatricSafe = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    AllergyClass = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hms_medications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "hms_prescription_sequences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    LastNumber = table.Column<int>(type: "integer", nullable: false),
                    Year = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hms_prescription_sequences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    PermissionLevel = table.Column<int>(type: "integer", nullable: false),
                    DefaultPermissions = table.Column<string>(type: "jsonb", nullable: false),
                    IsSystemRole = table.Column<bool>(type: "boolean", nullable: false),
                    IsAssignable = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "uhid_sequences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    LastNumber = table.Column<long>(type: "bigint", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_uhid_sequences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AccountGroups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    UniqueNumber = table.Column<int>(type: "integer", nullable: true),
                    PrimaryGroup = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    Type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    original_fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: true),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountGroups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Accounts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Ward = table.Column<int>(type: "integer", nullable: true),
                    Phone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Pan = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    ContactPerson = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    UniqueNumber = table.Column<int>(type: "integer", nullable: true),
                    CreditLimit = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    OpeningBalanceType = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    AccountGroupsId = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    original_fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: true),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    DefaultCashAccount = table.Column<bool>(type: "boolean", nullable: false),
                    DefaultVatAccount = table.Column<bool>(type: "boolean", nullable: false),
                    IsDefaultAccount = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Accounts_AccountGroups_AccountGroupsId",
                        column: x => x.AccountGroupsId,
                        principalTable: "AccountGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AccountShareTokens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    Token = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastAccessedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    AccessCount = table.Column<int>(type: "integer", nullable: false),
                    CreatedBy = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccountShareTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccountShareTokens_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "import_cost_components",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    component_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    is_vat_applicable = table.Column<bool>(type: "boolean", nullable: false),
                    is_capitalizable = table.Column<bool>(type: "boolean", nullable: false),
                    include_in_cif_value = table.Column<bool>(type: "boolean", nullable: false),
                    calculation_basis = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    include_in_vat_base = table.Column<bool>(type: "boolean", nullable: false),
                    is_system = table.Column<bool>(type: "boolean", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    default_account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    payable_account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_import_cost_components", x => x.id);
                    table.ForeignKey(
                        name: "FK_import_cost_components_Accounts_default_account_id",
                        column: x => x.default_account_id,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_import_cost_components_Accounts_payable_account_id",
                        column: x => x.payable_account_id,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Attendances",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DutyScheduleId = table.Column<Guid>(type: "uuid", nullable: true),
                    ScheduledDutyHours = table.Column<ScheduledDutyHours>(type: "jsonb", nullable: true),
                    ClockIn = table.Column<ClockInData>(type: "jsonb", nullable: true),
                    ClockOut = table.Column<ClockOutData>(type: "jsonb", nullable: true),
                    Status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    TotalHours = table.Column<decimal>(type: "numeric", nullable: false),
                    Overtime = table.Column<decimal>(type: "numeric", nullable: false),
                    LateMinutes = table.Column<int>(type: "integer", nullable: false),
                    EarlyDepartureMinutes = table.Column<int>(type: "integer", nullable: false),
                    Source = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DeviceInfo = table.Column<DeviceInfo>(type: "jsonb", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    AdjustedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    AdjustedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attendances", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    Action = table.Column<int>(type: "integer", maxLength: 50, nullable: false),
                    EntityType = table.Column<int>(type: "integer", maxLength: 50, nullable: false),
                    EntityId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    EntityName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    BillNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    OldValues = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    NewValues = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    IPAddress = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    UserAgent = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    SessionId = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    RequestPath = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    RequestMethod = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ClientVersion = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BackupHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    GoogleDriveFileId = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    FileName = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    FileSize = table.Column<long>(type: "bigint", nullable: false),
                    BackupDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    IsSuccess = table.Column<bool>(type: "boolean", nullable: false),
                    ErrorMessage = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BackupHistories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "barcode_preferences",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    label_width = table.Column<int>(type: "integer", nullable: false),
                    label_height = table.Column<int>(type: "integer", nullable: false),
                    labels_per_row = table.Column<int>(type: "integer", nullable: false),
                    barcode_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    default_quantity = table.Column<int>(type: "integer", nullable: false),
                    save_settings = table.Column<bool>(type: "boolean", nullable: false),
                    include_item_name = table.Column<bool>(type: "boolean", nullable: false),
                    include_price = table.Column<bool>(type: "boolean", nullable: false),
                    include_batch = table.Column<bool>(type: "boolean", nullable: false),
                    include_expiry = table.Column<bool>(type: "boolean", nullable: false),
                    font_size = table.Column<int>(type: "integer", nullable: false),
                    border = table.Column<bool>(type: "boolean", nullable: false),
                    paper_size = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    orientation = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    margin = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_barcode_preferences", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "BillCounters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    FiscalYearId = table.Column<Guid>(type: "uuid", nullable: false),
                    TransactionType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CurrentBillNumber = table.Column<long>(type: "bigint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BillCounters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "cash_counter_credit_notes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    session_id = table.Column<Guid>(type: "uuid", nullable: false),
                    credit_note_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    entry_type = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    account_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_counter_credit_notes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cash_counter_debit_notes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    session_id = table.Column<Guid>(type: "uuid", nullable: false),
                    debit_note_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    entry_type = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    account_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_counter_debit_notes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cash_counter_denominations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    session_id = table.Column<Guid>(type: "uuid", nullable: false),
                    denomination_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    quantity = table.Column<int>(type: "integer", nullable: false),
                    total_value = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_counter_denominations", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cash_counter_journal_vouchers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    session_id = table.Column<Guid>(type: "uuid", nullable: false),
                    journal_voucher_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    entry_type = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    account_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_counter_journal_vouchers", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cash_counter_payments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    session_id = table.Column<Guid>(type: "uuid", nullable: false),
                    payment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    payment_mode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_counter_payments", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cash_counter_purchase_bills",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    session_id = table.Column<Guid>(type: "uuid", nullable: false),
                    purchase_bill_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    payment_mode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_counter_purchase_bills", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cash_counter_purchase_returns",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    session_id = table.Column<Guid>(type: "uuid", nullable: false),
                    purchase_return_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    payment_mode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_counter_purchase_returns", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cash_counter_receipts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    session_id = table.Column<Guid>(type: "uuid", nullable: false),
                    receipt_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    receipt_mode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_counter_receipts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cash_counter_sales_bills",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    session_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sales_bill_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    payment_mode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_counter_sales_bills", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cash_counter_sales_returns",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    session_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sales_return_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    payment_mode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_counter_sales_returns", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cash_counter_sessions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: false),
                    opening_balance = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    closing_balance = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    expected_closing_balance = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_sales = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_returns = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_payments = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_receipts = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    cash_difference = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    opened_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    closed_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    opening_nepali_date = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    closing_nepali_date = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    opening_denominations_set = table.Column<bool>(type: "boolean", nullable: false),
                    closing_denominations_set = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_counter_sessions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "cash_counter_transactions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    session_id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    reference_id = table.Column<Guid>(type: "uuid", nullable: true),
                    reference_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    reference_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    nepali_date = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cash_counter_transactions", x => x.id);
                    table.ForeignKey(
                        name: "FK_cash_counter_transactions_cash_counter_sessions_session_id",
                        column: x => x.session_id,
                        principalTable: "cash_counter_sessions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    UniqueNumber = table.Column<int>(type: "integer", nullable: true),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: false),
                    original_fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: true),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "timezone('utc', now())"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClosingBalanceByFiscalYear",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Type = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    FiscalYearId = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClosingBalanceByFiscalYear", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClosingBalanceByFiscalYear_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Companies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Country = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    State = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    City = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Pan = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: false),
                    Phone = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Ward = table.Column<int>(type: "integer", nullable: true),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TradeType = table.Column<string>(type: "varchar(50)", nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    DateFormat = table.Column<string>(type: "varchar(20)", nullable: true),
                    RenewalDate = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FiscalYearStartDateNepali = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FiscalYearStartDateEnglish = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    VatEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    StoreManagement = table.Column<bool>(type: "boolean", nullable: false),
                    NotificationEmails = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'[]'::jsonb"),
                    AttendanceSettings_GeoFencingEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AttendanceSettings_WorkingHours_StartTime = table.Column<string>(type: "text", nullable: false),
                    AttendanceSettings_WorkingHours_EndTime = table.Column<string>(type: "text", nullable: false),
                    AttendanceSettings_WorkingHours_GracePeriod = table.Column<int>(type: "integer", nullable: false),
                    AttendanceSettings_AutoClockOut_Enabled = table.Column<bool>(type: "boolean", nullable: false),
                    AttendanceSettings_AutoClockOut_Time = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FiscalYears",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    StartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    EndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    StartDateNepali = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    EndDateNepali = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DateFormat = table.Column<string>(type: "varchar(20)", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    BillPrefixes_Sales = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    BillPrefixes_SalesQuotation = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    BillPrefixes_SalesReturn = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    BillPrefixes_Purchase = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    BillPrefixes_PurchaseReturn = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    BillPrefixes_Payment = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    BillPrefixes_Receipt = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    BillPrefixes_StockAdjustment = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    BillPrefixes_DebitNote = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    BillPrefixes_CreditNote = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    BillPrefixes_JournalVoucher = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    AccountId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FiscalYears", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FiscalYears_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FiscalYears_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "hms_doctors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    BranchId = table.Column<int>(type: "integer", nullable: true),
                    UserId = table.Column<Guid>(type: "uuid", nullable: true),
                    DoctorCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    FirstName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    MiddleName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    LastName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Gender = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    BloodGroup = table.Column<string>(type: "text", nullable: true),
                    MaritalStatus = table.Column<string>(type: "text", nullable: true),
                    Qualification = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    Specialization = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    RegistrationNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    RegistrationCouncil = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    RegistrationValidUntil = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ExperienceYears = table.Column<int>(type: "integer", nullable: true),
                    Bio = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    LanguagesSpoken = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    PrimaryPhone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    AlternatePhone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    City = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    District = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    State = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    PostalCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Country = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    EmergencyContactName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    EmergencyContactPhone = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    EmergencyContactRelation = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DoctorType = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    JoiningDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    EmploymentId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ConsultationFee = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    FollowUpFee = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    EmergencyFee = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    TeleconsultFee = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    DefaultCommissionPercent = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    BankName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    BankAccountNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    BankAccountHolder = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    BankBranch = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    BankSwift = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    PhotoUrl = table.Column<string>(type: "text", nullable: true),
                    SignatureUrl = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsAvailableForAppointments = table.Column<bool>(type: "boolean", nullable: false),
                    InactiveReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hms_doctors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_hms_doctors_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OfficeLocation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyAttendanceSettingsCompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Coordinates_Lat = table.Column<double>(type: "double precision", nullable: true),
                    Coordinates_Lng = table.Column<double>(type: "double precision", nullable: true),
                    Radius = table.Column<int>(type: "integer", nullable: false),
                    Address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfficeLocation", x => new { x.CompanyAttendanceSettingsCompanyId, x.Id });
                    table.ForeignKey(
                        name: "FK_OfficeLocation_Companies_CompanyAttendanceSettingsCompanyId",
                        column: x => x.CompanyAttendanceSettingsCompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "patients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    Uhid = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    FirstName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    MiddleName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    LastName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Gender = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IsDobEstimated = table.Column<bool>(type: "boolean", nullable: false),
                    AgeYears = table.Column<int>(type: "integer", nullable: true),
                    MaritalStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    BloodGroup = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Nationality = table.Column<string>(type: "text", nullable: true),
                    Religion = table.Column<string>(type: "text", nullable: true),
                    Occupation = table.Column<string>(type: "text", nullable: true),
                    PreferredLanguage = table.Column<string>(type: "text", nullable: true),
                    PrimaryPhone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    PrimaryEmail = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    IsSensitiveRecord = table.Column<bool>(type: "boolean", nullable: false),
                    IsDeceased = table.Column<bool>(type: "boolean", nullable: false),
                    DateOfDeath = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    PhotoUrl = table.Column<string>(type: "text", nullable: true),
                    MergedIntoPatientId = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    CreatedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patients", x => x.Id);
                    table.ForeignKey(
                        name: "FK_patients_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_patients_patients_MergedIntoPatientId",
                        column: x => x.MergedIntoPatientId,
                        principalTable: "patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Stores",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "timezone('utc', now())"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Stores_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "compositions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    unique_number = table.Column<int>(type: "integer", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: false),
                    original_fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: true),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "timezone('utc', now())"),
                    updated_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_compositions", x => x.id);
                    table.ForeignKey(
                        name: "FK_compositions_Companies_company_id",
                        column: x => x.company_id,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_compositions_FiscalYears_fiscal_year_id",
                        column: x => x.fiscal_year_id,
                        principalTable: "FiscalYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_compositions_FiscalYears_original_fiscal_year_id",
                        column: x => x.original_fiscal_year_id,
                        principalTable: "FiscalYears",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "InitialOpeningBalances",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    InitialFiscalYearId = table.Column<Guid>(type: "uuid", nullable: true),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Type = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InitialOpeningBalances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InitialOpeningBalances_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InitialOpeningBalances_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InitialOpeningBalances_FiscalYears_InitialFiscalYearId",
                        column: x => x.InitialFiscalYearId,
                        principalTable: "FiscalYears",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ItemCompanies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    UniqueNumber = table.Column<int>(type: "integer", nullable: true),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: false),
                    original_fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: true),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "timezone('utc', now())"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemCompanies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemCompanies_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemCompanies_FiscalYears_fiscal_year_id",
                        column: x => x.fiscal_year_id,
                        principalTable: "FiscalYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemCompanies_FiscalYears_original_fiscal_year_id",
                        column: x => x.original_fiscal_year_id,
                        principalTable: "FiscalYears",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MainUnits",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    UniqueNumber = table.Column<int>(type: "integer", nullable: true),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: false),
                    original_fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: true),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "timezone('utc', now())"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MainUnits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MainUnits_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MainUnits_FiscalYears_fiscal_year_id",
                        column: x => x.fiscal_year_id,
                        principalTable: "FiscalYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MainUnits_FiscalYears_original_fiscal_year_id",
                        column: x => x.original_fiscal_year_id,
                        principalTable: "FiscalYears",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "OpeningBalanceByFiscalYear",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Type = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    FiscalYearId = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OpeningBalanceByFiscalYear", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OpeningBalanceByFiscalYear_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OpeningBalanceByFiscalYear_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OpeningBalanceByFiscalYear_FiscalYears_FiscalYearId",
                        column: x => x.FiscalYearId,
                        principalTable: "FiscalYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OpeningBalances",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FiscalYearId = table.Column<Guid>(type: "uuid", nullable: true),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Type = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OpeningBalances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OpeningBalances_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OpeningBalances_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OpeningBalances_FiscalYears_FiscalYearId",
                        column: x => x.FiscalYearId,
                        principalTable: "FiscalYears",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Units",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    UniqueNumber = table.Column<int>(type: "integer", nullable: true),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: false),
                    original_fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: true),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "timezone('utc', now())"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Units", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Units_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Units_FiscalYears_fiscal_year_id",
                        column: x => x.fiscal_year_id,
                        principalTable: "FiscalYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Units_FiscalYears_original_fiscal_year_id",
                        column: x => x.original_fiscal_year_id,
                        principalTable: "FiscalYears",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    FiscalYearId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    IsAdmin = table.Column<bool>(type: "boolean", nullable: false),
                    IsEmailVerified = table.Column<bool>(type: "boolean", nullable: false),
                    EmailVerificationToken = table.Column<string>(type: "text", nullable: true),
                    EmailVerificationExpires = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ResetPasswordToken = table.Column<string>(type: "text", nullable: true),
                    ResetPasswordExpires = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    MenuPermissions = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'::jsonb"),
                    GrantedById = table.Column<Guid>(type: "uuid", nullable: true),
                    LastPermissionUpdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    Preferences_Theme = table.Column<string>(type: "varchar(10)", nullable: false),
                    AttendanceSettings_AutoAttendance = table.Column<bool>(type: "boolean", nullable: false),
                    AttendanceSettings_LastKnownLocation_Lat = table.Column<double>(type: "double precision", nullable: true),
                    AttendanceSettings_LastKnownLocation_Lng = table.Column<double>(type: "double precision", nullable: true),
                    AttendanceSettings_LastKnownLocation_Timestamp = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    AttendanceSettings_LastAttendanceDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    AutoBackupEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    BackupSchedule = table.Column<string>(type: "text", nullable: false),
                    BackupFormat = table.Column<string>(type: "text", nullable: false),
                    RefreshToken = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                    RefreshTokenExpiry = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    LastActivityAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_FiscalYears_FiscalYearId",
                        column: x => x.FiscalYearId,
                        principalTable: "FiscalYears",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Users_Users_GrantedById",
                        column: x => x.GrantedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "hms_doctor_commission_rules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DoctorId = table.Column<int>(type: "integer", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Value = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    DepartmentId = table.Column<int>(type: "integer", nullable: true),
                    ServiceId = table.Column<int>(type: "integer", nullable: true),
                    EffectiveFrom = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    EffectiveTo = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hms_doctor_commission_rules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_hms_doctor_commission_rules_hms_doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "hms_doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "hms_doctor_departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DoctorId = table.Column<int>(type: "integer", nullable: false),
                    DepartmentId = table.Column<int>(type: "integer", nullable: false),
                    IsPrimary = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hms_doctor_departments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_hms_doctor_departments_hms_departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "hms_departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_hms_doctor_departments_hms_doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "hms_doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "hms_doctor_documents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DoctorId = table.Column<int>(type: "integer", nullable: false),
                    DocumentType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    FileName = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    FileUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ContentType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    FileSizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    UploadedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hms_doctor_documents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_hms_doctor_documents_hms_doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "hms_doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "hms_doctor_leaves",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DoctorId = table.Column<int>(type: "integer", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    StartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    EndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    IsHalfDay = table.Column<bool>(type: "boolean", nullable: false),
                    HalfDayStart = table.Column<TimeSpan>(type: "interval", nullable: true),
                    HalfDayEnd = table.Column<TimeSpan>(type: "interval", nullable: true),
                    LeaveType = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    RejectionReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    RequestedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    ApprovedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hms_doctor_leaves", x => x.Id);
                    table.ForeignKey(
                        name: "FK_hms_doctor_leaves_hms_doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "hms_doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "hms_doctor_schedules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DoctorId = table.Column<int>(type: "integer", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    BranchId = table.Column<int>(type: "integer", nullable: true),
                    DayOfWeek = table.Column<int>(type: "integer", nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "interval", nullable: false),
                    EndTime = table.Column<TimeSpan>(type: "interval", nullable: false),
                    SlotDurationMinutes = table.Column<int>(type: "integer", nullable: false),
                    MaxPatients = table.Column<int>(type: "integer", nullable: false),
                    RoomNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Location = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ValidFrom = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ValidTo = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hms_doctor_schedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_hms_doctor_schedules_hms_doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "hms_doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "hms_appointments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    BranchId = table.Column<int>(type: "integer", nullable: true),
                    PatientId = table.Column<int>(type: "integer", nullable: false),
                    DoctorId = table.Column<int>(type: "integer", nullable: false),
                    DepartmentId = table.Column<int>(type: "integer", nullable: true),
                    AppointmentDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    SlotStart = table.Column<TimeSpan>(type: "interval", nullable: false),
                    SlotEnd = table.Column<TimeSpan>(type: "interval", nullable: false),
                    Type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ParentAppointmentId = table.Column<int>(type: "integer", nullable: true),
                    ChiefComplaint = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ConsultationFee = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    CheckedInAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    CalledAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    StartedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    CancelledAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    NoShowAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    CancellationReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    RescheduleReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    BookedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedByUserId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hms_appointments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_hms_appointments_hms_appointments_ParentAppointmentId",
                        column: x => x.ParentAppointmentId,
                        principalTable: "hms_appointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_hms_appointments_hms_departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "hms_departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_hms_appointments_hms_doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "hms_doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_hms_appointments_patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "patient_addresses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PatientId = table.Column<int>(type: "integer", nullable: false),
                    Type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    AddressLine1 = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    AddressLine2 = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    City = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    District = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    State = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    PostalCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Country = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    IsPrimary = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patient_addresses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_patient_addresses_patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "patient_allergies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PatientId = table.Column<int>(type: "integer", nullable: false),
                    Type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    AllergenName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Severity = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Reaction = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    OnsetDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    RecordedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patient_allergies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_patient_allergies_patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "patient_audit_logs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PatientId = table.Column<int>(type: "integer", nullable: false),
                    Action = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    EntityName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    EntityId = table.Column<int>(type: "integer", nullable: true),
                    UserId = table.Column<Guid>(type: "uuid", nullable: true),
                    UserName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    IpAddress = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    UserAgent = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ChangesJson = table.Column<string>(type: "text", nullable: true),
                    Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patient_audit_logs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_patient_audit_logs_patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "patient_chronic_conditions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PatientId = table.Column<int>(type: "integer", nullable: false),
                    ConditionName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    DiagnosedDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    RecordedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patient_chronic_conditions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_patient_chronic_conditions_patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "patient_consents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PatientId = table.Column<int>(type: "integer", nullable: false),
                    ConsentType = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ConsentVersion = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    GrantedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    WithdrawnAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    WitnessName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    SignedByPatient = table.Column<bool>(type: "boolean", nullable: false),
                    SignedByGuardian = table.Column<bool>(type: "boolean", nullable: false),
                    SignatureImageUrl = table.Column<string>(type: "text", nullable: true),
                    ConsentFormUrl = table.Column<string>(type: "text", nullable: true),
                    RecordedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patient_consents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_patient_consents_patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "patient_contacts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PatientId = table.Column<int>(type: "integer", nullable: false),
                    Type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Value = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IsPrimary = table.Column<bool>(type: "boolean", nullable: false),
                    IsVerified = table.Column<bool>(type: "boolean", nullable: false),
                    VerifiedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patient_contacts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_patient_contacts_patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "patient_diagnoses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PatientId = table.Column<int>(type: "integer", nullable: false),
                    DiagnosisName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Icd10Code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    DiagnosisDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsPrimary = table.Column<bool>(type: "boolean", nullable: false),
                    DoctorUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patient_diagnoses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_patient_diagnoses_patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "patient_documents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PatientId = table.Column<int>(type: "integer", nullable: false),
                    DocumentType = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    FileName = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    FileUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ContentType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    FileSizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsSensitive = table.Column<bool>(type: "boolean", nullable: false),
                    UploadedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patient_documents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_patient_documents_patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "patient_emergency_contacts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PatientId = table.Column<int>(type: "integer", nullable: false),
                    FullName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Relationship = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Phone = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    IsPrimary = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patient_emergency_contacts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_patient_emergency_contacts_patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "patient_guardians",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PatientId = table.Column<int>(type: "integer", nullable: false),
                    FullName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Relationship = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Phone = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Address = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    IsLegalGuardian = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patient_guardians", x => x.Id);
                    table.ForeignKey(
                        name: "FK_patient_guardians_patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "patient_identifiers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PatientId = table.Column<int>(type: "integer", nullable: false),
                    Type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Value = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    IsPrimary = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patient_identifiers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_patient_identifiers_patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "patient_medications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PatientId = table.Column<int>(type: "integer", nullable: false),
                    MedicationName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Dose = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Frequency = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Route = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    StartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    EndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IsOngoing = table.Column<bool>(type: "boolean", nullable: false),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    PrescribedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patient_medications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_patient_medications_patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "patient_merge_logs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SourcePatientId = table.Column<int>(type: "integer", nullable: false),
                    TargetPatientId = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Reason = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    RequestedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    ApprovedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    CompletedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    SnapshotJson = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patient_merge_logs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_patient_merge_logs_patients_SourcePatientId",
                        column: x => x.SourcePatientId,
                        principalTable: "patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_patient_merge_logs_patients_TargetPatientId",
                        column: x => x.TargetPatientId,
                        principalTable: "patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Racks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    StoreId = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "timezone('utc', now())"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Racks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Racks_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Racks_Stores_StoreId",
                        column: x => x.StoreId,
                        principalTable: "Stores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    hscode = table.Column<string>(type: "text", nullable: true),
                    category_id = table.Column<Guid>(type: "uuid", nullable: false),
                    items_company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    pu_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    main_unit_pu_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    main_unit_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ws_unit = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false, defaultValue: 0m),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    vat_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    opening_stock = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false, defaultValue: 0m),
                    min_stock = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false, defaultValue: 0m),
                    max_stock = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false, defaultValue: 100m),
                    reorder_level = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false, defaultValue: 0m),
                    unique_number = table.Column<int>(type: "integer", nullable: false),
                    barcode_number = table.Column<long>(type: "bigint", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    original_fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "active"),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    updated_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_items", x => x.id);
                    table.ForeignKey(
                        name: "FK_items_Categories_category_id",
                        column: x => x.category_id,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_items_Companies_company_id",
                        column: x => x.company_id,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_items_FiscalYears_original_fiscal_year_id",
                        column: x => x.original_fiscal_year_id,
                        principalTable: "FiscalYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_items_ItemCompanies_items_company_id",
                        column: x => x.items_company_id,
                        principalTable: "ItemCompanies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_items_MainUnits_main_unit_id",
                        column: x => x.main_unit_id,
                        principalTable: "MainUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_items_Units_unit_id",
                        column: x => x.unit_id,
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CompanyUsers",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyUsers", x => new { x.UserId, x.CompanyId });
                    table.ForeignKey(
                        name: "FK_CompanyUsers_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CompanyUsers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CreditNotes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BillNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    NepaliDate = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    FiscalYearId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CreditNotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CreditNotes_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CreditNotes_FiscalYears_FiscalYearId",
                        column: x => x.FiscalYearId,
                        principalTable: "FiscalYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CreditNotes_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DebitNotes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BillNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    FiscalYearId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DebitNotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DebitNotes_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DebitNotes_FiscalYears_FiscalYearId",
                        column: x => x.FiscalYearId,
                        principalTable: "FiscalYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DebitNotes_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DutySchedules",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    ScheduleType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DutyHours = table.Column<DutyHours>(type: "jsonb", nullable: false),
                    OfficeLocationId = table.Column<Guid>(type: "uuid", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    ValidFrom = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ValidTo = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    DaysOfWeek = table.Column<int[]>(type: "integer[]", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DutySchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DutySchedules_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DutySchedules_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "JournalVouchers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BillNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    FiscalYearId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JournalVouchers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JournalVouchers_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JournalVouchers_FiscalYears_FiscalYearId",
                        column: x => x.FiscalYearId,
                        principalTable: "FiscalYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JournalVouchers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BillNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    FiscalYearId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payments_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Payments_FiscalYears_FiscalYearId",
                        column: x => x.FiscalYearId,
                        principalTable: "FiscalYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Payments_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Receipts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BillNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    FiscalYearId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Receipts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Receipts_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Receipts_FiscalYears_FiscalYearId",
                        column: x => x.FiscalYearId,
                        principalTable: "FiscalYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Receipts_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Settings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoundOffSales = table.Column<bool>(type: "boolean", nullable: false),
                    RoundOffPurchase = table.Column<bool>(type: "boolean", nullable: false),
                    RoundOffSalesReturn = table.Column<bool>(type: "boolean", nullable: false),
                    RoundOffPurchaseReturn = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayTransactions = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayTransactionsForPurchase = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayTransactionsForSalesReturn = table.Column<bool>(type: "boolean", nullable: false),
                    DisplayTransactionsForPurchaseReturn = table.Column<bool>(type: "boolean", nullable: false),
                    UseVoucherLastDateForSales = table.Column<bool>(type: "boolean", nullable: false),
                    UseVoucherLastDateForSalesReturn = table.Column<bool>(type: "boolean", nullable: false),
                    UseVoucherLastDateForPurchase = table.Column<bool>(type: "boolean", nullable: false),
                    UseVoucherLastDateForPurchaseReturn = table.Column<bool>(type: "boolean", nullable: false),
                    UseVoucherLastDateForPayment = table.Column<bool>(type: "boolean", nullable: false),
                    UseVoucherLastDateForReceipt = table.Column<bool>(type: "boolean", nullable: false),
                    UseVoucherLastDateForJournal = table.Column<bool>(type: "boolean", nullable: false),
                    UseVoucherLastDateForDebitNote = table.Column<bool>(type: "boolean", nullable: false),
                    UseVoucherLastDateForCreditNote = table.Column<bool>(type: "boolean", nullable: false),
                    UseVoucherLastDateForSalesQuotation = table.Column<bool>(type: "boolean", nullable: false),
                    UseVoucherLastDateForStockAdjustment = table.Column<bool>(type: "boolean", nullable: false),
                    StoreManagement = table.Column<bool>(type: "boolean", nullable: false),
                    Value = table.Column<string>(type: "jsonb", nullable: false),
                    FiscalYearId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Settings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Settings_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Settings_FiscalYears_FiscalYearId",
                        column: x => x.FiscalYearId,
                        principalTable: "FiscalYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Settings_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "stock_adjustments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    bill_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    note = table.Column<string>(type: "text", nullable: true),
                    adjustment_type = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    sub_total = table.Column<decimal>(type: "numeric", nullable: false),
                    non_vat_adjustment = table.Column<decimal>(type: "numeric", nullable: false),
                    taxable_amount = table.Column<decimal>(type: "numeric", nullable: false),
                    discount_percentage = table.Column<decimal>(type: "numeric", nullable: false),
                    discount_amount = table.Column<decimal>(type: "numeric", nullable: false),
                    vat_percentage = table.Column<decimal>(type: "numeric", nullable: false, defaultValue: 13m),
                    vat_amount = table.Column<decimal>(type: "numeric", nullable: false),
                    total_amount = table.Column<decimal>(type: "numeric", nullable: false),
                    is_vat_exempt = table.Column<bool>(type: "boolean", nullable: false),
                    is_vat_all = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    round_off_amount = table.Column<decimal>(type: "numeric", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "active"),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: false),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_stock_adjustments", x => x.id);
                    table.ForeignKey(
                        name: "FK_stock_adjustments_Companies_company_id",
                        column: x => x.company_id,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_stock_adjustments_FiscalYears_fiscal_year_id",
                        column: x => x.fiscal_year_id,
                        principalTable: "FiscalYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_stock_adjustments_Users_user_id",
                        column: x => x.user_id,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserDevices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    DeviceFingerprint = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    DeviceName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    OperatingSystem = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    BrowserName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    BrowserVersion = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ScreenResolution = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    TimeZone = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Language = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    DeviceType = table.Column<int>(type: "integer", nullable: false),
                    RegistrationIpAddress = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    LastKnownIpAddress = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    RegistrationLocation = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    LastKnownLocation = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ApprovedById = table.Column<Guid>(type: "uuid", nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    RejectionReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    TrustScore = table.Column<int>(type: "integer", nullable: false),
                    LastUsedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    LoginCount = table.Column<int>(type: "integer", nullable: false),
                    ClientConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    ClientConfirmedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    BrowserProfileId = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                    LastSeenAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserDevices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserDevices_Users_ApprovedById",
                        column: x => x.ApprovedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_UserDevices_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoleId = table.Column<Guid>(type: "uuid", nullable: false),
                    AssignedById = table.Column<Guid>(type: "uuid", nullable: true),
                    AssignedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    IsPrimary = table.Column<bool>(type: "boolean", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    CustomPermissions = table.Column<string>(type: "jsonb", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_AssignedById",
                        column: x => x.AssignedById,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "hms_encounters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    PatientId = table.Column<int>(type: "integer", nullable: false),
                    DoctorId = table.Column<int>(type: "integer", nullable: false),
                    AppointmentId = table.Column<int>(type: "integer", nullable: true),
                    EncounterDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ChiefComplaint = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    HistoryOfPresentIllness = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    PastMedicalHistory = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    FamilyHistory = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    SocialHistory = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    ExaminationFindings = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    Assessment = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    TreatmentPlan = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    FollowUpAdvice = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    FollowUpDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    FinalizedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    FinalizedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    AmendmentReason = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hms_encounters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_hms_encounters_hms_appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "hms_appointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_hms_encounters_hms_doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "hms_doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_hms_encounters_patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "hms_queue_tokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    BranchId = table.Column<int>(type: "integer", nullable: true),
                    AppointmentId = table.Column<int>(type: "integer", nullable: false),
                    DoctorId = table.Column<int>(type: "integer", nullable: false),
                    PatientId = table.Column<int>(type: "integer", nullable: false),
                    QueueDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    TokenNumber = table.Column<int>(type: "integer", nullable: false),
                    TokenDisplay = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Priority = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    PriorityReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    EnqueuedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CalledAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    InConsultationAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    CalledByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hms_queue_tokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_hms_queue_tokens_hms_appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "hms_appointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "patient_allergy_compositions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PatientAllergyId = table.Column<int>(type: "integer", nullable: false),
                    CompositionId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_patient_allergy_compositions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_patient_allergy_compositions_compositions_CompositionId",
                        column: x => x.CompositionId,
                        principalTable: "compositions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_patient_allergy_compositions_patient_allergies_PatientAller~",
                        column: x => x.PatientAllergyId,
                        principalTable: "patient_allergies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "item_closing_stock_by_fiscal_year",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    item_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    closing_stock = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false, defaultValue: 0m),
                    closing_stock_value = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    purchase_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    sales_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_item_closing_stock_by_fiscal_year", x => x.id);
                    table.ForeignKey(
                        name: "FK_item_closing_stock_by_fiscal_year_Companies_company_id",
                        column: x => x.company_id,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_item_closing_stock_by_fiscal_year_FiscalYears_fiscal_year_id",
                        column: x => x.fiscal_year_id,
                        principalTable: "FiscalYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_item_closing_stock_by_fiscal_year_items_item_id",
                        column: x => x.item_id,
                        principalTable: "items",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "item_compositions",
                columns: table => new
                {
                    item_id = table.Column<Guid>(type: "uuid", nullable: false),
                    composition_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_item_compositions", x => new { x.item_id, x.composition_id });
                    table.ForeignKey(
                        name: "FK_item_compositions_compositions_composition_id",
                        column: x => x.composition_id,
                        principalTable: "compositions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_item_compositions_items_item_id",
                        column: x => x.item_id,
                        principalTable: "items",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "item_initial_opening_stocks",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    item_id = table.Column<Guid>(type: "uuid", nullable: false),
                    initial_fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: true),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    opening_stock = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false, defaultValue: 0m),
                    opening_stock_value = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    purchase_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    sales_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_item_initial_opening_stocks", x => x.id);
                    table.ForeignKey(
                        name: "FK_item_initial_opening_stocks_Companies_company_id",
                        column: x => x.company_id,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_item_initial_opening_stocks_FiscalYears_initial_fiscal_year~",
                        column: x => x.initial_fiscal_year_id,
                        principalTable: "FiscalYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_item_initial_opening_stocks_items_item_id",
                        column: x => x.item_id,
                        principalTable: "items",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "item_opening_stock_by_fiscal_year",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    item_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: false),
                    opening_stock = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false, defaultValue: 0m),
                    opening_stock_value = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    purchase_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    sales_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_item_opening_stock_by_fiscal_year", x => x.id);
                    table.ForeignKey(
                        name: "FK_item_opening_stock_by_fiscal_year_Companies_company_id",
                        column: x => x.company_id,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_item_opening_stock_by_fiscal_year_FiscalYears_fiscal_year_id",
                        column: x => x.fiscal_year_id,
                        principalTable: "FiscalYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_item_opening_stock_by_fiscal_year_items_item_id",
                        column: x => x.item_id,
                        principalTable: "items",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CreditNoteEntries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreditNoteId = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    EntryType = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    LineNumber = table.Column<int>(type: "integer", nullable: false),
                    ReferenceNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CreditNoteEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CreditNoteEntries_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CreditNoteEntries_CreditNotes_CreditNoteId",
                        column: x => x.CreditNoteId,
                        principalTable: "CreditNotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DebitNoteEntries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DebitNoteId = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    EntryType = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    LineNumber = table.Column<int>(type: "integer", nullable: false),
                    ReferenceNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DebitNoteEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DebitNoteEntries_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DebitNoteEntries_DebitNotes_DebitNoteId",
                        column: x => x.DebitNoteId,
                        principalTable: "DebitNotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "JournalEntries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    JournalVoucherId = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    EntryType = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    LineNumber = table.Column<int>(type: "integer", nullable: false),
                    ReferenceNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JournalEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JournalEntries_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JournalEntries_JournalVouchers_JournalVoucherId",
                        column: x => x.JournalVoucherId,
                        principalTable: "JournalVouchers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PaymentEntries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PaymentId = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    EntryType = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    InstType = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
                    BankAcc = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    InstNo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ReferenceNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    AccountGroupId = table.Column<Guid>(type: "uuid", nullable: true),
                    LineNumber = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentEntries_AccountGroups_AccountGroupId",
                        column: x => x.AccountGroupId,
                        principalTable: "AccountGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PaymentEntries_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PaymentEntries_Payments_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "Payments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReceiptEntries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ReceiptId = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    EntryType = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    InstType = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
                    BankAcc = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    InstNo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ReferenceNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceiptEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReceiptEntries_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReceiptEntries_Receipts_ReceiptId",
                        column: x => x.ReceiptId,
                        principalTable: "Receipts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "purchase_bills",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    first_printed = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    print_count = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    purchase_sales_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    original_copies = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bill_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    party_bill_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    vat_account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    purchase_account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    round_off_account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: true),
                    settings_id = table.Column<Guid>(type: "uuid", nullable: true),
                    fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sub_total = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    non_vat_purchase = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    taxable_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    total_cc_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    discount_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    discount_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    vat_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false, defaultValue: 13m),
                    vat_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    total_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    is_vat_exempt = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    is_vat_all = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    round_off_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    payment_mode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    TransactionDateNepali = table.Column<string>(type: "text", nullable: true),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    transaction_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    is_import = table.Column<bool>(type: "boolean", nullable: false),
                    import_country = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    import_declaration_no = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    declaration_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    port_of_loading = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    port_of_discharge = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    vessel_or_flight_no = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    shipping_bill_no = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    foreign_currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    foreign_cif_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    exchange_rate = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: true),
                    cif_value = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    claim_import_vat = table.Column<bool>(type: "boolean", nullable: false),
                    ItemId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_purchase_bills", x => x.id);
                    table.ForeignKey(
                        name: "FK_purchase_bills_Accounts_account_id",
                        column: x => x.account_id,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_purchase_bills_Accounts_purchase_account_id",
                        column: x => x.purchase_account_id,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_purchase_bills_Accounts_round_off_account_id",
                        column: x => x.round_off_account_id,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_purchase_bills_Accounts_vat_account_id",
                        column: x => x.vat_account_id,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_purchase_bills_Companies_company_id",
                        column: x => x.company_id,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_purchase_bills_FiscalYears_fiscal_year_id",
                        column: x => x.fiscal_year_id,
                        principalTable: "FiscalYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_purchase_bills_Settings_settings_id",
                        column: x => x.settings_id,
                        principalTable: "Settings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_purchase_bills_Units_unit_id",
                        column: x => x.unit_id,
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_purchase_bills_Users_user_id",
                        column: x => x.user_id,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_purchase_bills_items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "items",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "purchase_returns",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    first_printed = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    print_count = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    purchase_sales_return_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    original_copies = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bill_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    party_bill_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    settings_id = table.Column<Guid>(type: "uuid", nullable: true),
                    fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sub_total = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    non_vat_purchase_return = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    taxable_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    discount_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    discount_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    vat_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false, defaultValue: 13m),
                    vat_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    total_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    total_cc_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    is_vat_exempt = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    is_vat_all = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    round_off_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    payment_mode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    transaction_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    TransactionDateNepali = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    ItemId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_purchase_returns", x => x.id);
                    table.ForeignKey(
                        name: "FK_purchase_returns_Accounts_account_id",
                        column: x => x.account_id,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_purchase_returns_Companies_company_id",
                        column: x => x.company_id,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_purchase_returns_FiscalYears_fiscal_year_id",
                        column: x => x.fiscal_year_id,
                        principalTable: "FiscalYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_purchase_returns_Settings_settings_id",
                        column: x => x.settings_id,
                        principalTable: "Settings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_purchase_returns_Users_user_id",
                        column: x => x.user_id,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_purchase_returns_items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "items",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "sales_bills",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    first_printed = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    print_count = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    purchase_sales_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    original_copies = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bill_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    cash_account = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    cash_account_address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    cash_account_pan = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    cash_account_email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    cash_account_phone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    settings_id = table.Column<Guid>(type: "uuid", nullable: true),
                    fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sub_total = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    non_vat_sales = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    taxable_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    discount_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    discount_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    vat_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false, defaultValue: 13m),
                    vat_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    is_vat_exempt = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    is_vat_all = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    round_off_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    payment_mode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    cash_settlement_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    cash_received_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    cash_remaining_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    cash_settlement_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    cash_settlement_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cash_settlement_remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    cash_tendered_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    cash_change_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    transaction_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    TransactionDateNepali = table.Column<string>(type: "text", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    ItemId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sales_bills", x => x.id);
                    table.ForeignKey(
                        name: "FK_sales_bills_Accounts_account_id",
                        column: x => x.account_id,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_sales_bills_Companies_company_id",
                        column: x => x.company_id,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sales_bills_FiscalYears_fiscal_year_id",
                        column: x => x.fiscal_year_id,
                        principalTable: "FiscalYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sales_bills_Settings_settings_id",
                        column: x => x.settings_id,
                        principalTable: "Settings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_sales_bills_Users_user_id",
                        column: x => x.user_id,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sales_bills_items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "items",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "sales_quotations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    purchase_sales_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bill_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    settings_id = table.Column<Guid>(type: "uuid", nullable: true),
                    fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sub_total = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    non_vat_sales = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    taxable_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    discount_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    discount_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    vat_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    vat_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    is_vat_exempt = table.Column<bool>(type: "boolean", nullable: false),
                    is_vat_all = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    round_off_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    payment_mode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    TransactionDateNepali = table.Column<string>(type: "text", nullable: true),
                    transaction_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sales_quotations", x => x.id);
                    table.ForeignKey(
                        name: "FK_sales_quotations_Accounts_account_id",
                        column: x => x.account_id,
                        principalTable: "Accounts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_sales_quotations_Companies_company_id",
                        column: x => x.company_id,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_sales_quotations_FiscalYears_fiscal_year_id",
                        column: x => x.fiscal_year_id,
                        principalTable: "FiscalYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_sales_quotations_Settings_settings_id",
                        column: x => x.settings_id,
                        principalTable: "Settings",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_sales_quotations_Users_user_id",
                        column: x => x.user_id,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "stock_adjustment_items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    stock_adjustment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    item_id = table.Column<Guid>(type: "uuid", nullable: false),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    quantity = table.Column<decimal>(type: "numeric", nullable: false),
                    batch_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    expiry_date = table.Column<DateOnly>(type: "date", nullable: true),
                    pu_price = table.Column<decimal>(type: "numeric", nullable: false),
                    reason = table.Column<string[]>(type: "text[]", nullable: false),
                    vat_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_stock_adjustment_items", x => x.id);
                    table.ForeignKey(
                        name: "FK_stock_adjustment_items_Units_unit_id",
                        column: x => x.unit_id,
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_stock_adjustment_items_items_item_id",
                        column: x => x.item_id,
                        principalTable: "items",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_stock_adjustment_items_stock_adjustments_stock_adjustment_id",
                        column: x => x.stock_adjustment_id,
                        principalTable: "stock_adjustments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DeviceAuditLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DeviceId = table.Column<Guid>(type: "uuid", nullable: true),
                    UserId = table.Column<Guid>(type: "uuid", nullable: true),
                    Action = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    IpAddress = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    UserAgent = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Details = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeviceAuditLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeviceAuditLogs_UserDevices_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "UserDevices",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DeviceAuditLogs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "hms_encounter_diagnoses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EncounterId = table.Column<int>(type: "integer", nullable: false),
                    DiagnosisCodeId = table.Column<int>(type: "integer", nullable: true),
                    Code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    System = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Certainty = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    OnsetDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hms_encounter_diagnoses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_hms_encounter_diagnoses_hms_diagnosis_codes_DiagnosisCodeId",
                        column: x => x.DiagnosisCodeId,
                        principalTable: "hms_diagnosis_codes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_hms_encounter_diagnoses_hms_encounters_EncounterId",
                        column: x => x.EncounterId,
                        principalTable: "hms_encounters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "hms_prescriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    EncounterId = table.Column<int>(type: "integer", nullable: false),
                    PatientId = table.Column<int>(type: "integer", nullable: false),
                    DoctorId = table.Column<int>(type: "integer", nullable: false),
                    PrescriptionNumber = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    PrescribedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    DiagnosisSummary = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Advice = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    FollowUpInstructions = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    FinalizedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    FinalizedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    DigitalSignatureHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    IsPrinted = table.Column<bool>(type: "boolean", nullable: false),
                    PrintedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hms_prescriptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_hms_prescriptions_hms_doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "hms_doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_hms_prescriptions_hms_encounters_EncounterId",
                        column: x => x.EncounterId,
                        principalTable: "hms_encounters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_hms_prescriptions_patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "hms_vital_signs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EncounterId = table.Column<int>(type: "integer", nullable: false),
                    SystolicBP = table.Column<int>(type: "integer", nullable: true),
                    DiastolicBP = table.Column<int>(type: "integer", nullable: true),
                    Pulse = table.Column<int>(type: "integer", nullable: true),
                    Temperature = table.Column<decimal>(type: "numeric", nullable: true),
                    RespiratoryRate = table.Column<int>(type: "integer", nullable: true),
                    SpO2 = table.Column<int>(type: "integer", nullable: true),
                    HeightCm = table.Column<decimal>(type: "numeric", nullable: true),
                    WeightKg = table.Column<decimal>(type: "numeric", nullable: true),
                    Bmi = table.Column<decimal>(type: "numeric", nullable: true),
                    RecordedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hms_vital_signs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_hms_vital_signs_hms_encounters_EncounterId",
                        column: x => x.EncounterId,
                        principalTable: "hms_encounters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "purchase_bill_import_components",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    purchase_bill_id = table.Column<Guid>(type: "uuid", nullable: false),
                    component_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    basis_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    is_capitalized = table.Column<bool>(type: "boolean", nullable: false),
                    is_vat_credited = table.Column<bool>(type: "boolean", nullable: false),
                    remarks = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_purchase_bill_import_components", x => x.id);
                    table.ForeignKey(
                        name: "FK_purchase_bill_import_components_import_cost_components_comp~",
                        column: x => x.component_id,
                        principalTable: "import_cost_components",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_purchase_bill_import_components_purchase_bills_purchase_bil~",
                        column: x => x.purchase_bill_id,
                        principalTable: "purchase_bills",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "purchase_bill_items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    purchase_bill_id = table.Column<Guid>(type: "uuid", nullable: false),
                    item_id = table.Column<Guid>(type: "uuid", nullable: false),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ws_unit = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: true),
                    quantity = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false),
                    bonus = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: true),
                    alt_bonus = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: true),
                    price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    pu_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    discount_percentage_per_item = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false, defaultValue: 0m),
                    discount_amount_per_item = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    net_pu_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    cc_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false, defaultValue: 0m),
                    item_cc_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    mrp = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    alt_mrp = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    margin_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false, defaultValue: 0m),
                    currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    alt_quantity = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: true),
                    alt_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    alt_pu_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    batch_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    expiry_date = table.Column<DateOnly>(type: "date", nullable: true),
                    vat_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    unique_uuid = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    TransactionDateNepali = table.Column<string>(type: "text", nullable: true),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    transaction_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    landed_cost_per_unit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    cif_value_per_item = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    customs_duty_per_item = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    excise_duty_per_item = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    import_vat_per_item = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    weight_kg_per_item = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: true),
                    hs_code_per_item = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_purchase_bill_items", x => x.id);
                    table.CheckConstraint("CK_PurchaseBillItem_VatStatus", "vat_status IN ('13', 'vatExempt')");
                    table.ForeignKey(
                        name: "FK_purchase_bill_items_Units_unit_id",
                        column: x => x.unit_id,
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_purchase_bill_items_items_item_id",
                        column: x => x.item_id,
                        principalTable: "items",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_purchase_bill_items_purchase_bills_purchase_bill_id",
                        column: x => x.purchase_bill_id,
                        principalTable: "purchase_bills",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "purchase_return_items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    purchase_return_id = table.Column<Guid>(type: "uuid", nullable: false),
                    item_id = table.Column<Guid>(type: "uuid", nullable: false),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ws_unit = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: true),
                    quantity = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: true),
                    bonus = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: true),
                    bill_quantity = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false),
                    actual_quantity = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false),
                    price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    pu_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    discount_percentage_per_item = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    discount_amount_per_item = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    net_pu_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    mrp = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    margin_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false, defaultValue: 0m),
                    cc_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    item_cc_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    main_unit_pu_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    alt_quantity = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: true),
                    alt_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    alt_pu_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    batch_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    expiry_date = table.Column<DateOnly>(type: "date", nullable: true),
                    vat_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    unique_uuid = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    purchase_bill_id = table.Column<Guid>(type: "uuid", nullable: true),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    TransactionDateNepali = table.Column<string>(type: "text", nullable: true),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    transaction_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_purchase_return_items", x => x.id);
                    table.CheckConstraint("CK_PurchaseReturnItem_VatStatus", "vat_status IN ('13', 'vatExempt')");
                    table.ForeignKey(
                        name: "FK_purchase_return_items_Units_unit_id",
                        column: x => x.unit_id,
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_purchase_return_items_items_item_id",
                        column: x => x.item_id,
                        principalTable: "items",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_purchase_return_items_purchase_bills_purchase_bill_id",
                        column: x => x.purchase_bill_id,
                        principalTable: "purchase_bills",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_purchase_return_items_purchase_returns_purchase_return_id",
                        column: x => x.purchase_return_id,
                        principalTable: "purchase_returns",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "sales_bill_items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    sales_bill_id = table.Column<Guid>(type: "uuid", nullable: false),
                    item_id = table.Column<Guid>(type: "uuid", nullable: false),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    quantity = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false),
                    price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    pu_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    mrp = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    net_pu_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    discount_percentage_per_item = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    discount_amount_per_item = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    net_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    batch_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    expiry_date = table.Column<DateOnly>(type: "date", nullable: true),
                    margin_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    vat_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    unique_uuid = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    purchase_bill_id = table.Column<Guid>(type: "uuid", nullable: true),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    TransactionDateNepali = table.Column<string>(type: "text", nullable: true),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    transaction_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sales_bill_items", x => x.id);
                    table.ForeignKey(
                        name: "FK_sales_bill_items_Units_unit_id",
                        column: x => x.unit_id,
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sales_bill_items_items_item_id",
                        column: x => x.item_id,
                        principalTable: "items",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sales_bill_items_sales_bills_sales_bill_id",
                        column: x => x.sales_bill_id,
                        principalTable: "sales_bills",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "sales_returns",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    company_id = table.Column<Guid>(type: "uuid", nullable: false),
                    first_printed = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    print_count = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    original_sales_bill_id = table.Column<Guid>(type: "uuid", nullable: true),
                    original_sales_bill_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    purchase_sales_return_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    original_copies = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bill_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    account_id = table.Column<Guid>(type: "uuid", nullable: true),
                    cash_account = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    cash_account_address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    cash_account_pan = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    cash_account_email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    cash_account_phone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: true),
                    settings_id = table.Column<Guid>(type: "uuid", nullable: true),
                    fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sub_total = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    non_vat_sales_return = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    taxable_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    discount_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    discount_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    vat_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false, defaultValue: 13m),
                    vat_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    total_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    is_vat_exempt = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    is_vat_all = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    round_off_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    payment_mode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    quantity = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: true),
                    price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    TransactionDateNepali = table.Column<string>(type: "text", nullable: true),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    transaction_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    ItemId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sales_returns", x => x.id);
                    table.ForeignKey(
                        name: "FK_sales_returns_Accounts_account_id",
                        column: x => x.account_id,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_sales_returns_Companies_company_id",
                        column: x => x.company_id,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sales_returns_FiscalYears_fiscal_year_id",
                        column: x => x.fiscal_year_id,
                        principalTable: "FiscalYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sales_returns_Settings_settings_id",
                        column: x => x.settings_id,
                        principalTable: "Settings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_sales_returns_Units_unit_id",
                        column: x => x.unit_id,
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_sales_returns_Users_user_id",
                        column: x => x.user_id,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sales_returns_items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "items",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_sales_returns_sales_bills_original_sales_bill_id",
                        column: x => x.original_sales_bill_id,
                        principalTable: "sales_bills",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "sales_quotation_items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    sales_quotation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    item_id = table.Column<Guid>(type: "uuid", nullable: false),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ws_unit = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: true),
                    quantity = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false),
                    price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    vat_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    unique_uuid = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    PuPrice = table.Column<decimal>(type: "numeric", nullable: true),
                    discount_percentage_per_item = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    discount_amount_per_item = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sales_quotation_items", x => x.id);
                    table.ForeignKey(
                        name: "FK_sales_quotation_items_Units_unit_id",
                        column: x => x.unit_id,
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_sales_quotation_items_items_item_id",
                        column: x => x.item_id,
                        principalTable: "items",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_sales_quotation_items_sales_quotations_sales_quotation_id",
                        column: x => x.sales_quotation_id,
                        principalTable: "sales_quotations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "hms_prescription_items",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PrescriptionId = table.Column<int>(type: "integer", nullable: false),
                    MedicationId = table.Column<int>(type: "integer", nullable: false),
                    DrugName = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    GenericName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Strength = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Form = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Dose = table.Column<decimal>(type: "numeric", nullable: false),
                    DoseUnit = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Route = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Frequency = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FrequencyPerDay = table.Column<int>(type: "integer", nullable: true),
                    Timing = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    DurationDays = table.Column<int>(type: "integer", nullable: false),
                    QuantityToDispense = table.Column<decimal>(type: "numeric", nullable: true),
                    StartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    EndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    Instructions = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsPrn = table.Column<bool>(type: "boolean", nullable: false),
                    PrnReason = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    AllergyOverride = table.Column<bool>(type: "boolean", nullable: false),
                    AllergyOverrideReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hms_prescription_items", x => x.Id);
                    table.ForeignKey(
                        name: "FK_hms_prescription_items_hms_medications_MedicationId",
                        column: x => x.MedicationId,
                        principalTable: "hms_medications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_hms_prescription_items_hms_prescriptions_PrescriptionId",
                        column: x => x.PrescriptionId,
                        principalTable: "hms_prescriptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "purchase_bill_item_import_components",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    purchase_bill_item_id = table.Column<Guid>(type: "uuid", nullable: false),
                    component_id = table.Column<Guid>(type: "uuid", nullable: false),
                    allocated_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_purchase_bill_item_import_components", x => x.id);
                    table.ForeignKey(
                        name: "FK_purchase_bill_item_import_components_import_cost_components~",
                        column: x => x.component_id,
                        principalTable: "import_cost_components",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_purchase_bill_item_import_components_purchase_bill_items_pu~",
                        column: x => x.purchase_bill_item_id,
                        principalTable: "purchase_bill_items",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "sales_return_items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    sales_return_id = table.Column<Guid>(type: "uuid", nullable: false),
                    item_id = table.Column<Guid>(type: "uuid", nullable: false),
                    unit_id = table.Column<Guid>(type: "uuid", nullable: false),
                    quantity = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false),
                    price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    net_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    pu_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    margin_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    mrp = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    discount_percentage_per_item = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false, defaultValue: 0m),
                    discount_amount_per_item = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    net_pu_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    batch_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    expiry_date = table.Column<DateOnly>(type: "date", nullable: true),
                    vat_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    unique_uuid = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    TransactionDateNepali = table.Column<string>(type: "text", nullable: true),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    transaction_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sales_return_items", x => x.id);
                    table.CheckConstraint("CK_SalesReturnItem_VatStatus", "vat_status IN ('13', 'vatExempt')");
                    table.ForeignKey(
                        name: "FK_sales_return_items_Units_unit_id",
                        column: x => x.unit_id,
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sales_return_items_items_item_id",
                        column: x => x.item_id,
                        principalTable: "items",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sales_return_items_sales_returns_sales_return_id",
                        column: x => x.sales_return_id,
                        principalTable: "sales_returns",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "stock_entries",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    item_id = table.Column<Guid>(type: "uuid", nullable: false),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    ws_unit = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: true),
                    quantity = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false),
                    bill_quantity = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false),
                    actual_quantity = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: false),
                    bonus = table.Column<decimal>(type: "numeric(10,3)", precision: 10, scale: 3, nullable: true),
                    batch_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, defaultValue: "XXX"),
                    expiry_date = table.Column<DateOnly>(type: "date", nullable: false),
                    price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    net_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    pu_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    cc_percentage = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    item_cc_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    discount_percentage_per_item = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false, defaultValue: 0m),
                    discount_amount_per_item = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    net_pu_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    main_unit_pu_price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    mrp = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    margin_percentage = table.Column<decimal>(type: "numeric(10,4)", precision: 10, scale: 4, nullable: false, defaultValue: 0m),
                    currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    fiscal_year_id = table.Column<Guid>(type: "uuid", nullable: true),
                    unique_uuid = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    purchase_bill_id = table.Column<Guid>(type: "uuid", nullable: true),
                    sales_return_bill_id = table.Column<Guid>(type: "uuid", nullable: true),
                    expiry_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "safe"),
                    days_until_expiry = table.Column<int>(type: "integer", nullable: false, defaultValue: 730),
                    store_id = table.Column<Guid>(type: "uuid", nullable: true),
                    rack_id = table.Column<Guid>(type: "uuid", nullable: true),
                    source_transfer_from_store_id = table.Column<Guid>(type: "uuid", nullable: true),
                    source_transfer_original_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    source_transfer_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    updated_at = table.Column<DateTime>(type: "timestamp without time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_stock_entries", x => x.id);
                    table.ForeignKey(
                        name: "FK_stock_entries_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_stock_entries_FiscalYears_fiscal_year_id",
                        column: x => x.fiscal_year_id,
                        principalTable: "FiscalYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_stock_entries_Racks_rack_id",
                        column: x => x.rack_id,
                        principalTable: "Racks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_stock_entries_Stores_store_id",
                        column: x => x.store_id,
                        principalTable: "Stores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_stock_entries_items_item_id",
                        column: x => x.item_id,
                        principalTable: "items",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_stock_entries_purchase_bills_purchase_bill_id",
                        column: x => x.purchase_bill_id,
                        principalTable: "purchase_bills",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_stock_entries_sales_returns_sales_return_bill_id",
                        column: x => x.sales_return_bill_id,
                        principalTable: "sales_returns",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "Transactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountId = table.Column<Guid>(type: "uuid", nullable: true),
                    PurchaseBillId = table.Column<Guid>(type: "uuid", nullable: true),
                    PurchaseReturnBillId = table.Column<Guid>(type: "uuid", nullable: true),
                    SalesBillId = table.Column<Guid>(type: "uuid", nullable: true),
                    SalesReturnBillId = table.Column<Guid>(type: "uuid", nullable: true),
                    JournalBillId = table.Column<Guid>(type: "uuid", nullable: true),
                    DebitNoteId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreditNoteId = table.Column<Guid>(type: "uuid", nullable: true),
                    PaymentAccountId = table.Column<Guid>(type: "uuid", nullable: true),
                    ReceiptAccountId = table.Column<Guid>(type: "uuid", nullable: true),
                    Type = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    IsType = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true),
                    BillNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    PartyBillNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    TotalDebit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalCredit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    taxable_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    non_taxable_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    VatPercentage = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    VatAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    round_off_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    PaymentMode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    InstType = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    BankAcc = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    InstNo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    PurchaseSalesType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    PurchaseSalesReturnType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    PaymentReceiptType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    JournalAccountType = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    JournalAccountDrCrType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    DrCrNoteAccountType = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    DrCrNoteAccountTypes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    PaymentAccountId2 = table.Column<Guid>(type: "uuid", nullable: true),
                    ReceiptAccountId2 = table.Column<Guid>(type: "uuid", nullable: true),
                    DebitAccountId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreditAccountId = table.Column<Guid>(type: "uuid", nullable: true),
                    FiscalYearId = table.Column<Guid>(type: "uuid", nullable: false),
                    date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    transaction_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    NepaliDate = table.Column<string>(type: "text", nullable: true),
                    TransactionDateNepali = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cash_settlement_status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    cash_settlement_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    cash_settlement_date = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    cash_settlement_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    cash_settlement_remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Transactions_Accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transactions_Accounts_CreditAccountId",
                        column: x => x.CreditAccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transactions_Accounts_DebitAccountId",
                        column: x => x.DebitAccountId,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transactions_Accounts_PaymentAccountId2",
                        column: x => x.PaymentAccountId2,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transactions_Accounts_ReceiptAccountId2",
                        column: x => x.ReceiptAccountId2,
                        principalTable: "Accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transactions_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transactions_CreditNotes_CreditNoteId",
                        column: x => x.CreditNoteId,
                        principalTable: "CreditNotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transactions_DebitNotes_DebitNoteId",
                        column: x => x.DebitNoteId,
                        principalTable: "DebitNotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transactions_FiscalYears_FiscalYearId",
                        column: x => x.FiscalYearId,
                        principalTable: "FiscalYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transactions_JournalVouchers_JournalBillId",
                        column: x => x.JournalBillId,
                        principalTable: "JournalVouchers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transactions_Payments_PaymentAccountId",
                        column: x => x.PaymentAccountId,
                        principalTable: "Payments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transactions_Receipts_ReceiptAccountId",
                        column: x => x.ReceiptAccountId,
                        principalTable: "Receipts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transactions_Users_cash_settlement_user_id",
                        column: x => x.cash_settlement_user_id,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Transactions_purchase_bills_PurchaseBillId",
                        column: x => x.PurchaseBillId,
                        principalTable: "purchase_bills",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transactions_purchase_returns_PurchaseReturnBillId",
                        column: x => x.PurchaseReturnBillId,
                        principalTable: "purchase_returns",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transactions_sales_bills_SalesBillId",
                        column: x => x.SalesBillId,
                        principalTable: "sales_bills",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Transactions_sales_returns_SalesReturnBillId",
                        column: x => x.SalesReturnBillId,
                        principalTable: "sales_returns",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "transaction_items",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TransactionId = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemId = table.Column<Guid>(type: "uuid", nullable: true),
                    UnitId = table.Column<Guid>(type: "uuid", nullable: true),
                    WSUnit = table.Column<int>(type: "integer", nullable: true),
                    Quantity = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: true),
                    Bonus = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: true),
                    Price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    PuPrice = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    DiscountPercentagePerItem = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    DiscountAmountPerItem = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    NetPuPrice = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    taxable_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    VatPercentage = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    VatAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    Debit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Credit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_transaction_items", x => x.Id);
                    table.ForeignKey(
                        name: "FK_transaction_items_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalTable: "Transactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_transaction_items_Units_UnitId",
                        column: x => x.UnitId,
                        principalTable: "Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_transaction_items_items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "items",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AccountGroups_CompanyId",
                table: "AccountGroups",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountGroups_Name_CompanyId",
                table: "AccountGroups",
                columns: new[] { "Name", "CompanyId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AccountGroups_original_fiscal_year_id",
                table: "AccountGroups",
                column: "original_fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_AccountGroupsId",
                table: "Accounts",
                column: "AccountGroupsId");

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_CompanyId_UniqueNumber",
                table: "Accounts",
                columns: new[] { "CompanyId", "UniqueNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_Name_CompanyId",
                table: "Accounts",
                columns: new[] { "Name", "CompanyId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_original_fiscal_year_id",
                table: "Accounts",
                column: "original_fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_AccountShareToken_Account_Active",
                table: "AccountShareTokens",
                columns: new[] { "AccountId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_AccountShareToken_AccountId",
                table: "AccountShareTokens",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_AccountShareToken_Token",
                table: "AccountShareTokens",
                column: "Token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_CompanyId",
                table: "Attendances",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_UserId",
                table: "Attendances",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_Action",
                table: "AuditLogs",
                column: "Action");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_BillNumber",
                table: "AuditLogs",
                column: "BillNumber");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_CompanyId",
                table: "AuditLogs",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_CreatedAt",
                table: "AuditLogs",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_CreatedAt_CompanyId",
                table: "AuditLogs",
                columns: new[] { "CreatedAt", "CompanyId" });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_EntityId",
                table: "AuditLogs",
                column: "EntityId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_EntityType",
                table: "AuditLogs",
                column: "EntityType");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserId",
                table: "AuditLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserId_CreatedAt",
                table: "AuditLogs",
                columns: new[] { "UserId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_BackupHistories_BackupDate",
                table: "BackupHistories",
                column: "BackupDate");

            migrationBuilder.CreateIndex(
                name: "IX_BackupHistories_CompanyId",
                table: "BackupHistories",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_BackupHistories_UserId",
                table: "BackupHistories",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_barcode_preferences_user_id",
                table: "barcode_preferences",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_BillCounters_CompanyId_FiscalYearId_TransactionType",
                table: "BillCounters",
                columns: new[] { "CompanyId", "FiscalYearId", "TransactionType" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BillCounters_FiscalYearId",
                table: "BillCounters",
                column: "FiscalYearId");

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterCreditNote_CreditNoteId",
                table: "cash_counter_credit_notes",
                column: "credit_note_id");

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterCreditNote_Session_CreditNote",
                table: "cash_counter_credit_notes",
                columns: new[] { "session_id", "credit_note_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterCreditNote_SessionId",
                table: "cash_counter_credit_notes",
                column: "session_id");

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterDebitNote_DebitNoteId",
                table: "cash_counter_debit_notes",
                column: "debit_note_id");

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterDebitNote_Session_DebitNote",
                table: "cash_counter_debit_notes",
                columns: new[] { "session_id", "debit_note_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterDebitNote_SessionId",
                table: "cash_counter_debit_notes",
                column: "session_id");

            migrationBuilder.CreateIndex(
                name: "IX_cash_counter_denominations_session_id",
                table: "cash_counter_denominations",
                column: "session_id");

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterJournalVoucher_JournalVoucherId",
                table: "cash_counter_journal_vouchers",
                column: "journal_voucher_id");

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterJournalVoucher_Session_JournalVoucher",
                table: "cash_counter_journal_vouchers",
                columns: new[] { "session_id", "journal_voucher_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterJournalVoucher_SessionId",
                table: "cash_counter_journal_vouchers",
                column: "session_id");

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterPayment_PaymentId",
                table: "cash_counter_payments",
                column: "payment_id");

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterPayment_Session_Payment",
                table: "cash_counter_payments",
                columns: new[] { "session_id", "payment_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterPayment_SessionId",
                table: "cash_counter_payments",
                column: "session_id");

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterPurchaseBill_PurchaseBillId",
                table: "cash_counter_purchase_bills",
                column: "purchase_bill_id");

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterPurchaseBill_Session_PurchaseBill",
                table: "cash_counter_purchase_bills",
                columns: new[] { "session_id", "purchase_bill_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterPurchaseBill_SessionId",
                table: "cash_counter_purchase_bills",
                column: "session_id");

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterPurchaseReturn_PurchaseReturnId",
                table: "cash_counter_purchase_returns",
                column: "purchase_return_id");

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterPurchaseReturn_Session_PurchaseReturn",
                table: "cash_counter_purchase_returns",
                columns: new[] { "session_id", "purchase_return_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterPurchaseReturn_SessionId",
                table: "cash_counter_purchase_returns",
                column: "session_id");

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterReceipt_ReceiptId",
                table: "cash_counter_receipts",
                column: "receipt_id");

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterReceipt_Session_Receipt",
                table: "cash_counter_receipts",
                columns: new[] { "session_id", "receipt_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterReceipt_SessionId",
                table: "cash_counter_receipts",
                column: "session_id");

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterSalesBill_SalesBillId",
                table: "cash_counter_sales_bills",
                column: "sales_bill_id");

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterSalesBill_Session_SalesBill",
                table: "cash_counter_sales_bills",
                columns: new[] { "session_id", "sales_bill_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterSalesBill_SessionId",
                table: "cash_counter_sales_bills",
                column: "session_id");

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterSalesReturn_SalesReturnId",
                table: "cash_counter_sales_returns",
                column: "sales_return_id");

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterSalesReturn_Session_SalesReturn",
                table: "cash_counter_sales_returns",
                columns: new[] { "session_id", "sales_return_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CashCounterSalesReturn_SessionId",
                table: "cash_counter_sales_returns",
                column: "session_id");

            migrationBuilder.CreateIndex(
                name: "IX_cash_counter_sessions_company_id",
                table: "cash_counter_sessions",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_cash_counter_sessions_fiscal_year_id",
                table: "cash_counter_sessions",
                column: "fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_cash_counter_sessions_user_id",
                table: "cash_counter_sessions",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_cash_counter_transactions_session_id",
                table: "cash_counter_transactions",
                column: "session_id");

            migrationBuilder.CreateIndex(
                name: "IX_cash_counter_transactions_user_id",
                table: "cash_counter_transactions",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_fiscal_year_id",
                table: "Categories",
                column: "fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name_CompanyId",
                table: "Categories",
                columns: new[] { "Name", "CompanyId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Categories_original_fiscal_year_id",
                table: "Categories",
                column: "original_fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_Category_Company_UniqueNumber",
                table: "Categories",
                columns: new[] { "CompanyId", "UniqueNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClosingBalanceByFiscalYear_AccountId",
                table: "ClosingBalanceByFiscalYear",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_ClosingBalanceByFiscalYear_CompanyId",
                table: "ClosingBalanceByFiscalYear",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ClosingBalanceByFiscalYear_FiscalYearId",
                table: "ClosingBalanceByFiscalYear",
                column: "FiscalYearId");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_Name",
                table: "Companies",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Companies_OwnerId",
                table: "Companies",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyUsers_CompanyId",
                table: "CompanyUsers",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Composition_Company",
                table: "compositions",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_Composition_Company_UniqueNumber",
                table: "compositions",
                columns: new[] { "company_id", "unique_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_compositions_fiscal_year_id",
                table: "compositions",
                column: "fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_compositions_name_company_id",
                table: "compositions",
                columns: new[] { "name", "company_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_compositions_original_fiscal_year_id",
                table: "compositions",
                column: "original_fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_CreditNoteEntries_AccountId",
                table: "CreditNoteEntries",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_CreditNoteEntries_CreatedAt",
                table: "CreditNoteEntries",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_CreditNoteEntries_CreditNoteId_AccountId_EntryType",
                table: "CreditNoteEntries",
                columns: new[] { "CreditNoteId", "AccountId", "EntryType" });

            migrationBuilder.CreateIndex(
                name: "IX_CreditNoteEntries_EntryType_Amount",
                table: "CreditNoteEntries",
                columns: new[] { "EntryType", "Amount" });

            migrationBuilder.CreateIndex(
                name: "IX_CreditNoteEntries_LineNumber",
                table: "CreditNoteEntries",
                column: "LineNumber");

            migrationBuilder.CreateIndex(
                name: "IX_CreditNoteEntries_Note_Type",
                table: "CreditNoteEntries",
                columns: new[] { "CreditNoteId", "EntryType" });

            migrationBuilder.CreateIndex(
                name: "IX_CreditNoteEntries_UpdatedAt",
                table: "CreditNoteEntries",
                column: "UpdatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_CreditNotes_BillNumber",
                table: "CreditNotes",
                column: "BillNumber");

            migrationBuilder.CreateIndex(
                name: "IX_CreditNotes_BillNumber_CompanyId_FiscalYearId",
                table: "CreditNotes",
                columns: new[] { "BillNumber", "CompanyId", "FiscalYearId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CreditNotes_CompanyId_FiscalYearId_BillNumber",
                table: "CreditNotes",
                columns: new[] { "CompanyId", "FiscalYearId", "BillNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_CreditNotes_CompanyId_FiscalYearId_date",
                table: "CreditNotes",
                columns: new[] { "CompanyId", "FiscalYearId", "date" });

            migrationBuilder.CreateIndex(
                name: "IX_CreditNotes_CompanyId_Status_IsActive",
                table: "CreditNotes",
                columns: new[] { "CompanyId", "Status", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_CreditNotes_date",
                table: "CreditNotes",
                column: "date");

            migrationBuilder.CreateIndex(
                name: "IX_CreditNotes_FiscalYearId",
                table: "CreditNotes",
                column: "FiscalYearId");

            migrationBuilder.CreateIndex(
                name: "IX_CreditNotes_IsActive",
                table: "CreditNotes",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_CreditNotes_NepaliDate",
                table: "CreditNotes",
                column: "NepaliDate");

            migrationBuilder.CreateIndex(
                name: "IX_CreditNotes_Status",
                table: "CreditNotes",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_CreditNotes_UserId",
                table: "CreditNotes",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_DebitNoteEntries_AccountId",
                table: "DebitNoteEntries",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_DebitNoteEntries_CreatedAt",
                table: "DebitNoteEntries",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_DebitNoteEntries_DebitNoteId_AccountId_EntryType",
                table: "DebitNoteEntries",
                columns: new[] { "DebitNoteId", "AccountId", "EntryType" });

            migrationBuilder.CreateIndex(
                name: "IX_DebitNoteEntries_LineNumber",
                table: "DebitNoteEntries",
                column: "LineNumber");

            migrationBuilder.CreateIndex(
                name: "IX_DebitNoteEntries_Note_Type",
                table: "DebitNoteEntries",
                columns: new[] { "DebitNoteId", "EntryType" });

            migrationBuilder.CreateIndex(
                name: "IX_DebitNotes_BillNumber_CompanyId_FiscalYearId",
                table: "DebitNotes",
                columns: new[] { "BillNumber", "CompanyId", "FiscalYearId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DebitNotes_CompanyId_FiscalYearId_date",
                table: "DebitNotes",
                columns: new[] { "CompanyId", "FiscalYearId", "date" });

            migrationBuilder.CreateIndex(
                name: "IX_DebitNotes_date",
                table: "DebitNotes",
                column: "date");

            migrationBuilder.CreateIndex(
                name: "IX_DebitNotes_FiscalYearId",
                table: "DebitNotes",
                column: "FiscalYearId");

            migrationBuilder.CreateIndex(
                name: "IX_DebitNotes_IsActive",
                table: "DebitNotes",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_DebitNotes_NepaliDate",
                table: "DebitNotes",
                column: "NepaliDate");

            migrationBuilder.CreateIndex(
                name: "IX_DebitNotes_Status",
                table: "DebitNotes",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_DebitNotes_UserId",
                table: "DebitNotes",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_DeviceAuditLogs_CreatedAt",
                table: "DeviceAuditLogs",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_DeviceAuditLogs_DeviceId",
                table: "DeviceAuditLogs",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_DeviceAuditLogs_UserId",
                table: "DeviceAuditLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_DutySchedules_CompanyId",
                table: "DutySchedules",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_DutySchedules_UserId",
                table: "DutySchedules",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_FiscalYears_AccountId",
                table: "FiscalYears",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_FiscalYears_CompanyId",
                table: "FiscalYears",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_FiscalYears_IsActive",
                table: "FiscalYears",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_FiscalYears_Name_CompanyId",
                table: "FiscalYears",
                columns: new[] { "Name", "CompanyId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_hms_appointment_audit_logs_AppointmentId",
                table: "hms_appointment_audit_logs",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_hms_appointment_audit_logs_CreatedAt",
                table: "hms_appointment_audit_logs",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_hms_appointments_CompanyId_AppointmentDate",
                table: "hms_appointments",
                columns: new[] { "CompanyId", "AppointmentDate" });

            migrationBuilder.CreateIndex(
                name: "IX_hms_appointments_CompanyId_PatientId_AppointmentDate",
                table: "hms_appointments",
                columns: new[] { "CompanyId", "PatientId", "AppointmentDate" });

            migrationBuilder.CreateIndex(
                name: "IX_hms_appointments_CompanyId_Status",
                table: "hms_appointments",
                columns: new[] { "CompanyId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_hms_appointments_DepartmentId",
                table: "hms_appointments",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_hms_appointments_DoctorId",
                table: "hms_appointments",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_hms_appointments_ParentAppointmentId",
                table: "hms_appointments",
                column: "ParentAppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_hms_appointments_PatientId",
                table: "hms_appointments",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "UX_Appointment_Doctor_Date_Slot_Active",
                table: "hms_appointments",
                columns: new[] { "DoctorId", "AppointmentDate", "SlotStart" },
                unique: true,
                filter: "\"Status\" NOT IN ('Cancelled','NoShow','Rescheduled')");

            migrationBuilder.CreateIndex(
                name: "IX_hms_departments_CompanyId_Code",
                table: "hms_departments",
                columns: new[] { "CompanyId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_hms_diagnosis_codes_Display",
                table: "hms_diagnosis_codes",
                column: "Display");

            migrationBuilder.CreateIndex(
                name: "IX_hms_diagnosis_codes_System_Code",
                table: "hms_diagnosis_codes",
                columns: new[] { "System", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_hms_doctor_commission_rules_DoctorId_IsActive",
                table: "hms_doctor_commission_rules",
                columns: new[] { "DoctorId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_hms_doctor_departments_DepartmentId",
                table: "hms_doctor_departments",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_hms_doctor_departments_DoctorId_DepartmentId",
                table: "hms_doctor_departments",
                columns: new[] { "DoctorId", "DepartmentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_hms_doctor_documents_DoctorId",
                table: "hms_doctor_documents",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_hms_doctor_leaves_DoctorId_Status_StartDate_EndDate",
                table: "hms_doctor_leaves",
                columns: new[] { "DoctorId", "Status", "StartDate", "EndDate" });

            migrationBuilder.CreateIndex(
                name: "IX_hms_doctor_schedules_DoctorId_DayOfWeek_Status",
                table: "hms_doctor_schedules",
                columns: new[] { "DoctorId", "DayOfWeek", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Doctor_Company_DoctorCode",
                table: "hms_doctors",
                columns: new[] { "CompanyId", "DoctorCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Doctor_Company_Name",
                table: "hms_doctors",
                columns: new[] { "CompanyId", "LastName", "FirstName" });

            migrationBuilder.CreateIndex(
                name: "IX_Doctor_Email",
                table: "hms_doctors",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_Doctor_PrimaryPhone",
                table: "hms_doctors",
                column: "PrimaryPhone");

            migrationBuilder.CreateIndex(
                name: "IX_hms_doctors_CompanyId_IsActive",
                table: "hms_doctors",
                columns: new[] { "CompanyId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_hms_encounter_diagnoses_DiagnosisCodeId",
                table: "hms_encounter_diagnoses",
                column: "DiagnosisCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_hms_encounter_diagnoses_EncounterId_Type",
                table: "hms_encounter_diagnoses",
                columns: new[] { "EncounterId", "Type" });

            migrationBuilder.CreateIndex(
                name: "IX_hms_encounters_AppointmentId",
                table: "hms_encounters",
                column: "AppointmentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_hms_encounters_CompanyId_DoctorId_EncounterDate",
                table: "hms_encounters",
                columns: new[] { "CompanyId", "DoctorId", "EncounterDate" });

            migrationBuilder.CreateIndex(
                name: "IX_hms_encounters_CompanyId_PatientId_EncounterDate",
                table: "hms_encounters",
                columns: new[] { "CompanyId", "PatientId", "EncounterDate" });

            migrationBuilder.CreateIndex(
                name: "IX_hms_encounters_DoctorId",
                table: "hms_encounters",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_hms_encounters_PatientId",
                table: "hms_encounters",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_hms_medications_GenericName",
                table: "hms_medications",
                column: "GenericName");

            migrationBuilder.CreateIndex(
                name: "IX_hms_medications_Name",
                table: "hms_medications",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_hms_medications_RxNormCui",
                table: "hms_medications",
                column: "RxNormCui");

            migrationBuilder.CreateIndex(
                name: "IX_hms_prescription_items_MedicationId",
                table: "hms_prescription_items",
                column: "MedicationId");

            migrationBuilder.CreateIndex(
                name: "IX_hms_prescription_items_PrescriptionId_SortOrder",
                table: "hms_prescription_items",
                columns: new[] { "PrescriptionId", "SortOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_hms_prescription_sequences_CompanyId",
                table: "hms_prescription_sequences",
                column: "CompanyId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_hms_prescriptions_CompanyId_PrescriptionNumber",
                table: "hms_prescriptions",
                columns: new[] { "CompanyId", "PrescriptionNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_hms_prescriptions_DoctorId",
                table: "hms_prescriptions",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_hms_prescriptions_EncounterId",
                table: "hms_prescriptions",
                column: "EncounterId");

            migrationBuilder.CreateIndex(
                name: "IX_hms_prescriptions_PatientId",
                table: "hms_prescriptions",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_hms_queue_tokens_AppointmentId",
                table: "hms_queue_tokens",
                column: "AppointmentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_hms_queue_tokens_CompanyId_DoctorId_QueueDate",
                table: "hms_queue_tokens",
                columns: new[] { "CompanyId", "DoctorId", "QueueDate" });

            migrationBuilder.CreateIndex(
                name: "IX_hms_queue_tokens_CompanyId_DoctorId_QueueDate_TokenNumber",
                table: "hms_queue_tokens",
                columns: new[] { "CompanyId", "DoctorId", "QueueDate", "TokenNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_hms_queue_tokens_CompanyId_QueueDate_Status",
                table: "hms_queue_tokens",
                columns: new[] { "CompanyId", "QueueDate", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_hms_vital_signs_EncounterId",
                table: "hms_vital_signs",
                column: "EncounterId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_import_cost_components_company_id_code",
                table: "import_cost_components",
                columns: new[] { "company_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_import_cost_components_default_account_id",
                table: "import_cost_components",
                column: "default_account_id");

            migrationBuilder.CreateIndex(
                name: "IX_import_cost_components_payable_account_id",
                table: "import_cost_components",
                column: "payable_account_id");

            migrationBuilder.CreateIndex(
                name: "IX_InitialOpeningBalances_AccountId",
                table: "InitialOpeningBalances",
                column: "AccountId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InitialOpeningBalances_CompanyId",
                table: "InitialOpeningBalances",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_InitialOpeningBalances_InitialFiscalYearId",
                table: "InitialOpeningBalances",
                column: "InitialFiscalYearId");

            migrationBuilder.CreateIndex(
                name: "IX_item_closing_stock_by_fiscal_year_company_id",
                table: "item_closing_stock_by_fiscal_year",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_item_closing_stock_by_fiscal_year_fiscal_year_id",
                table: "item_closing_stock_by_fiscal_year",
                column: "fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_ItemClosingStockByFiscalYear_ItemId_FiscalYearId",
                table: "item_closing_stock_by_fiscal_year",
                columns: new[] { "item_id", "fiscal_year_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemCompositions_Composition",
                table: "item_compositions",
                column: "composition_id");

            migrationBuilder.CreateIndex(
                name: "IX_ItemCompositions_CreatedAt",
                table: "item_compositions",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "IX_ItemCompositions_Item",
                table: "item_compositions",
                column: "item_id");

            migrationBuilder.CreateIndex(
                name: "IX_item_initial_opening_stocks_company_id",
                table: "item_initial_opening_stocks",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_item_initial_opening_stocks_initial_fiscal_year_id",
                table: "item_initial_opening_stocks",
                column: "initial_fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_ItemInitialOpeningStock_ItemId",
                table: "item_initial_opening_stocks",
                column: "item_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_item_opening_stock_by_fiscal_year_company_id",
                table: "item_opening_stock_by_fiscal_year",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_item_opening_stock_by_fiscal_year_fiscal_year_id",
                table: "item_opening_stock_by_fiscal_year",
                column: "fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_ItemOpeningStockByFiscalYear_ItemId_FiscalYearId",
                table: "item_opening_stock_by_fiscal_year",
                columns: new[] { "item_id", "fiscal_year_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemCompanies_fiscal_year_id",
                table: "ItemCompanies",
                column: "fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_ItemCompanies_Name_CompanyId",
                table: "ItemCompanies",
                columns: new[] { "Name", "CompanyId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ItemCompanies_original_fiscal_year_id",
                table: "ItemCompanies",
                column: "original_fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_ItemCompany_Company_UniqueNumber",
                table: "ItemCompanies",
                columns: new[] { "CompanyId", "UniqueNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Item_Company_BarcodeNumber",
                table: "items",
                columns: new[] { "company_id", "barcode_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Item_Company_Category",
                table: "items",
                columns: new[] { "company_id", "category_id" });

            migrationBuilder.CreateIndex(
                name: "IX_Item_Company_Hscode",
                table: "items",
                columns: new[] { "company_id", "hscode" });

            migrationBuilder.CreateIndex(
                name: "IX_Item_Company_Name",
                table: "items",
                columns: new[] { "company_id", "name" });

            migrationBuilder.CreateIndex(
                name: "IX_Item_Company_UniqueNumber",
                table: "items",
                columns: new[] { "company_id", "unique_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Item_Company_VatStatus",
                table: "items",
                columns: new[] { "company_id", "vat_status" });

            migrationBuilder.CreateIndex(
                name: "IX_Item_Name",
                table: "items",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "IX_Item_Name_Company_FiscalYear",
                table: "items",
                columns: new[] { "name", "company_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_items_category_id",
                table: "items",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "IX_items_items_company_id",
                table: "items",
                column: "items_company_id");

            migrationBuilder.CreateIndex(
                name: "IX_items_main_unit_id",
                table: "items",
                column: "main_unit_id");

            migrationBuilder.CreateIndex(
                name: "IX_items_original_fiscal_year_id",
                table: "items",
                column: "original_fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_items_unit_id",
                table: "items",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntries_AccountId",
                table: "JournalEntries",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntries_Voucher_Type",
                table: "JournalEntries",
                columns: new[] { "JournalVoucherId", "EntryType" });

            migrationBuilder.CreateIndex(
                name: "IX_JournalVouchers_BillNumber_CompanyId_FiscalYearId",
                table: "JournalVouchers",
                columns: new[] { "BillNumber", "CompanyId", "FiscalYearId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_JournalVouchers_CompanyId",
                table: "JournalVouchers",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_JournalVouchers_FiscalYearId",
                table: "JournalVouchers",
                column: "FiscalYearId");

            migrationBuilder.CreateIndex(
                name: "IX_JournalVouchers_UserId",
                table: "JournalVouchers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MainUnit_Company_UniqueNumber",
                table: "MainUnits",
                columns: new[] { "CompanyId", "UniqueNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MainUnits_fiscal_year_id",
                table: "MainUnits",
                column: "fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_MainUnits_Name_CompanyId",
                table: "MainUnits",
                columns: new[] { "Name", "CompanyId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MainUnits_original_fiscal_year_id",
                table: "MainUnits",
                column: "original_fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_OpeningBalanceByFiscalYear_AccountId",
                table: "OpeningBalanceByFiscalYear",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_OpeningBalanceByFiscalYear_CompanyId",
                table: "OpeningBalanceByFiscalYear",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_OpeningBalanceByFiscalYear_FiscalYearId",
                table: "OpeningBalanceByFiscalYear",
                column: "FiscalYearId");

            migrationBuilder.CreateIndex(
                name: "IX_OpeningBalances_AccountId",
                table: "OpeningBalances",
                column: "AccountId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OpeningBalances_CompanyId",
                table: "OpeningBalances",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_OpeningBalances_FiscalYearId",
                table: "OpeningBalances",
                column: "FiscalYearId");

            migrationBuilder.CreateIndex(
                name: "IX_patient_addresses_PatientId",
                table: "patient_addresses",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_patient_allergies_PatientId_IsActive",
                table: "patient_allergies",
                columns: new[] { "PatientId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_patient_allergy_compositions_CompositionId",
                table: "patient_allergy_compositions",
                column: "CompositionId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAllergyComposition_Allergy_Composition",
                table: "patient_allergy_compositions",
                columns: new[] { "PatientAllergyId", "CompositionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_patient_audit_logs_Action",
                table: "patient_audit_logs",
                column: "Action");

            migrationBuilder.CreateIndex(
                name: "IX_patient_audit_logs_PatientId_CreatedAt",
                table: "patient_audit_logs",
                columns: new[] { "PatientId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_patient_chronic_conditions_PatientId",
                table: "patient_chronic_conditions",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_patient_consents_PatientId",
                table: "patient_consents",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_patient_contacts_PatientId_Type",
                table: "patient_contacts",
                columns: new[] { "PatientId", "Type" });

            migrationBuilder.CreateIndex(
                name: "IX_patient_diagnoses_PatientId",
                table: "patient_diagnoses",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_patient_documents_PatientId",
                table: "patient_documents",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_patient_emergency_contacts_PatientId",
                table: "patient_emergency_contacts",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_patient_guardians_PatientId",
                table: "patient_guardians",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_patient_identifiers_PatientId",
                table: "patient_identifiers",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientIdentifier_Type_Value",
                table: "patient_identifiers",
                columns: new[] { "Type", "Value" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_patient_medications_PatientId",
                table: "patient_medications",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_patient_merge_logs_SourcePatientId",
                table: "patient_merge_logs",
                column: "SourcePatientId");

            migrationBuilder.CreateIndex(
                name: "IX_patient_merge_logs_TargetPatientId",
                table: "patient_merge_logs",
                column: "TargetPatientId");

            migrationBuilder.CreateIndex(
                name: "IX_Patient_Company_Name",
                table: "patients",
                columns: new[] { "CompanyId", "LastName", "FirstName" });

            migrationBuilder.CreateIndex(
                name: "IX_Patient_Company_Uhid",
                table: "patients",
                columns: new[] { "CompanyId", "Uhid" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Patient_PrimaryEmail",
                table: "patients",
                column: "PrimaryEmail");

            migrationBuilder.CreateIndex(
                name: "IX_Patient_PrimaryPhone",
                table: "patients",
                column: "PrimaryPhone");

            migrationBuilder.CreateIndex(
                name: "IX_patients_MergedIntoPatientId",
                table: "patients",
                column: "MergedIntoPatientId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentEntries_AccountGroupId",
                table: "PaymentEntries",
                column: "AccountGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentEntries_AccountId",
                table: "PaymentEntries",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentEntries_AccountId_EntryType",
                table: "PaymentEntries",
                columns: new[] { "AccountId", "EntryType" });

            migrationBuilder.CreateIndex(
                name: "IX_PaymentEntries_CreatedAt",
                table: "PaymentEntries",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentEntries_EntryType",
                table: "PaymentEntries",
                column: "EntryType");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentEntries_EntryType_Amount",
                table: "PaymentEntries",
                columns: new[] { "EntryType", "Amount" });

            migrationBuilder.CreateIndex(
                name: "IX_PaymentEntries_InstType",
                table: "PaymentEntries",
                column: "InstType");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentEntries_InstType_BankAcc",
                table: "PaymentEntries",
                columns: new[] { "InstType", "BankAcc" });

            migrationBuilder.CreateIndex(
                name: "IX_PaymentEntries_PaymentId",
                table: "PaymentEntries",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentEntries_PaymentId_AccountId_EntryType",
                table: "PaymentEntries",
                columns: new[] { "PaymentId", "AccountId", "EntryType" });

            migrationBuilder.CreateIndex(
                name: "IX_PaymentEntries_PaymentId_EntryType",
                table: "PaymentEntries",
                columns: new[] { "PaymentId", "EntryType" });

            migrationBuilder.CreateIndex(
                name: "IX_PaymentEntries_ReferenceNumber",
                table: "PaymentEntries",
                column: "ReferenceNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_BillNumber",
                table: "Payments",
                column: "BillNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_BillNumber_CompanyId_FiscalYearId",
                table: "Payments",
                columns: new[] { "BillNumber", "CompanyId", "FiscalYearId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_CompanyId_FiscalYearId_BillNumber",
                table: "Payments",
                columns: new[] { "CompanyId", "FiscalYearId", "BillNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_Payments_CompanyId_FiscalYearId_date",
                table: "Payments",
                columns: new[] { "CompanyId", "FiscalYearId", "date" });

            migrationBuilder.CreateIndex(
                name: "IX_Payments_CompanyId_Status_IsActive",
                table: "Payments",
                columns: new[] { "CompanyId", "Status", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_Payments_date",
                table: "Payments",
                column: "date");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_FiscalYearId",
                table: "Payments",
                column: "FiscalYearId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_IsActive",
                table: "Payments",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_Status",
                table: "Payments",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_UserId",
                table: "Payments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_purchase_bill_import_components_component_id",
                table: "purchase_bill_import_components",
                column: "component_id");

            migrationBuilder.CreateIndex(
                name: "IX_purchase_bill_import_components_purchase_bill_id_component_~",
                table: "purchase_bill_import_components",
                columns: new[] { "purchase_bill_id", "component_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_purchase_bill_item_import_components_component_id",
                table: "purchase_bill_item_import_components",
                column: "component_id");

            migrationBuilder.CreateIndex(
                name: "IX_purchase_bill_item_import_components_purchase_bill_item_id",
                table: "purchase_bill_item_import_components",
                column: "purchase_bill_item_id");

            migrationBuilder.CreateIndex(
                name: "IX_purchase_bill_items_unit_id",
                table: "purchase_bill_items",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseBillItem_Item",
                table: "purchase_bill_items",
                column: "item_id");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseBillItem_PurchaseBill",
                table: "purchase_bill_items",
                column: "purchase_bill_id");

            migrationBuilder.CreateIndex(
                name: "IX_purchase_bills_account_id",
                table: "purchase_bills",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "IX_purchase_bills_ItemId",
                table: "purchase_bills",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_purchase_bills_purchase_account_id",
                table: "purchase_bills",
                column: "purchase_account_id");

            migrationBuilder.CreateIndex(
                name: "IX_purchase_bills_round_off_account_id",
                table: "purchase_bills",
                column: "round_off_account_id");

            migrationBuilder.CreateIndex(
                name: "IX_purchase_bills_settings_id",
                table: "purchase_bills",
                column: "settings_id");

            migrationBuilder.CreateIndex(
                name: "IX_purchase_bills_unit_id",
                table: "purchase_bills",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "IX_purchase_bills_vat_account_id",
                table: "purchase_bills",
                column: "vat_account_id");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseBill_BillNumber_Company_FiscalYear",
                table: "purchase_bills",
                columns: new[] { "bill_number", "company_id", "fiscal_year_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseBill_Company",
                table: "purchase_bills",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseBill_Date",
                table: "purchase_bills",
                column: "date");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseBill_FiscalYear",
                table: "purchase_bills",
                column: "fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseBill_User",
                table: "purchase_bills",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_purchase_return_items_unit_id",
                table: "purchase_return_items",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReturnItem_BatchNumber",
                table: "purchase_return_items",
                column: "batch_number");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReturnItem_Item",
                table: "purchase_return_items",
                column: "item_id");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReturnItem_PurchaseBill",
                table: "purchase_return_items",
                column: "purchase_bill_id");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReturnItem_PurchaseReturn",
                table: "purchase_return_items",
                column: "purchase_return_id");

            migrationBuilder.CreateIndex(
                name: "IX_purchase_returns_account_id",
                table: "purchase_returns",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "IX_purchase_returns_ItemId",
                table: "purchase_returns",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_purchase_returns_settings_id",
                table: "purchase_returns",
                column: "settings_id");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReturn_BillNumber_Company_FiscalYear",
                table: "purchase_returns",
                columns: new[] { "bill_number", "company_id", "fiscal_year_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReturn_Company",
                table: "purchase_returns",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReturn_Date",
                table: "purchase_returns",
                column: "date");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReturn_FiscalYear",
                table: "purchase_returns",
                column: "fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseReturn_User",
                table: "purchase_returns",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_Racks_CompanyId",
                table: "Racks",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Racks_Name_CompanyId",
                table: "Racks",
                columns: new[] { "Name", "CompanyId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Racks_StoreId",
                table: "Racks",
                column: "StoreId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptEntries_AccountId",
                table: "ReceiptEntries",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptEntries_AccountId_EntryType",
                table: "ReceiptEntries",
                columns: new[] { "AccountId", "EntryType" });

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptEntries_CreatedAt",
                table: "ReceiptEntries",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptEntries_EntryType",
                table: "ReceiptEntries",
                column: "EntryType");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptEntries_EntryType_Amount",
                table: "ReceiptEntries",
                columns: new[] { "EntryType", "Amount" });

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptEntries_InstType",
                table: "ReceiptEntries",
                column: "InstType");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptEntries_InstType_BankAcc",
                table: "ReceiptEntries",
                columns: new[] { "InstType", "BankAcc" });

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptEntries_ReceiptId",
                table: "ReceiptEntries",
                column: "ReceiptId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptEntries_ReceiptId_AccountId_EntryType",
                table: "ReceiptEntries",
                columns: new[] { "ReceiptId", "AccountId", "EntryType" });

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptEntries_ReceiptId_EntryType",
                table: "ReceiptEntries",
                columns: new[] { "ReceiptId", "EntryType" });

            migrationBuilder.CreateIndex(
                name: "IX_ReceiptEntries_ReferenceNumber",
                table: "ReceiptEntries",
                column: "ReferenceNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Receipts_BillNumber",
                table: "Receipts",
                column: "BillNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Receipts_BillNumber_CompanyId_FiscalYearId",
                table: "Receipts",
                columns: new[] { "BillNumber", "CompanyId", "FiscalYearId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Receipts_CompanyId_FiscalYearId_BillNumber",
                table: "Receipts",
                columns: new[] { "CompanyId", "FiscalYearId", "BillNumber" });

            migrationBuilder.CreateIndex(
                name: "IX_Receipts_CompanyId_FiscalYearId_date",
                table: "Receipts",
                columns: new[] { "CompanyId", "FiscalYearId", "date" });

            migrationBuilder.CreateIndex(
                name: "IX_Receipts_CompanyId_Status_IsActive",
                table: "Receipts",
                columns: new[] { "CompanyId", "Status", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_Receipts_date",
                table: "Receipts",
                column: "date");

            migrationBuilder.CreateIndex(
                name: "IX_Receipts_FiscalYearId",
                table: "Receipts",
                column: "FiscalYearId");

            migrationBuilder.CreateIndex(
                name: "IX_Receipts_IsActive",
                table: "Receipts",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Receipts_Status",
                table: "Receipts",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Receipts_UserId",
                table: "Receipts",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sales_bill_items_item_id",
                table: "sales_bill_items",
                column: "item_id");

            migrationBuilder.CreateIndex(
                name: "IX_sales_bill_items_sales_bill_id",
                table: "sales_bill_items",
                column: "sales_bill_id");

            migrationBuilder.CreateIndex(
                name: "IX_sales_bill_items_unit_id",
                table: "sales_bill_items",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "IX_sales_bills_account_id",
                table: "sales_bills",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "IX_sales_bills_company_id",
                table: "sales_bills",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_sales_bills_fiscal_year_id",
                table: "sales_bills",
                column: "fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_sales_bills_ItemId",
                table: "sales_bills",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_sales_bills_settings_id",
                table: "sales_bills",
                column: "settings_id");

            migrationBuilder.CreateIndex(
                name: "IX_sales_bills_user_id",
                table: "sales_bills",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_SalesBill_BillNumber_Company_FiscalYear",
                table: "sales_bills",
                columns: new[] { "bill_number", "company_id", "fiscal_year_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sales_quotation_items_item_id",
                table: "sales_quotation_items",
                column: "item_id");

            migrationBuilder.CreateIndex(
                name: "IX_sales_quotation_items_sales_quotation_id",
                table: "sales_quotation_items",
                column: "sales_quotation_id");

            migrationBuilder.CreateIndex(
                name: "IX_sales_quotation_items_unit_id",
                table: "sales_quotation_items",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "IX_sales_quotations_account_id",
                table: "sales_quotations",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "IX_sales_quotations_company_id",
                table: "sales_quotations",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_sales_quotations_fiscal_year_id",
                table: "sales_quotations",
                column: "fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_sales_quotations_settings_id",
                table: "sales_quotations",
                column: "settings_id");

            migrationBuilder.CreateIndex(
                name: "IX_sales_quotations_user_id",
                table: "sales_quotations",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_SalesQuotation_Date_BillNumber_Company_FiscalYear",
                table: "sales_quotations",
                columns: new[] { "date", "bill_number", "company_id", "fiscal_year_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sales_return_items_unit_id",
                table: "sales_return_items",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "IX_SalesReturnItem_BatchNumber",
                table: "sales_return_items",
                column: "batch_number");

            migrationBuilder.CreateIndex(
                name: "IX_SalesReturnItem_Item",
                table: "sales_return_items",
                column: "item_id");

            migrationBuilder.CreateIndex(
                name: "IX_SalesReturnItem_SalesReturn",
                table: "sales_return_items",
                column: "sales_return_id");

            migrationBuilder.CreateIndex(
                name: "IX_sales_returns_account_id",
                table: "sales_returns",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "IX_sales_returns_ItemId",
                table: "sales_returns",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_sales_returns_settings_id",
                table: "sales_returns",
                column: "settings_id");

            migrationBuilder.CreateIndex(
                name: "IX_sales_returns_unit_id",
                table: "sales_returns",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "IX_SalesReturn_BillNumber_Company_FiscalYear",
                table: "sales_returns",
                columns: new[] { "bill_number", "company_id", "fiscal_year_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SalesReturn_Company",
                table: "sales_returns",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_SalesReturn_Date",
                table: "sales_returns",
                column: "date");

            migrationBuilder.CreateIndex(
                name: "IX_SalesReturn_FiscalYear",
                table: "sales_returns",
                column: "fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_SalesReturn_OriginalSalesBill",
                table: "sales_returns",
                column: "original_sales_bill_id");

            migrationBuilder.CreateIndex(
                name: "IX_SalesReturn_User",
                table: "sales_returns",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_Settings_CompanyId_UserId_FiscalYearId",
                table: "Settings",
                columns: new[] { "CompanyId", "UserId", "FiscalYearId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Settings_FiscalYearId",
                table: "Settings",
                column: "FiscalYearId");

            migrationBuilder.CreateIndex(
                name: "IX_Settings_UserId",
                table: "Settings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_stock_adjustment_items_item_id",
                table: "stock_adjustment_items",
                column: "item_id");

            migrationBuilder.CreateIndex(
                name: "IX_stock_adjustment_items_stock_adjustment_id",
                table: "stock_adjustment_items",
                column: "stock_adjustment_id");

            migrationBuilder.CreateIndex(
                name: "IX_stock_adjustment_items_unit_id",
                table: "stock_adjustment_items",
                column: "unit_id");

            migrationBuilder.CreateIndex(
                name: "IX_stock_adjustments_billnumber_company_fiscalyear",
                table: "stock_adjustments",
                columns: new[] { "bill_number", "company_id", "fiscal_year_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_stock_adjustments_company_id",
                table: "stock_adjustments",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "IX_stock_adjustments_fiscal_year_id",
                table: "stock_adjustments",
                column: "fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_stock_adjustments_user_id",
                table: "stock_adjustments",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_stock_entries_CompanyId",
                table: "stock_entries",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_stock_entries_fiscal_year_id",
                table: "stock_entries",
                column: "fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_stock_entries_purchase_bill_id",
                table: "stock_entries",
                column: "purchase_bill_id");

            migrationBuilder.CreateIndex(
                name: "IX_stock_entries_rack_id",
                table: "stock_entries",
                column: "rack_id");

            migrationBuilder.CreateIndex(
                name: "IX_stock_entries_sales_return_bill_id",
                table: "stock_entries",
                column: "sales_return_bill_id");

            migrationBuilder.CreateIndex(
                name: "IX_stock_entries_store_id",
                table: "stock_entries",
                column: "store_id");

            migrationBuilder.CreateIndex(
                name: "IX_StockEntry_BatchNumber",
                table: "stock_entries",
                column: "batch_number");

            migrationBuilder.CreateIndex(
                name: "IX_StockEntry_ExpiryDate",
                table: "stock_entries",
                column: "expiry_date");

            migrationBuilder.CreateIndex(
                name: "IX_StockEntry_Item_ExpiryDate",
                table: "stock_entries",
                columns: new[] { "item_id", "expiry_date" });

            migrationBuilder.CreateIndex(
                name: "IX_StockEntry_ItemId",
                table: "stock_entries",
                column: "item_id");

            migrationBuilder.CreateIndex(
                name: "IX_Stores_CompanyId",
                table: "Stores",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Stores_Name_CompanyId",
                table: "Stores",
                columns: new[] { "Name", "CompanyId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_transaction_items_CreatedAt",
                table: "transaction_items",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_transaction_items_ItemId",
                table: "transaction_items",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_transaction_items_TransactionId",
                table: "transaction_items",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_transaction_items_TransactionId_ItemId",
                table: "transaction_items",
                columns: new[] { "TransactionId", "ItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_transaction_items_UnitId",
                table: "transaction_items",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_AccountId",
                table: "Transactions",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_BillNumber",
                table: "Transactions",
                column: "BillNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_cash_settlement_user_id",
                table: "Transactions",
                column: "cash_settlement_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_CompanyId_FiscalYearId_date",
                table: "Transactions",
                columns: new[] { "CompanyId", "FiscalYearId", "date" });

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_CreditAccountId",
                table: "Transactions",
                column: "CreditAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_CreditNoteId",
                table: "Transactions",
                column: "CreditNoteId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_DebitAccountId",
                table: "Transactions",
                column: "DebitAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_DebitNoteId",
                table: "Transactions",
                column: "DebitNoteId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_FiscalYearId",
                table: "Transactions",
                column: "FiscalYearId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_IsActive",
                table: "Transactions",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_JournalBillId",
                table: "Transactions",
                column: "JournalBillId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_PaymentAccountId",
                table: "Transactions",
                column: "PaymentAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_PaymentAccountId2",
                table: "Transactions",
                column: "PaymentAccountId2");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_PurchaseBillId",
                table: "Transactions",
                column: "PurchaseBillId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_PurchaseReturnBillId",
                table: "Transactions",
                column: "PurchaseReturnBillId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_ReceiptAccountId",
                table: "Transactions",
                column: "ReceiptAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_ReceiptAccountId2",
                table: "Transactions",
                column: "ReceiptAccountId2");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_SalesBillId",
                table: "Transactions",
                column: "SalesBillId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_SalesReturnBillId",
                table: "Transactions",
                column: "SalesReturnBillId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_Status",
                table: "Transactions",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_Type",
                table: "Transactions",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_uhid_sequences_CompanyId",
                table: "uhid_sequences",
                column: "CompanyId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Unit_Company_UniqueNumber",
                table: "Units",
                columns: new[] { "CompanyId", "UniqueNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Units_fiscal_year_id",
                table: "Units",
                column: "fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_Units_Name_CompanyId",
                table: "Units",
                columns: new[] { "Name", "CompanyId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Units_original_fiscal_year_id",
                table: "Units",
                column: "original_fiscal_year_id");

            migrationBuilder.CreateIndex(
                name: "IX_UserDevices_ApprovedById",
                table: "UserDevices",
                column: "ApprovedById");

            migrationBuilder.CreateIndex(
                name: "IX_UserDevices_DeviceFingerprint",
                table: "UserDevices",
                column: "DeviceFingerprint");

            migrationBuilder.CreateIndex(
                name: "IX_UserDevices_Status",
                table: "UserDevices",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_UserDevices_UserId_DeviceFingerprint",
                table: "UserDevices",
                columns: new[] { "UserId", "DeviceFingerprint" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_AssignedById",
                table: "UserRoles",
                column: "AssignedById");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_RoleId",
                table: "UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_UserId_IsPrimary",
                table: "UserRoles",
                columns: new[] { "UserId", "IsPrimary" },
                unique: true,
                filter: "\"IsPrimary\" = true");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Active_LastActivity",
                table: "Users",
                columns: new[] { "IsActive", "LastActivityAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_FiscalYearId",
                table: "Users",
                column: "FiscalYearId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_GrantedById",
                table: "Users",
                column: "GrantedById");

            migrationBuilder.CreateIndex(
                name: "IX_Users_LastActivityAt",
                table: "Users",
                column: "LastActivityAt");

            migrationBuilder.CreateIndex(
                name: "IX_Users_RefreshToken",
                table: "Users",
                column: "RefreshToken");

            migrationBuilder.AddForeignKey(
                name: "FK_AccountGroups_Companies_CompanyId",
                table: "AccountGroups",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AccountGroups_FiscalYears_original_fiscal_year_id",
                table: "AccountGroups",
                column: "original_fiscal_year_id",
                principalTable: "FiscalYears",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Accounts_Companies_CompanyId",
                table: "Accounts",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Accounts_FiscalYears_original_fiscal_year_id",
                table: "Accounts",
                column: "original_fiscal_year_id",
                principalTable: "FiscalYears",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Attendances_Companies_CompanyId",
                table: "Attendances",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Attendances_Users_UserId",
                table: "Attendances",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AuditLogs_Companies_CompanyId",
                table: "AuditLogs",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AuditLogs_Users_UserId",
                table: "AuditLogs",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BackupHistories_Companies_CompanyId",
                table: "BackupHistories",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_barcode_preferences_Users_user_id",
                table: "barcode_preferences",
                column: "user_id",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BillCounters_Companies_CompanyId",
                table: "BillCounters",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_BillCounters_FiscalYears_FiscalYearId",
                table: "BillCounters",
                column: "FiscalYearId",
                principalTable: "FiscalYears",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_cash_counter_credit_notes_cash_counter_sessions_session_id",
                table: "cash_counter_credit_notes",
                column: "session_id",
                principalTable: "cash_counter_sessions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_cash_counter_debit_notes_cash_counter_sessions_session_id",
                table: "cash_counter_debit_notes",
                column: "session_id",
                principalTable: "cash_counter_sessions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_cash_counter_denominations_cash_counter_sessions_session_id",
                table: "cash_counter_denominations",
                column: "session_id",
                principalTable: "cash_counter_sessions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_cash_counter_journal_vouchers_cash_counter_sessions_session~",
                table: "cash_counter_journal_vouchers",
                column: "session_id",
                principalTable: "cash_counter_sessions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_cash_counter_payments_cash_counter_sessions_session_id",
                table: "cash_counter_payments",
                column: "session_id",
                principalTable: "cash_counter_sessions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_cash_counter_purchase_bills_cash_counter_sessions_session_id",
                table: "cash_counter_purchase_bills",
                column: "session_id",
                principalTable: "cash_counter_sessions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_cash_counter_purchase_returns_cash_counter_sessions_session~",
                table: "cash_counter_purchase_returns",
                column: "session_id",
                principalTable: "cash_counter_sessions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_cash_counter_receipts_cash_counter_sessions_session_id",
                table: "cash_counter_receipts",
                column: "session_id",
                principalTable: "cash_counter_sessions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_cash_counter_sales_bills_cash_counter_sessions_session_id",
                table: "cash_counter_sales_bills",
                column: "session_id",
                principalTable: "cash_counter_sessions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_cash_counter_sales_returns_cash_counter_sessions_session_id",
                table: "cash_counter_sales_returns",
                column: "session_id",
                principalTable: "cash_counter_sessions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_cash_counter_sessions_Companies_company_id",
                table: "cash_counter_sessions",
                column: "company_id",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_cash_counter_sessions_FiscalYears_fiscal_year_id",
                table: "cash_counter_sessions",
                column: "fiscal_year_id",
                principalTable: "FiscalYears",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_cash_counter_sessions_Users_user_id",
                table: "cash_counter_sessions",
                column: "user_id",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_cash_counter_transactions_Users_user_id",
                table: "cash_counter_transactions",
                column: "user_id",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Categories_Companies_CompanyId",
                table: "Categories",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Categories_FiscalYears_fiscal_year_id",
                table: "Categories",
                column: "fiscal_year_id",
                principalTable: "FiscalYears",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Categories_FiscalYears_original_fiscal_year_id",
                table: "Categories",
                column: "original_fiscal_year_id",
                principalTable: "FiscalYears",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ClosingBalanceByFiscalYear_Companies_CompanyId",
                table: "ClosingBalanceByFiscalYear",
                column: "CompanyId",
                principalTable: "Companies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ClosingBalanceByFiscalYear_FiscalYears_FiscalYearId",
                table: "ClosingBalanceByFiscalYear",
                column: "FiscalYearId",
                principalTable: "FiscalYears",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Companies_Users_OwnerId",
                table: "Companies",
                column: "OwnerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccountGroups_Companies_CompanyId",
                table: "AccountGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_Accounts_Companies_CompanyId",
                table: "Accounts");

            migrationBuilder.DropForeignKey(
                name: "FK_FiscalYears_Companies_CompanyId",
                table: "FiscalYears");

            migrationBuilder.DropForeignKey(
                name: "FK_AccountGroups_FiscalYears_original_fiscal_year_id",
                table: "AccountGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_Accounts_FiscalYears_original_fiscal_year_id",
                table: "Accounts");

            migrationBuilder.DropTable(
                name: "AccountShareTokens");

            migrationBuilder.DropTable(
                name: "Attendances");

            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "BackupHistories");

            migrationBuilder.DropTable(
                name: "barcode_preferences");

            migrationBuilder.DropTable(
                name: "BillCounters");

            migrationBuilder.DropTable(
                name: "cash_counter_credit_notes");

            migrationBuilder.DropTable(
                name: "cash_counter_debit_notes");

            migrationBuilder.DropTable(
                name: "cash_counter_denominations");

            migrationBuilder.DropTable(
                name: "cash_counter_journal_vouchers");

            migrationBuilder.DropTable(
                name: "cash_counter_payments");

            migrationBuilder.DropTable(
                name: "cash_counter_purchase_bills");

            migrationBuilder.DropTable(
                name: "cash_counter_purchase_returns");

            migrationBuilder.DropTable(
                name: "cash_counter_receipts");

            migrationBuilder.DropTable(
                name: "cash_counter_sales_bills");

            migrationBuilder.DropTable(
                name: "cash_counter_sales_returns");

            migrationBuilder.DropTable(
                name: "cash_counter_transactions");

            migrationBuilder.DropTable(
                name: "ClosingBalanceByFiscalYear");

            migrationBuilder.DropTable(
                name: "CompanyUsers");

            migrationBuilder.DropTable(
                name: "CreditNoteEntries");

            migrationBuilder.DropTable(
                name: "DebitNoteEntries");

            migrationBuilder.DropTable(
                name: "DeviceAuditLogs");

            migrationBuilder.DropTable(
                name: "DutySchedules");

            migrationBuilder.DropTable(
                name: "hms_appointment_audit_logs");

            migrationBuilder.DropTable(
                name: "hms_doctor_commission_rules");

            migrationBuilder.DropTable(
                name: "hms_doctor_departments");

            migrationBuilder.DropTable(
                name: "hms_doctor_documents");

            migrationBuilder.DropTable(
                name: "hms_doctor_leaves");

            migrationBuilder.DropTable(
                name: "hms_doctor_schedules");

            migrationBuilder.DropTable(
                name: "hms_encounter_diagnoses");

            migrationBuilder.DropTable(
                name: "hms_prescription_items");

            migrationBuilder.DropTable(
                name: "hms_prescription_sequences");

            migrationBuilder.DropTable(
                name: "hms_queue_tokens");

            migrationBuilder.DropTable(
                name: "hms_vital_signs");

            migrationBuilder.DropTable(
                name: "InitialOpeningBalances");

            migrationBuilder.DropTable(
                name: "item_closing_stock_by_fiscal_year");

            migrationBuilder.DropTable(
                name: "item_compositions");

            migrationBuilder.DropTable(
                name: "item_initial_opening_stocks");

            migrationBuilder.DropTable(
                name: "item_opening_stock_by_fiscal_year");

            migrationBuilder.DropTable(
                name: "JournalEntries");

            migrationBuilder.DropTable(
                name: "OfficeLocation");

            migrationBuilder.DropTable(
                name: "OpeningBalanceByFiscalYear");

            migrationBuilder.DropTable(
                name: "OpeningBalances");

            migrationBuilder.DropTable(
                name: "patient_addresses");

            migrationBuilder.DropTable(
                name: "patient_allergy_compositions");

            migrationBuilder.DropTable(
                name: "patient_audit_logs");

            migrationBuilder.DropTable(
                name: "patient_chronic_conditions");

            migrationBuilder.DropTable(
                name: "patient_consents");

            migrationBuilder.DropTable(
                name: "patient_contacts");

            migrationBuilder.DropTable(
                name: "patient_diagnoses");

            migrationBuilder.DropTable(
                name: "patient_documents");

            migrationBuilder.DropTable(
                name: "patient_emergency_contacts");

            migrationBuilder.DropTable(
                name: "patient_guardians");

            migrationBuilder.DropTable(
                name: "patient_identifiers");

            migrationBuilder.DropTable(
                name: "patient_medications");

            migrationBuilder.DropTable(
                name: "patient_merge_logs");

            migrationBuilder.DropTable(
                name: "PaymentEntries");

            migrationBuilder.DropTable(
                name: "purchase_bill_import_components");

            migrationBuilder.DropTable(
                name: "purchase_bill_item_import_components");

            migrationBuilder.DropTable(
                name: "purchase_return_items");

            migrationBuilder.DropTable(
                name: "ReceiptEntries");

            migrationBuilder.DropTable(
                name: "sales_bill_items");

            migrationBuilder.DropTable(
                name: "sales_quotation_items");

            migrationBuilder.DropTable(
                name: "sales_return_items");

            migrationBuilder.DropTable(
                name: "stock_adjustment_items");

            migrationBuilder.DropTable(
                name: "stock_entries");

            migrationBuilder.DropTable(
                name: "transaction_items");

            migrationBuilder.DropTable(
                name: "uhid_sequences");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "cash_counter_sessions");

            migrationBuilder.DropTable(
                name: "UserDevices");

            migrationBuilder.DropTable(
                name: "hms_diagnosis_codes");

            migrationBuilder.DropTable(
                name: "hms_medications");

            migrationBuilder.DropTable(
                name: "hms_prescriptions");

            migrationBuilder.DropTable(
                name: "compositions");

            migrationBuilder.DropTable(
                name: "patient_allergies");

            migrationBuilder.DropTable(
                name: "import_cost_components");

            migrationBuilder.DropTable(
                name: "purchase_bill_items");

            migrationBuilder.DropTable(
                name: "sales_quotations");

            migrationBuilder.DropTable(
                name: "stock_adjustments");

            migrationBuilder.DropTable(
                name: "Racks");

            migrationBuilder.DropTable(
                name: "Transactions");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "hms_encounters");

            migrationBuilder.DropTable(
                name: "Stores");

            migrationBuilder.DropTable(
                name: "CreditNotes");

            migrationBuilder.DropTable(
                name: "DebitNotes");

            migrationBuilder.DropTable(
                name: "JournalVouchers");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "Receipts");

            migrationBuilder.DropTable(
                name: "purchase_bills");

            migrationBuilder.DropTable(
                name: "purchase_returns");

            migrationBuilder.DropTable(
                name: "sales_returns");

            migrationBuilder.DropTable(
                name: "hms_appointments");

            migrationBuilder.DropTable(
                name: "sales_bills");

            migrationBuilder.DropTable(
                name: "hms_departments");

            migrationBuilder.DropTable(
                name: "hms_doctors");

            migrationBuilder.DropTable(
                name: "patients");

            migrationBuilder.DropTable(
                name: "Settings");

            migrationBuilder.DropTable(
                name: "items");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "ItemCompanies");

            migrationBuilder.DropTable(
                name: "MainUnits");

            migrationBuilder.DropTable(
                name: "Units");

            migrationBuilder.DropTable(
                name: "Companies");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "FiscalYears");

            migrationBuilder.DropTable(
                name: "Accounts");

            migrationBuilder.DropTable(
                name: "AccountGroups");
        }
    }
}
