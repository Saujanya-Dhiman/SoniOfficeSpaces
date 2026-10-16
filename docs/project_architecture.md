# Project Architecture (.NET Clean Architecture)
**Solution Name:** `SoniOfficeSpaces`

## Architecture Style
This solution strictly adheres to **Clean Architecture**. Dependencies flow inward toward the Domain core. The system is a modular monolith: one deployable web app, four layers, clear seams for future change.

## Projects Structure
```text
SoniOfficeSpaces.sln
 ┣ src/
 ┃ ┣ SoniOfficeSpaces.Domain          (Entities, Enums, Value Objects, Domain Exceptions - no dependencies)
 ┃ ┣ SoniOfficeSpaces.Application     (Interfaces/Ports, DTOs, Services, Validators, Business Rules)
 ┃ ┣ SoniOfficeSpaces.Infrastructure  (EF Core, PostgreSQL DbContext, Repositories, external adapters)
 ┃ ┗ SoniOfficeSpaces.Web             (ASP.NET Core MVC, Controllers, ViewModels, Tailwind Razor Views)
 ┗ tests/
   ┣ SoniOfficeSpaces.Domain.Tests
   ┣ SoniOfficeSpaces.Application.Tests
   ┗ SoniOfficeSpaces.Infrastructure.Tests
```

## Dependency Rules
1. **Domain:** Pure C#. No NuGet packages, no external frameworks.
2. **Application:** Depends **only** on `Domain` (project reference). Defines interfaces for repositories and external services. Allowed NuGet packages are limited to framework-agnostic libraries (`FluentValidation`, `Microsoft.Extensions.DependencyInjection.Abstractions`, `Microsoft.Extensions.Options`, `Microsoft.Extensions.Logging.Abstractions`). No EF Core, no ASP.NET Core, no Npgsql.
3. **Infrastructure:** Depends on `Application` and `Domain`. Implements persistence (EF Core + PostgreSQL) and all adapters declared in Application.
4. **Web (Presentation):** Depends on `Application` and `Infrastructure` (the latter **only** to call `AddInfrastructure()` in `Program.cs`). Controllers must **never** reference `DbContext`, EF Core, or entities.

```text
Web ──► Application ──► Domain
 │           ▲             ▲
 └─► Infrastructure ───────┘   (Infrastructure implements Application interfaces)
```

## Folder Conventions
```text
Domain/
  Entities/        Property, PropertyMedia, Amenity, PropertyAmenity, Inquiry, InquiryNote, AdminUser
  Enums/           FurnishingType, MediaType, InquiryStatus, InquirySource, AdminRole
  Exceptions/      DomainException, InvalidStatusTransitionException
  Common/          BaseEntity (Id, CreatedAt, UpdatedAt), ISoftDeletable

Application/
  Abstractions/    IPropertyRepository, IInquiryRepository, IAdminUserRepository, IUnitOfWork,
                   IPasswordHasher, INotificationService, IDateTimeProvider, IMediaUrlValidator
  Services/        PropertyService, InquiryService, QuoteService, AuthService (+ interfaces)
  DTOs/            PropertyListItemDto, PropertyDetailDto, PropertyFilterDto, QuoteRequestDto, QuoteResultDto,
                   CreateInquiryDto, InquiryListItemDto, ...
  Validators/      CreateInquiryValidator, PropertyFilterValidator, ...
  Common/          Result<T>, PagedResult<T>, PhoneNumberNormalizer
  DependencyInjection.cs   -> AddApplication()

Infrastructure/
  Persistence/     SoniDbContext, Configurations/*, Migrations/, SeedData
  Repositories/    PropertyRepository, InquiryRepository, AdminUserRepository
  Services/        BcryptPasswordHasher, TelegramNotificationService, SystemDateTimeProvider
  DependencyInjection.cs   -> AddInfrastructure(IConfiguration)

Web/
  Controllers/     HomeController, PropertiesController, InquiriesController, AdminController
  ViewModels/      mapped from DTOs; never from entities
  Views/           Home, Properties (Index, Details, Compare), Admin, Shared (_Layout, partials)
  Mapping/         DTO -> ViewModel extension methods
  Middleware/      GlobalExceptionMiddleware, SecurityHeadersMiddleware
  Styles/          Tailwind input.css; tailwind.config.js
  wwwroot/         compiled CSS, JS, static assets
```

## Cross-Cutting Concerns
| Concern | Port (Application) | Adapter (Infrastructure / Web) |
| :--- | :--- | :--- |
| Password hashing | `IPasswordHasher` | `BcryptPasswordHasher` (BCrypt.Net-Next) |
| Time | `IDateTimeProvider` | `SystemDateTimeProvider` |
| Lead alerts | `INotificationService` | `TelegramNotificationService` (email/WhatsApp Business can be added later) |
| Persistence / transactions | `IUnitOfWork` | `SoniDbContext` |
| Authentication | `IAuthService` | Cookie auth configured in Web; lockout rules in Application |
| Logging | `ILogger<T>` | Serilog |

Because `BCrypt.Net` is a NuGet package, hashing lives behind `IPasswordHasher`; the Application layer never references BCrypt directly.

## Runtime & Deployment Architecture
- **Container:** Multi-stage `Dockerfile` (SDK image to build, ASP.NET runtime image to run). Render deploys the container.
- **Reverse proxy:** Render terminates TLS. Enable `ForwardedHeaders` (`X-Forwarded-For`, `X-Forwarded-Proto`) so HTTPS redirection, cookies and rate limiting work correctly.
- **Data Protection:** Keys persisted to PostgreSQL (`PersistKeysToDbContext`). Otherwise redeploys invalidate admin sessions and anti-forgery tokens.
- **Health:** `/health` endpoint (database check) for UptimeRobot.
- **Migrations:** Applied automatically only in Development. In Production run them as a deliberate step (`dotnet ef database update` or an idempotent SQL script) against Neon.
- **Database access:** Neon pooled connection string, `SSL Mode=Require`, Npgsql `EnableRetryOnFailure` to absorb cold starts.
- **Static media:** Images on Cloudinary (or similar); videos as YouTube embeds. No persistent files on the web server.
- **Caching:** `ResponseCache`/output caching for public listing pages (short TTL); invalidate on admin writes.

## Request Flow (example: submit inquiry)
1. Browser POSTs to `InquiriesController.Create` (anti-forgery, rate limit, honeypot).
2. Controller maps ViewModel to `CreateInquiryDto` and calls `IInquiryService.CreateAsync`.
3. Service validates (FluentValidation), normalizes phone, checks 24h duplicates, creates the `Inquiry` entity, persists via `IInquiryRepository` + `IUnitOfWork`.
4. Service calls `INotificationService` to alert the sales team (failure is logged, never blocks the lead).
5. Controller returns JSON `{ success, whatsappUrl }` or a redirect to a thank-you view.

## Architectural Decision Log
| Decision | Rationale |
| :--- | :--- |
| Modular monolith, not microservices | One small team, one deployable; keeps hosting cost near zero |
| EF Core migrations as source of truth | Prevents drift between model and DB; `database_schema.md` documents the target |
| Soft delete on properties | Preserves inquiry history and SEO URLs (can return 410/redirect) |
| Slugs for public URLs | SEO-friendly and non-guessable compared with GUIDs in URLs |
| Notifications behind a port | Telegram today, WhatsApp Business API or email later without touching business code |
