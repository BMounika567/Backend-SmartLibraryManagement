using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.DTOs.LibraryRegistration;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibraryRegistrationController : BaseController
    {
        private readonly ILibraryRegistrationService _registrationService;
        public LibraryRegistrationController(ILibraryRegistrationService registrationService)
        {
            _registrationService = registrationService;
        }
        [HttpPost("submit")]
        public async Task<IActionResult> SubmitRegistration([FromForm] LibraryRegistrationDto dto, IFormFile? logoFile)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
                if (logoFile != null)
                {
                    var logoUrl = await SaveLogoFileAsync(logoFile);
                    dto.LogoUrl = logoUrl;
                }
                var request = await _registrationService.SubmitRegistrationAsync(dto);
                return Ok(new { success = true, data = request, message = "Library registration submitted successfully. Please wait for admin approval." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        private async Task<string> SaveLogoFileAsync(IFormFile logoFile)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var fileExtension = Path.GetExtension(logoFile.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(fileExtension))
                throw new Exception("Only image files (jpg, jpeg, png, gif) are allowed for logo.");
            if (logoFile.Length > 5 * 1024 * 1024)
                throw new Exception("Logo file size cannot exceed 5MB.");
            var fileName = $"logo_{Guid.NewGuid()}{fileExtension}";
            var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "logos");
            if (!Directory.Exists(uploadsPath))
                Directory.CreateDirectory(uploadsPath);
            var filePath = Path.Combine(uploadsPath, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await logoFile.CopyToAsync(stream);
            }
            return $"/uploads/logos/{fileName}";
        }
        [HttpGet("pending")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> GetPendingRequests()
        {
            try
            {
                var requests = await _registrationService.GetPendingRequestsAsync();
                return Ok(new { success = true, data = requests });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("{requestId}/approve")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> ApproveRequest(Guid requestId)
        {
            try
            {
                var userId = GetUserId();
                var request = await _registrationService.ApproveRequestAsync(requestId, userId);
                return Ok(new { success = true, data = request, message = "Library registration approved successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("{requestId}/reject")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> RejectRequest(Guid requestId, [FromBody] ApproveRejectDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
                var userId = GetUserId();
                var request = await _registrationService.RejectRequestAsync(requestId, dto.Reason ?? "No reason provided", userId);
                return Ok(new { success = true, data = request, message = "Library registration rejected" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("all")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var requests = await _registrationService.GetAllAsync();
                return Ok(new { success = true, data = requests });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("{id}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var request = await _registrationService.GetByIdAsync(id);
                return Ok(new { success = true, data = request });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var result = await _registrationService.DeleteAsync(id);
                if (!result) return NotFound(new { success = false, message = "Registration request not found" });
                return Ok(new { success = true, message = "Registration request deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}