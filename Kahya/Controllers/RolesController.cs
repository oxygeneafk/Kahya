using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Kahya.Infrastructure.Authorization;
using Kahya.Infrastructure.Persistence;
using Kahya.Domain.Constants;
using Kahya.Domain.Entities;
using Kahya.Application.DTOs;

namespace Kahya.Controllers;

[HasPermission(Permissions.RolesView)]
public class RolesController : Controller
{
    private readonly KahyaDbContext _dbContext;

    public RolesController(KahyaDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IActionResult> Index()
    {
        var roles = await _dbContext.Roles
            .Include(r => r.RolePermissions)
            .Include(r => r.Users)
            .OrderBy(r => r.CreatedAt)
            .Select(r => new RoleDto
            {
                Id = r.Id,
                Name = r.Name,
                DisplayName = r.DisplayName,
                Description = r.Description,
                IsSystemRole = r.IsSystemRole,
                UserCount = r.Users.Count(u => !u.IsDeleted),
                PermissionCount = r.RolePermissions.Count(rp => !rp.IsDeleted),
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();

        return View(roles);
    }

    [HasPermission(Permissions.RolesCreate)]
    public IActionResult Create()
    {
        var allPermissions = GetGroupedPermissions(new List<string>());
        ViewBag.PermissionGroups = allPermissions;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.RolesCreate)]
    public async Task<IActionResult> Create(string? name, string displayName, string? description, List<string>? permissions)
    {
        if (string.IsNullOrWhiteSpace(displayName))
        {
            ViewBag.Error = "Rol adı zorunludur.";
            ViewBag.PermissionGroups = GetGroupedPermissions(permissions ?? new());
            return View();
        }

        // JS çalışmadıysa sunucu tarafında slug üret
        if (string.IsNullOrWhiteSpace(name))
            name = ToSlug(displayName);

        if (await _dbContext.Roles.AnyAsync(r => r.Name == name))
        {
            ViewBag.Error = "Bu isimde bir rol zaten mevcut.";
            ViewBag.PermissionGroups = GetGroupedPermissions(permissions ?? new());
            return View();
        }

        var role = new Role
        {
            Name = name,
            DisplayName = displayName,
            Description = description,
            IsSystemRole = false
        };
        _dbContext.Roles.Add(role);
        await _dbContext.SaveChangesAsync();

        // Yetki ata
        if (permissions?.Any() == true)
        {
            var permEntities = await _dbContext.Permissions
                .Where(p => permissions.Contains(p.Key))
                .ToListAsync();

            foreach (var perm in permEntities)
            {
                _dbContext.RolePermissions.Add(new RolePermission
                {
                    RoleId = role.Id,
                    PermissionId = perm.Id
                });
            }
            await _dbContext.SaveChangesAsync();
        }

        TempData["Success"] = $"'{displayName}' rolü başarıyla oluşturuldu.";
        return RedirectToAction(nameof(Index));
    }

    [HasPermission(Permissions.RolesEdit)]
    public async Task<IActionResult> Edit(Guid id)
    {
        var role = await _dbContext.Roles
            .Include(r => r.RolePermissions)
            .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (role == null) return NotFound();

        var grantedKeys = role.RolePermissions
            .Where(rp => !rp.IsDeleted)
            .Select(rp => rp.Permission.Key)
            .ToList();

        ViewBag.PermissionGroups = GetGroupedPermissions(grantedKeys);
        ViewBag.Role = role;

        return View(role);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.RolesEdit)]
    public async Task<IActionResult> Edit(Guid id, string displayName, string? description, List<string>? permissions)
    {
        var role = await _dbContext.Roles
            .Include(r => r.RolePermissions)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (role == null) return NotFound();

        if (string.IsNullOrWhiteSpace(displayName))
        {
            ViewBag.Error = "Görünen ad zorunludur.";
            var grantedKeys = role.RolePermissions.Where(rp => !rp.IsDeleted).Select(rp => rp.PermissionId.ToString()).ToList();
            ViewBag.PermissionGroups = GetGroupedPermissions(permissions ?? new());
            ViewBag.Role = role;
            return View(role);
        }

        role.DisplayName = displayName;
        role.Description = description;
        role.UpdatedAt = DateTime.UtcNow;

        // Mevcut yetkileri yönet (soft-deleted dahil tümünü al)
        var allExisting = await _dbContext.RolePermissions
            .IgnoreQueryFilters()
            .Where(rp => rp.RoleId == role.Id)
            .ToListAsync();

        var requestedPermKeys = permissions ?? new List<string>();
        var allPerms = await _dbContext.Permissions.ToListAsync();
        var requestedPermIds = allPerms
            .Where(p => requestedPermKeys.Contains(p.Key))
            .Select(p => p.Id)
            .ToHashSet();

        foreach (var existing in allExisting)
        {
            if (requestedPermIds.Contains(existing.PermissionId))
            {
                // Zaten var — soft-deleted ise restore et
                if (existing.IsDeleted)
                {
                    existing.IsDeleted = false;
                    existing.DeletedAt = null;
                }
                requestedPermIds.Remove(existing.PermissionId);
            }
            else
            {
                // Artık istenmiyorsa fiziksel sil
                _dbContext.RolePermissions.Remove(existing);
            }
        }

        // Geriye kalan yeni yetkileri ekle
        foreach (var permId in requestedPermIds)
        {
            _dbContext.RolePermissions.Add(new RolePermission
            {
                RoleId = role.Id,
                PermissionId = permId
            });
        }

        await _dbContext.SaveChangesAsync();

        TempData["Success"] = $"'{role.DisplayName}' rolü güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.RolesDelete)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var role = await _dbContext.Roles
            .Include(r => r.Users)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (role == null) return NotFound();

        if (role.IsSystemRole)
        {
            TempData["Error"] = "Sistem rolleri silinemez.";
            return RedirectToAction(nameof(Index));
        }

        if (role.Users.Any(u => !u.IsDeleted))
        {
            TempData["Error"] = "Bu role atanmış kullanıcılar var. Önce kullanıcıları farklı bir role taşıyın.";
            return RedirectToAction(nameof(Index));
        }

        role.IsDeleted = true;
        role.DeletedAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync();

        TempData["Success"] = $"'{role.DisplayName}' rolü silindi.";
        return RedirectToAction(nameof(Index));
    }

    private List<(string Group, List<PermissionDto> Permissions)> GetGroupedPermissions(List<string> grantedKeys)
    {
        return Permissions.All
            .GroupBy(p => p.Group)
            .Select(g => (
                Group: g.Key,
                Permissions: g.Select(p => new PermissionDto
                {
                    Key = p.Key,
                    DisplayName = p.DisplayName,
                    Group = p.Group,
                    IsGranted = grantedKeys.Contains(p.Key)
                }).ToList()
            ))
            .ToList();
    }

    private static string ToSlug(string text)
    {
        var trMap = new Dictionary<char, char>
        {
            {'ç','c'},{'Ç','C'},{'ğ','g'},{'Ğ','G'},{'ı','i'},{'İ','I'},
            {'ö','o'},{'Ö','O'},{'ş','s'},{'Ş','S'},{'ü','u'},{'Ü','U'}
        };

        var sb = new System.Text.StringBuilder(text.Length);
        foreach (var ch in text)
        {
            if (trMap.TryGetValue(ch, out var mapped))
                sb.Append(mapped);
            else if (char.IsLetterOrDigit(ch) || ch == ' ')
                sb.Append(ch);
        }

        // PascalCase: her kelimenin ilk harfi büyük
        var words = sb.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return string.Concat(words.Select(w =>
            char.ToUpperInvariant(w[0]) + w[1..].ToLowerInvariant()));
    }
}
