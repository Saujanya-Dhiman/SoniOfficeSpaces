# SoniOfficeSpaces - Clean Architecture .NET MVC Web App

## Project Overview
A production-ready commercial real estate leasing web application for **Soni Office Spaces** (Phase 8A, Sector 75, Mohali, Punjab), specializing in fully furnished, semi-furnished and unfurnished IT/ITES-ready office spaces. Built with ASP.NET Core MVC, 4-layer Clean Architecture, PostgreSQL and Tailwind CSS.

**Business goal:** turn visiting business owners into qualified leads (call, WhatsApp, inquiry, site visit) as fast as possible, and give the sales team a lightweight CRM to follow up.

---

## Technical Stack
| Concern | Choice |
| :--- | :--- |
| Framework | .NET 8 (LTS) / ASP.NET Core MVC |
| Architecture | 4-layer Clean Architecture (Domain, Application, Infrastructure, Web) |
| Database | PostgreSQL 16 (Neon.tech, **pooled** connection string, `SSL Mode=Require`) |
| ORM | Entity Framework Core + `Npgsql.EntityFrameworkCore.PostgreSQL` + `EFCore.NamingConventions` (snake_case) |
| Validation / Mapping | FluentValidation, explicit mapping extension methods (no magic mappers required) |
| Logging | Serilog (console sink, structured logs) |
| Frontend | Razor Views, Tailwind CSS (built with Tailwind CLI, **not** the CDN script), vanilla JS / Alpine.js |
| Media | External image/video hosting (Cloudinary free tier for images, YouTube for video). **Never store uploads on the Render disk; it is ephemeral.** |
| Hosting | Render.com via **Docker** (Render has no native .NET runtime) + UptimeRobot keep-alive |
| Testing | xUnit, FluentAssertions, Moq/NSubstitute, Testcontainers (PostgreSQL) for integration tests |
| CI | GitHub Actions: restore, build, test, Docker build |

### Hosting notes (free tier realities)
- Render free web services sleep after inactivity; UptimeRobot pinging `/health` every 5 minutes keeps it warm.
- Neon also auto-suspends idle compute; the first query after idle can be slow. Configure Npgsql retry (`EnableRetryOnFailure`) and use the pooled host (`-pooler`).
- ASP.NET Data Protection keys must be persisted to the database. Otherwise every redeploy invalidates admin login cookies and anti-forgery tokens.

---

## Repository Layout
```text
/
 ┣ src/
 ┃ ┣ SoniOfficeSpaces.Domain/
 ┃ ┣ SoniOfficeSpaces.Application/
 ┃ ┣ SoniOfficeSpaces.Infrastructure/
 ┃ ┗ SoniOfficeSpaces.Web/
 ┣ tests/
 ┃ ┣ SoniOfficeSpaces.Domain.Tests/
 ┃ ┣ SoniOfficeSpaces.Application.Tests/
 ┃ ┗ SoniOfficeSpaces.Infrastructure.Tests/
 ┣ docs/            (the 5 blueprint files live here)
 ┣ Dockerfile
 ┣ .github/workflows/ci.yml
 ┗ SoniOfficeSpaces.sln
```

## Required Environment Variables
| Variable | Purpose |
| :--- | :--- |
| `ConnectionStrings__Default` | Neon pooled PostgreSQL connection string |
| `Admin__SeedUsername` / `Admin__SeedPassword` | One-time admin seed (password is hashed with BCrypt; remove after first run) |
| `Cloudinary__Url` | Image hosting (optional in dev) |
| `Notifications__TelegramBotToken` / `Notifications__TelegramChatId` | Instant new-lead alerts to the sales team |
| `Contact__WhatsAppNumber` | International format without `+`, e.g. `917696410928` |
| `ASPNETCORE_FORWARDEDHEADERS_ENABLED` | `true` on Render (reverse proxy) |

Secrets are never committed. Use `dotnet user-secrets` locally.

---

## Step-by-Step Implementation Roadmap

### Phase 1: Solution Setup
- Create solution `SoniOfficeSpaces.sln` with 4 `src` projects and 3 `tests` projects.
- Enable `<Nullable>enable</Nullable>` and `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>` via `Directory.Build.props`.
- Configure project references strictly per the Dependency Flow rules in `project_architecture.md`.
- Add `.editorconfig`, `.gitignore`, and the CI workflow.

### Phase 2: Domain Layer Development
- Enums: `FurnishingType`, `MediaType`, `InquiryStatus`, `InquirySource`, `AdminRole`.
- Entities: `Property`, `PropertyMedia`, `Amenity`, `PropertyAmenity`, `Inquiry`, `InquiryNote`, `AdminUser`.
- Put invariants in the entities (price > 0, capacity > 0, single cover image, valid status transitions).

### Phase 3: Infrastructure Layer Setup
- Implement `SoniDbContext` with Fluent API configurations (one `IEntityTypeConfiguration<T>` per entity), snake_case naming, enum-to-string conversions, global soft-delete query filter.
- Override `SaveChangesAsync` to maintain `updated_at` / `updated_by`.
- Generate EF Core migrations from the model; `database_schema.md` is the reference. Add raw SQL (partial indexes, check constraints, trigger) in migrations.
- Implement repositories (`PropertyRepository`, `InquiryRepository`, `AdminUserRepository`), `BcryptPasswordHasher`, `TelegramNotificationService`, `SystemDateTimeProvider`.
- Persist Data Protection keys to the database.

### Phase 4: Application Layer Logic
- DTOs, FluentValidation validators, mapping extensions.
- Services: `PropertyService`, `InquiryService`, `QuoteService`, `AuthService`.
- Business rules: Seating Calculator, Instant Quote, Lead Processing (normalize phone, deduplicate within 24h, notify, set source/UTM).

### Phase 5: Presentation Layer & UI
- Configure Tailwind CLI build in `SoniOfficeSpaces.Web` (output minified CSS to `wwwroot/css`).
- Controllers: `HomeController`, `PropertiesController`, `InquiriesController` (public POST/JSON), `AdminController` (cookie auth, `[Authorize]`).
- Razor Views: Home, Listing (filters), Detail (carousel + video tab), Compare, Admin CRM (lead pipeline, notes, property CRUD).
- Global exception handler, `/health` endpoint, security headers, rate limiting.

### Phase 6: Conversion Features
- Instant Quote Generator, Smart Filters + Shortlist/Compare, Site-Visit Scheduler, context-aware WhatsApp/Call routing (see `ui_ux_guidelines.md`).
- Click and funnel analytics events.

### Phase 7: SEO, Security & Performance Hardening
- Slug URLs, meta/Open Graph tags, JSON-LD (`LocalBusiness`, `Offer`), `sitemap.xml`, `robots.txt`.
- Anti-forgery, rate limiting on inquiry endpoints, honeypot, login lockout, CSP.
- Response caching for listing pages, `AsNoTracking` + projections, lazy-loaded WebP images.

### Phase 8: Testing & Deployment
- Unit tests (Domain, Application), integration tests (repositories against PostgreSQL via Testcontainers).
- Dockerfile, Render service, Neon database, UptimeRobot monitor on `/health`.
- Run migrations on startup in Development only; apply them via a controlled step in Production.

---

## Definition of Done (per feature)
- Follows layer rules and `prompt_instructions.md`.
- Async end-to-end with `CancellationToken`.
- Validated input (server side), no entities in views.
- Unit tests for business rules; build and tests green in CI.
- Mobile-first layout verified at 360px width; Lighthouse mobile performance >= 90.
