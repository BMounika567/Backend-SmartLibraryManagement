using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.DTOs.LibrarySettings;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.Attributes;
using AutoMapper;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibraryController : BaseController
    {
        private readonly ILibraryService _libraryService;
        private readonly ContextClass _context;
        private readonly IMapper _mapper;
        public LibraryController(ILibraryService libraryService, ContextClass context, IMapper mapper)
        {
            _libraryService = libraryService;
            _context = context;
            _mapper = mapper;
        }
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetLibrary()
        {
            try
            {
                var tenantId = GetTenantId();
                var library = await _context.Libraries
                    .Where(l => l.Id == tenantId && l.IsActive)
                    .Select(l => new { l.Id, l.Name, l.Code, l.Address, l.Phone, l.LogoUrl })
                    .FirstOrDefaultAsync();
                if (library == null)
                    return NotFound(new { success = false, message = "Library not found" });
                return Ok(new { success = true, data = library });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("info")]
        [Authorize]
        public async Task<IActionResult> GetLibraryInfoGet()
        {
            try
            {
                var tenantId = GetTenantId();
                var library = await _context.Libraries
                    .Where(l => l.Id == tenantId && l.IsActive)
                    .Select(l => new { l.Id, l.Name, l.Code, l.Address, l.Phone, l.LogoUrl })
                    .FirstOrDefaultAsync();
                if (library == null)
                    return NotFound(new { success = false, message = "Library not found for user" });
                return Ok(new { success = true, data = library });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-all")]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var tenantId = GetTenantId();
                var library = await _context.Libraries
                    .Where(l => l.Id == tenantId && l.IsActive)
                    .Select(l => new { l.Id, l.Name, l.Code, l.Address, l.Phone, l.LogoUrl })
                    .FirstOrDefaultAsync();
                if (library == null)
                    return NotFound(new { success = false, message = "Library not found" });
                return Ok(new { success = true, data = new[] { library } });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-info")]
        [Authorize]
        public async Task<IActionResult> GetLibraryInfo()
        {
            try
            {
                var tenantId = GetTenantId();
                var library = await _context.Libraries
                    .Where(l => l.Id == tenantId && l.IsActive)
                    .Select(l => new { l.Id, l.Name, l.Code, l.Address, l.Phone, l.LogoUrl })
                    .FirstOrDefaultAsync();
                if (library == null)
                    return NotFound(new { success = false, message = "Library not found for user" });
                return Ok(new { success = true, data = library });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get")]
        public async Task<IActionResult> GetById([FromBody] GetLibraryDto dto)
        {
            try
            {
                var library = await _libraryService.GetByIdAsync(dto.Id);
                if (library == null)
                    return NotFound(new { success = false, message = "Library not found" });
                return Ok(new { success = true, data = library });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("create")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Create([FromBody] CreateLibraryDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
                var library = await _libraryService.CreateAsync(dto);
                return Ok(new { success = true, data = library, message = "Library created successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("update")]
        [Authorize(Roles = "SuperAdmin,LibraryAdmin")]
        public async Task<IActionResult> Update([FromBody] UpdateLibraryWithIdDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
                var library = await _libraryService.UpdateAsync(dto.Id, dto);
                return Ok(new { success = true, data = library, message = "Library updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("delete")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete([FromBody] DeleteLibraryDto dto)
        {
            try
            {
                var result = await _libraryService.DeleteAsync(dto.Id);
                if (!result)
                    return NotFound(new { success = false, message = "Library not found" });
                return Ok(new { success = true, message = "Library deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("settings")]
        [Authorize]
        public async Task<IActionResult> GetSettings()
        {
            try
            {
                var tenantId = GetTenantId();
                var settings = await _context.LibrarySettings
                    .FirstOrDefaultAsync(s => s.TenantId == tenantId);
                if (settings == null)
                    return NotFound(new { success = false, message = "Settings not found" });
                var dto = _mapper.Map<LibrarySettingsDto>(settings);
                return Ok(new { success = true, data = dto });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPut("settings")]
        [Authorize(Roles = "LibraryAdmin,Librarian")]
        [Audit("UPDATE", "LibrarySettings")]
        public async Task<IActionResult> UpdateSettings([FromBody] LibrarySettingsDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
                var tenantId = GetTenantId();
                var settings = await _context.LibrarySettings
                    .FirstOrDefaultAsync(s => s.TenantId == tenantId);
                if (settings == null)
                    return NotFound(new { success = false, message = "Settings not found" });
                _mapper.Map(dto, settings);
                settings.UpdatedDate = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                return Ok(new { success = true, message = "Settings updated successfully", data = dto });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
    public class GetLibraryDto
    {
        public Guid Id { get; set; }
    }
    public class UpdateLibraryWithIdDto : UpdateLibraryDto
    {
        public Guid Id { get; set; }
    }
    public class DeleteLibraryDto
    {
        public Guid Id { get; set; }
    }
}