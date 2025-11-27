using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PaymentsController : BaseController
    {
        private readonly IFinePaymentService _finePaymentService;
        public PaymentsController(IFinePaymentService finePaymentService)
        {
            _finePaymentService = finePaymentService;
        }
        [HttpPost("get-all")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _finePaymentService.GetAllAsync(tenantId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-paid")]
        public async Task<IActionResult> GetPaidPayments()
        {
            try
            {
                var tenantId = GetTenantId();
                var result = await _finePaymentService.GetPaidPaymentsAsync(tenantId);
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
                var result = await _finePaymentService.GetByUserIdAsync(userId, tenantId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}