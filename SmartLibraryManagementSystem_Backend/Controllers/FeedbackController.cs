using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using SmartLibraryManagementSystem_Backend.Data;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FeedbackController : BaseController
    {
        private readonly ContextClass _context;
        public FeedbackController(ContextClass context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllFeedback()
        {
            try
            {
                var tenantId = GetTenantId();
                var feedback = new List<object>();
                return Ok(new { success = true, data = feedback });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateFeedback([FromBody] CreateFeedbackDto dto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var userId = GetUserId();
                var tenantId = GetTenantId();
                var feedback = new
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    TenantId = tenantId,
                    Subject = dto.Subject,
                    Message = dto.Message,
                    Rating = dto.Rating,
                    CreatedDate = DateTime.UtcNow
                };
                return Ok(new { success = true, data = feedback, message = "Feedback submitted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
    public class CreateFeedbackDto
    {
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public int Rating { get; set; }
    }
}