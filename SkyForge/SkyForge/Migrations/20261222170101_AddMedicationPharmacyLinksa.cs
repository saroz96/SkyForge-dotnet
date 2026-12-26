using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkyForge.Migrations
{
    /// <inheritdoc />
    public partial class AddMedicationPharmacyLinksa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_hms_medications_compositions_CompositionId",
                table: "hms_medications");

            migrationBuilder.DropForeignKey(
                name: "FK_hms_medications_items_ItemId",
                table: "hms_medications");

            migrationBuilder.AlterColumn<int>(
                name: "MedicationId",
                table: "hms_prescription_items",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.CreateIndex(
                name: "IX_hms_medications_CompositionId_ItemId",
                table: "hms_medications",
                columns: new[] { "CompositionId", "ItemId" },
                unique: true,
                filter: "\"CompositionId\" IS NOT NULL OR \"ItemId\" IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_hms_medications_compositions_CompositionId",
                table: "hms_medications",
                column: "CompositionId",
                principalTable: "compositions",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_hms_medications_items_ItemId",
                table: "hms_medications",
                column: "ItemId",
                principalTable: "items",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_hms_medications_compositions_CompositionId",
                table: "hms_medications");

            migrationBuilder.DropForeignKey(
                name: "FK_hms_medications_items_ItemId",
                table: "hms_medications");

            migrationBuilder.DropIndex(
                name: "IX_hms_medications_CompositionId_ItemId",
                table: "hms_medications");

            migrationBuilder.AlterColumn<int>(
                name: "MedicationId",
                table: "hms_prescription_items",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_hms_medications_compositions_CompositionId",
                table: "hms_medications",
                column: "CompositionId",
                principalTable: "compositions",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_hms_medications_items_ItemId",
                table: "hms_medications",
                column: "ItemId",
                principalTable: "items",
                principalColumn: "id");
        }
    }
}
