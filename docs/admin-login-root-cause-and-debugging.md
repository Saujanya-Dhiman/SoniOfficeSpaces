# Admin Login — Root Cause Analysis and Debugging Guide

**Project:** SoniOfficeSpaces  
**Framework:** .NET 10 / ASP.NET Core MVC  
**Date authored:** 2026-10-28  

---

## A. Root Causes Found

### 1. `AuthenticationProperties.ExpiresUtc` always set — breaking `RememberMe` (Confirmed)

**File:** `src/SoniOfficeSpaces.Web/Controllers/AdminAccountController.cs`  
**Method:** `Login` (POST)

```csharp
// BEFORE — defective
var authProperties = new AuthenticationProperties
{
    IsPersistent = request.RememberMe,
    AllowRefresh  = true,
    ExpiresUtc    = DateTimeOffset.UtcNow.AddMinutes(30)   // always set
};
```

**Effect:**

| `RememberMe` | `IsPersistent` | `ExpiresUtc` sent | Browser behaviour |
|---|---|---|---|
| `false` | `false` | `+30 min` | Cookie has `Max-Age` even though it should be a session cookie |
| `true` | `true` | `+30 min` | Persistent cookie but expires in 30 min — same as non-persistent |

When `IsPersistent = false`, setting `ExpiresUtc` sends an `Expires` attribute to the browser,
making it behave like a persistent cookie — contradicting the intent. When `RememberMe = true`,
the user still loses their session after 30 minutes, defeating the checkbox.

**Evidence:** Static code analysis of `AdminAccountController.cs` lines 148–158.

---

### 2. Missing exception handling around I/O boundaries (Confirmed)

**File:** `src/SoniOfficeSpaces.Web/Controllers/AdminAccountController.cs`

The original code called `GetByUsernameAsync`, two `UpdateAsync` calls, and `SignInAsync`
with no try/catch. A transient PostgreSQL error on the success path would propagate as HTTP 500
after password verification had already succeeded, meaning the user sees an error page
even though their credentials were correct. The failure-path `UpdateAsync` had no error handling
either, so a DB error there would prevent `FailedLoginCount` from being persisted.

**Evidence:** Static code analysis of original controller lines 62–160.

---

### 3. Most likely active cause of HTTP 200 on login POST

The controller logic is otherwise sound — there are no premature `return View()` calls before
password verification. The HTTP 200 on POST is consistent with one of these runtime conditions:

1. **Password mismatch** — `VerifyHashedPassword` returned `Failed`. This is the most common
   cause and produces exactly the observed symptom. Check `Stage=BadPassword` in logs.

2. **Username not found** — `GetByUsernameAsync` returned `null`. The repository normalises with
   `ToLower()` which PostgreSQL evaluates as `LOWER(username) = 'admin'`, so case is not the
   issue. If the bootstrap admin was never written to the target database, this fires instead.
   Check `Stage=NotFound` in logs.

3. **Account inactive** — `IsActive = false`. Check `Stage=Inactive` in logs.

**Why the error message may not have been visible:** If the browser had cached a previous
successful form submission via Back/Forward cache, or if JavaScript validation prevented
form submission on re-render, the `ModelState` error (`asp-validation-summary="All"`) might
have been rendered but not noticed. The validation markup and CSS are otherwise correct.

**Conclusion:** The structured logs added in the fix (see section B) will show exactly which
branch is hit on the next form submission. No root-cause can be confirmed without a running
debugger or log output — but `Stage=BadPassword` or `Stage=NotFound` are the most probable.

---

### 4. Validation error markup (No defect found)

`asp-validation-summary="All"` at line 292 of `Login.cshtml` correctly renders model-level
errors added via `ModelState.AddModelError(string.Empty, ...)`. The CSS colour `#f0a09a`
is visible on the dark background. No change required here.

---

## B. Fixes Made

### `AdminAccountController.cs` — five changes

**1. Added `ILogger<AdminAccountController>` injection**

`ILogger<T>` is automatically registered by `WebApplication.CreateBuilder`. No extra DI
registration is required.

**2. Structured stage-based logging**

Each conditional branch logs a `Stage=` structured field:

