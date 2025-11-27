using Microsoft.AspNetCore.Mvc;
using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.Interfaces.ServiceInterface;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using SmartLibraryManagementSystem_Backend.Data;
using Microsoft.EntityFrameworkCore;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FineController : BaseController
    {
        private readonly IFineRepository _fineRepository;
        public FineController(IFineRepository fineRepository)
        {
            _fineRepository = fineRepository;
        }
        [HttpPost("calculate")]
        public async Task<IActionResult> CalculateFine([FromBody] CalculateFineDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
                var tenantId = GetTenantId();
                var issue = await _fineRepository.CalculateFineAsync(
                    dto.BookIssueId,
                    dto.FinePerDay,
                    dto.MaxFineAmount,
                    tenantId);
                return Ok(new { success = true, data = issue, message = "Fine calculated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("waive")]
        public async Task<IActionResult> WaiveFine([FromBody] WaiveFineWithIdDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
                var tenantId = GetTenantId();
                var waivedBy = GetUserId();
                var result = await _fineRepository.WaiveFineAsync(dto.BookIssueId, dto.WaiverReason, waivedBy, tenantId, dto.Notes);
                return Ok(new { success = true, data = result, message = "Fine waived successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("adjust")]
        public async Task<IActionResult> AdjustFine([FromBody] AdjustFineWithIdDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
                var tenantId = GetTenantId();
                var adjustedBy = GetUserId();
                var result = await _fineRepository.AdjustFineAsync(dto.BookIssueId, dto.NewAmount, dto.Reason, adjustedBy, tenantId);
                return Ok(new { success = true, data = result, message = "Fine adjusted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-all")]
        public async Task<IActionResult> GetAllFines()
        {
            try
            {
                var tenantId = GetTenantId();
                var fines = await _fineRepository.GetAllFinesAsync(tenantId);
                return Ok(new { success = true, data = fines });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-overdue")]
        public async Task<IActionResult> GetOverdueFines()
        {
            try
            {
                var tenantId = GetTenantId();
                var overdueFines = await _fineRepository.GetOverdueFinesAsync(tenantId);
                return Ok(new { success = true, data = overdueFines });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("get-by-user")]
        public async Task<IActionResult> GetUserFines()
        {
            try
            {
                var tenantId = GetTenantId();
                var userId = GetUserId();
                var fines = await _fineRepository.GetMemberFinesAsync(userId, tenantId);
                return Ok(new { success = true, data = fines });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpPost("calculate-for-issue")]
        public async Task<IActionResult> CalculateFineForIssue([FromBody] CalculateFineForIssueDto dto)
        {
            try
            {
                var tenantId = GetTenantId();
                var fineAmount = await _fineRepository.CalculateFineForIssueAsync(dto.IssueId, tenantId);
                return Ok(new { success = true, data = new { fineAmount = fineAmount } });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("all")]
        public async Task<IActionResult> GetAllFinesGet()
        {
            try
            {
                var tenantId = GetTenantId();
                var fines = await _fineRepository.GetAllFinesAsync(tenantId);
                return Ok(new { success = true, data = fines });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("overdue")]
        public async Task<IActionResult> GetOverdueFinesGet()
        {
            try
            {
                var tenantId = GetTenantId();
                var overdueFines = await _fineRepository.GetOverdueFinesAsync(tenantId);
                return Ok(new { success = true, data = overdueFines });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserFinesGet(Guid userId)
        {
            try
            {
                var tenantId = GetTenantId();
                var fines = await _fineRepository.GetMemberFinesAsync(userId, tenantId);
                return Ok(new { success = true, data = fines });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        [HttpGet("calculate/{issueId}")]
        public async Task<IActionResult> CalculateFineForIssueGet(Guid issueId)
        {
            try
            {
                var tenantId = GetTenantId();
                var fineAmount = await _fineRepository.CalculateFineForIssueAsync(issueId, tenantId);
                return Ok(new { success = true, data = new { fineAmount = fineAmount } });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
    public class WaiveFineWithIdDto : WaiveFineDto
    {
        public Guid BookIssueId { get; set; }
    }
    public class AdjustFineWithIdDto : AdjustFineDto
    {
        public Guid BookIssueId { get; set; }
    }
    public class CalculateFineForIssueDto
    {
        public Guid IssueId { get; set; }
    }
}