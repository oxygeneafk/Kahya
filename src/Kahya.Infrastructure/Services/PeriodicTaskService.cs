using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Kahya.Domain.Entities;
using Kahya.Domain.Enums;
using Kahya.Infrastructure.Persistence;

namespace Kahya.Infrastructure.Services;

public class PeriodicTaskService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<PeriodicTaskService> _logger;
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(15);

    public PeriodicTaskService(IServiceScopeFactory scopeFactory, ILogger<PeriodicTaskService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("PeriodicTaskService started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessPeriodicTasks(stoppingToken);
                await ProcessOverdueTasks(stoppingToken);
                await ProcessExpiredContracts(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in PeriodicTaskService");
            }

            await Task.Delay(Interval, stoppingToken);
        }
    }

    private async Task ProcessPeriodicTasks(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<KahyaDbContext>();

        var now = DateTime.UtcNow;

        var duePeriods = await db.ContractPeriods
            .Include(p => p.Contract)
                .ThenInclude(c => c.Customer)
            .Where(p => !p.IsDeleted
                && p.NextDueDate <= now
                && p.Contract != null
                && !p.Contract.IsDeleted
                && p.Contract.Status == ContractStatus.Active)
            .ToListAsync(ct);

        foreach (var period in duePeriods)
        {
            var alreadyExists = await db.Tasks.AnyAsync(t =>
                t.ContractPeriodId == period.Id
                && t.Type == TaskItemType.Automatic
                && t.DueDate.Date == period.NextDueDate.Date
                && !t.IsDeleted, ct);

            if (alreadyExists)
            {
                AdvanceNextDueDate(period);
                continue;
            }

            var customerName = period.Contract.Customer?.CompanyName ?? "Müşteri";
            var taskTitle = $"{customerName} - {period.Contract.Name} ({period.PeriodType})";

            var task = new TaskItem
            {
                Title = taskTitle,
                Description = period.Description ?? $"{period.PeriodType} periyoduna göre otomatik oluşturuldu.",
                Type = TaskItemType.Automatic,
                Status = TaskItemStatus.Pending,
                DueDate = period.NextDueDate,
                ContractId = period.ContractId,
                ContractPeriodId = period.Id
            };

            db.Tasks.Add(task);

            var notification = new Notification
            {
                Title = "Yeni Periyodik Görev",
                Message = $"'{taskTitle}' görevi otomatik oluşturuldu.",
                Type = NotificationType.PeriodTaskCreated,
                TaskItemId = task.Id,
                ContractId = period.ContractId
            };

            db.Notifications.Add(notification);

            _logger.LogInformation("Auto-created task for period {PeriodId}: {Title}", period.Id, taskTitle);

            AdvanceNextDueDate(period);
        }

        await db.SaveChangesAsync(ct);
    }

    private async Task ProcessOverdueTasks(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<KahyaDbContext>();

        var now = DateTime.UtcNow;

        var overdueTasks = await db.Tasks
            .Where(t => !t.IsDeleted
                && t.DueDate < now
                && t.Status != TaskItemStatus.Completed
                && t.Status != TaskItemStatus.Cancelled
                && t.Status != TaskItemStatus.Overdue)
            .ToListAsync(ct);

        foreach (var task in overdueTasks)
        {
            task.Status = TaskItemStatus.Overdue;

            var notification = new Notification
            {
                Title = "Gecikmiş Görev",
                Message = $"'{task.Title}' görevi gecikti!",
                Type = NotificationType.TaskOverdue,
                UserId = task.AssignedUserId,
                TaskItemId = task.Id,
                ContractId = task.ContractId
            };

            db.Notifications.Add(notification);

            _logger.LogInformation("Task {TaskId} marked as overdue: {Title}", task.Id, task.Title);
        }

        await db.SaveChangesAsync(ct);
    }

    private async Task ProcessExpiredContracts(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<KahyaDbContext>();

        var now = DateTime.UtcNow;

        var expiredContracts = await db.Contracts
            .Where(c => !c.IsDeleted
                && c.EndDate < now
                && c.Status == ContractStatus.Active)
            .ToListAsync(ct);

        foreach (var contract in expiredContracts)
        {
            contract.Status = ContractStatus.Expired;

            var notification = new Notification
            {
                Title = "Sözleşme Süresi Doldu",
                Message = $"'{contract.Name}' sözleşmesinin süresi doldu.",
                Type = NotificationType.ContractExpired,
                ContractId = contract.Id
            };

            db.Notifications.Add(notification);

            _logger.LogInformation("Contract {ContractId} marked as expired: {Name}", contract.Id, contract.Name);
        }

        // Expiring soon (within 7 days)
        var expiringContracts = await db.Contracts
            .Where(c => !c.IsDeleted
                && c.EndDate > now
                && c.EndDate <= now.AddDays(7)
                && c.Status == ContractStatus.Active)
            .ToListAsync(ct);

        foreach (var contract in expiringContracts)
        {
            var alreadyNotified = await db.Notifications.AnyAsync(n =>
                n.ContractId == contract.Id
                && n.Type == NotificationType.ContractExpiring
                && n.CreatedAt > now.AddDays(-1)
                && !n.IsDeleted, ct);

            if (alreadyNotified)
                continue;

            var daysLeft = (int)(contract.EndDate - now).TotalDays;

            var notification = new Notification
            {
                Title = "Sözleşme Süresi Doluyor",
                Message = $"'{contract.Name}' sözleşmesinin süresine {daysLeft} gün kaldı.",
                Type = NotificationType.ContractExpiring,
                ContractId = contract.Id
            };

            db.Notifications.Add(notification);
        }

        await db.SaveChangesAsync(ct);
    }

    private static void AdvanceNextDueDate(ContractPeriod period)
    {
        period.NextDueDate = period.PeriodType switch
        {
            PeriodType.Daily => period.NextDueDate.AddDays(1),
            PeriodType.Weekly => period.NextDueDate.AddDays(7),
            PeriodType.BiWeekly => period.NextDueDate.AddDays(14),
            PeriodType.Monthly => period.NextDueDate.AddMonths(1),
            PeriodType.Quarterly => period.NextDueDate.AddMonths(3),
            PeriodType.Custom => period.NextDueDate.AddDays(period.IntervalValue),
            _ => period.NextDueDate.AddDays(period.IntervalValue)
        };
    }
}
