using Microsoft.AspNetCore.Mvc;
using SmartLibraryManagementSystem_Backend.Interfaces.RepositoryInterface;
using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.Controllers.Base;
using Microsoft.AspNetCore.Authorization;
using AutoMapper;
namespace SmartLibraryManagementSystem_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NotificationController : BaseController
    {
        private readonly INotificationRepository _repository;
        private readonly IMapper _mapper;
        public NotificationController(INotificationRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        [HttpGet("recent")]
        public async Task<IActionResult> GetRecentNotificationsGet()
        {
            var userId = GetUserId();
            var notifications = await _repository.GetUserNotificationsAsync(userId, GetTenantId().ToString());
            var recent = notifications.Take(5).ToList();
            return Ok(new { success = true, data = recent });
        }
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserNotificationsGet(Guid userId)
        {
            var notifications = await _repository.GetUserNotificationsAsync(userId, GetTenantId().ToString());
            return Ok(new { success = true, data = notifications });
        }
        [HttpPost("get-user-notifications")]
        public async Task<IActionResult> GetUserNotifications()
        {
            var userId = GetUserId();
            var notifications = await _repository.GetUserNotificationsAsync(userId, GetTenantId().ToString());
            return Ok(new { success = true, data = notifications });
        }
        [HttpPost("get-recent")]
        public async Task<IActionResult> GetRecentNotifications()
        {
            var userId = GetUserId();
            var notifications = await _repository.GetUserNotificationsAsync(userId, GetTenantId().ToString());
            var recent = notifications.Take(5).ToList();
            return Ok(new { success = true, data = recent });
        }
        [HttpPost("create")]
        public async Task<IActionResult> CreateNotification([FromBody] CreateNotificationDto dto)
        {
            var notification = await _repository.CreateNotificationAsync(dto, GetTenantId().ToString());
            return Ok(notification);
        }
        [HttpPost("mark-read")]
        public async Task<IActionResult> MarkAsRead([FromBody] MarkNotificationDto dto)
        {
            var success = await _repository.MarkAsSentAsync(dto.Id, GetTenantId().ToString());
            if (!success) return NotFound();
            return Ok();
        }
        [HttpPost("overdue-reminders")]
        public async Task<IActionResult> CreateOverdueReminders()
        {
            var count = await _repository.CreateOverdueRemindersAsync(GetTenantId().ToString());
            return Ok(new { NotificationsCreated = count });
        }
        [HttpPost("reservation-ready")]
        public async Task<IActionResult> NotifyReservationReady([FromBody] NotifyReservationDto dto)
        {
            var success = await _repository.CreateReservationReadyNotificationAsync(dto.ReservationId, GetTenantId().ToString());
            if (!success) return NotFound("Reservation not found");
            return Ok();
        }
    }
    public class MarkNotificationDto
    {
        public Guid Id { get; set; }
    }
    public class NotifyReservationDto
    {
        public Guid ReservationId { get; set; }
    }
}