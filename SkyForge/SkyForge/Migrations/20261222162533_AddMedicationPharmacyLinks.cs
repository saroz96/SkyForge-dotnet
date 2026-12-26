using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkyForge.Migrations
{
    /// <inheritdoc />
    public partial class AddMedicationPharmacyLinks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CompositionId",
                table: "hms_medications",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ItemId",
                table: "hms_medications",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "NeedsReview",
                table: "hms_medications",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_hms_medications_CompositionId",
                table: "hms_medications",
                column: "CompositionId");

            migrationBuilder.CreateIndex(
                name: "IX_hms_medications_ItemId",
                table: "hms_medications",
                column: "ItemId");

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
                name: "IX_hms_medications_CompositionId",
                table: "hms_medications");

            migrationBuilder.DropIndex(
                name: "IX_hms_medications_ItemId",
                table: "hms_medications");

            migrationBuilder.DropColumn(
                name: "CompositionId",
                table: "hms_medications");

            migrationBuilder.DropColumn(
                name: "ItemId",
                table: "hms_medications");

            migrationBuilder.DropColumn(
                name: "NeedsReview",
                table: "hms_medications");
        }
    }
}
