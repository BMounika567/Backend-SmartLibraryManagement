using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using SmartLibraryManagementSystem_Backend.Services;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FineCalculationController : BaseController
    {
        private readonly FineCalculationService _fineCalculationService;
        public FineCalculationController(FineCalculationService fineCalculationService)
        {
            _fineCalculationService = fineCalculationService;
        }
        [HttpPost("process-overdue")]
        public async Task<IActionResult> ProcessOverdueFines()
        {
            try
            {
                var tenantId = GetTenantId();
                await _fineCalculationService.ProcessOverdueFinesAsync(tenantId);
                return Ok(new { success = true, message = "Overdue fines processed successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}