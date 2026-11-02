using SoniOfficeSpaces.Application.Models;
using SoniOfficeSpaces.Application.Validators;

namespace SoniOfficeSpaces.Application.Tests;

public class AdminLoginRequestValidatorTests
{
    private readonly AdminLoginRequestValidator _validator = new();

    // ── Valid inputs ──────────────────────────────────────────────────

    [Fact]
    public async Task Valid_credentials_pass_validation()
    {
        var request = new AdminLoginRequest
        {
            Username = "admin",
            Password = "SecureP@ss1"
        };

        var result = await _validator.ValidateAsync(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task RememberMe_false_is_valid()
    {
        var request = new AdminLoginRequest
        {
            Username = "admin",
            Password = "SecureP@ss1",
            RememberMe = false
        };

        var result = await _validator.ValidateAsync(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task RememberMe_true_is_valid()
    {
        var request = new AdminLoginRequest
        {
            Username = "admin",
            Password = "SecureP@ss1",
            RememberMe = true
        };

        var result = await _validator.ValidateAsync(request);

        Assert.True(result.IsValid);
    }

    // ── Username rules ────────────────────────────────────────────────

    [Fact]
    public async Task Empty_username_fails_validation()
    {
        var request = new AdminLoginRequest
        {
            Username = "",
            Password = "SecureP@ss1"
        };

        var result = await _validator.ValidateAsync(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors,
            e => e.PropertyName == nameof(AdminLoginRequest.Username));
    }

    [Fact]
    public async Task Whitespace_username_fails_validation()
    {
        var request = new AdminLoginRequest
        {
            Username = "   ",
            Password = "SecureP@ss1"
        };

        var result = await _validator.ValidateAsync(request);

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task Username_exceeding_50_chars_fails_validation()
    {
        var request = new AdminLoginRequest
        {
            Username = new string('a', 51),
            Password = "SecureP@ss1"
        };

        var result = await _validator.ValidateAsync(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors,
            e => e.PropertyName == nameof(AdminLoginRequest.Username));
    }

    [Fact]
    public async Task Username_of_exactly_50_chars_passes_validation()
    {
        var request = new AdminLoginRequest
        {
            Username = new string('a', 50),
            Password = "SecureP@ss1"
        };

        var result = await _validator.ValidateAsync(request);

        Assert.True(result.IsValid);
    }

    // ── Password rules ────────────────────────────────────────────────

    [Fact]
    public async Task Empty_password_fails_validation()
    {
        var request = new AdminLoginRequest
        {
            Username = "admin",
            Password = ""
        };

        var result = await _validator.ValidateAsync(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors,
            e => e.PropertyName == nameof(AdminLoginRequest.Password));
    }

    [Fact]
    public async Task Password_exceeding_128_chars_fails_validation()
    {
        var request = new AdminLoginRequest
        {
            Username = "admin",
            Password = new string('x', 129)
        };

        var result = await _validator.ValidateAsync(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors,
            e => e.PropertyName == nameof(AdminLoginRequest.Password));
    }

    [Fact]
    public async Task Password_of_exactly_128_chars_passes_validation()
    {
        var request = new AdminLoginRequest
        {
            Username = "admin",
            Password = new string('x', 128)
        };

        var result = await _validator.ValidateAsync(request);

        Assert.True(result.IsValid);
    }

    // ── Both fields empty ─────────────────────────────────────────────

    [Fact]
    public async Task Both_empty_returns_two_errors()
    {
        var request = new AdminLoginRequest
        {
            Username = "",
            Password = ""
        };

        var result = await _validator.ValidateAsync(request);

        Assert.False(result.IsValid);
        Assert.True(result.Errors.Count >= 2);
    }
}
