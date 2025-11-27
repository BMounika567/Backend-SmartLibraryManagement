using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using SmartLibraryManagementSystem_Backend.DTOs.LibrarianInvitation;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LibrarianInvitationController : BaseController
    {
        private readonly ILibrarianInvitationService _service;
        public LibrarianInvitationController(ILibrarianInvitationService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _service.GetAllAsync(tenantId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("active")]
        public async Task<IActionResult> GetActiveInvitations()
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _service.GetActiveInvitationsAsync(tenantId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("expired")]
        public async Task<IActionResult> GetExpiredInvitations()
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _service.GetExpiredInvitationsAsync(tenantId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("code/{invitationCode}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetByInvitationCode(string invitationCode)
        {
            try
            {
                var result = await _service.GetByInvitationCodeAsync(invitationCode);
                if (result == null) return NotFound(new { success = false, message = "Invitation not found" });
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
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateLibrarianInvitationDto dto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var tenantId = GetTenantId();
                var createdBy = GetUserId();
                var result = await _service.CreateAsync(dto, tenantId, createdBy);
                return Ok(new { success = true, data = result, message = "Librarian invitation created successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("use")]
        [AllowAnonymous]
        public async Task<IActionResult> UseInvitation([FromBody] UseInvitationDto dto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var result = await _service.UseInvitationAsync(dto);
                return Ok(new { success = true, data = result, message = "Invitation used successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("resend")]
        public async Task<IActionResult> ResendInvitation([FromBody] ResendInvitationDto dto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var result = await _service.ResendInvitationAsync(dto);
                return Ok(new { success = true, data = result, message = "Invitation resent successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateLibrarianInvitationDto dto)
        {
            try
            {
                if (id != dto.Id) return BadRequest(new { success = false, message = "Mismatched Invitation ID" });
                var result = await _service.UpdateAsync(dto);
                return Ok(new { success = true, data = result, message = "Invitation updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var result = await _service.DeleteAsync(id);
                if (!result) return NotFound(new { success = false, message = "Invitation not found" });
                return Ok(new { success = true, message = "Invitation deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}