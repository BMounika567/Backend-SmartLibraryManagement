using Microsoft.AspNetCore.Mvc;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PublicLibraryController : ControllerBase
    {
        private readonly ILibraryService _libraryService;
        public PublicLibraryController(ILibraryService libraryService)
        {
            _libraryService = libraryService;
        }
        [HttpGet("libraries")]
        public async Task<IActionResult> GetAllPublicLibraries()
        {
            try
            {
                var libraries = await _libraryService.GetAllAsync();
                var publicLibraries = libraries.Select(l => new
                {
                    l.Id,
                    l.Name,
                    l.Code,
                    l.Address,
                    l.Phone,
                    l.LogoUrl,
                    l.TotalBooks,
                    l.TotalUsers
                });
                return Ok(new { success = true, data = publicLibraries });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("libraries/{id}")]
        public async Task<IActionResult> GetLibraryDetails(Guid id)
        {
            try
            {
                var library = await _libraryService.GetByIdAsync(id);
                if (library == null)
                    return NotFound(new { success = false, message = "Library not found" });
                var publicInfo = new
                {
                    library.Id,
                    library.Name,
                    library.Code,
                    library.Address,
                    library.Phone,
                    library.LogoUrl,
                    library.TotalBooks,
                    library.TotalUsers,
                    library.CreatedDate
                };
                return Ok(new { success = true, data = publicInfo });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}