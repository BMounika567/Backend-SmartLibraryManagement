using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartLibraryManagementSystem_Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddPhoneNumberToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_BookBookTags",
                table: "BookBookTags");

            migrationBuilder.DropIndex(
                name: "IX_BookBookTags_BookId",
                table: "BookBookTags");

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "Users",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsSmsDelivered",
                table: "Notifications",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSmsEnabled",
                table: "Notifications",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "SmsDeliveredDate",
                table: "Notifications",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_BookBookTags",
                table: "BookBookTags",
                columns: new[] { "BookId", "TagId" });

            migrationBuilder.UpdateData(
                table: "Notifications",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                columns: new[] { "IsSmsDelivered", "IsSmsEnabled", "SmsDeliveredDate" },
                values: new object[] { false, false, null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "PhoneNumber",
                value: null);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "PhoneNumber",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_BookBookTags",
                table: "BookBookTags");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IsSmsDelivered",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "IsSmsEnabled",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "SmsDeliveredDate",
                table: "Notifications");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BookBookTags",
                table: "BookBookTags",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_BookBookTags_BookId",
                table: "BookBookTags",
                column: "BookId");
        }
    }
}
