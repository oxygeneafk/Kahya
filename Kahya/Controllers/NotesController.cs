using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Kahya.Application.Features.Notes.Commands.CreateNote;
using Kahya.Application.Features.Notes.Queries.GetNotesByCustomer;
using Kahya.Application.Features.Customers.Queries.GetAllCustomers;
using Kahya.Infrastructure.Authorization;
using Kahya.Domain.Constants;

namespace Kahya.Controllers;

[HasPermission(Permissions.NotesView)]
public class NotesController : Controller
{
    private readonly IMediator _mediator;

    public NotesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> Index()
    {
        var customers = await _mediator.Send(new GetAllCustomersQuery { PageSize = 1000 });
        var allNotes = new List<Kahya.Application.DTOs.NoteDto>();

        if (customers.IsSuccess)
        {
            foreach (var c in customers.Value!)
            {
                var notes = await _mediator.Send(new GetNotesByCustomerQuery { CustomerId = c.Id });
                if (notes.IsSuccess)
                    allNotes.AddRange(notes.Value!);
            }
        }

        return View(allNotes.OrderByDescending(n => n.ContactDate).ToList());
    }

    [HasPermission(Permissions.NotesCreate)]
    public async Task<IActionResult> Create(Guid? customerId)
    {
        var customers = await _mediator.Send(new GetAllCustomersQuery { PageSize = 1000 });
        ViewBag.Customers = customers.IsSuccess ? customers.Value : new();
        ViewBag.SelectedCustomerId = customerId;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.NotesCreate)]
    public async Task<IActionResult> Create(CreateNoteCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
        {
            ViewBag.Error = result.Error;
            var customers = await _mediator.Send(new GetAllCustomersQuery { PageSize = 1000 });
            ViewBag.Customers = customers.IsSuccess ? customers.Value : new();
            return View(command);
        }

        TempData["Success"] = "Görüşme notu başarıyla eklendi.";
        return RedirectToAction("Details", "Customers", new { id = command.CustomerId });
    }
}
