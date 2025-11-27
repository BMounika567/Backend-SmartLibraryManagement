using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface
{
    public interface IReviewService
    {
        Task<Review> CreateReviewAsync(CreateReviewDto dto, Guid tenantId);
        Task<Review?> UpdateReviewAsync(Guid reviewId, UpdateReviewDto dto, Guid tenantId);
        Task<bool> DeleteReviewAsync(Guid reviewId, Guid tenantId);
        Task<IEnumerable<ReviewDto>> GetBookReviewsAsync(Guid bookId, Guid tenantId);
        Task<IEnumerable<ReviewDto>> GetUserReviewsAsync(Guid userId, Guid tenantId);
        Task<BookRatingDto> GetBookAverageRatingAsync(Guid bookId, Guid tenantId);
        Task<IEnumerable<TopRatedBookDto>> GetTopRatedBooksAsync(Guid tenantId, int limit = 10);
        Task<bool> HasUserReviewedBookAsync(Guid userId, Guid bookId, Guid tenantId);
    }
}