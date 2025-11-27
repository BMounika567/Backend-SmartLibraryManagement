using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReviewController : BaseController
    {
        private readonly IReviewService _reviewService;
        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }
        [HttpPost("create")]
        public async Task<IActionResult> CreateReview([FromBody] CreateReviewDto dto)
        {
            try
            {
                var tenantId = GetTenantId();
                var review = await _reviewService.CreateReviewAsync(dto, tenantId);
                return Ok(new { success = true, data = review, message = "Review created successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("update")]
        public async Task<IActionResult> UpdateReview([FromBody] UpdateReviewDto dto)
        {
            try
            {
                var tenantId = GetTenantId();
                var review = await _reviewService.UpdateReviewAsync(dto.Id, dto, tenantId);
                if (review == null) return NotFound(new { success = false, message = "Review not found" });
                return Ok(new { success = true, data = review, message = "Review updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("delete")]
        public async Task<IActionResult> DeleteReview([FromBody] DeleteReviewDto dto)
        {
            try
            {
                var tenantId = GetTenantId();
                var success = await _reviewService.DeleteReviewAsync(dto.Id, tenantId);
                if (!success) return NotFound(new { success = false, message = "Review not found" });
                return Ok(new { success = true, message = "Review deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-by-book")]
        public async Task<IActionResult> GetBookReviews([FromBody] GetBookReviewsDto dto)
        {
            try
            {
                var tenantId = GetTenantId();
                var reviews = await _reviewService.GetBookReviewsAsync(dto.BookId, tenantId);
                return Ok(new { success = true, data = reviews });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-by-user")]
        public async Task<IActionResult> GetUserReviews()
        {
            try
            {
                var tenantId = GetTenantId();
                var userId = GetUserId();
                var reviews = await _reviewService.GetUserReviewsAsync(userId, tenantId);
                return Ok(new { success = true, data = reviews });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-book-rating")]
        public async Task<IActionResult> GetBookRating([FromBody] GetBookRatingDto dto)
        {
            try
            {
                var tenantId = GetTenantId();
                var rating = await _reviewService.GetBookAverageRatingAsync(dto.BookId, tenantId);
                return Ok(new { success = true, data = rating });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-top-rated")]
        public async Task<IActionResult> GetTopRatedBooks([FromBody] GetTopRatedBooksDto dto)
        {
            try
            {
                var tenantId = GetTenantId();
                var books = await _reviewService.GetTopRatedBooksAsync(tenantId, dto.Limit);
                return Ok(new { success = true, data = books });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("can-review")]
        public async Task<IActionResult> CanUserReviewBook([FromBody] CanReviewBookDto dto)
        {
            try
            {
                var tenantId = GetTenantId();
                var hasReviewed = await _reviewService.HasUserReviewedBookAsync(dto.UserId, dto.BookId, tenantId);
                return Ok(new { 
                    success = true, 
                    data = new {
                        canReview = !hasReviewed,
                        hasReviewed = hasReviewed,
                        message = hasReviewed ? "You have already reviewed this book" : "You can review this book"
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
    public class DeleteReviewDto
    {
        public Guid Id { get; set; }
    }
    public class GetBookReviewsDto
    {
        public Guid BookId { get; set; }
    }
    public class GetBookRatingDto
    {
        public Guid BookId { get; set; }
    }
    public class GetTopRatedBooksDto
    {
        public int Limit { get; set; } = 10;
    }
    public class CanReviewBookDto
    {
        public Guid UserId { get; set; }
        public Guid BookId { get; set; }
    }
}