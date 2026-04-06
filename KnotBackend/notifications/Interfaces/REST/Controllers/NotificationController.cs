using AutoMapper;
using KnotBackend.notifications.Domain.Model.Commands;
using KnotBackend.notifications.Domain.Model.Queries;
using KnotBackend.notifications.Domain.Services;
using KnotBackend.notifications.Interfaces.REST.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using KnotBackend.shared.Infrastructure.Authentication;

namespace KnotBackend.notifications.Interfaces.REST.Controllers
{
    [Authorize(Roles = "UserCustomer,Admin")]
    [ApiController]
    [Route("api/v1/notifications")]
    [Produces("application/json")]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationCommandService _notificationCommandService;
        private readonly INotificationQueryService _notificationQueryService;
        private readonly IMapper _mapper;

        public NotificationController(
            INotificationCommandService notificationCommandService,
            INotificationQueryService notificationQueryService,
            IMapper mapper)
        {
            _notificationCommandService = notificationCommandService;
            _notificationQueryService = notificationQueryService;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<ActionResult<NotificationResource>> CreateNotification([FromBody] CreateNotificationResource resource)
        {
            var command = _mapper.Map<CreateNotificationCommand>(resource);
            if (command.CreatedAt == default)
            {
                command = command with { CreatedAt = DateTime.UtcNow };
            }

            var notification = await _notificationCommandService.Handle(command);
            var response = _mapper.Map<NotificationResource>(notification);
            return CreatedAtAction(nameof(GetNotificationById), new { id = notification.Id }, response);
        }

        [HttpGet("me")]
        public async Task<ActionResult<IEnumerable<NotificationResource>>> GetActiveNotificationsForCurrentUser()
        {
            var requesterId = User.GetUserIdFromJwt();
            var notifications = await _notificationQueryService.Handle(new GetAllNotificationsByUserIdQuery(requesterId));
            return Ok(_mapper.Map<IEnumerable<NotificationResource>>(notifications));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<NotificationResource>> GetNotificationById(int id)
        {
            var requesterId = User.GetUserIdFromJwt();
            var notification = await _notificationQueryService.Handle(new GetNotificationByIdQuery(id));
            if (notification == null) return NotFound();

            if (notification.UserId != requesterId)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "Only the recipient can view this notification." });
            }

            return Ok(_mapper.Map<NotificationResource>(notification));
        }

        [HttpPatch("hide-all")]
        public async Task<IActionResult> HideAllNotificationsForCurrentUser()
        {
            var requesterId = User.GetUserIdFromJwt();
            await _notificationCommandService.Handle(new HideAllNotificationsForUserCommand(requesterId));
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteNotification(int id)
        {
            var requesterId = User.GetUserIdFromJwt();
            try
            {
                var deleted = await _notificationCommandService.Handle(new DeleteNotificationCommand(id, requesterId));
                if (!deleted)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
            }
        }

    }
}
