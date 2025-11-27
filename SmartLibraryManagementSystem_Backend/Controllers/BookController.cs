using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartLibraryManagementSystem_Backend.Attributes;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using SmartLibraryManagementSystem_Backend.Data;
using SmartLibraryManagementSystem_Backend.DTOs.Book;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using System.Linq;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BookController : BaseController
    {
        private readonly IBookService _service;
        public BookController(IBookService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllBooks()
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _service.GetAllAsync(tenantId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message, stackTrace = ex.StackTrace });
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookById(Guid id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message, stackTrace = ex.StackTrace });
            }
        }
        [HttpGet("by-category/{categoryId}")]
        public async Task<IActionResult> GetBooksByCategory(Guid categoryId)
        {
            try
            {
                var tenantId = GetTenantId();
                var books = await _service.GetAllAsync(tenantId);
                var categoryBooks = books.Where(b => b.CategoryId == categoryId).ToList();
                return Ok(new { success = true, data = categoryBooks });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message, stackTrace = ex.StackTrace });
            }
        }
        [HttpPost("get-all")]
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
                return StatusCode(500, new { success = false, message = ex.Message, stackTrace = ex.StackTrace });
            }
        }
        [HttpPost("get")]
        public async Task<IActionResult> GetById([FromBody] GetBookDto dto)
        {
            try
            {
                var result = await _service.GetByIdAsync(dto.Id);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message, stackTrace = ex.StackTrace });
            }
        }
        [HttpPost("create")]
        [Authorize(Roles = "Librarian,LibraryAdmin")]
        [Audit("CREATE", "Book")]
        public async Task<IActionResult> Create([FromBody] CreateBookDto dto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var tenantId = GetTenantId();
                var result = await _service.CreateAsync(dto, tenantId);
                return Ok(new { success = true, data = result, message = "Book created successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message, stackTrace = ex.StackTrace });
            }
        }
        [HttpPost("update")]
        [Authorize(Roles = "Librarian,LibraryAdmin")]
        public async Task<IActionResult> Update([FromBody] UpdateBookDto dto)
        {
            var result = await _service.UpdateAsync(dto);
            return Ok(result);
        }
        [HttpPost("delete")]
        [Authorize(Roles = "Librarian,LibraryAdmin")]
        public async Task<IActionResult> Delete([FromBody] DeleteBookDto dto)
        {
            var result = await _service.DeleteAsync(dto.Id);
            if (!result) return NotFound();
            return NoContent();
        }
        [HttpPost("upload-image/{type}")]
        [RequestSizeLimit(5 * 1024 * 1024)]
        public async Task<IActionResult> UploadImage(string type, IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest(new { success = false, message = "No file uploaded" });
                var allowedTypes = type.ToLower() == "digital-content" 
                    ? new[] { "application/pdf" }
                    : new[] { "image/jpeg", "image/jpg", "image/png", "image/webp" };
                if (!allowedTypes.Contains(file.ContentType.ToLower()))
                {
                    var errorMessage = type.ToLower() == "digital-content" 
                        ? "Only PDF files are allowed for digital content"
                        : "Only image files are allowed";
                    return BadRequest(new { success = false, message = errorMessage });
                }
                var uploadDir = type.ToLower() switch
                {
                    "book-cover" => "book-covers",
                    "profile" => "profiles",
                    "digital-content" => "digital-content",
                    "library-logo" => "library",
                    "library-interior" => "library/interior",
                    "floor-plan" => "library/floor-plans",
                    "event-poster" => "events",
                    "author-photo" => "authors",
                    "staff-photo" => "staff",
                    "documents" => "documents",
                    "category-icon" => "categories",
                    _ => "general"
                };
                var uploadsPath = Path.Combine("wwwroot", "uploads", uploadDir);
                Directory.CreateDirectory(uploadsPath);
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                var filePath = Path.Combine(uploadsPath, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                var imageUrl = $"/uploads/{uploadDir}/{fileName}";
                return Ok(new { 
                    success = true, 
                    imageUrl = imageUrl,
                    fileUrl = imageUrl,
                    fileName = fileName,
                    fileSize = file.Length
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}