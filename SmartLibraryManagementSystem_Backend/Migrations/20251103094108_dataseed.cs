using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartLibraryManagementSystem_Backend.Migrations
{
    /// <inheritdoc />
    public partial class dataseed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "BookCategories",
                columns: new[] { "Id", "CreatedDate", "LibraryId", "Name", "TenantId", "UpdatedDate" },
                values: new object[] { new Guid("44444444-4444-4444-4444-444444444444"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Technology", new Guid("11111111-1111-1111-1111-111111111111"), null });

            migrationBuilder.InsertData(
                table: "Libraries",
                columns: new[] { "Id", "Address", "Code", "CreatedDate", "EmailDomain", "IsActive", "LogoUrl", "Name", "Phone", "UpdatedDate" },
                values: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), "Hyderabad, India", "LIB001", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "centralibrary.com", true, "/images/library-logo.png", "Central Smart Library", "9999999999", null });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "AvailableCopies", "CategoryId", "CoverImageUrl", "CreatedDate", "Description", "ISBN", "LibraryId", "PublishYear", "Section", "ShelfNumber", "TenantId", "Title", "TotalCopies", "UpdatedDate" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555555"), "John Smith", 4, new Guid("44444444-4444-4444-4444-444444444444"), "/books/csharp.png", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A complete guide to learn C# for beginners", "ISBN-12345", null, 2022, "Programming", "A12", new Guid("11111111-1111-1111-1111-111111111111"), "Learning C#", 5, null });

            migrationBuilder.InsertData(
                table: "LibrarySettings",
                columns: new[] { "Id", "CreatedDate", "FinePerDay", "LibraryId", "MaxBooksAllowed", "MaxDaysAllowed", "MembershipFee", "UpdatedDate" },
                values: new object[] { new Guid("88888888-8888-8888-8888-888888888888"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5m, new Guid("11111111-1111-1111-1111-111111111111"), 5, 14, 200m, null });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedDate", "Email", "IsApprovedByAdmin", "IsEmailVerified", "LibraryMembershipId", "Name", "PasswordHash", "Role", "TenantId", "UpdatedDate" },
                values: new object[,]
                {
                    { new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@centralibrary.com", true, true, "LIB-ADMIN-001", "Admin User", "admin123", "LibraryAdmin", new Guid("11111111-1111-1111-1111-111111111111"), null },
                    { new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "john.doe@gmail.com", true, true, "LIB-MEM-001", "John Doe", "user123", "Member", new Guid("11111111-1111-1111-1111-111111111111"), null }
                });

            migrationBuilder.InsertData(
                table: "BookCopies",
                columns: new[] { "Id", "Barcode", "BookId", "CopyNumber", "CreatedDate", "QRCode", "Status", "TenantId", "UpdatedDate" },
                values: new object[] { new Guid("66666666-6666-6666-6666-666666666666"), "BC12345", new Guid("55555555-5555-5555-5555-555555555555"), 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "QR12345", 0, new Guid("11111111-1111-1111-1111-111111111111"), null });

            migrationBuilder.InsertData(
                table: "DigitalContents",
                columns: new[] { "Id", "ContentType", "CreatedDate", "Description", "FileUrl", "TenantId", "Title", "UpdatedDate", "UploadedBy" },
                values: new object[] { new Guid("77777777-7777-7777-7777-777777777777"), "PDF", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Basic C# learning notes", "/files/csharp-notes.pdf", new Guid("11111111-1111-1111-1111-111111111111"), "C# Beginner Notes", null, new Guid("22222222-2222-2222-2222-222222222222") });

            migrationBuilder.InsertData(
                table: "Notifications",
                columns: new[] { "Id", "CreatedDate", "IsEmailSent", "Message", "SentDate", "TenantId", "UpdatedDate", "UserId" },
                values: new object[] { new Guid("ff45ee7a-3c6c-4243-acd9-d3c20b544d73"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Welcome to the library! Your account has been activated.", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("11111111-1111-1111-1111-111111111111"), null, new Guid("33333333-3333-3333-3333-333333333333") });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666666"));

            migrationBuilder.DeleteData(
                table: "DigitalContents",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777777"));

            migrationBuilder.DeleteData(
                table: "LibrarySettings",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888888"));

            migrationBuilder.DeleteData(
                table: "Notifications",
                keyColumn: "Id",
                keyValue: new Guid("ff45ee7a-3c6c-4243-acd9-d3c20b544d73"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"));

            migrationBuilder.DeleteData(
                table: "BookCategories",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"));

            migrationBuilder.DeleteData(
                table: "Libraries",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));
        }
    }
}
