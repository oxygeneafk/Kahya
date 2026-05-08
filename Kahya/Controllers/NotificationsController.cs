using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Kahya.Application.Features.Notifications.Queries.GetNotifications;
using Kahya.Application.Features.Notifications.Commands.MarkAsRead;
using System.Security.Claims;

namespace Kahya.Controllers;

[Authorize]
public class NotificationsController : Controller
{
    private readonly IMediator _mediator;

    public NotificationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var result = await _mediator.Send(new GetNotificationsQuery
        {
            UserId = userId != null ? Guid.Parse(userId) : null,
            Take = 100
        });

        return View(result.IsSuccess ? result.Value : new());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAsRead(Guid id)
    {
        await _mediator.Send(new MarkNotificationAsReadCommand { NotificationId = id });
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllAsRead()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var result = await _mediator.Send(new GetNotificationsQuery
        {
            UserId = userId != null ? Guid.Parse(userId) : null,
            UnreadOnly = true,
            Take = 500
        });

        if (result.IsSuccess)
        {
            foreach (var n in result.Value!)
            {
                await _mediator.Send(new MarkNotificationAsReadCommand { NotificationId = n.Id });
            }
        }

        TempData["Success"] = "Tüm bildirimler okundu olarak işaretlendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> GetPreview()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var result = await _mediator.Send(new GetNotificationsQuery
        {
            UserId = userId != null ? Guid.Parse(userId) : null,
            Take = 8
        });

        if (!result.IsSuccess) return Json(new { items = new object[0], unread = 0 });

        var items = result.Value!.Select(n => new
        {
            n.Id,
            n.Title,
            n.Message,
            n.IsRead,
            n.Type,
            CreatedAt = n.CreatedAt.ToString("dd.MM HH:mm")
        });

        var unread = result.Value!.Count(n => !n.IsRead);
        return Json(new { items, unread });
    }

    [HttpGet]
    public async Task<IActionResult> GetUnreadCount()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var result = await _mediator.Send(new GetNotificationsQuery
        {
            UserId = userId != null ? Guid.Parse(userId) : null,
            UnreadOnly = true,
            Take = 100
        });

        var count = result.IsSuccess ? result.Value!.Count : 0;
        return Json(new { count });
    }
}
