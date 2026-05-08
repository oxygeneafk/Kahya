using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Kahya.Application.Features.Customers.Commands.CreateCustomer;
using Kahya.Application.Features.Customers.Commands.UpdateCustomer;
using Kahya.Application.Features.Customers.Commands.DeleteCustomer;
using Kahya.Application.Features.Customers.Queries.GetAllCustomers;
using Kahya.Application.Features.Customers.Queries.GetCustomerById;
using Kahya.Application.Features.Contracts.Queries.GetContractsByCustomer;
using Kahya.Application.Features.Notes.Queries.GetNotesByCustomer;
using Kahya.Infrastructure.Authorization;
using Kahya.Domain.Constants;

namespace Kahya.Controllers;

[HasPermission(Permissions.CustomersView)]
public class CustomersController : Controller
{
    private readonly IMediator _mediator;

    public CustomersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var result = await _mediator.Send(new GetAllCustomersQuery
        {
            SearchTerm = search,
            PageSize = 100
        });

        ViewBag.Search = search;
        return View(result.IsSuccess ? result.Value : new());
    }

    [HasPermission(Permissions.CustomersCreate)]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.CustomersCreate)]
    public async Task<IActionResult> Create(CreateCustomerCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
        {
            ViewBag.Error = result.Error;
            return View(command);
        }

        TempData["Success"] = "Müşteri başarıyla oluşturuldu.";
        return RedirectToAction(nameof(Details), new { id = result.Value!.Id });
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var customer = await _mediator.Send(new GetCustomerByIdQuery { Id = id });
        if (!customer.IsSuccess)
            return NotFound();

        var contracts = await _mediator.Send(new GetContractsByCustomerQuery { CustomerId = id });
        var notes = await _mediator.Send(new GetNotesByCustomerQuery { CustomerId = id });

        ViewBag.Contracts = contracts.IsSuccess ? contracts.Value : new();
        ViewBag.Notes = notes.IsSuccess ? notes.Value : new();

        return View(customer.Value);
    }

    [HasPermission(Permissions.CustomersEdit)]
    public async Task<IActionResult> Edit(Guid id)
    {
        var result = await _mediator.Send(new GetCustomerByIdQuery { Id = id });
        if (!result.IsSuccess)
            return NotFound();

        var customer = result.Value!;
        var command = new UpdateCustomerCommand
        {
            Id = customer.Id,
            CompanyName = customer.CompanyName,
            ContactPerson = customer.ContactPerson,
            Phone = customer.Phone,
            Email = customer.Email,
            Address = customer.Address,
            Notes = customer.Notes
        };

        return View(command);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.CustomersEdit)]
    public async Task<IActionResult> Edit(Guid id, UpdateCustomerCommand command)
    {
        command.Id = id;
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
        {
            ViewBag.Error = result.Error;
            return View(command);
        }

        TempData["Success"] = "Müşteri başarıyla güncellendi.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.CustomersDelete)]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _mediator.Send(new DeleteCustomerCommand { Id = id });
        TempData["Success"] = "Müşteri silindi.";
        return RedirectToAction(nameof(Index));
    }
}
