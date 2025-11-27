using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using SmartLibraryManagementSystem_Backend.DTOs.BookReturnRequest;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using SmartLibraryManagementSystem_Backend.Data;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BookReturnRequestController : BaseController
    {
        private readonly IBookReturnRequestService _service;
        public BookReturnRequestController(IBookReturnRequestService service)
        {
            _service = service;
        }
        [HttpGet]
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
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-all")]
        public async Task<IActionResult> GetAllPost([FromServices] ContextClass context)
        {
            try
            {
                var tenantId = await GetTenantIdAsync(context);
                var result = await _service.GetAllAsync(tenantId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("my-requests")]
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
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id);
                if (result == null)
                    return NotFound(new { success = false, message = "Return request not found" });
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateBookReturnRequestDto dto, [FromServices] ContextClass context)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var userId = GetUserId();
                var tenantId = await GetTenantIdAsync(context);
                var result = await _service.CreateAsync(dto, userId, tenantId);
                return Ok(new { success = true, data = result, message = "Return request submitted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("{id}/process")]
        public async Task<IActionResult> Process(Guid id, [FromBody] ProcessReturnRequestDto dto)
        {
            try
            {
                var librarianId = GetUserId();
                var result = await _service.ProcessAsync(id, dto, librarianId);
                var message = dto.Approve ? "Return request approved successfully" : "Return request rejected";
                return Ok(new { success = true, data = result, message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}