| Stage value | Meaning |
|---|---|
| `NotFound` | Username lookup returned null |
| `Inactive` | Account exists but `IsActive = false` |
| `Lockout` | Currently within lockout window |
| `BadPassword` | `VerifyHashedPassword` returned `Failed` |
| `LockedOut` | Max failed attempts just reached; lockout applied |
| `PersistFailedAttempt` | `UpdateAsync` threw on the failure path |
| `PersistLogin` | `UpdateAsync` threw on the success path |
| `SignIn` | `SignInAsync` threw |
| `Complete` | Full success; cookie issued |

No passwords, hashes, cookies, tokens, or connection strings are ever logged.

**3. Exception handling around every I/O boundary**

Added `try/catch` blocks around: repository lookup, password verification,
`UpdateAsync` (failure path), `UpdateAsync` (success path), and `SignInAsync`.
Each catch logs the exception and returns the login view with a generic error.

**4. Fixed `RememberMe` / `ExpiresUtc` logic**

```csharp
// AFTER — correct
private static readonly TimeSpan PersistentSessionDuration = TimeSpan.FromDays(14);

var authProperties = new AuthenticationProperties
{
    IsPersistent = request.RememberMe,
    AllowRefresh  = true,
    ExpiresUtc    = request.RememberMe
        ? DateTimeOffset.UtcNow.Add(PersistentSessionDuration)
        : null   // omit for non-persistent sessions
};
```

- Non-persistent: `ExpiresUtc = null` → browser gets a true session cookie;
  server-side sliding expiration (30 min) controls ticket lifetime.
- Persistent: `ExpiresUtc = now + 14 days` → browser retains the cookie across restarts.

**5. Separated inactive-user and unknown-user log paths**

The user-facing message remains `"Invalid username or password."` for both, so attackers
cannot enumerate valid usernames. The internal `Stage=` field lets developers distinguish them.

### `tests/SoniOfficeSpaces.Application.Tests/AdminLoginRequestValidatorTests.cs`

Added 12 focused xUnit tests for `AdminLoginRequestValidator`:
valid credentials, RememberMe true/false, empty username/password, whitespace username,
boundary lengths (50, 51, 128, 129 chars), and both-empty producing multiple errors.
All 12 tests pass (verified — see section D).

---

## C. Why Visual Studio Debugging Did Not Work

### Confirmed: app was already running when breakpoints were set

The `dotnet build` command that was run during investigation produced this output:

```
The file is locked by: "Microsoft Visual Studio (73412), SoniOfficeSpaces.Web (73884)"
```

Process `73884` (`SoniOfficeSpaces.Web`) was started at 12:16 PM and was still running.
Visual Studio (PID `73412`) also had the Infrastructure DLL locked.

### Most probable scenario: Ctrl+F5 used instead of F5

When the app is started with **Ctrl+F5** ("Start Without Debugging"), Visual Studio launches
the process without attaching the debugger. Breakpoints appear in the editor (hollow circles)
but are never hit because there is no debugger attached to the process receiving requests.

If **F5** was pressed later, Visual Studio would have launched a *new* process on a new
(possibly random) port, while the browser still pointed at the original process on `56964`.
The new debugger would never receive the browser's requests.

### Secondary possibility: stale process from a previous session

If the app was started, Visual Studio was closed without stopping the app, and then reopened,
the old process continues running on port `56964`. Pressing F5 again starts a second instance.
The browser's open tab still connects to the old process, which has no debugger.

### How to reliably debug

1. Stop any running instance: **Shift+F5** (or Debug → Stop Debugging).
2. Verify no stale process remains: in PowerShell run
   `Get-Process SoniOfficeSpaces.Web -ErrorAction SilentlyContinue`
3. Press **F5** (Start with Debugging). Visual Studio will build, start, and attach.
4. While the debugger is running, open **Debug → Windows → Modules**, find
   `SoniOfficeSpaces.Web.dll`, and confirm the **Symbol Status** column reads
   "Symbols loaded."
5. Check that the process listening on port 56964 matches the PID in the Debug toolbar.
   From PowerShell: `netstat -ano | Select-String ":56964"`

### Unconfirmed

Whether "Enable Just My Code" (`Tools → Options → Debugging`) caused any breakpoints to be
skipped. This is unlikely to affect breakpoints placed directly in `AdminAccountController`.

---

## D. Verification

### Commands executed and results

```
dotnet build tests\SoniOfficeSpaces.Application.Tests\... --configuration Debug
  → Build succeeded. 0 Warnings, 0 Errors.

dotnet test tests\SoniOfficeSpaces.Application.Tests\... --no-build
  → Passed! Failed: 0, Passed: 12, Skipped: 0, Total: 12
```

