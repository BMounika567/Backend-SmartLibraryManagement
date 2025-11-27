using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Data
{
    public class ContextClass : DbContext
    {
        public ContextClass(DbContextOptions<ContextClass> options) : base(options) { }
        public DbSet<Library> Libraries { get; set; }
        public DbSet<LibrarySettings> LibrarySettings { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<BookCategory> BookCategories { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<BookCopy> BookCopies { get; set; }
        public DbSet<BookIssue> BookIssues { get; set; }
        public DbSet<BookReservation> BookReservations { get; set; }
        public DbSet<FinePayment> FinePayments { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<LibraryRegistrationRequest> LibraryRegistrationRequests { get; set; }
        public DbSet<LibrarianInvitation> LibrarianInvitations { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<BookRequest> BookRequests { get; set; }
        public DbSet<BookReturnRequest> BookReturnRequests { get; set; }
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>()
                .HasOne(u => u.Library)
                .WithMany(l => l.Users)
                .HasForeignKey(u => u.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Book>()
                .HasOne(b => b.Category)
                .WithMany(c => c.Books)
                .HasForeignKey(b => b.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<BookCopy>()
                .HasOne(bc => bc.Book)
                .WithMany(b => b.Copies)
                .HasForeignKey(bc => bc.BookId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<BookIssue>()
                .HasOne(bi => bi.BookCopy)
                .WithMany()
                .HasForeignKey(bi => bi.BookCopyId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<BookIssue>()
                .HasOne(bi => bi.User)
                .WithMany(u => u.BookIssues)
                .HasForeignKey(bi => bi.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<FinePayment>()
                .HasOne(fp => fp.BookIssue)
                .WithMany(bi => bi.FinePayments)
                .HasForeignKey(fp => fp.BookIssueId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<FinePayment>()
                .HasOne(fp => fp.User)
                .WithMany(u => u.FinePayments)
                .HasForeignKey(fp => fp.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<FinePayment>()
                .HasOne(fp => fp.Librarian)
                .WithMany()
                .HasForeignKey(fp => fp.LibrarianId)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<BookReservation>()
                .HasOne(br => br.Book)
                .WithMany(b => b.BookReservations)
                .HasForeignKey(br => br.BookId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<BookReservation>()
                .HasOne(br => br.User)
                .WithMany(u => u.BookReservations)
                .HasForeignKey(br => br.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Review>()
                .HasOne(r => r.Book)
                .WithMany(b => b.Reviews)
                .HasForeignKey(r => r.BookId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Review>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<AuditLog>()
                .HasOne(a => a.User)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(a => a.PerformedBy)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<LibraryRegistrationRequest>()
                .HasOne(r => r.ApprovedByUser)
                .WithMany()
                .HasForeignKey(r => r.ApprovedBy)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<RefreshToken>()
                .HasOne(rt => rt.User)
                .WithMany()
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Document>()
                .HasOne(d => d.User)
                .WithMany()
                .HasForeignKey(d => d.UploadedBy)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<BookRequest>()
                .HasOne(br => br.Book)
                .WithMany()
                .HasForeignKey(br => br.BookId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<BookRequest>()
                .HasOne(br => br.User)
                .WithMany()
                .HasForeignKey(br => br.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<BookRequest>()
                .HasOne(br => br.ApprovedByLibrarian)
                .WithMany()
                .HasForeignKey(br => br.ApprovedByLibrarianId)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<BookRequest>()
                .HasOne(br => br.BookIssue)
                .WithOne()
                .HasForeignKey<BookRequest>(br => br.BookIssueId)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<BookReturnRequest>()
                .HasOne(brr => brr.BookIssue)
                .WithMany()
                .HasForeignKey(brr => brr.BookIssueId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<BookReturnRequest>()
                .HasOne(brr => brr.User)
                .WithMany()
                .HasForeignKey(brr => brr.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<BookReturnRequest>()
                .HasOne(brr => brr.ApprovedByLibrarian)
                .WithMany()
                .HasForeignKey(brr => brr.ApprovedByLibrarianId)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<PasswordResetToken>()
                .HasOne(prt => prt.User)
                .WithMany()
                .HasForeignKey(prt => prt.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            var libraryId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            var libraryAdminId = Guid.Parse("22222222-2222-2222-2222-222222222222");
            var memberUserId = Guid.Parse("33333333-3333-3333-3333-333333333333");
            var superAdminId = Guid.Parse("44444444-4444-4444-4444-444444444444");
            var categoryId = Guid.Parse("55555555-5555-5555-5555-555555555555");
            var bookId = Guid.Parse("66666666-6666-6666-6666-666666666666");
            var bookCopyId = Guid.Parse("77777777-7777-7777-7777-777777777777");
            var notificationId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
            var seedDate = new DateTime(2025, 01, 01);
            modelBuilder.Entity<Library>().HasData(new Library
            {
                Id = libraryId,
                CreatedDate = seedDate,
                Name = "Central Smart Library",
                Code = "LIB001",
                Address = "Hyderabad, India",
                Phone = "9999999999",
                LogoUrl = "/images/library-logo.png",
                IsActive = true
            });
            modelBuilder.Entity<LibrarySettings>().HasData(new LibrarySettings
            {
                Id = Guid.Parse("99999999-9999-9999-9999-999999999999"),
                CreatedDate = seedDate,
                TenantId = libraryId,
                MaxBooksAllowed = 5,
                MaxDaysAllowed = 14,
                FinePerDay = 5,
                MembershipFee = 200
            });
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = libraryAdminId,
                    TenantId = libraryId,
                    CreatedDate = seedDate,
                    Name = "Admin User",
                    Email = "admin@centralibrary.com",
                    PasswordHash = "$2a$11$vI8aWBnW3fID.ZQ4/zo1G.q1lRps.9cGLcZEiGDMVr5yUP1KUOYTa",
                    Role = "LibraryAdmin",
                    IsApprovedByAdmin = true,
                    LibraryMembershipId = "LIB-ADMIN-001"
                },
                new User
                {
                    Id = memberUserId,
                    TenantId = libraryId,
                    CreatedDate = seedDate,
                    Name = "John Doe",
                    Email = "john.doe@gmail.com",
                    PasswordHash = "$2a$11$YQigg4HaBVXMzC1Y6Bt7/.VqGTLsQVHpkKnpXm58jMNrC/nDh7P0e",
                    Role = "Member",
                    IsApprovedByAdmin = true,
                    LibraryMembershipId = "LIB-MEM-001"
                }
            );
            modelBuilder.Entity<BookCategory>().HasData(new BookCategory
            {
                Id = categoryId,
                TenantId = libraryId,
                CreatedDate = seedDate,
                Name = "Technology"
            });
            modelBuilder.Entity<Book>().HasData(new Book
            {
                Id = bookId,
                TenantId = libraryId,
                CreatedDate = seedDate,
                Title = "Learning C#",
                Author = "John Smith",
                ISBN = "ISBN-12345",
                Description = "A complete guide to learn C# for beginners",
                CategoryId = categoryId,
                CoverImageUrl = "/books/csharp.png",
                PublishYear = 2022,
                TotalCopies = 5,
                AvailableCopies = 4,
                ShelfNumber = "A12",
                Section = "Programming"
            });
            modelBuilder.Entity<BookCopy>().HasData(new BookCopy
            {
                Id = bookCopyId,
                TenantId = libraryId,
                CreatedDate = seedDate,
                BookId = bookId,
                CopyNumber = 1,
                Barcode = "BC12345",
                QRCode = "QR12345",
                Status = BookCopyStatus.Available
            });
            modelBuilder.Entity<Notification>().HasData(new Notification
            {
                Id = notificationId,
                TenantId = libraryId,
                CreatedDate = seedDate,
                UserId = memberUserId,
                Message = "Welcome to the library! Your account has been activated.",
                IsEmailSent = true,
                SentDate = seedDate
            });
        }
    }
}
