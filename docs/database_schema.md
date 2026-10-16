# Database Schema & Data Models (PostgreSQL 16)

**Conventions:** snake_case names; `uuid` primary keys (`gen_random_uuid()` is built in from PostgreSQL 13); all timestamps are `timestamptz` stored in UTC; enums stored as `varchar` + `CHECK` constraint (mapped with `HasConversion<string>()` in EF Core); money in INR as `numeric(12,2)`.

**Source of truth:** EF Core migrations. This document is the reference the model and migrations must match. Partial indexes, check constraints, generated columns and triggers are added via raw SQL inside migrations (`migrationBuilder.Sql(...)`).

---

## 1. `properties`
| Column | Type | Constraints / Default | Description |
| :--- | :--- | :--- | :--- |
| `id` | `uuid` | **PK**, DEFAULT `gen_random_uuid()` | Unique property identifier |
| `slug` | `varchar(220)` | NOT NULL, **UNIQUE** | URL-friendly identifier (e.g. `furnished-it-office-phase-8a-mohali`) |
| `title` | `varchar(200)` | NOT NULL | Listing title |
| `description` | `text` | NOT NULL | Detailed description |
| `sector` | `varchar(100)` | NOT NULL | Sector / phase in Mohali (e.g. `Phase 8A`, `Sector 75`) |
| `address_line` | `varchar(300)` | NULL | Street / building address |
| `city` | `varchar(100)` | NOT NULL, DEFAULT `'Mohali'` | City |
| `latitude` | `numeric(9,6)` | NULL | For map embeds and structured data |
| `longitude` | `numeric(9,6)` | NULL | For map embeds and structured data |
| `furnishing_type` | `varchar(50)` | NOT NULL | `FullyFurnished`, `SemiFurnished`, `Unfurnished` |
| `area_sqft` | `integer` | NULL, CHECK `> 0` | Carpet/super area in sq ft |
| `seating_capacity` | `integer` | NOT NULL, CHECK `> 0` | Seating / employee capacity |
| `price_per_month` | `numeric(12,2)` | NOT NULL, CHECK `> 0` | Monthly rent (INR) |
| `price_per_seat` | `numeric(12,2)` | **GENERATED ALWAYS** AS `round(price_per_month / seating_capacity, 2)` STORED | Powers the calculator and "per seat" sorting |
| `maintenance_charges` | `numeric(12,2)` | NOT NULL, DEFAULT `0`, CHECK `>= 0` | Monthly maintenance (INR) |
| `security_deposit` | `numeric(12,2)` | NULL, CHECK `>= 0` | Refundable deposit (INR) |
| `min_lease_months` | `smallint` | NOT NULL, DEFAULT `11`, CHECK `> 0` | Minimum lock-in |
| `is_available` | `boolean` | NOT NULL, DEFAULT `true` | Listing active status |
| `is_featured` | `boolean` | NOT NULL, DEFAULT `false` | Pin to top of home/listing |
| `display_order` | `integer` | NOT NULL, DEFAULT `0` | Manual sort override |
| `created_at` | `timestamptz` | NOT NULL, DEFAULT `now()` | Creation timestamp |
| `updated_at` | `timestamptz` | NOT NULL, DEFAULT `now()` | Maintained by trigger and EF `SaveChangesAsync` |
| `created_by` | `uuid` | NULL, FK `admin_users.id` ON DELETE SET NULL | Audit |
| `updated_by` | `uuid` | NULL, FK `admin_users.id` ON DELETE SET NULL | Audit |
| `deleted_at` | `timestamptz` | NULL | Soft delete marker (EF global query filter) |

## 2. `amenities`
| Column | Type | Constraints / Default | Description |
| :--- | :--- | :--- | :--- |
| `id` | `smallint` | **PK**, GENERATED ALWAYS AS IDENTITY | Amenity ID |
| `code` | `varchar(50)` | NOT NULL, **UNIQUE** | e.g. `POWER_BACKUP`, `ELEVATOR`, `PARKING`, `CAFETERIA`, `FIBER_INTERNET`, `CCTV` |
| `name` | `varchar(100)` | NOT NULL | Display label |
| `icon` | `varchar(50)` | NULL | Icon key used by the UI |

## 3. `property_amenities` (many-to-many)
| Column | Type | Constraints | Description |
| :--- | :--- | :--- | :--- |
| `property_id` | `uuid` | FK `properties.id` ON DELETE CASCADE | Property |
| `amenity_id` | `smallint` | FK `amenities.id` ON DELETE CASCADE | Amenity |
| | | **PK** (`property_id`, `amenity_id`) | |

