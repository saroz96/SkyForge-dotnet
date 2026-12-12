using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SkyForge.Migrations
{
    /// <inheritdoc />
    public partial class AddDiagnosisAndPrescription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                name: "IX_hms_encounter_diagnoses_DiagnosisCodeId",
                table: "hms_encounter_diagnoses",
                column: "DiagnosisCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_hms_encounter_diagnoses_EncounterId_Type",
                table: "hms_encounter_diagnoses",
                columns: new[] { "EncounterId", "Type" });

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "hms_encounter_diagnoses");

            migrationBuilder.DropTable(
                name: "hms_prescription_items");

            migrationBuilder.DropTable(
                name: "hms_prescription_sequences");

            migrationBuilder.DropTable(
                name: "hms_diagnosis_codes");

            migrationBuilder.DropTable(
                name: "hms_medications");

            migrationBuilder.DropTable(
                name: "hms_prescriptions");
        }
    }
}
