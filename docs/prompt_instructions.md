# AI Coding Standards & Rules

These rules apply to every piece of code generated for this repository. If a request conflicts with them, follow these rules and explain the deviation.

**Architecture:** 4-layer Clean Architecture (Domain, Application, Infrastructure, Web). Not "3-tier". See `project_architecture.md`.

## Clean Architecture Rules
1. **Controllers Must Be Thin:** MVC Controllers in `SoniOfficeSpaces.Web` only receive HTTP requests, call application services, and return Views, JSON or redirects. No SQL, no EF Core, no `DbContext`, no business rules.
2. **Dependency Injection:** Services (`IPropertyService`, `IInquiryService`, `IQuoteService`, `IAuthService`) and repositories (`IPropertyRepository`, `IInquiryRepository`, `IAdminUserRepository`) are registered via extension methods: `AddApplication()` and `AddInfrastructure(IConfiguration)`. `Program.cs` only calls them. Use constructor injection; no service locator, no `new` for services.
3. **DTOs & ViewModels:** Never pass Entity models to Razor Views or return them as JSON. Application layer returns DTOs; Web layer maps DTOs to ViewModels. Mapping is done with explicit extension methods.
4. **Dependency Direction:** Domain references nothing. Application references Domain only. Infrastructure references Application + Domain. Web references Application, plus Infrastructure solely for DI registration.
5. **Ports & Adapters:** Anything touching the outside world (database, time, hashing, notifications, file/image hosting) is an interface in Application and an implementation in Infrastructure. Use `IDateTimeProvider` instead of `DateTime.UtcNow` in business logic.
6. **Validation:** Use FluentValidation validators in Application for all inbound DTOs. Controllers check `ModelState` / validation result and never trust client input.
7. **Error Handling:** Services return a `Result<T>` (or throw specific domain exceptions) for expected failures. Unexpected exceptions are handled by a global exception middleware; never swallow exceptions.

## Code Integrity & Performance
1. **Async/Await:** All database operations and I/O are `async`/`await` (`ToListAsync()`, `FirstOrDefaultAsync()`, `SaveChangesAsync()`). Accept and pass a `CancellationToken`. No `.Result`, `.Wait()` or `async void`.
2. **PostgreSQL Compatibility:** Use `Npgsql.EntityFrameworkCore.PostgreSQL`. Map `uuid`, `timestamptz` (UTC `DateTime`/`DateTimeOffset`), `numeric(12,2)`. Table and column names are snake_case. Enums are stored as strings via `HasConversion<string>()` and protected by check constraints.
3. **Read Performance:** Use `AsNoTracking()` and `Select` projections for read paths. Never load entities just to map them to a list DTO. Paginate every list (keyset or `Skip/Take` with a stable sort). Avoid N+1 queries; use explicit `Include` or projections.
4. **Configuration & Secrets:** Never hardcode connection strings, keys, tokens or phone numbers. Read them from `appsettings.json` (non-secret defaults only), environment variables or user-secrets, via strongly typed options (`IOptions<T>`).
5. **Security Baseline:**
   - `[ValidateAntiForgeryToken]` (or global auto-validation) on every state-changing MVC action.
   - Admin area requires `[Authorize]` with cookie authentication; passwords hashed with BCrypt (work factor >= 11); lockout after repeated failures.
   - Public inquiry endpoints are rate limited and include a honeypot field.
   - Video URLs are validated against an allow-list of hosts (`youtube.com`, `youtu.be`, `player.vimeo.com`) before being rendered in an iframe. Razor output stays HTML-encoded; never use `Html.Raw` on user-supplied content.
6. **Logging:** Use `ILogger<T>` with structured templates. Never log phone numbers, emails or passwords in clear text.
7. **Nullable & Warnings:** Nullable reference types enabled; warnings treated as errors.

## Style & Testing
1. Naming: `PascalCase` types and methods, `_camelCase` private fields, `Async` suffix on async methods, interfaces prefixed with `I`.
2. One class per file. Folders mirror responsibility (see `project_architecture.md`).
3. Every business rule (seating calculator, quote, status transitions, phone normalization, duplicate-lead detection) has unit tests.
4. Repositories are covered by integration tests against a real PostgreSQL container, not the EF in-memory provider.
5. Prefer small, composable methods and early returns. No commented-out code. XML doc comments on public Application interfaces.

## Output Expectations for the AI
- Provide complete files, not fragments, unless asked otherwise.
- State the target project and path for every file (e.g. `src/SoniOfficeSpaces.Application/Services/PropertyService.cs`).
- Do not introduce new NuGet packages without naming them and the project they belong to, and never add any package to Domain.
