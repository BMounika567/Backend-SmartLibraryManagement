using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using SmartLibraryManagementSystem_Backend.DTOs.BookRequest;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using SmartLibraryManagementSystem_Backend.Data;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BookRequestController : BaseController
    {
        private readonly IBookRequestService _service;
        public BookRequestController(IBookRequestService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllRequests([FromServices] ContextClass context)
        {
            try
            {
                var tenantId = await GetTenantIdAsync(context);
                var result = await _service.GetAllAsync(tenantId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message, details = ex.InnerException?.Message });
            }
        }
        [HttpGet("my-requests")]
        public async Task<IActionResult> GetMyRequestsGet([FromServices] ContextClass context)
        {
            try
            {
                var userId = GetUserId();
                var tenantId = await GetTenantIdAsync(context);
                var result = await _service.GetByUserIdAsync(userId, tenantId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-all")]
        public async Task<IActionResult> GetAll([FromServices] ContextClass context)
        {
            try
            {
                var tenantId = await GetTenantIdAsync(context);
                var result = await _service.GetAllAsync(tenantId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message, details = ex.InnerException?.Message });
            }
        }
        [HttpPost("get-my-requests")]
        public async Task<IActionResult> GetMyRequests([FromServices] ContextClass context)
        {
            try
            {
                var userId = GetUserId();
                var tenantId = await GetTenantIdAsync(context);
                var result = await _service.GetByUserIdAsync(userId, tenantId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get")]
        public async Task<IActionResult> GetById([FromBody] GetBookRequestDto dto)
        {
            try
            {
                var result = await _service.GetByIdAsync(Guid.Parse(dto.Id));
                if (result == null)
                    return NotFound(new { success = false, message = "Request not found" });
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateBookRequestDto dto, [FromServices] ContextClass context)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var userId = GetUserId();
                var tenantId = await GetTenantIdAsync(context);
                var result = await _service.CreateAsync(dto, userId, tenantId);
                return Ok(new { success = true, data = result, message = "Book request submitted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("approve")]
        public async Task<IActionResult> Approve([FromBody] ApproveBookRequestDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                    return BadRequest(new { success = false, message = "Validation failed", errors = errors });
                }
                var librarianId = GetUserId();
                if (librarianId == Guid.Empty)
                {
                    return BadRequest(new { success = false, message = "Invalid librarian ID" });
                }
                var result = await _service.ApproveAsync(dto.Id, dto, librarianId);
                return Ok(new { success = true, data = result, message = "Request approved successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message, details = ex.InnerException?.Message });
            }
        }
        [HttpPost("reject")]
        public async Task<IActionResult> Reject([FromBody] RejectBookRequestDto dto)
        {
            try
            {
                var librarianId = GetUserId();
                var result = await _service.RejectAsync(dto.Id, dto, librarianId);
                return Ok(new { success = true, data = result, message = "Request rejected successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("pickup-complete")]
        public async Task<IActionResult> CompletePickup([FromBody] CompletePickupDto dto)
        {
            try
            {
                var librarianId = GetUserId();
                var result = await _service.CompletePickupAsync(dto.Id, librarianId);
                return Ok(new { success = true, data = result, message = "Book issued successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("cancel")]
        public async Task<IActionResult> Cancel([FromBody] CancelBookRequestDto dto)
        {
            try
            {
                var userId = GetUserId();
                var result = await _service.CancelAsync(Guid.Parse(dto.Id), userId);
                if (!result)
                    return NotFound(new { success = false, message = "Request not found" });
                return Ok(new { success = true, message = "Request cancelled successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}