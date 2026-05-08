using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Kahya.Domain.Interfaces.Repositories;
using Kahya.Domain.Entities;
using Kahya.Infrastructure.Persistence;

namespace Kahya.Controllers;

public class AccountController : Controller
{
    private readonly IRepository<User> _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly KahyaDbContext _dbContext;

    public AccountController(IRepository<User> userRepository, IUnitOfWork unitOfWork, KahyaDbContext dbContext)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _dbContext = dbContext;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password, string? returnUrl = null)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            ViewBag.Error = "E-posta ve şifre zorunludur.";
            return View();
        }

        var users = await _userRepository.GetAllAsync();
        var user = users.FirstOrDefault(u => u.Email.ToLower() == email.ToLower() && u.IsActive);

        if (user == null || !VerifyPassword(password, user.PasswordHash))
        {
            ViewBag.Error = "Geçersiz e-posta veya şifre.";
            return View();
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role.ToString())
        };

        // RoleId yoksa DB'den taze çek
        var dbUser = await _dbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == user.Id);
        var roleId = dbUser?.RoleId ?? user.RoleId;

        // RoleId hâlâ null ise enum Role'den eşleştir ve kaydet
        if (!roleId.HasValue)
        {
            var matchingRole = await _dbContext.Roles
                .FirstOrDefaultAsync(r => r.Name == user.Role.ToString());
            if (matchingRole != null)
            {
                roleId = matchingRole.Id;
                var userToUpdate = await _dbContext.Users.FindAsync(user.Id);
                if (userToUpdate != null)
                {
                    userToUpdate.RoleId = roleId.Value;
                    await _dbContext.SaveChangesAsync();
                }
            }
        }

        // Dinamik rol yetkilerini claim olarak ekle
        if (roleId.HasValue)
        {
            var permissions = await _dbContext.RolePermissions
                .IgnoreQueryFilters()
                .Where(rp => rp.RoleId == roleId.Value && !rp.IsDeleted)
                .Include(rp => rp.Permission)
                .Where(rp => rp.Permission != null)
                .Select(rp => rp.Permission.Key)
                .ToListAsync();

            foreach (var perm in permissions)
            {
                claims.Add(new Claim("Permission", perm));
            }

            // Dinamik rol adını da ekle
            var role = await _dbContext.Roles
                .FirstOrDefaultAsync(r => r.Id == roleId.Value);

            if (role != null)
            {
                claims.Add(new Claim(ClaimTypes.Role, role.Name));
                claims.Add(new Claim("DynamicRole", role.DisplayName));
            }
        }

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
            });

        user.LastLoginAt = DateTime.UtcNow;
        _userRepository.Update(user);
        await _unitOfWork.SaveChangesAsync();

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    private static bool VerifyPassword(string password, string hash)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        var bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
        var computed = Convert.ToBase64String(bytes);
        return computed == hash;
    }
}