## 4. `property_media`
| Column | Type | Constraints / Default | Description |
| :--- | :--- | :--- | :--- |
| `id` | `uuid` | **PK**, DEFAULT `gen_random_uuid()` | Media ID |
| `property_id` | `uuid` | NOT NULL, FK `properties.id` ON DELETE CASCADE | Parent property |
| `media_type` | `varchar(20)` | NOT NULL, CHECK in (`Image`, `Video`) | Media kind |
| `media_url` | `text` | NOT NULL | Image URL or video embed URL (host allow-list enforced in Application) |
| `alt_text` | `varchar(200)` | NULL | Accessibility / SEO |
| `sort_order` | `integer` | NOT NULL, DEFAULT `0` | Carousel order |
| `is_cover_image` | `boolean` | NOT NULL, DEFAULT `false` | Main cover image (images only) |
| `created_at` | `timestamptz` | NOT NULL, DEFAULT `now()` | Upload timestamp |

## 5. `inquiries` (CRM leads)
| Column | Type | Constraints / Default | Description |
| :--- | :--- | :--- | :--- |
| `id` | `uuid` | **PK**, DEFAULT `gen_random_uuid()` | Inquiry ID |
| `property_id` | `uuid` | NULL, FK `properties.id` ON DELETE SET NULL | Optional property link |
| `full_name` | `varchar(100)` | NOT NULL | Lead name |
| `phone` | `varchar(20)` | NOT NULL, CHECK E.164 pattern | Normalized phone, e.g. `+917696410928` |
| `email` | `varchar(150)` | NULL | Lead email |
| `message` | `text` | NULL | Requirement text |
| `team_size` | `smallint` | NULL, CHECK `> 0` | Captured from the seating calculator |
| `budget_max` | `numeric(12,2)` | NULL | Optional budget |
| `preferred_visit_at` | `timestamptz` | NULL | Site-visit request slot |
| `source` | `varchar(30)` | NOT NULL, DEFAULT `'WebForm'`, CHECK in (`WebForm`, `Calculator`, `Quote`, `SiteVisit`, `WhatsApp`, `Call`) | Lead origin |
| `utm_source` / `utm_medium` / `utm_campaign` | `varchar(100)` | NULL | Marketing attribution |
| `ip_hash` | `varchar(64)` | NULL | SHA-256 of IP + salt for spam analysis (no raw IPs stored) |
| `status` | `varchar(30)` | NOT NULL, DEFAULT `'New'`, CHECK in (`New`, `Contacted`, `Qualified`, `SiteVisitScheduled`, `Won`, `Lost`) | Pipeline stage (replaces the old `Closed`; map `Closed` to `Won` or `Lost` when migrating) |
| `assigned_to` | `uuid` | NULL, FK `admin_users.id` ON DELETE SET NULL | Owner of the lead |
| `contacted_at` | `timestamptz` | NULL | First-response time (SLA tracking) |
| `submitted_at` | `timestamptz` | NOT NULL, DEFAULT `now()` | Submission time |
| `updated_at` | `timestamptz` | NOT NULL, DEFAULT `now()` | Last change |

## 6. `inquiry_notes`
| Column | Type | Constraints / Default | Description |
| :--- | :--- | :--- | :--- |
| `id` | `uuid` | **PK**, DEFAULT `gen_random_uuid()` | Note ID |
| `inquiry_id` | `uuid` | NOT NULL, FK `inquiries.id` ON DELETE CASCADE | Parent lead |
| `admin_user_id` | `uuid` | NULL, FK `admin_users.id` ON DELETE SET NULL | Author |
| `note` | `text` | NOT NULL | Follow-up note / call outcome |
| `created_at` | `timestamptz` | NOT NULL, DEFAULT `now()` | Timestamp |

## 7. `admin_users`
| Column | Type | Constraints / Default | Description |
| :--- | :--- | :--- | :--- |
| `id` | `uuid` | **PK**, DEFAULT `gen_random_uuid()` | Admin ID |
| `username` | `varchar(50)` | NOT NULL | Login username (case-insensitive unique, see index below) |
| `password_hash` | `text` | NOT NULL | BCrypt hash |
| `role` | `varchar(30)` | NOT NULL, DEFAULT `'Admin'`, CHECK in (`Admin`, `Sales`) | Authorization role |
| `is_active` | `boolean` | NOT NULL, DEFAULT `true` | Disable without deleting |
| `failed_login_count` | `integer` | NOT NULL, DEFAULT `0` | Brute-force protection |
| `lockout_until` | `timestamptz` | NULL | Temporary lockout |
| `last_login_at` | `timestamptz` | NULL | Audit |
| `created_at` | `timestamptz` | NOT NULL, DEFAULT `now()` | Created |

## 8. `data_protection_keys`
Created by EF Core (`PersistKeysToDbContext<SoniDbContext>()`): `id int PK`, `friendly_name text`, `xml text`. Required so cookies and anti-forgery tokens survive redeploys on Render.

---