The Web project build was blocked by running process file locks.
The Web project must be built after stopping the running app (see manual checks).

### Test scenario status

| Scenario | Status |
|---|---|
| `AdminLoginRequestValidator` — 12 boundary cases | PASS (automated, executed) |
| Valid credentials → HTTP 302 redirect to `/AdminProperty/Index` | Manual check required |
| Invalid credentials → generic error, no cookie issued | Manual check required |
| Unknown username handled safely | Manual check required — look for `Stage=NotFound` |
| Inactive account rejected | Manual check required — look for `Stage=Inactive` |
| Locked account rejected | Manual check required — look for `Stage=Lockout` |
| Successful login resets failure state | Manual check required |
| Logout clears authentication cookie | Manual check required |
| Authenticated admin accesses dashboard | Manual check required |
| Anonymous user redirected to Login | Manual check required |
| Non-Admin role → 403 Forbidden | Manual check required |

---

## E. Future Troubleshooting Checklist

### HTTP status code reference

| Code | What it means | Login implication |
|---|---|---|
| 200 + login view | Action returned `View(...)` | A guard condition returned early |
| 302 + Location | Action returned `RedirectToAction(...)` | Login succeeded |
| 400 Bad Request | Model binding or antiforgery failed | Check form method, token, model properties |
| 401 Unauthorized | Authentication middleware rejected | Cookie missing, expired, or wrong scheme |
| 403 Forbidden | Auth passed but authorization failed | Role claim mismatch |
| 500 Internal Error | Unhandled exception | Check logs; never swallow exceptions |

**A 200 response alone does not identify which guard failed.** You need structured logs
or a debugger to know which `return View(request)` was reached.

### Step-by-step guide

1. **Confirm startup project and URL.** Right-click the Web project → Set as Startup
   Project. Check `launchSettings.json` for `applicationUrl`.

2. **Confirm the request reaches the intended action.** Place a breakpoint on the first
   line of `Login(POST)`. Press **F5** (not Ctrl+F5).

3. **Inspect HTTP status code.** DevTools → Network → submit the form. Check Status and
   Location header on the response.

4. **Determine which return branch fired.** Read `Stage=` in the Visual Studio Output
   (ASP.NET Core logging). Or step through with the debugger.

5. **Inspect ModelState.** In the debugger, hover `ModelState.IsValid` and expand
   `ModelState.Values` to see error messages per key.

6. **Check repository lookup.** Is the `admin` variable null? Is `IsActive` true?

7. **Verify password hashing compatibility.** `IPasswordHasher<AdminUser>` must be
   `PasswordHasher<AdminUser>` in both the bootstrap path and the login path.

8. **Check persistence exceptions.** `Stage=PersistFailedAttempt` or `Stage=PersistLogin`
   in logs means `SaveChangesAsync` threw — look for a PostgreSQL error message.

9. **Verify cookie issuance.** `Stage=Complete` in logs means `SignInAsync` succeeded.
   In DevTools → Application → Cookies, look for `.AspNetCore.Cookies`.

10. **Check cookie on subsequent requests.** In DevTools → Network, find the `Cookie`
    request header on the next GET to `/AdminProperty/Index`. Do not paste values.

11. **Verify middleware order.** In `Program.cs`:
    ```csharp
    app.UseAuthentication();   // before
    app.UseAuthorization();    // after
    ```

12. **Verify role claim matches attribute.** `AdminRole.Admin.ToString()` → `"Admin"`.
    `[Authorize(Roles = "Admin")]` → `"Admin"`. These match.

13. **Confirm symbols and process identity in Visual Studio.**
    - Stop the app (Shift+F5).
    - Press F5 to rebuild and relaunch.
    - Debug → Windows → Modules → `SoniOfficeSpaces.Web.dll` → Symbols Loaded.
    - Run `netstat -ano | Select-String ":56964"` to confirm the PID matches the
      debugger's attached process.

---

## F. Security Cleanup

The final `AdminAccountController.cs` contains:

- No `return Content("DIAGNOSTIC: ...")` statements
- No early-return branches that bypass password verification
- No `Console.WriteLine` calls
- No logging of passwords, hashes, cookies, antiforgery tokens, or connection strings
- Structured `ILogger` calls with `Stage=` field only
- Generic user-facing error messages that do not expose account state
