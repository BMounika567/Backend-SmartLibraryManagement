using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using SmartLibraryManagementSystem_Backend.DTOs.BookCopy;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BookCopyController : BaseController
    {
        private readonly IBookCopyService _service;
        public BookCopyController(IBookCopyService service)
        {
            _service = service;
        }
        [HttpGet("barcode/{code}")]
        public async Task<IActionResult> GetByBarcodeGet(string code)
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _service.GetByBarcodeAsync(code, tenantId);
                if (result == null) return NotFound(new { success = false, message = "Book copy not found" });
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("qrcode/{code}")]
        public async Task<IActionResult> GetByQRCodeGet(string code)
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _service.GetByQRCodeAsync(code, tenantId);
                if (result == null) return NotFound(new { success = false, message = "Book copy not found" });
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("book/{bookId}")]
        public async Task<IActionResult> GetByBookIdGet(Guid bookId)
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _service.GetByBookIdAsync(bookId, tenantId);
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
        [HttpPost("get-by-book")]
        public async Task<IActionResult> GetByBookId([FromBody] GetBookCopiesByBookDto dto)
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _service.GetByBookIdAsync(dto.BookId, tenantId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get")]
        public async Task<IActionResult> GetById([FromBody] GetBookCopyDto dto)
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
        [HttpPost("get-by-barcode")]
        public async Task<IActionResult> GetByBarcode([FromBody] GetBookCopyByBarcodeDto dto)
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _service.GetByBarcodeAsync(dto.Barcode, tenantId);
                if (result == null) return NotFound(new { success = false, message = "Book copy not found" });
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-by-qrcode")]
        public async Task<IActionResult> GetByQRCode([FromBody] GetBookCopyByQRCodeDto dto)
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _service.GetByQRCodeAsync(dto.QrCode, tenantId);
                if (result == null) return NotFound(new { success = false, message = "Book copy not found" });
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateBookCopyDto dto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var tenantId = GetTenantId();
                var result = await _service.CreateAsync(dto, tenantId);
                return Ok(new { success = true, data = result, message = "Book copy created successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("create-multiple")]
        public async Task<IActionResult> CreateMultiple([FromBody] CreateMultipleBookCopiesDto dto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var tenantId = GetTenantId();
                var result = await _service.CreateMultipleAsync(dto, tenantId);
                return Ok(new { success = true, data = result, message = $"{dto.NumberOfCopies} book copies created successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] UpdateBookCopyDto dto)
        {
            try
            {
                var result = await _service.UpdateAsync(dto);
                return Ok(new { success = true, data = result, message = "Book copy updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("delete")]
        public async Task<IActionResult> Delete([FromBody] DeleteBookCopyDto dto)
        {
            try
            {
                var result = await _service.DeleteAsync(dto.Id);
                if (!result) return NotFound(new { success = false, message = "Book copy not found" });
                return Ok(new { success = true, message = "Book copy deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
    public class GetBookCopiesByBookDto
    {
        public Guid BookId { get; set; }
    }
    public class GetBookCopyDto
    {
        public Guid Id { get; set; }
    }
    public class GetBookCopyByBarcodeDto
    {
        public string Barcode { get; set; }
    }
    public class DeleteBookCopyDto
    {
        public Guid Id { get; set; }
    }
    public class GetBookCopyByQRCodeDto
    {
        public string QrCode { get; set; }
    }
}