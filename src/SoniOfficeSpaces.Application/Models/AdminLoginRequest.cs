using System;
using System.Collections.Generic;
using System.Text;

namespace SoniOfficeSpaces.Application.Models;

public class AdminLoginRequest
{
    public string Username { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}