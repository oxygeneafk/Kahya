using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Kahya.Application.Features.Contracts.Commands.CreateContract;
using Kahya.Application.Features.Contracts.Commands.UpdateContract;
using Kahya.Application.Features.Contracts.Queries.GetContractsByCustomer;
using Kahya.Application.Features.Contracts.Queries.GetContractById;
using Kahya.Application.Features.Contracts.Queries.GetAllContracts;
using Kahya.Application.Features.ContractPeriods.Queries.GetPeriodsByContract;
using Kahya.Application.Features.Tasks.Queries.GetTasksByContract;
using Kahya.Application.Features.Customers.Queries.GetAllCustomers;
using Kahya.Application.Features.ContractPeriods.Commands.CreateContractPeriod;
using Kahya.Application.Features.Attachments.Queries.GetAttachmentsByContract;
using Kahya.Domain.Entities;
using Kahya.Domain.Interfaces.Repositories;
using Kahya.Infrastructure.Authorization;
using Kahya.Domain.Constants;
using System.Security.Claims;

namespace Kahya.Controllers;

[HasPermission(Permissions.ContractsView)]
public class ContractsController : Controller
{
    private readonly IMediator _mediator;
    private readonly IRepository<Attachment> _attachmentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IWebHostEnvironment _env;

    public ContractsController(
        IMediator mediator,
        IRepository<Attachment> attachmentRepository,
        IUnitOfWork unitOfWork,
        IWebHostEnvironment env)
    {
        _mediator = mediator;
        _attachmentRepository = attachmentRepository;
        _unitOfWork = unitOfWork;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        var result = await _mediator.Send(new GetAllContractsQuery());
        return View(result.IsSuccess ? result.Value : new());
    }

    [HasPermission(Permissions.ContractsCreate)]
    public async Task<IActionResult> Create(Guid? customerId)
    {
        var customers = await _mediator.Send(new GetAllCustomersQuery { PageSize = 1000 });
        ViewBag.Customers = customers.IsSuccess ? customers.Value : new();
        ViewBag.SelectedCustomerId = customerId;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.ContractsCreate)]
    public async Task<IActionResult> Create(CreateContractCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
        {
            ViewBag.Error = result.Error;
            var customers = await _mediator.Send(new GetAllCustomersQuery { PageSize = 1000 });
            ViewBag.Customers = customers.IsSuccess ? customers.Value : new();
            return View(command);
        }

        TempData["Success"] = "Sözleşme başarıyla oluşturuldu.";
        return RedirectToAction(nameof(Details), new { id = result.Value!.Id });
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var contract = await _mediator.Send(new GetContractByIdQuery { Id = id });
        if (!contract.IsSuccess)
            return NotFound();

        var periods = await _mediator.Send(new GetPeriodsByContractQuery { ContractId = id });
        var tasks = await _mediator.Send(new GetTasksByContractQuery { ContractId = id });
        var attachments = await _mediator.Send(new GetAttachmentsByContractQuery { ContractId = id });

        ViewBag.Periods = periods.IsSuccess ? periods.Value : new();
        ViewBag.Tasks = tasks.IsSuccess ? tasks.Value : new();
        ViewBag.Attachments = attachments.IsSuccess ? attachments.Value : new();

        return View(contract.Value);
    }

    [HasPermission(Permissions.ContractsEdit)]
    public async Task<IActionResult> Edit(Guid id)
    {
        var contract = await _mediator.Send(new GetContractByIdQuery { Id = id });
        if (!contract.IsSuccess)
            return NotFound();

        var c = contract.Value!;
        var command = new UpdateContractCommand
        {
            Id = c.Id,
            Name = c.Name,
            StartDate = c.StartDate,
            EndDate = c.EndDate,
            ServiceDescription = c.ServiceDescription,
            Price = c.Price
        };

        ViewBag.CustomerName = c.CustomerName;
        return View(command);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.ContractsEdit)]
    public async Task<IActionResult> Edit(Guid id, UpdateContractCommand command)
    {
        command.Id = id;
        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
        {
            ViewBag.Error = result.Error;
            var contract = await _mediator.Send(new GetContractByIdQuery { Id = id });
            ViewBag.CustomerName = contract.IsSuccess ? contract.Value!.CustomerName : "";
            return View(command);
        }

        TempData["Success"] = "Sözleşme başarıyla güncellendi.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.ContractsEdit)]
    public async Task<IActionResult> AddPeriod(CreateContractPeriodCommand command)
    {
        var result = await _mediator.Send(command);

        if (result.IsSuccess)
            TempData["Success"] = "Periyot başarıyla eklendi.";
        else
            TempData["Error"] = result.Error;

        return RedirectToAction(nameof(Details), new { id = command.ContractId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.ContractsEdit)]
    public async Task<IActionResult> UploadFile(Guid contractId, IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            TempData["Error"] = "Lütfen bir dosya seçin.";
            return RedirectToAction(nameof(Details), new { id = contractId });
        }

        if (file.Length > 10 * 1024 * 1024)
        {
            TempData["Error"] = "Dosya boyutu en fazla 10 MB olabilir.";
            return RedirectToAction(nameof(Details), new { id = contractId });
        }

        var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "contracts");
        Directory.CreateDirectory(uploadsDir);

        var storedFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var filePath = Path.Combine(uploadsDir, storedFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var attachment = new Attachment
        {
            FileName = file.FileName,
            StoredFileName = storedFileName,
            ContentType = file.ContentType,
            FileSize = file.Length,
            ContractId = contractId,
            UploadedByUserId = userId != null ? Guid.Parse(userId) : null
        };

        await _attachmentRepository.AddAsync(attachment);
        await _unitOfWork.SaveChangesAsync();

        TempData["Success"] = "Dosya başarıyla yüklendi.";
        return RedirectToAction(nameof(Details), new { id = contractId });
    }

    public async Task<IActionResult> DownloadFile(Guid id)
    {
        var attachment = await _attachmentRepository.GetByIdAsync(id);
        if (attachment == null)
            return NotFound();

        var filePath = Path.Combine(_env.WebRootPath, "uploads", "contracts", attachment.StoredFileName);
        if (!System.IO.File.Exists(filePath))
            return NotFound();

        var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
        return File(fileBytes, attachment.ContentType, attachment.FileName);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.ContractsDelete)]
    public async Task<IActionResult> DeleteFile(Guid id, Guid contractId)
    {
        var attachment = await _attachmentRepository.GetByIdAsync(id);
        if (attachment != null)
        {
            var filePath = Path.Combine(_env.WebRootPath, "uploads", "contracts", attachment.StoredFileName);
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);

            attachment.IsDeleted = true;
            attachment.DeletedAt = DateTime.UtcNow;
            _attachmentRepository.Update(attachment);
            await _unitOfWork.SaveChangesAsync();

            TempData["Success"] = "Dosya silindi.";
        }

        return RedirectToAction(nameof(Details), new { id = contractId });
    }
}
