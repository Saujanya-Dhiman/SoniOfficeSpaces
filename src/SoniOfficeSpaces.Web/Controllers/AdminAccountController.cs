
using System.Security.Claims;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

using SoniOfficeSpaces.Application.Interfaces;
using SoniOfficeSpaces.Application.Models;
using SoniOfficeSpaces.Domain.Entities;

namespace SoniOfficeSpaces.Web.Controllers;

public class AdminAccountController : Controller
{
    private readonly IAdminUserRepository _adminUserRepository;
    private readonly IPasswordHasher<AdminUser> _passwordHasher;
    private readonly ILogger<AdminAccountController> _logger;

    private const int MaxFailedAttempts = 5;

    private static readonly TimeSpan LockoutDuration =
        TimeSpan.FromMinutes(15);

    // Persistent session duration when "Remember me" is checked.
    private static readonly TimeSpan PersistentSessionDuration =
        TimeSpan.FromDays(14);

    public AdminAccountController(
        IAdminUserRepository adminUserRepository,
        IPasswordHasher<AdminUser> passwordHasher,
        ILogger<AdminAccountController> logger)
    {
        _adminUserRepository = adminUserRepository;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "AdminProperty");
        }

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        AdminLoginRequest request,
        CancellationToken cancellationToken)
    {
        // ── 1. Basic input guard ──────────────────────────────────────
        if (string.IsNullOrWhiteSpace(request.Username) ||
            string.IsNullOrWhiteSpace(request.Password) ||
            request.Username.Length > 50 ||
            request.Password.Length > 128)
        {
            ModelState.AddModelError(
                string.Empty,
                "Please enter a valid username and password.");

            return View(request);
        }

        var normalizedUsername = request.Username.Trim();

        // ── 2. Repository lookup ──────────────────────────────────────
        AdminUser? admin;
        try
        {
            admin = await _adminUserRepository.GetByUsernameAsync(
                normalizedUsername,
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Login: database error during username lookup for {Stage}.",
                "GetByUsername");

            ModelState.AddModelError(
                string.Empty,
                "A server error occurred. Please try again.");

            return View(request);
        }

        // ── 3. Unknown user or inactive account ───────────────────────
        //      Both conditions return the same generic error so that an
        //      attacker cannot enumerate valid usernames.
        if (admin is null)
        {
            _logger.LogWarning(
                "Login: username not found. Stage=NotFound.");

            ModelState.AddModelError(
                string.Empty,
                "Invalid username or password.");

            return View(request);
        }

        if (!admin.IsActive)
        {
            _logger.LogWarning(
                "Login: account is inactive. Stage=Inactive AdminId={AdminId}.",
                admin.Id);

            ModelState.AddModelError(
                string.Empty,
                "Invalid username or password.");

            return View(request);
        }

        // ── 4. Lockout check ──────────────────────────────────────────
        if (admin.LockoutUntil.HasValue)
        {
            if (admin.LockoutUntil.Value > DateTime.UtcNow)
            {
                _logger.LogWarning(
                    "Login: account is locked out until {LockoutUntil}. Stage=Lockout AdminId={AdminId}.",
                    admin.LockoutUntil.Value,
                    admin.Id);

                ModelState.AddModelError(
                    string.Empty,
                    "Too many failed attempts. Please try again later.");

                return View(request);
            }

            // Lockout has expired — clear it before continuing.
            admin.LockoutUntil = null;
            admin.FailedLoginCount = 0;
        }

        // ── 5. Password verification ──────────────────────────────────
        PasswordVerificationResult verificationResult;
        try
        {
            verificationResult =
                _passwordHasher.VerifyHashedPassword(
                    admin,
                    admin.PasswordHash,
                    request.Password);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Login: exception during password verification. Stage=VerifyHash AdminId={AdminId}.",
                admin.Id);

            ModelState.AddModelError(
                string.Empty,
                "A server error occurred. Please try again.");

            return View(request);
        }

        if (verificationResult == PasswordVerificationResult.Failed)
        {
            admin.FailedLoginCount++;

            if (admin.FailedLoginCount >= MaxFailedAttempts)
            {
                admin.LockoutUntil =
                    DateTime.UtcNow.Add(LockoutDuration);

                admin.FailedLoginCount = 0;

                _logger.LogWarning(
                    "Login: max failed attempts reached; account locked. Stage=LockedOut AdminId={AdminId}.",
                    admin.Id);
            }
            else
            {
                _logger.LogWarning(
                    "Login: password verification failed. Stage=BadPassword AdminId={AdminId} FailedCount={FailedCount}.",
                    admin.Id,
                    admin.FailedLoginCount);
            }

            try
            {
                await _adminUserRepository.UpdateAsync(
                    admin,
                    cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Login: failed to persist failed-attempt counter. Stage=PersistFailedAttempt AdminId={AdminId}.",
                    admin.Id);
            }

            ModelState.AddModelError(
                string.Empty,
                "Invalid username or password.");

            return View(request);
        }

        // ── 6. Successful verification — optionally rehash ────────────
        if (verificationResult == PasswordVerificationResult.SuccessRehashNeeded)
        {
            _logger.LogInformation(
                "Login: rehashing password for AdminId={AdminId}.", admin.Id);

            admin.PasswordHash = _passwordHasher.HashPassword(
                admin,
                request.Password);
        }

        // ── 7. Reset counters and record last login ───────────────────
        admin.FailedLoginCount = 0;
        admin.LockoutUntil = null;
        admin.LastLoginAt = DateTime.UtcNow;

        try
        {
            await _adminUserRepository.UpdateAsync(
                admin,
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Login: failed to persist successful-login state. Stage=PersistLogin AdminId={AdminId}.",
                admin.Id);

            ModelState.AddModelError(
                string.Empty,
                "A server error occurred. Please try again.");

            return View(request);
        }

        // ── 8. Issue authentication cookie ────────────────────────────
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, admin.Id.ToString()),
            new(ClaimTypes.Name, admin.Username),
            new(ClaimTypes.Role, admin.Role.ToString())
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        // When RememberMe is true the cookie is persistent and lives for
        // PersistentSessionDuration.  When false the cookie is a session
        // cookie (no Max-Age / Expires sent to the browser) and the
        // server-side sliding expiration controls ticket lifetime.
        var authProperties = new AuthenticationProperties
        {
            IsPersistent = request.RememberMe,
            AllowRefresh = true,
            ExpiresUtc = request.RememberMe
                ? DateTimeOffset.UtcNow.Add(PersistentSessionDuration)
                : null
        };

        try
        {
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                authProperties);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Login: SignInAsync failed. Stage=SignIn AdminId={AdminId}.",
                admin.Id);

            ModelState.AddModelError(
                string.Empty,
                "A server error occurred. Please try again.");

            return View(request);
        }

        _logger.LogInformation(
            "Login: sign-in succeeded. Stage=Complete AdminId={AdminId} Persistent={Persistent}.",
            admin.Id,
            request.RememberMe);

        return RedirectToAction("Index", "AdminProperty");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
