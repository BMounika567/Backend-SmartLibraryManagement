using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly ContextClass _context;
        public ReviewRepository(ContextClass context)
        {
            _context = context;
        }
        public async Task<Review> CreateReviewAsync(CreateReviewDto dto, string tenantId)
        {
            var tenantGuid = Guid.Parse(tenantId);
            if (await HasUserReviewedBookAsync(dto.UserId, dto.BookId, tenantId))
                throw new Exception("User has already reviewed this book");
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == dto.BookId && b.TenantId == tenantGuid);
            if (book == null) throw new Exception("Book not found");
            var userExists = await _context.Users.AnyAsync(u => u.Id == dto.UserId && u.TenantId == tenantGuid);
            if (!userExists) throw new Exception("User not found");
            var review = new Review
            {
                Id = Guid.NewGuid(),
                TenantId = tenantGuid,
                BookId = dto.BookId,
                UserId = dto.UserId,
                Rating = dto.Rating,
                Comment = dto.Comment
            };
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
            return review;
        }
        public async Task<Review?> UpdateReviewAsync(Guid reviewId, UpdateReviewDto dto, string tenantId)
        {
            var tenantGuid = Guid.Parse(tenantId);
            var review = await _context.Reviews
                .FirstOrDefaultAsync(r => r.Id == reviewId && r.TenantId == tenantGuid);
            if (review == null) return null;
            review.Rating = dto.Rating;
            review.Comment = dto.Comment;
            await _context.SaveChangesAsync();
            return review;
        }
        public async Task<bool> DeleteReviewAsync(Guid reviewId, string tenantId)
        {
            var tenantGuid = Guid.Parse(tenantId);
            var review = await _context.Reviews
                .FirstOrDefaultAsync(r => r.Id == reviewId && r.TenantId == tenantGuid);
            if (review == null) return false;
            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<IEnumerable<ReviewDto>> GetBookReviewsAsync(Guid bookId, string tenantId)
        {
            var tenantGuid = Guid.Parse(tenantId);
            return await _context.Reviews
                .Where(r => r.BookId == bookId && r.TenantId == tenantGuid)
                .Include(r => r.User)
                .Include(r => r.Book)
                .OrderByDescending(r => r.CreatedDate)
                .Select(r => new ReviewDto
                {
                    Id = r.Id,
                    BookId = r.BookId,
                    UserId = r.UserId,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedDate = r.CreatedDate,
                    UserName = r.User.Name,
                    BookTitle = r.Book.Title
                })
                .ToListAsync();
        }
        public async Task<IEnumerable<ReviewDto>> GetUserReviewsAsync(Guid userId, string tenantId)
        {
            var tenantGuid = Guid.Parse(tenantId);
            return await _context.Reviews
                .Where(r => r.UserId == userId && r.TenantId == tenantGuid)
                .Include(r => r.User)
                .Include(r => r.Book)
                .OrderByDescending(r => r.CreatedDate)
                .Select(r => new ReviewDto
                {
                    Id = r.Id,
                    BookId = r.BookId,
                    UserId = r.UserId,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedDate = r.CreatedDate,
                    UserName = r.User.Name,
                    BookTitle = r.Book.Title
                })
                .ToListAsync();
        }
        public async Task<BookRatingDto> GetBookAverageRatingAsync(Guid bookId, string tenantId)
        {
            var tenantGuid = Guid.Parse(tenantId);
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == bookId && b.TenantId == tenantGuid);
            if (book == null) throw new Exception("Book not found");
            var reviews = await _context.Reviews
                .Where(r => r.BookId == bookId && r.TenantId == tenantGuid)
                .ToListAsync();
            var ratingDistribution = new int[5];
            foreach (var review in reviews)
            {
                ratingDistribution[review.Rating - 1]++;
            }
            return new BookRatingDto
            {
                BookId = bookId,
                BookTitle = book.Title,
                AverageRating = reviews.Any() ? Math.Round(reviews.Average(r => r.Rating), 2) : 0,
                TotalReviews = reviews.Count,
                RatingDistribution = ratingDistribution
            };
        }
        public async Task<IEnumerable<TopRatedBookDto>> GetTopRatedBooksAsync(string tenantId, int limit = 10)
        {
            var tenantGuid = Guid.Parse(tenantId);
            return await _context.Reviews
                .Where(r => r.TenantId == tenantGuid)
                .GroupBy(r => new { r.BookId, r.Book.Title, r.Book.Author, r.Book.CoverImageUrl })
                .Select(g => new TopRatedBookDto
                {
                    BookId = g.Key.BookId,
                    Title = g.Key.Title,
                    Author = g.Key.Author,
                    AverageRating = Math.Round(g.Average(r => r.Rating), 2),
                    TotalReviews = g.Count(),
                    CoverImageUrl = g.Key.CoverImageUrl
                })
                .Where(b => b.TotalReviews >= 3)
                .OrderByDescending(b => b.AverageRating)
                .ThenByDescending(b => b.TotalReviews)
                .Take(limit)
                .ToListAsync();
        }
        public async Task<bool> HasUserReviewedBookAsync(Guid userId, Guid bookId, string tenantId)
        {
            var tenantGuid = Guid.Parse(tenantId);
            return await _context.Reviews
                .AnyAsync(r => r.UserId == userId && r.BookId == bookId && r.TenantId == tenantGuid);
        }
        public async Task<bool> HasUserBorrowedBookAsync(Guid userId, Guid bookId, string tenantId)
        {
            var tenantGuid = Guid.Parse(tenantId);
            return await _context.BookIssues
                .Include(bi => bi.BookCopy)
                .AnyAsync(bi => bi.UserId == userId && 
                               bi.BookCopy.BookId == bookId && 
                               bi.TenantId == tenantGuid);
        }
    }
}