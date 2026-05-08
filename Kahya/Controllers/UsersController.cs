using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Kahya.Application.Features.Users.Queries.GetAllUsers;
using Kahya.Application.Features.Users.Queries.GetUserById;
using Kahya.Application.Features.Users.Commands.CreateUser;
using Kahya.Application.Features.Users.Commands.UpdateUser;
using Kahya.Domain.Enums;
using Kahya.Infrastructure.Authorization;
using Kahya.Infrastructure.Persistence;
using Kahya.Domain.Constants;

namespace Kahya.Controllers;

[HasPermission(Permissions.UsersView)]
public class UsersController : Controller
{
    private readonly IMediator _mediator;
    private readonly KahyaDbContext _dbContext;

    public UsersController(IMediator mediator, KahyaDbContext dbContext)
    {
        _mediator = mediator;
        _dbContext = dbContext;
    }

    public async Task<IActionResult> Index()
    {
        var result = await _mediator.Send(new GetAllUsersQuery());
        var users = result.IsSuccess ? result.Value! : new();

        // Dinamik rol adlarını ekle
        var dbUsers = await _dbContext.Users
            .AsNoTracking()
            .Where(u => !u.IsDeleted && u.RoleId != null)
            .Select(u => new { u.Id, u.RoleId })
            .ToListAsync();
        var roleIds = dbUsers.Where(u => u.RoleId.HasValue).Select(u => u.RoleId!.Value).Distinct().ToList();
        var roles = await _dbContext.Roles
            .Where(r => roleIds.Contains(r.Id))
            .ToDictionaryAsync(r => r.Id, r => r.DisplayName);

        foreach (var user in users)
        {
            var dbUser = dbUsers.FirstOrDefault(u => u.Id == user.Id);
            if (dbUser?.RoleId != null && roles.TryGetValue(dbUser.RoleId.Value, out var displayName))
                user.RoleDisplayName = displayName;
        }

        return View(users);
    }

    [HasPermission(Permissions.UsersCreate)]
    public async Task<IActionResult> Create()
    {
        ViewBag.Roles = await _dbContext.Roles.Where(r => !r.IsDeleted).OrderBy(r => r.DisplayName).ToListAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.UsersCreate)]
    public async Task<IActionResult> Create(CreateUserCommand command)
    {
        // RoleId'den enum Role'ü ve RoleId'yi ayarla
        if (command.RoleId.HasValue)
        {
            var dbRole = await _dbContext.Roles.FindAsync(command.RoleId.Value);
            if (dbRole != null)
            {
                if (Enum.TryParse<UserRole>(dbRole.Name, out var enumRole))
                    command.Role = enumRole;
                else
                    command.Role = UserRole.Employee;
            }
        }

        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
        {
            ViewBag.Error = result.Error;
            ViewBag.Roles = await _dbContext.Roles.Where(r => !r.IsDeleted).OrderBy(r => r.DisplayName).ToListAsync();
            return View(command);
        }

        // RoleId ata
        if (command.RoleId.HasValue)
        {
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == command.Email);
            if (user != null)
            {
                user.RoleId = command.RoleId.Value;
                await _dbContext.SaveChangesAsync();
            }
        }

        TempData["Success"] = "Kullanıcı başarıyla oluşturuldu.";
        return RedirectToAction(nameof(Index));
    }

    [HasPermission(Permissions.UsersEdit)]
    public async Task<IActionResult> Edit(Guid id)
    {
        var result = await _mediator.Send(new GetUserByIdQuery { Id = id });
        if (!result.IsSuccess)
            return NotFound();

        var user = result.Value!;
        var dbUser = await _dbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);

        var command = new UpdateUserCommand
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Phone = user.Phone,
            Role = Enum.Parse<UserRole>(user.Role),
            IsActive = user.IsActive,
            RoleId = dbUser?.RoleId
        };

        ViewBag.Roles = await _dbContext.Roles.Where(r => !r.IsDeleted).OrderBy(r => r.DisplayName).ToListAsync();
        return View(command);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.UsersEdit)]
    public async Task<IActionResult> Edit(Guid id, UpdateUserCommand command)
    {
        command.Id = id;

        // RoleId'den enum Role'ü ayarla
        if (command.RoleId.HasValue)
        {
            var dbRole = await _dbContext.Roles.FindAsync(command.RoleId.Value);
            if (dbRole != null)
            {
                if (Enum.TryParse<UserRole>(dbRole.Name, out var enumRole))
                    command.Role = enumRole;
                else
                    command.Role = UserRole.Employee;
            }
        }

        var result = await _mediator.Send(command);

        if (!result.IsSuccess)
        {
            ViewBag.Error = result.Error;
            ViewBag.Roles = await _dbContext.Roles.Where(r => !r.IsDeleted).OrderBy(r => r.DisplayName).ToListAsync();
            return View(command);
        }

        // RoleId güncelle
        var user = await _dbContext.Users.FindAsync(id);
        if (user != null && command.RoleId.HasValue)
        {
            user.RoleId = command.RoleId.Value;
            await _dbContext.SaveChangesAsync();
        }

        TempData["Success"] = "Kullanıcı başarıyla güncellendi.";
        return RedirectToAction(nameof(Index));
    }
}
