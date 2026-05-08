using Kahya.Application;
using Kahya.Infrastructure;
using Kahya.Infrastructure.Persistence;
using Kahya.Domain.Entities;
using Kahya.Domain.Enums;
using Kahya.Domain.Constants;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Clean Architecture DI
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Forwarded Headers (reverse proxy / IIS)
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

// Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    });

// MVC + API
builder.Services.AddControllersWithViews();
builder.Services.AddOpenApi();

var app = builder.Build();

// Seed permissions, roles and admin user
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<KahyaDbContext>();
    await db.Database.MigrateAsync();

    // Seed permissions
    if (!await db.Permissions.AnyAsync())
    {
        foreach (var (key, displayName, group) in Permissions.All)
        {
            db.Permissions.Add(new Permission
            {
                Key = key,
                DisplayName = displayName,
                Group = group
            });
        }
        await db.SaveChangesAsync();
    }

    // Seed system roles
    if (!await db.Roles.AnyAsync())
    {
        var allPermissions = await db.Permissions.ToListAsync();

        // Admin rolü — tüm yetkiler
        var adminRole = new Role
        {
            Name = "Admin",
            DisplayName = "Yönetici",
            Description = "Tam yetkili sistem yöneticisi",
            IsSystemRole = true
        };
        db.Roles.Add(adminRole);

        // Manager rolü — kullanıcı/rol yönetimi hariç
        var managerRole = new Role
        {
            Name = "Manager",
            DisplayName = "Müdür",
            Description = "Müşteri, sözleşme, görev ve rapor yönetimi",
            IsSystemRole = true
        };
        db.Roles.Add(managerRole);

        // Employee rolü — sadece görev görüntüleme
        var employeeRole = new Role
        {
            Name = "Employee",
            DisplayName = "Personel",
            Description = "Atanan görevleri görüntüle ve güncelle",
            IsSystemRole = true
        };
        db.Roles.Add(employeeRole);

        await db.SaveChangesAsync();

        // Admin: tüm yetkiler
        foreach (var perm in allPermissions)
        {
            db.RolePermissions.Add(new RolePermission { RoleId = adminRole.Id, PermissionId = perm.Id });
        }

        // Manager: kullanıcı/rol yönetimi ve dashboard revenue hariç tüm yetkiler
        var managerExclude = new[] { Permissions.UsersCreate, Permissions.UsersEdit, Permissions.RolesView, Permissions.RolesCreate, Permissions.RolesEdit, Permissions.RolesDelete };
        foreach (var perm in allPermissions.Where(p => !managerExclude.Contains(p.Key)))
        {
            db.RolePermissions.Add(new RolePermission { RoleId = managerRole.Id, PermissionId = perm.Id });
        }

        // Employee: sadece görev görüntüleme ve düzenleme
        var employeePerms = new[] { Permissions.TasksView, Permissions.TasksEdit };
        foreach (var perm in allPermissions.Where(p => employeePerms.Contains(p.Key)))
        {
            db.RolePermissions.Add(new RolePermission { RoleId = employeeRole.Id, PermissionId = perm.Id });
        }

        await db.SaveChangesAsync();
    }

    // Seed admin user
    if (!await db.Users.AnyAsync())
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        var hash = Convert.ToBase64String(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes("Admin123!")));

        var adminRole = await db.Roles.FirstAsync(r => r.Name == "Admin");

        db.Users.Add(new User
        {
            FullName = "Admin",
            Email = "admin@kahya.com",
            PasswordHash = hash,
            Phone = "0500 000 0000",
            Role = UserRole.Admin,
            RoleId = adminRole.Id,
            IsActive = true
        });
        await db.SaveChangesAsync();
    }
    else
    {
        // Mevcut kullanıcılara RoleId atanmamışsa ata
        var usersWithoutRole = await db.Users.Where(u => u.RoleId == null).ToListAsync();
        if (usersWithoutRole.Any())
        {
            var roles = await db.Roles.ToListAsync();
            foreach (var user in usersWithoutRole)
            {
                var matchingRole = roles.FirstOrDefault(r => r.Name == user.Role.ToString());
                if (matchingRole != null)
                    user.RoleId = matchingRole.Id;
            }
            await db.SaveChangesAsync();
        }
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("Kahya - İş Yönetim Sistemi API");
        options.WithTheme(ScalarTheme.BluePlanet);
    });
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseForwardedHeaders();

// www.kahya.izdiba.com → kahya.izdiba.com redirect
if (!app.Environment.IsDevelopment())
{
    app.Use(async (context, next) =>
    {
        var host = context.Request.Host.Host;
        if (host.StartsWith("www.", StringComparison.OrdinalIgnoreCase))
        {
            var newHost = host[4..];
            var newUrl = $"{context.Request.Scheme}://{newHost}{context.Request.Path}{context.Request.QueryString}";
            context.Response.Redirect(newUrl, permanent: true);
            return;
        }
        await next();
    });
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
