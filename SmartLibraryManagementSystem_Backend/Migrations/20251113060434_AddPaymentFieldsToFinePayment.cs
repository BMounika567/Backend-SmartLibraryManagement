using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartLibraryManagementSystem_Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymentFieldsToFinePayment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "LibrarianId",
                table: "FinePayments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "FinePayments",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentType",
                table: "FinePayments",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReceiptId",
                table: "FinePayments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransactionId",
                table: "FinePayments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FinePayments_LibrarianId",
                table: "FinePayments",
                column: "LibrarianId");

            migrationBuilder.AddForeignKey(
                name: "FK_FinePayments_Users_LibrarianId",
                table: "FinePayments",
                column: "LibrarianId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FinePayments_Users_LibrarianId",
                table: "FinePayments");

            migrationBuilder.DropIndex(
                name: "IX_FinePayments_LibrarianId",
                table: "FinePayments");

            migrationBuilder.DropColumn(
                name: "LibrarianId",
                table: "FinePayments");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "FinePayments");

            migrationBuilder.DropColumn(
                name: "PaymentType",
                table: "FinePayments");

            migrationBuilder.DropColumn(
                name: "ReceiptId",
                table: "FinePayments");

            migrationBuilder.DropColumn(
                name: "TransactionId",
                table: "FinePayments");
        }
    }
}
