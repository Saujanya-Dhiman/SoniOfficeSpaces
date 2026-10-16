# UI/UX & Design Guidelines

**Audience:** Business owners, IT/ITES founders and operations heads in Mohali/Chandigarh. Most arrive on **mobile**, from Google search or WhatsApp, and want three answers fast: *Does it fit my team? What will it cost? Can I see it?* Design mobile-first (360px baseline) and minimize clicks to contact.

## Contact Constants (single source of truth, read from configuration)
| Item | Value |
| :--- | :--- |
| Display number | `+91 76964 10928` |
| Call link | `tel:+917696410928` |
| WhatsApp link | `https://wa.me/917696410928?text=<url-encoded prefilled message>` |
| Address | Phase 8A, Sector 75, Mohali, Punjab |

> **Fix from the previous version:** the floating button used `sms:+917696410928`, which opens SMS, not WhatsApp. Use `wa.me` for WhatsApp and `tel:` for calls. The header number `076964 10928` is standardized to the international format above.

## Color Palette & Theme
- **Primary Brand:** Deep Royal Blue (`#1E3A8A` / `blue-900`): headers, primary buttons, links.
- **Secondary Neutral:** Corporate Slate (`#334155` / `slate-700`): body text, secondary UI.
- **Accent Highlight:** Warm Amber (`#F59E0B` / `amber-500`): badges, highlights, key CTA fills.
- **Background & Card:** Clean White (`#FFFFFF`) with subtle borders (`border-gray-200`) and soft shadows.
- **Success (WhatsApp):** `#25D366` only for the WhatsApp button.

**Accessibility rules**
- Amber on white fails contrast (about 2:1). Use amber only as a **fill with dark text** (`text-slate-900`), never as text on white.
- White text on `blue-900` passes AA. Body text `slate-700` on white passes AA.
- Minimum tap target 44x44px; visible focus rings; all images have `alt`; forms have labels and error messages tied by `aria-describedby`.

## Typography & Performance
- One font family (e.g. Inter) self-hosted or via `font-display: swap`; two weights max.
- Tailwind compiled with the CLI and purged; target CSS under 30 KB gzipped.
- Images: WebP/AVIF via the image host with width variants (`srcset`), `loading="lazy"` below the fold, explicit width/height to avoid layout shift. Hero image is preloaded.
- Targets (mobile, Lighthouse): LCP < 2.5s, CLS < 0.1, Performance >= 90, Accessibility >= 95, SEO >= 95.

## Core Features & Layouts
1. **Header & Navigation**
   - Responsive bar: logo, links (Listings, Contact), a `tel:` Quick Contact button showing `+91 76964 10928`.
   - On mobile: collapsed menu, phone icon always visible.

2. **Hero Section & Interactive Seating Calculator**
   - Slider + numeric input for team size (5 to 100 seats, step 1, plus "100+ talk to us").
   - Optional toggles: Furnishing, Preferred area.
   - Real-time results (debounced 300ms, server endpoint `GET /api/quote/seating?seats=..`) showing matching spaces and an **estimated monthly rent range**.
   - **Business rule:** match properties with `seating_capacity >= seats` and `<= seats * 1.5`, ordered by `price_per_seat`. Estimate = `seats x price_per_seat` (min to max of matches, plus maintenance when set). If no match, show the closest larger option and a "Request custom options" CTA.
   - Result card CTA: "Get exact quote on WhatsApp" (see Feature A).

3. **Property Card Grid**
   - Cover photo (aspect 4:3, lazy loaded), badges for Sector (e.g. Phase 8A, Sector 75), Furnishing, Capacity.
   - Price tag with "per month" and derived "per seat" line.
   - Primary CTA: "View Walkthrough & Details". Secondary icons: Call, WhatsApp, "Add to shortlist".
   - Skeleton loaders while filtering; empty state with WhatsApp CTA.

4. **Property Detail Page**
   - Image carousel (swipe on mobile) and a **Video Walkthrough tab** (YouTube/Vimeo embed, `loading="lazy"`, host allow-list enforced server-side).
   - Key facts strip: area, capacity, price, per seat, deposit, maintenance, minimum lease.
   - Amenities checklist rendered from `amenities` (Power backup, Elevator, Parking, etc.).
   - Embedded map (link or iframe) for Phase 8A, Sector 75 listings.
   - Direct Lead Inquiry popup modal (name, phone, optional email/message, consent checkbox). Pre-filled with the property and any team size from the calculator.
   - Sticky bottom bar on mobile: **Call | WhatsApp | Book Site Visit**.
   - "Similar spaces" section (same sector or capacity band).

