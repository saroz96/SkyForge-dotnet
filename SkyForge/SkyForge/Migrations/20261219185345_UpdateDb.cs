using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkyForge.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "claim_import_vat",
                table: "purchase_bills");

            migrationBuilder.DropColumn(
                name: "cif_value_per_item",
                table: "purchase_bill_items");

            migrationBuilder.DropColumn(
                name: "customs_duty_per_item",
                table: "purchase_bill_items");

            migrationBuilder.DropColumn(
                name: "excise_duty_per_item",
                table: "purchase_bill_items");

            migrationBuilder.DropColumn(
                name: "hs_code_per_item",
                table: "purchase_bill_items");

            migrationBuilder.DropColumn(
                name: "import_vat_per_item",
                table: "purchase_bill_items");

            migrationBuilder.DropColumn(
                name: "weight_kg_per_item",
                table: "purchase_bill_items");

            migrationBuilder.DropColumn(
                name: "is_capitalized",
                table: "purchase_bill_import_components");

            migrationBuilder.DropColumn(
                name: "is_vat_credited",
                table: "purchase_bill_import_components");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "claim_import_vat",
                table: "purchase_bills",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "cif_value_per_item",
                table: "purchase_bill_items",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "customs_duty_per_item",
                table: "purchase_bill_items",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "excise_duty_per_item",
                table: "purchase_bill_items",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "hs_code_per_item",
                table: "purchase_bill_items",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "import_vat_per_item",
                table: "purchase_bill_items",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "weight_kg_per_item",
                table: "purchase_bill_items",
                type: "numeric(10,3)",
                precision: 10,
                scale: 3,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_capitalized",
                table: "purchase_bill_import_components",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_vat_credited",
                table: "purchase_bill_import_components",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }
    }
}
