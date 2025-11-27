using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface
{
    public interface IReviewRepository
    {
        Task<Review> CreateReviewAsync(CreateReviewDto dto, string tenantId);
        Task<Review?> UpdateReviewAsync(Guid reviewId, UpdateReviewDto dto, string tenantId);
        Task<bool> DeleteReviewAsync(Guid reviewId, string tenantId);
        Task<IEnumerable<ReviewDto>> GetBookReviewsAsync(Guid bookId, string tenantId);
        Task<IEnumerable<ReviewDto>> GetUserReviewsAsync(Guid userId, string tenantId);
        Task<BookRatingDto> GetBookAverageRatingAsync(Guid bookId, string tenantId);
        Task<IEnumerable<TopRatedBookDto>> GetTopRatedBooksAsync(string tenantId, int limit = 10);
        Task<bool> HasUserReviewedBookAsync(Guid userId, Guid bookId, string tenantId);
        Task<bool> HasUserBorrowedBookAsync(Guid userId, Guid bookId, string tenantId);
    }
}