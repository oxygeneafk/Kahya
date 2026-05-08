using MediatR;
using Kahya.Domain.Common;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Notifications.Queries.GetNotifications;

public class GetNotificationsQuery : IRequest<Result<List<NotificationDto>>>
{
    public Guid? UserId { get; set; }
    public bool UnreadOnly { get; set; }
    public int Take { get; set; } = 50;
}
