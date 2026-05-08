using MediatR;
using Microsoft.Extensions.Logging;
using Kahya.Domain.Common;
using Kahya.Domain.Entities;
using Kahya.Domain.Interfaces.Repositories;
using Kahya.Application.DTOs;

namespace Kahya.Application.Features.Notifications.Queries.GetNotifications;

public class GetNotificationsQueryHandler : IRequestHandler<GetNotificationsQuery, Result<List<NotificationDto>>>
{
    private readonly IRepository<Notification> _notificationRepository;
    private readonly ILogger<GetNotificationsQueryHandler> _logger;

    public GetNotificationsQueryHandler(
        IRepository<Notification> notificationRepository,
        ILogger<GetNotificationsQueryHandler> logger)
    {
        _notificationRepository = notificationRepository;
        _logger = logger;
    }

    public async Task<Result<List<NotificationDto>>> Handle(GetNotificationsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var notifications = await _notificationRepository.FindAsync(n => !n.IsDeleted, cancellationToken);

            var query = notifications.AsQueryable();

            if (request.UserId.HasValue)
                query = query.Where(n => n.UserId == request.UserId.Value || n.UserId == null);

            if (request.UnreadOnly)
                query = query.Where(n => !n.IsRead);

            var result = query
                .OrderByDescending(n => n.CreatedAt)
                .Take(request.Take)
                .Select(n => new NotificationDto
                {
                    Id = n.Id,
                    Title = n.Title,
                    Message = n.Message,
                    Type = n.Type.ToString(),
                    IsRead = n.IsRead,
                    ReadAt = n.ReadAt,
                    UserId = n.UserId,
                    UserName = n.User != null ? n.User.FullName : null,
                    TaskItemId = n.TaskItemId,
                    ContractId = n.ContractId,
                    CreatedAt = n.CreatedAt
                })
                .ToList();

            return Result<List<NotificationDto>>.Success(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting notifications");
            return Result<List<NotificationDto>>.Failure("Bildirimler alınırken hata oluştu.");
        }
    }
}
