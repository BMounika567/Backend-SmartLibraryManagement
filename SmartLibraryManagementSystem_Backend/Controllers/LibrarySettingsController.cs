using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartLibraryManagementSystem_Backend.Attributes;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using SmartLibraryManagementSystem_Backend.DTOs.LibrarySettings;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LibrarySettingsController : BaseController
    {
        private readonly ILibrarySettingsService _service;
        public LibrarySettingsController(ILibrarySettingsService service)
        {
            _service = service;
        }
        [HttpPost("get")]
        public async Task<IActionResult> Get()
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _service.GetByTenantIdAsync(tenantId);
                if (result == null) return NotFound(new { success = false, message = "Settings not found" });
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("create")]
        [Authorize(Roles = "LibraryAdmin")]
        public async Task<IActionResult> Create([FromBody] CreateLibrarySettingsDto dto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var tenantId = GetTenantId();
                var result = await _service.CreateAsync(dto, tenantId);
                return Ok(new { success = true, data = result, message = "Library settings created successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("update")]
        [Authorize(Roles = "LibraryAdmin,Librarian")]
        [Audit("UPDATE", "LibrarySettings")]
        public async Task<IActionResult> Update([FromBody] UpdateLibrarySettingsDto dto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var tenantId = GetTenantId();
                var result = await _service.UpdateAsync(dto, tenantId);
                return Ok(new { success = true, data = result, message = "Library settings updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("delete")]
        [Authorize(Roles = "LibraryAdmin")]
        public async Task<IActionResult> Delete()
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _service.DeleteAsync(tenantId);
                if (!result) return NotFound(new { success = false, message = "Settings not found" });
                return Ok(new { success = true, message = "Library settings deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}