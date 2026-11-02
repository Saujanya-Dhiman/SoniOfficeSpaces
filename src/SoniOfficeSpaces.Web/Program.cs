
using FluentValidation;

using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using SoniOfficeSpaces.Application.Interfaces;
using SoniOfficeSpaces.Application.Models;
using SoniOfficeSpaces.Domain.Entities;
using SoniOfficeSpaces.Domain.Enums;
using SoniOfficeSpaces.Infrastructure.DependencyInjection;
using SoniOfficeSpaces.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    WebRootPath = "wwwroot"
});

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Database connection string 'DefaultConnection' is missing.");
}

builder.Services.AddDbContext<SoniDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddInfrastructure();

builder.Services.AddControllersWithViews();

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/AdminAccount/Login";
        options.AccessDeniedPath = "/AdminAccount/AccessDenied";

        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;

        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    });

builder.Services.AddAuthorization();

builder.Services
    .AddValidatorsFromAssemblyContaining<CreatePropertyRequest>();

builder.Services
    .AddScoped<IPasswordHasher<AdminUser>, PasswordHasher<AdminUser>>();

var app = builder.Build();

// Create the initial Admin account only in Development.
if (app.Environment.IsDevelopment())
{
    var username = builder.Configuration["BootstrapAdmin:Username"]?.Trim();
    var password = builder.Configuration["BootstrapAdmin:Password"];

    if (!string.IsNullOrWhiteSpace(username) &&
        !string.IsNullOrWhiteSpace(password))
    {
        if (username.Length > 50 || password.Length > 128)
        {
            throw new InvalidOperationException(
                "Bootstrap admin credentials exceed the allowed length.");
        }

        await using var scope = app.Services.CreateAsyncScope();

        var repository = scope.ServiceProvider
            .GetRequiredService<IAdminUserRepository>();

        var existingAdmin = await repository.GetByUsernameAsync(
            username,
            CancellationToken.None);

        if (existingAdmin is null)
        {
            var passwordHasher = scope.ServiceProvider
                .GetRequiredService<IPasswordHasher<AdminUser>>();

            var dbContext = scope.ServiceProvider
                .GetRequiredService<SoniDbContext>();

            var admin = new AdminUser
            {
                Id = Guid.NewGuid(),
                Username = username,
                Role = AdminRole.Admin,
                IsActive = true,
                FailedLoginCount = 0,
                CreatedAt = DateTime.UtcNow
            };

            admin.PasswordHash = passwordHasher.HashPassword(
                admin,
                password);

            dbContext.AdminUsers.Add(admin);

            await dbContext.SaveChangesAsync();
        }
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
