using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartLibraryManagementSystem_Backend.Migrations
{
    /// <inheritdoc />
    public partial class RemoveLibraryIdFromLibrarySettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LibrarySettings_Libraries_LibraryId",
                table: "LibrarySettings");

            migrationBuilder.DropIndex(
                name: "IX_LibrarySettings_LibraryId",
                table: "LibrarySettings");

            migrationBuilder.DropColumn(
                name: "IsEmailDomainVerified",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "LibraryId",
                table: "LibrarySettings",
                newName: "TenantId");

            migrationBuilder.AddColumn<Guid>(
                name: "SettingsId",
                table: "Libraries",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Libraries",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "SettingsId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_Libraries_SettingsId",
                table: "Libraries",
                column: "SettingsId");

            migrationBuilder.AddForeignKey(
                name: "FK_Libraries_LibrarySettings_SettingsId",
                table: "Libraries",
                column: "SettingsId",
                principalTable: "LibrarySettings",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Libraries_LibrarySettings_SettingsId",
                table: "Libraries");

            migrationBuilder.DropIndex(
                name: "IX_Libraries_SettingsId",
                table: "Libraries");

            migrationBuilder.DropColumn(
                name: "SettingsId",
                table: "Libraries");

            migrationBuilder.RenameColumn(
                name: "TenantId",
                table: "LibrarySettings",
                newName: "LibraryId");

            migrationBuilder.AddColumn<bool>(
                name: "IsEmailDomainVerified",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "IsEmailDomainVerified",
                value: false);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "IsEmailDomainVerified",
                value: false);

            migrationBuilder.CreateIndex(
                name: "IX_LibrarySettings_LibraryId",
                table: "LibrarySettings",
                column: "LibraryId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_LibrarySettings_Libraries_LibraryId",
                table: "LibrarySettings",
                column: "LibraryId",
                principalTable: "Libraries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
