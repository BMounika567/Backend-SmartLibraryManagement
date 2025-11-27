using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartLibraryManagementSystem_Backend.Migrations
{
    /// <inheritdoc />
    public partial class CleanPasswordImplementation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsEmailVerified",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "EmailDomain",
                table: "LibraryRegistrationRequests");

            migrationBuilder.DropColumn(
                name: "EmailDomain",
                table: "Libraries");

            migrationBuilder.AddColumn<Guid>(
                name: "UserId1",
                table: "SearchHistories",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SearchHistories_UserId1",
                table: "SearchHistories",
                column: "UserId1");

            migrationBuilder.AddForeignKey(
                name: "FK_SearchHistories_Users_UserId1",
                table: "SearchHistories",
                column: "UserId1",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SearchHistories_Users_UserId1",
                table: "SearchHistories");

            migrationBuilder.DropIndex(
                name: "IX_SearchHistories_UserId1",
                table: "SearchHistories");

            migrationBuilder.DropColumn(
                name: "UserId1",
                table: "SearchHistories");

            migrationBuilder.AddColumn<bool>(
                name: "IsEmailVerified",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "EmailDomain",
                table: "LibraryRegistrationRequests",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EmailDomain",
                table: "Libraries",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Libraries",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "EmailDomain",
                value: "centralibrary.com");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "IsEmailVerified",
                value: true);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "IsEmailVerified",
                value: true);
        }
    }
}
