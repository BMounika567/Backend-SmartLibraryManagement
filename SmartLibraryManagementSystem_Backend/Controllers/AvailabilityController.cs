using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AvailabilityController : BaseController
    {
        private readonly IAvailabilityService _availabilityService;
        public AvailabilityController(IAvailabilityService availabilityService)
        {
            _availabilityService = availabilityService;
        }
        [HttpGet("book/{bookId}")]
        public async Task<IActionResult> GetBookAvailability(Guid bookId)
        {
            try
            {
                var tenantId = GetTenantId();
                var availability = await _availabilityService.GetBookAvailabilityAsync(bookId, tenantId);
                if (availability == null)
                    return NotFound(new { success = false, message = "Book not found" });
                return Ok(new { success = true, data = availability });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableBooks()
        {
            try
            {
                var tenantId = GetTenantId();
                var books = await _availabilityService.GetAvailableBooksAsync(tenantId);
                return Ok(new { success = true, data = books });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("unavailable")]
        public async Task<IActionResult> GetUnavailableBooks()
        {
            try
            {
                var tenantId = GetTenantId();
                var books = await _availabilityService.GetUnavailableBooksAsync(tenantId);
                return Ok(new { success = true, data = books });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("summary")]
        public async Task<IActionResult> GetAvailabilitySummary()
        {
            try
            {
                var tenantId = GetTenantId();
                var summary = await _availabilityService.GetAvailabilitySummaryAsync(tenantId);
                return Ok(new { success = true, data = summary });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}