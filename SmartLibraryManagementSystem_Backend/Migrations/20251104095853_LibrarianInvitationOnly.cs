using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartLibraryManagementSystem_Backend.Migrations
{
    /// <inheritdoc />
    public partial class LibrarianInvitationOnly : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                keyValue: new Guid("99999999-9999-9999-9999-999999999999"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"));

            migrationBuilder.DeleteData(
                table: "BookCategories",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"));

            migrationBuilder.CreateTable(
                name: "LibrarianInvitations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    InvitationCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    IsUsed = table.Column<bool>(type: "bit", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UsedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LibrarianInvitations", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "BookCategories",
                columns: new[] { "Id", "CreatedDate", "LibraryId", "Name", "TenantId", "UpdatedDate" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555555"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Technology", new Guid("11111111-1111-1111-1111-111111111111"), null });

            migrationBuilder.InsertData(
                table: "DigitalContents",
                columns: new[] { "Id", "ContentType", "CreatedDate", "Description", "FileUrl", "TenantId", "Title", "UpdatedDate", "UploadedBy" },
                values: new object[] { new Guid("88888888-8888-8888-8888-888888888888"), "PDF", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Basic C# learning notes", "/files/csharp-notes.pdf", new Guid("11111111-1111-1111-1111-111111111111"), "C# Beginner Notes", null, new Guid("22222222-2222-2222-2222-222222222222") });

            migrationBuilder.InsertData(
                table: "LibrarySettings",
                columns: new[] { "Id", "CreatedDate", "FinePerDay", "LibraryId", "MaxBooksAllowed", "MaxDaysAllowed", "MembershipFee", "UpdatedDate" },
                values: new object[] { new Guid("99999999-9999-9999-9999-999999999999"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5m, new Guid("11111111-1111-1111-1111-111111111111"), 5, 14, 200m, null });

            migrationBuilder.InsertData(
                table: "Notifications",
                columns: new[] { "Id", "CreatedDate", "IsEmailSent", "Message", "SentDate", "TenantId", "UpdatedDate", "UserId" },
                values: new object[] { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Welcome to the library! Your account has been activated.", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("11111111-1111-1111-1111-111111111111"), null, new Guid("33333333-3333-3333-3333-333333333333") });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "PasswordHash",
                value: "$2a$11$vI8aWBnW3fID.ZQ4/zo1G.q1lRps.9cGLcZEiGDMVr5yUP1KUOYTa");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "PasswordHash",
                value: "$2a$11$YQigg4HaBVXMzC1Y6Bt7/.VqGTLsQVHpkKnpXm58jMNrC/nDh7P0e");

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "AvailableCopies", "CategoryId", "CoverImageUrl", "CreatedDate", "Description", "ISBN", "LibraryId", "PublishYear", "Section", "ShelfNumber", "TenantId", "Title", "TotalCopies", "UpdatedDate" },
                values: new object[] { new Guid("66666666-6666-6666-6666-666666666666"), "John Smith", 4, new Guid("55555555-5555-5555-5555-555555555555"), "/books/csharp.png", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A complete guide to learn C# for beginners", "ISBN-12345", null, 2022, "Programming", "A12", new Guid("11111111-1111-1111-1111-111111111111"), "Learning C#", 5, null });

            migrationBuilder.InsertData(
                table: "BookCopies",
                columns: new[] { "Id", "Barcode", "BookId", "CopyNumber", "CreatedDate", "QRCode", "Status", "TenantId", "UpdatedDate" },
                values: new object[] { new Guid("77777777-7777-7777-7777-777777777777"), "BC12345", new Guid("66666666-6666-6666-6666-666666666666"), 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "QR12345", 0, new Guid("11111111-1111-1111-1111-111111111111"), null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LibrarianInvitations");

            migrationBuilder.DeleteData(
                table: "BookCopies",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777777"));

            migrationBuilder.DeleteData(
                table: "DigitalContents",
                keyColumn: "Id",
                keyValue: new Guid("88888888-8888-8888-8888-888888888888"));

            migrationBuilder.DeleteData(
                table: "LibrarySettings",
                keyColumn: "Id",
                keyValue: new Guid("99999999-9999-9999-9999-999999999999"));

            migrationBuilder.DeleteData(
                table: "Notifications",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"));

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666666"));

            migrationBuilder.DeleteData(
                table: "BookCategories",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"));

            migrationBuilder.InsertData(
                table: "BookCategories",
                columns: new[] { "Id", "CreatedDate", "LibraryId", "Name", "TenantId", "UpdatedDate" },
                values: new object[] { new Guid("44444444-4444-4444-4444-444444444444"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Technology", new Guid("11111111-1111-1111-1111-111111111111"), null });

            migrationBuilder.InsertData(
                table: "DigitalContents",
                columns: new[] { "Id", "ContentType", "CreatedDate", "Description", "FileUrl", "TenantId", "Title", "UpdatedDate", "UploadedBy" },
                values: new object[] { new Guid("77777777-7777-7777-7777-777777777777"), "PDF", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Basic C# learning notes", "/files/csharp-notes.pdf", new Guid("11111111-1111-1111-1111-111111111111"), "C# Beginner Notes", null, new Guid("22222222-2222-2222-2222-222222222222") });

            migrationBuilder.InsertData(
                table: "LibrarySettings",
                columns: new[] { "Id", "CreatedDate", "FinePerDay", "LibraryId", "MaxBooksAllowed", "MaxDaysAllowed", "MembershipFee", "UpdatedDate" },
                values: new object[] { new Guid("88888888-8888-8888-8888-888888888888"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5m, new Guid("11111111-1111-1111-1111-111111111111"), 5, 14, 200m, null });

            migrationBuilder.InsertData(
                table: "Notifications",
                columns: new[] { "Id", "CreatedDate", "IsEmailSent", "Message", "SentDate", "TenantId", "UpdatedDate", "UserId" },
                values: new object[] { new Guid("99999999-9999-9999-9999-999999999999"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Welcome to the library! Your account has been activated.", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("11111111-1111-1111-1111-111111111111"), null, new Guid("33333333-3333-3333-3333-333333333333") });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "PasswordHash",
                value: "admin123");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                column: "PasswordHash",
                value: "user123");

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "AvailableCopies", "CategoryId", "CoverImageUrl", "CreatedDate", "Description", "ISBN", "LibraryId", "PublishYear", "Section", "ShelfNumber", "TenantId", "Title", "TotalCopies", "UpdatedDate" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555555"), "John Smith", 4, new Guid("44444444-4444-4444-4444-444444444444"), "/books/csharp.png", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A complete guide to learn C# for beginners", "ISBN-12345", null, 2022, "Programming", "A12", new Guid("11111111-1111-1111-1111-111111111111"), "Learning C#", 5, null });

            migrationBuilder.InsertData(
                table: "BookCopies",
                columns: new[] { "Id", "Barcode", "BookId", "CopyNumber", "CreatedDate", "QRCode", "Status", "TenantId", "UpdatedDate" },
                values: new object[] { new Guid("66666666-6666-6666-6666-666666666666"), "BC12345", new Guid("55555555-5555-5555-5555-555555555555"), 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "QR12345", 0, new Guid("11111111-1111-1111-1111-111111111111"), null });
        }
    }
}
