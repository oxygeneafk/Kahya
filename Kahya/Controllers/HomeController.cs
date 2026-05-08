using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Kahya.Application.Features.Customers.Queries.GetAllCustomers;
using Kahya.Application.Features.Tasks.Queries.GetUpcomingTasks;
using Kahya.Application.Features.Tasks.Queries.GetAllTasks;
using Kahya.Application.Features.Contracts.Queries.GetAllContracts;
using Kahya.Application.Features.Notes.Queries.GetNotesByCustomer;
using Kahya.Application.Features.Users.Queries.GetAllUsers;
using Kahya.Application.Features.Notifications.Queries.GetNotifications;
using Kahya.Domain.Constants;
using Kahya.Models;
using System.Diagnostics;
using System.Security.Claims;

namespace Kahya.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IMediator _mediator;

        public HomeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        private bool HasPermission(string perm) => User.HasClaim("Permission", perm) || User.IsInRole("Admin");

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var hasDashboardFull = HasPermission(Permissions.DashboardFull);
            var hasRevenue = HasPermission(Permissions.DashboardRevenue);
            var hasCustomers = HasPermission(Permissions.CustomersView);
            var hasContracts = HasPermission(Permissions.ContractsView);
            var hasNotes = HasPermission(Permissions.NotesView);

            ViewBag.IsEmployee = !hasDashboardFull;
            ViewBag.HasCustomersPermission = hasCustomers;
            ViewBag.HasContractsPermission = hasContracts;
            ViewBag.HasRevenuePermission = hasRevenue;
            ViewBag.HasTasksCreatePermission = HasPermission(Permissions.TasksCreate);
            ViewBag.HasNotesPermission = hasNotes;

            // Dashboard.Full yetkisi varsa tam admin dashboard
            if (hasDashboardFull)
                return await AdminDashboard(userId);

            // Dashboard.Full yok ama başka yönetim yetkileri varsa hibrit dashboard
            if (hasCustomers || hasContracts || hasRevenue || hasNotes)
            {
                ViewBag.IsEmployee = false;
                return await AdminDashboard(userId);
            }

            return await EmployeeDashboard(userId);
        }

        private async Task<IActionResult> EmployeeDashboard(string? userId)
        {
            var myUserId = userId != null ? Guid.Parse(userId) : (Guid?)null;
            var myTasks = await _mediator.Send(new GetUpcomingTasksQuery { DaysAhead = 365, AssignedUserId = myUserId });
            var allMyTasks = await _mediator.Send(new GetAllTasksQuery());

            var myTaskList = myTasks.IsSuccess ? myTasks.Value! : new();
            var allMyTaskList = allMyTasks.IsSuccess
                ? allMyTasks.Value!.Where(t => t.AssignedUserId == myUserId).ToList()
                : new();

            int pendingTasks = allMyTaskList.Count(t => t.Status == "Pending" || t.Status == "Assigned");
            int inProgressTasks = allMyTaskList.Count(t => t.Status == "InProgress");
            int completedTasks = allMyTaskList.Count(t => t.Status == "Completed");
            int overdueTasks = allMyTaskList.Count(t => t.Status == "Overdue" || (t.DueDate < DateTime.UtcNow && t.Status != "Completed" && t.Status != "Cancelled"));

            ViewBag.TotalTasks = allMyTaskList.Count;
            ViewBag.PendingTasks = pendingTasks;
            ViewBag.InProgressTasks = inProgressTasks;
            ViewBag.CompletedTasks = completedTasks;
            ViewBag.OverdueTasks = overdueTasks;
            ViewBag.UpcomingTasks = myTaskList.Take(10).ToList();

            var culture = new System.Globalization.CultureInfo("tr-TR");
            var weekLabels = new List<string>();
            var weekCounts = new List<int>();
            for (int i = 6; i >= 0; i--)
            {
                var day = DateTime.Now.Date.AddDays(-i);
                weekLabels.Add(culture.DateTimeFormat.GetAbbreviatedDayName(day.DayOfWeek));
                weekCounts.Add(allMyTaskList.Count(t => t.CompletedAt.HasValue && t.CompletedAt.Value.Date == day));
            }
            ViewBag.WeekLabels = weekLabels;
            ViewBag.WeekCounts = weekCounts;

            var notifications = await _mediator.Send(new GetNotificationsQuery
            {
                UserId = myUserId,
                UnreadOnly = true,
                Take = 5
            });
            ViewBag.RecentNotifications = notifications.IsSuccess ? notifications.Value : new();
            ViewBag.UnreadNotifCount = notifications.IsSuccess ? notifications.Value!.Count : 0;

            ViewBag.CustomerCount = 0;
            ViewBag.ContractCount = 0;
            ViewBag.NoteCount = 0;
            ViewBag.TaskCount = myTaskList.Count;
            ViewBag.RecentCustomers = new List<Kahya.Application.DTOs.CustomerDto>();
            ViewBag.RecentContracts = new List<Kahya.Application.DTOs.ContractDto>();
            ViewBag.TotalRevenue = 0m;
            ViewBag.ActiveRevenue = 0m;
            ViewBag.MonthlyRevenue = 0.0;
            ViewBag.UserCount = 0;
            ViewBag.WorkloadNames = new List<string>();
            ViewBag.WorkloadCounts = new List<int>();
            ViewBag.CalendarDays = new List<string>();
            ViewBag.CalendarCounts = new List<int>();
            ViewBag.CalendarTasks = new List<string>();

            return View();
        }

        private async Task<IActionResult> AdminDashboard(string? userId)
        {
            var customers = await _mediator.Send(new GetAllCustomersQuery { PageSize = 1000 });
            var upcomingTasks = await _mediator.Send(new GetUpcomingTasksQuery { DaysAhead = 30 });
            var allTasks = await _mediator.Send(new GetAllTasksQuery());
            var allContracts = await _mediator.Send(new GetAllContractsQuery());
            var allUsers = await _mediator.Send(new GetAllUsersQuery());

            var customerList = customers.IsSuccess ? customers.Value! : new();
            var allTaskList = allTasks.IsSuccess ? allTasks.Value! : new();
            var contractList = allContracts.IsSuccess ? allContracts.Value! : new();
            var userList = allUsers.IsSuccess ? allUsers.Value! : new();

            int noteCount = 0;
            foreach (var c in customerList)
            {
                var notes = await _mediator.Send(new GetNotesByCustomerQuery { CustomerId = c.Id });
                if (notes.IsSuccess)
                    noteCount += notes.Value!.Count;
            }

            int pendingTasks = allTaskList.Count(t => t.Status == "Pending" || t.Status == "Assigned");
            int inProgressTasks = allTaskList.Count(t => t.Status == "InProgress");
            int completedTasks = allTaskList.Count(t => t.Status == "Completed");
            int overdueTasks = allTaskList.Count(t => t.Status == "Overdue" || (t.DueDate < DateTime.UtcNow && t.Status != "Completed" && t.Status != "Cancelled"));

            var weekLabels = new List<string>();
            var weekCounts = new List<int>();
            var culture = new System.Globalization.CultureInfo("tr-TR");
            for (int i = 6; i >= 0; i--)
            {
                var day = DateTime.Now.Date.AddDays(-i);
                var count = allTaskList.Count(t => t.CompletedAt.HasValue && t.CompletedAt.Value.Date == day);
                weekLabels.Add(culture.DateTimeFormat.GetAbbreviatedDayName(day.DayOfWeek));
                weekCounts.Add(count);
            }

            var activeContracts = contractList.Where(c => c.Status == "Active").ToList();
            var totalRevenue = contractList.Sum(c => c.Price);
            var activeRevenue = activeContracts.Sum(c => c.Price);
            var monthlyRevenue = activeContracts.Any()
                ? activeContracts.Sum(c =>
                {
                    var months = Math.Max(1, (c.EndDate - c.StartDate).TotalDays / 30.0);
                    return (double)c.Price / months;
                })
                : 0;

            var workloadData = userList
                .Where(u => u.IsActive)
                .Select(u => new { u.FullName, u.AssignedTaskCount })
                .OrderByDescending(u => u.AssignedTaskCount)
                .Take(8)
                .ToList();
            ViewBag.WorkloadNames = workloadData.Select(w => w.FullName).ToList();
            ViewBag.WorkloadCounts = workloadData.Select(w => w.AssignedTaskCount).ToList();

            var calendarTasks = allTaskList
                .Where(t => t.DueDate >= DateTime.Now.Date && t.DueDate <= DateTime.Now.Date.AddDays(14) && t.Status != "Completed" && t.Status != "Cancelled")
                .GroupBy(t => t.DueDate.Date)
                .Select(g => new { Date = g.Key, Count = g.Count(), Tasks = g.Take(3).Select(t => t.Title).ToList() })
                .OrderBy(g => g.Date)
                .ToList();
            ViewBag.CalendarDays = calendarTasks.Select(c => c.Date.ToString("dd MMM", culture)).ToList();
            ViewBag.CalendarCounts = calendarTasks.Select(c => c.Count).ToList();
            ViewBag.CalendarTasks = calendarTasks.Select(c => string.Join(", ", c.Tasks)).ToList();

            var notifications = await _mediator.Send(new GetNotificationsQuery
            {
                UserId = userId != null ? Guid.Parse(userId) : null,
                UnreadOnly = true,
                Take = 5
            });
            ViewBag.RecentNotifications = notifications.IsSuccess ? notifications.Value : new();
            ViewBag.UnreadNotifCount = notifications.IsSuccess ? notifications.Value!.Count : 0;

            ViewBag.CustomerCount = customerList.Count;
            ViewBag.TaskCount = upcomingTasks.IsSuccess ? upcomingTasks.Value!.Count : 0;
            ViewBag.ContractCount = contractList.Count;
            ViewBag.NoteCount = noteCount;
            ViewBag.UpcomingTasks = upcomingTasks.IsSuccess ? upcomingTasks.Value : new();
            ViewBag.RecentCustomers = customerList.Take(5).ToList();

            ViewBag.TotalTasks = allTaskList.Count;
            ViewBag.PendingTasks = pendingTasks;
            ViewBag.InProgressTasks = inProgressTasks;
            ViewBag.CompletedTasks = completedTasks;
            ViewBag.OverdueTasks = overdueTasks;
            ViewBag.WeekLabels = weekLabels;
            ViewBag.WeekCounts = weekCounts;
            ViewBag.RecentContracts = contractList
                .OrderByDescending(c => c.CreatedAt)
                .Take(5)
                .ToList();

            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.ActiveRevenue = activeRevenue;
            ViewBag.MonthlyRevenue = monthlyRevenue;
            ViewBag.UserCount = userList.Count;

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
