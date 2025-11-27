using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using SmartLibraryManagementSystem_Backend.DTOs.FinePayment;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FinePaymentController : BaseController
    {
        private readonly IFinePaymentService _service;
        public FinePaymentController(IFinePaymentService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllPayments()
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
        [HttpPost("get-by-user")]
        public async Task<IActionResult> GetByUserId()
        {
            try
            {
                var tenantId = GetTenantId();
                var userId = GetUserId();
                var result = await _service.GetByUserIdAsync(userId, tenantId);
                var sanitizedResult = result.Select(x => new {
                    x.Id,
                    x.Amount,
                    x.PaymentMethod,
                    x.PaymentDate,
                    x.Status,
                    x.BookTitle,
                    x.BookAuthor,
                    x.CreatedDate
                });
                return Ok(new { success = true, data = sanitizedResult });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingPayments()
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _service.GetPendingPaymentsAsync(tenantId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("paid")]
        public async Task<IActionResult> GetPaidPayments()
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _service.GetPaidPaymentsAsync(tenantId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-history")]
        public async Task<IActionResult> GetPaymentHistory()
        {
            try
            {
                var userId = GetUserId();
                var tenantId = GetTenantId();
                var result = await _service.GetByUserIdAsync(userId, tenantId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-receipt")]
        public async Task<IActionResult> GetReceipt([FromBody] GetReceiptDto dto)
        {
            try
            {
                var result = await _service.GetByIdAsync(dto.PaymentId);
                if (result == null)
                    return NotFound(new { success = false, message = "Payment not found" });
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-by-fine")]
        public async Task<IActionResult> GetByFineId([FromBody] GetByFineDto dto)
        {
            try
            {
                var result = await _service.GetByBookIssueIdAsync(dto.FineId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-by-book-issue")]
        public async Task<IActionResult> GetByBookIssueId([FromBody] GetByBookIssueDto dto)
        {
            try
            {
                var result = await _service.GetByBookIssueIdAsync(dto.BookIssueId);
                if (result == null) return NotFound(new { success = false, message = "Fine payment not found" });
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-by-id")]
        public async Task<IActionResult> GetById([FromBody] GetFinePaymentByIdDto dto)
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
        public async Task<IActionResult> Create([FromBody] CreateFinePaymentDto dto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var tenantId = GetTenantId();
                var result = await _service.CreateAsync(dto, tenantId);
                return Ok(new { success = true, data = result, message = "Fine payment created successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("pay")]
        public async Task<IActionResult> PayFine([FromBody] PayFineWithIdDto dto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var result = await _service.PayFineAsync(dto.Id, dto);
                return Ok(new { success = true, data = result, message = "Fine payment processed successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("pay/{id}")]
        public async Task<IActionResult> PayFineAlternate(Guid id, [FromBody] PayFineDto dto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var result = await _service.PayFineAsync(id, dto);
                return Ok(new { success = true, data = result, message = "Fine payment processed successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("process")]
        public async Task<IActionResult> ProcessPayment([FromBody] ProcessPaymentDto dto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);
                var result = await _service.ProcessPaymentAsync(dto);
                return Ok(new { success = true, data = result, message = "Payment processed successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("update")]
        public async Task<IActionResult> Update([FromBody] UpdateFinePaymentDto dto)
        {
            try
            {
                var result = await _service.UpdateAsync(dto);
                return Ok(new { success = true, data = result, message = "Fine payment updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("delete")]
        public async Task<IActionResult> Delete([FromBody] DeleteFinePaymentDto dto)
        {
            try
            {
                var result = await _service.DeleteAsync(dto.Id);
                if (!result) return NotFound(new { success = false, message = "Fine payment not found" });
                return Ok(new { success = true, message = "Fine payment deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
    public class GetReceiptDto
    {
        public Guid PaymentId { get; set; }
    }
    public class PayFineWithIdDto : PayFineDto
    {
        public Guid Id { get; set; }
    }
    public class DeleteFinePaymentDto
    {
        public Guid Id { get; set; }
    }
    public class GetByFineDto
    {
        public Guid FineId { get; set; }
    }
    public class GetByBookIssueDto
    {
        public Guid BookIssueId { get; set; }
    }
    public class GetFinePaymentByIdDto
    {
        public Guid Id { get; set; }
    }
}