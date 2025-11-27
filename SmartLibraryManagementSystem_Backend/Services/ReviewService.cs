using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using SmartLibraryManagementSystem_Backend.Models;
namespace SmartLibraryManagementSystem_Backend.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;
        public ReviewService(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }
        public async Task<Review> CreateReviewAsync(CreateReviewDto dto, Guid tenantId)
        {
            if (await _reviewRepository.HasUserReviewedBookAsync(dto.UserId, dto.BookId, tenantId.ToString()))
            {
                throw new InvalidOperationException("User has already reviewed this book");
            }
            if (!await _reviewRepository.HasUserBorrowedBookAsync(dto.UserId, dto.BookId, tenantId.ToString()))
            {
                throw new InvalidOperationException("You can only review books that you have borrowed from the library");
            }
            return await _reviewRepository.CreateReviewAsync(dto, tenantId.ToString());
        }
        public async Task<Review?> UpdateReviewAsync(Guid reviewId, UpdateReviewDto dto, Guid tenantId)
        {
            return await _reviewRepository.UpdateReviewAsync(reviewId, dto, tenantId.ToString());
        }
        public async Task<bool> DeleteReviewAsync(Guid reviewId, Guid tenantId)
        {
            return await _reviewRepository.DeleteReviewAsync(reviewId, tenantId.ToString());
        }
        public async Task<IEnumerable<ReviewDto>> GetBookReviewsAsync(Guid bookId, Guid tenantId)
        {
            return await _reviewRepository.GetBookReviewsAsync(bookId, tenantId.ToString());
        }
        public async Task<IEnumerable<ReviewDto>> GetUserReviewsAsync(Guid userId, Guid tenantId)
        {
            return await _reviewRepository.GetUserReviewsAsync(userId, tenantId.ToString());
        }
        public async Task<BookRatingDto> GetBookAverageRatingAsync(Guid bookId, Guid tenantId)
        {
            return await _reviewRepository.GetBookAverageRatingAsync(bookId, tenantId.ToString());
        }
        public async Task<IEnumerable<TopRatedBookDto>> GetTopRatedBooksAsync(Guid tenantId, int limit = 10)
        {
            return await _reviewRepository.GetTopRatedBooksAsync(tenantId.ToString(), limit);
        }
        public async Task<bool> HasUserReviewedBookAsync(Guid userId, Guid bookId, Guid tenantId)
        {
            return await _reviewRepository.HasUserReviewedBookAsync(userId, bookId, tenantId.ToString());
        }
    }
}