## Constraints, Indexes & Triggers (reference SQL)
```sql
-- ===== Check constraints =====
ALTER TABLE properties ADD CONSTRAINT chk_properties_price       CHECK (price_per_month > 0);
ALTER TABLE properties ADD CONSTRAINT chk_properties_capacity    CHECK (seating_capacity > 0);
ALTER TABLE properties ADD CONSTRAINT chk_properties_area        CHECK (area_sqft IS NULL OR area_sqft > 0);
ALTER TABLE properties ADD CONSTRAINT chk_properties_maintenance CHECK (maintenance_charges >= 0);
ALTER TABLE properties ADD CONSTRAINT chk_properties_deposit     CHECK (security_deposit IS NULL OR security_deposit >= 0);
ALTER TABLE properties ADD CONSTRAINT chk_properties_lease       CHECK (min_lease_months > 0);
ALTER TABLE properties ADD CONSTRAINT chk_properties_furnishing  CHECK (furnishing_type IN ('FullyFurnished','SemiFurnished','Unfurnished'));

ALTER TABLE property_media ADD CONSTRAINT chk_property_media_type  CHECK (media_type IN ('Image','Video'));
ALTER TABLE property_media ADD CONSTRAINT chk_media_cover_is_image CHECK (is_cover_image = false OR media_type = 'Image');

ALTER TABLE inquiries ADD CONSTRAINT chk_inquiries_status CHECK (status IN ('New','Contacted','Qualified','SiteVisitScheduled','Won','Lost'));
ALTER TABLE inquiries ADD CONSTRAINT chk_inquiries_source CHECK (source IN ('WebForm','Calculator','Quote','SiteVisit','WhatsApp','Call'));
ALTER TABLE inquiries ADD CONSTRAINT chk_inquiries_phone  CHECK (phone ~ '^\+[1-9][0-9]{9,14}$');
ALTER TABLE inquiries ADD CONSTRAINT chk_inquiries_team   CHECK (team_size IS NULL OR team_size > 0);

ALTER TABLE admin_users ADD CONSTRAINT chk_admin_role CHECK (role IN ('Admin','Sales'));

-- ===== Single cover image per property =====
CREATE UNIQUE INDEX idx_unique_property_cover_image
    ON property_media (property_id) WHERE is_cover_image = true;

-- ===== Case-insensitive unique username =====
CREATE UNIQUE INDEX idx_admin_users_username_lower ON admin_users (lower(username));

-- ===== Property listing / filter performance (public pages) =====
CREATE INDEX idx_properties_listing
    ON properties (is_featured DESC, display_order, created_at DESC)
    WHERE is_available = true AND deleted_at IS NULL;

CREATE INDEX idx_properties_capacity_price
    ON properties (seating_capacity, price_per_month)
    WHERE is_available = true AND deleted_at IS NULL;

CREATE INDEX idx_properties_sector_furnishing
    ON properties (sector, furnishing_type)
    WHERE is_available = true AND deleted_at IS NULL;

CREATE INDEX idx_properties_price_per_seat
    ON properties (price_per_seat)
    WHERE is_available = true AND deleted_at IS NULL;

-- ===== Child tables =====
CREATE INDEX idx_property_media_property ON property_media (property_id, sort_order);
CREATE INDEX idx_property_amenities_amenity ON property_amenities (amenity_id);

-- ===== CRM queries =====
CREATE INDEX idx_inquiries_status_submitted ON inquiries (status, submitted_at DESC);
CREATE INDEX idx_inquiries_property         ON inquiries (property_id) WHERE property_id IS NOT NULL;
CREATE INDEX idx_inquiries_phone            ON inquiries (phone);   -- duplicate-lead detection
CREATE INDEX idx_inquiries_assigned         ON inquiries (assigned_to, status) WHERE assigned_to IS NOT NULL;
CREATE INDEX idx_inquiry_notes_inquiry      ON inquiry_notes (inquiry_id, created_at DESC);

-- ===== updated_at trigger =====
CREATE OR REPLACE FUNCTION set_updated_at() RETURNS trigger AS $$
BEGIN
    NEW.updated_at = now();
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_properties_updated_at BEFORE UPDATE ON properties
    FOR EACH ROW EXECUTE FUNCTION set_updated_at();
CREATE TRIGGER trg_inquiries_updated_at BEFORE UPDATE ON inquiries
    FOR EACH ROW EXECUTE FUNCTION set_updated_at();
```

## Seed Data
- `amenities`: `POWER_BACKUP`, `ELEVATOR`, `PARKING`, `FIBER_INTERNET`, `CCTV`, `CAFETERIA`, `AC`, `RECEPTION`, `CONFERENCE_ROOM`, `WATER_24X7`.
- First admin user is created from `Admin__SeedUsername` / `Admin__SeedPassword` environment variables (hashed at runtime). Never commit credentials.

## Query Guidelines
- Public listing queries filter on `is_available = true AND deleted_at IS NULL` so the partial indexes are used (EF global query filter handles `deleted_at`).
- Use `price_per_seat` for the Seating Calculator and sorting; do not recompute it in application code.
- Duplicate-lead check: same normalized `phone` within the last 24 hours, update the existing lead (add a note) instead of creating a new one.
- Inquiry list in the admin panel is paginated and sorted by `submitted_at DESC`; add keyset pagination if volume exceeds a few thousand rows.
- Retention: consider anonymizing leads older than a defined period (DPDP Act compliance); keep a consent flag in the UI form.
