using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Kahya.Application.Features.Tasks.Commands.CreateTaskItem;
using Kahya.Application.Features.Tasks.Commands.UpdateTaskStatus;
using Kahya.Application.Features.Tasks.Queries.GetUpcomingTasks;
using Kahya.Application.Features.Customers.Queries.GetAllCustomers;
using Kahya.Application.Features.Contracts.Queries.GetContractsByCustomer;
using Kahya.Infrastructure.Authorization;
using Kahya.Domain.Constants;
using System.Security.Claims;

namespace Kahya.Controllers;

[HasPermission(Permissions.TasksView)]
public class TasksController : Controller
{
    private readonly IMediator _mediator;

    public TasksController(IMediator mediator)
    {
        _mediator = mediator;
    }

    private bool HasCreatePermission => User.HasClaim("Permission", Permissions.TasksCreate) || User.IsInRole("Admin");
    private Guid? CurrentUserId
    {
        get
        {
            var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return id != null ? Guid.Parse(id) : null;
        }
    }

    public async Task<IActionResult> Index(int daysAhead = 30)
    {
        var query = new GetUpcomingTasksQuery { DaysAhead = daysAhead };

        // Tasks.Assign yetkisi yoksa sadece kendi görevlerini görsün
        if (!User.HasClaim("Permission", Permissions.TasksAssign) && !User.IsInRole("Admin"))
            query.AssignedUserId = CurrentUserId;

        var result = await _mediator.Send(query);
        ViewBag.DaysAhead = daysAhead;
        ViewBag.HasCreatePermission = HasCreatePermission;
        return View(result.IsSuccess ? result.Value : new());
    }

    [HasPermission(Permissions.TasksCreate)]
    public async Task<IActionResult> Create(Guid? contractId)
    {
        var customers = await _mediator.Send(new GetAllCustomersQuery { PageSize = 1000 });
        ViewBag.Customers = customers.IsSuccess ? customers.Value : new();
        ViewBag.SelectedContractId = contractId;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.TasksCreate)]
    public async Task<IActionResult> Create(CreateTaskItemCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
        {
            ViewBag.Error = result.Error;
            var customers = await _mediator.Send(new GetAllCustomersQuery { PageSize = 1000 });
            ViewBag.Customers = customers.IsSuccess ? customers.Value : new();
            return View(command);
        }

        TempData["Success"] = "Görev başarıyla oluşturuldu.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.TasksEdit)]
    public async Task<IActionResult> UpdateStatus(Guid taskId, Kahya.Domain.Enums.TaskItemStatus status, string? returnUrl)
    {
        await _mediator.Send(new UpdateTaskStatusCommand { TaskId = taskId, Status = status });
        TempData["Success"] = "Görev durumu güncellendi.";

        if (!string.IsNullOrEmpty(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> GetContracts(Guid customerId)
    {
        var contracts = await _mediator.Send(new GetContractsByCustomerQuery { CustomerId = customerId });
        if (!contracts.IsSuccess)
            return Json(Array.Empty<object>());

        return Json(contracts.Value!.Select(c => new { c.Id, c.Name }));
    }
}