5. **Floating Action Bar**
   - Floating WhatsApp button (`wa.me` with a prefilled message including the property title and URL) and a Call button (`tel:`).
   - Never overlaps the inquiry modal or cookie notice; respects iOS safe areas.
   - Each click fires an analytics event and, where possible, logs an anonymous `WhatsApp`/`Call` source lead stub (optional).

## High-Impact Conversion Features

### Feature A: Instant Quote Generator (calculator to lead)
**Why:** Business owners want price certainty before talking. A quote that requires a phone number captures a qualified lead with team size and budget already known.
- Inputs: team size, furnishing preference, preferred sector, lease start (month).
- Output: a shareable quote card for the top 1-3 matching spaces: monthly rent, maintenance, deposit, estimated 11-month cost, per-seat cost.
- Gate: show the headline range freely; unlock the detailed quote after name + phone (OTP not required initially).
- Delivery: on-screen + "Send to my WhatsApp" (`wa.me` link with the summary) and a printable/PDF view.
- Backend: `IQuoteService.GenerateAsync(QuoteRequestDto)` returns `QuoteResultDto`; creates an `Inquiry` with `source = 'Quote'`, `team_size`, `budget_max`.

### Feature B: Smart Filters + Shortlist & Compare
**Why:** Decision-makers compare 2-3 options and share with partners. Reducing friction increases return visits and WhatsApp shares.
- Sticky filter bar: seats (range), budget (range), sector, furnishing, amenities (multi-select), "Ready to move".
- Sort: Recommended, Price low to high, Price per seat, Capacity.
- URL-driven filters (`?seats=20-40&sector=Phase+8A&furnishing=FullyFurnished`) so results are shareable and indexable; server-rendered with progressive enhancement via fetch.
- Shortlist (heart icon, stored in `localStorage`, up to 3) feeding a **Compare** page: side-by-side table of capacity, price, per seat, area, amenities, with a "Share shortlist on WhatsApp" button.

### Feature C: Site-Visit Scheduler + Context-Aware WhatsApp Routing
**Why:** A booked visit is the strongest buying signal. Reduce the step from "interested" to "visit" to under 30 seconds.
- "Book a Site Visit" opens a modal: choose date (next 7 days), time slot (e.g. 10:00-13:00, 14:00-18:00, Sat half-day), name, phone. Writes `preferred_visit_at` and `source = 'SiteVisit'`, status `New`.
- Instant confirmation screen with "Confirm on WhatsApp" prefilled: *"Hi, I'm {name}. I'd like to visit {property} on {date}, {slot}."*
- Admin panel shows today's/tomorrow's visits at the top of the CRM board.
- Sales team gets an instant Telegram alert for every new lead (target first response under 5 minutes during business hours; track via `contacted_at`).

### Supporting Conversion Details
- Trust bar under the hero: years in business, number of spaces, "IT/ITES ready, power backup, high-speed internet ready", Google rating when available.
- Micro-copy emphasizing "No brokerage"/"Flexible lease" only if factually true for the business.
- Exit-intent (desktop) and 40-second dwell prompt (mobile): "Not sure which fits? Tell us your team size."
- Analytics events: `calculator_used`, `quote_generated`, `inquiry_submitted`, `whatsapp_click`, `call_click`, `visit_booked`, `shortlist_add`, `compare_viewed`. (Use GA4 or Plausible, behind cookie-consent where required.)

## Admin CRM Panel (internal)
- Kanban/list of leads by status: New, Contacted, Qualified, SiteVisitScheduled, Won, Lost.
- Lead drawer: contact actions (Call/WhatsApp), property, team size, budget, UTM/source, notes timeline, assign owner, quick status change.
- Filters: status, source, date range, assigned user; badge for leads uncontacted > 15 minutes.
- Property management: create/edit, media ordering, cover image selection, amenities, availability toggle, featured toggle.
- Dashboard: leads today/week, source breakdown, funnel (visit to won), average first-response time.

## SEO & Local Discovery
- Clean slug URLs: `/properties/{slug}`. Unique `<title>` and meta description per page, canonical tags, Open Graph images.
- JSON-LD: `LocalBusiness` (name, address, phone, geo, opening hours) sitewide; `Offer`/`Product`-style data on property pages.
- `sitemap.xml` generated from available properties; `robots.txt`; Google Business Profile link-up.
- Landing sections for high-intent queries: "furnished office space in Mohali", "IT office for rent Phase 8A", "office space Sector 75 Mohali".

## UX Quality Checklist
- Forms: inline validation, numeric keypad for phone (`inputmode="tel"`), no required email, success state within the modal, double-submit protection.
- Errors: friendly messages and a visible WhatsApp/Call fallback if a form fails.
- Cookie/consent notice and privacy policy link near every lead form (DPDP Act readiness).
- Test on real mid-range Android devices and Safari iOS before release.
