using MediatR;
using Kahya.Domain.Common;

namespace Kahya.Application.Features.Notifications.Commands.MarkAsRead;

public class MarkNotificationAsReadCommand : IRequest<Result>
{
    public Guid NotificationId { get; set; }
}
