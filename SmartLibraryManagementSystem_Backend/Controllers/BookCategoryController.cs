using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using SmartLibraryManagementSystem_Backend.DTOs.BookCategory;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BookCategoryController : BaseController
    {
        private readonly IBookCategoryService _service;
        public BookCategoryController(IBookCategoryService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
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
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get")]
        public async Task<IActionResult> GetById([FromBody] GetBookCategoryDto dto)
        {
            try
            {
                var result = await _service.GetByIdAsync(dto.Id);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateBookCategoryDto dto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var tenantId = GetTenantId();
                var result = await _service.CreateAsync(dto, tenantId);
                return Ok(new { success = true, data = result, message = "Category created successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] UpdateBookCategoryDto dto)
        {
            try
            {
                var result = await _service.UpdateAsync(dto);
                return Ok(new { success = true, data = result, message = "Category updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("delete")]
        public async Task<IActionResult> Delete([FromBody] DeleteBookCategoryDto dto)
        {
            try
            {
                var result = await _service.DeleteAsync(dto.Id);
                if (!result) return NotFound(new { success = false, message = "Category not found" });
                return Ok(new { success = true, message = "Category deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-books")]
        public async Task<IActionResult> GetBooks([FromBody] GetCategoryBooksDto dto)
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _service.GetBooksAsync(dto.CategoryId, tenantId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
    public class GetBookCategoryDto
    {
        public Guid Id { get; set; }
    }
    public class DeleteBookCategoryDto
    {
        public Guid Id { get; set; }
    }
    public class GetCategoryBooksDto
    {
        public Guid CategoryId { get; set; }
    }
}