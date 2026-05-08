using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Kahya.Application.Features.Customers.Queries.GetAllCustomers;
using Kahya.Application.Features.Tasks.Queries.GetAllTasks;
using Kahya.Application.Features.Contracts.Queries.GetAllContracts;
using Kahya.Application.Features.Users.Queries.GetAllUsers;
using Kahya.Infrastructure.Authorization;
using Kahya.Domain.Constants;

namespace Kahya.Controllers;

[HasPermission(Permissions.ReportsView)]
public class ReportsController : Controller
{
    private readonly IMediator _mediator;

    public ReportsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index()
    {
        var customers = await _mediator.Send(new GetAllCustomersQuery { PageSize = 10000 });
        var tasks = await _mediator.Send(new GetAllTasksQuery());
        var contracts = await _mediator.Send(new GetAllContractsQuery());
        var users = await _mediator.Send(new GetAllUsersQuery());

        var customerList = customers.IsSuccess ? customers.Value! : new();
        var taskList = tasks.IsSuccess ? tasks.Value! : new();
        var contractList = contracts.IsSuccess ? contracts.Value! : new();
        var userList = users.IsSuccess ? users.Value! : new();

        var culture = new System.Globalization.CultureInfo("tr-TR");

        // Revenue per month (last 12 months)
        var monthlyRevenueData = new List<(string Label, decimal Amount)>();
        for (int i = 11; i >= 0; i--)
        {
            var month = DateTime.Now.AddMonths(-i);
            var label = month.ToString("MMM yy", culture);
            var amount = contractList
                .Where(c => c.CreatedAt.Year == month.Year && c.CreatedAt.Month == month.Month)
                .Sum(c => c.Price);
            monthlyRevenueData.Add((label, amount));
        }
        ViewBag.MonthlyRevenueLabels = monthlyRevenueData.Select(m => m.Label).ToList();
        ViewBag.MonthlyRevenueValues = monthlyRevenueData.Select(m => m.Amount).ToList();

        // Task completion by month (last 6 months)
        var monthlyTaskData = new List<(string Label, int Created, int Completed)>();
        for (int i = 5; i >= 0; i--)
        {
            var month = DateTime.Now.AddMonths(-i);
            var label = month.ToString("MMM yy", culture);
            var created = taskList.Count(t => t.CreatedAt.Year == month.Year && t.CreatedAt.Month == month.Month);
            var completed = taskList.Count(t => t.CompletedAt.HasValue && t.CompletedAt.Value.Year == month.Year && t.CompletedAt.Value.Month == month.Month);
            monthlyTaskData.Add((label, created, completed));
        }
        ViewBag.MonthlyTaskLabels = monthlyTaskData.Select(m => m.Label).ToList();
        ViewBag.MonthlyTaskCreated = monthlyTaskData.Select(m => m.Created).ToList();
        ViewBag.MonthlyTaskCompleted = monthlyTaskData.Select(m => m.Completed).ToList();

        // User performance
        var userPerformance = userList
            .Where(u => u.IsActive)
            .Select(u => new
            {
                u.FullName,
                u.AssignedTaskCount,
                CompletedCount = taskList.Count(t => t.AssignedUserId == u.Id && t.Status == "Completed"),
                OverdueCount = taskList.Count(t => t.AssignedUserId == u.Id && (t.Status == "Overdue" || (t.DueDate < DateTime.UtcNow && t.Status != "Completed" && t.Status != "Cancelled")))
            })
            .OrderByDescending(u => u.CompletedCount)
            .ToList();
        ViewBag.UserPerformance = userPerformance.Select(u => new { u.FullName, u.AssignedTaskCount, u.CompletedCount, u.OverdueCount }).ToList();

        // Summary stats
        ViewBag.TotalCustomers = customerList.Count;
        ViewBag.TotalContracts = contractList.Count;
        ViewBag.TotalTasks = taskList.Count;
        ViewBag.TotalRevenue = contractList.Sum(c => c.Price);
        ViewBag.ActiveContracts = contractList.Count(c => c.Status == "Active");
        ViewBag.CompletedTasks = taskList.Count(t => t.Status == "Completed");
        ViewBag.OverdueTasks = taskList.Count(t => t.Status == "Overdue" || (t.DueDate < DateTime.UtcNow && t.Status != "Completed" && t.Status != "Cancelled"));

        // Contract status distribution
        ViewBag.ContractActive = contractList.Count(c => c.Status == "Active");
        ViewBag.ContractDraft = contractList.Count(c => c.Status == "Draft");
        ViewBag.ContractCompleted = contractList.Count(c => c.Status == "Completed");
        ViewBag.ContractExpired = contractList.Count(c => c.Status == "Expired");
        ViewBag.ContractCancelled = contractList.Count(c => c.Status == "Cancelled");

        return View();
    }
}
