# Product
<!-- impeccable:product-schema 1 -->

## Platform
android

## Stack
The Android prototype uses C#, .NET 10 MAUI, XAML and simple MVVM. Group agreement on the long-term stack is open.

## Users and purpose
Students, international students and newcomers need to discover places, find activities and meet people in a new city. This SDU Experts in Teams project combines city discovery and social discovery.

## Capabilities and constraints
Aarhus is the default city. The four tabs support category filtering, local search and details. Version 0.8.0 bundles 90 real Aarhus places: five retained official-source venues and 85 OSM records with attribution, snapshot date and source links. Missing optional information stays blank. The 16 demonstration activities, attendance and six offers are fictional. Mapsui.Maui 5.1.0 displays an interactive OpenStreetMap map with shared Map/List results and individually selectable records at shared locations. No venue partnership or redeemable offer is implied.

Aarhus remains the first-install discovery city. A compact selector also centres Copenhagen and Sønderborg, with honest empty catalogue states where local data is unavailable. City choice and a confirmed manual map reference persist locally. Users can request one foreground GPS fix, tap and confirm a manual point without permission, or reset to the selected city. Active-reference distances drive nearby filters and sorting; no background tracking or GPS spoofing is implemented. GPS fixes remain in memory and do not change the selected city.

Join or leave demo activities from their details, with capacity and cancellation checks. My activities contains joined demos and personal plans. Create a plan with a title, description, one of 18 flat categories, date/time, optional capacity and a venue or custom coordinates. Edit, cancel and delete owned plans from their details. Unlocated plans stay in lists. Place Details can prefill the same form with venue/address/coordinates and a suggested category, without attaching a promotion. Offer Details separately prefill that form; persisted PlaceId and PromotionId connect the plan, venue and illustrative promotion. Period labels and scheduling warnings never promise a real discount.

Joined demo IDs and created plans persist in separate app-private JSON files. Version 1 records remain readable through optional field defaults. Failed writes keep previous records, unreadable files are preserved for retry, and dates remain local clock values as entered. Historical plans remain visible. Accounts, a shared backend, cross-device sync, publishing, invitations, live attendance, bookings, verified deals and Business Web Portal integration are outside this mobile MVP. Android phones are the verification target.

Version 0.8.1 makes Student deals an explicit view within Discover. Its six offers remain accessible independently of place category/radius filters, which are retained when returning to Places. Promotion cards offer Create activity directly, and offer details give the same action priority above the conditions. Both reuse the existing creation form and persistence.

Version 0.9.0 adds Upcoming/Past/Cancelled history, an honest Undated fallback, and All/Created/Joined filters. A start at or before the current local time is past; it does not imply attendance. Demonstration dates are fixed in November 2026 rather than advancing at launch. Create similar activity opens a new draft with blank date/time; venue details remain linked, while expired, missing or date-inapplicable copied offers are omitted. Existing activity storage remains version 1.

Optional Android reminders use native inexact alarms and a separate durable preferences/delivery journal. No reminders is the default; permission is requested only when saving an enabled choice. Created/joined activity mutations, app activation and system recovery broadcasts reconcile alarms. Receivers validate current saved records before delivery. Times use the current phone time zone, with explicit DST handling. Exact delivery, force-stop recovery without reopening, shared attendance and remote push are not promised.

The Profile page summarizes existing locally saved activity data, including upcoming previews and created/joined/past counts using My activities classification. Name and interests are editable local preferences; no account or online social history is implied. Data & Licenses centralizes catalogue provenance and prototype limitations while linked OpenStreetMap attribution remains beside OSM-derived content. Example activities, participants and illustrative offers retain concise, honest labels.

## Brand commitments
CrewHop is the name chosen by the project owner on 23 October 2026. On 10 November 2026, the owner approved a new identity for version 0.5.0. It uses forest and blue-green accents, cream pages, white cards, sand notices and Plus Jakarta Sans. MAUI and native Android controls use light mode. Dark resources remain in the source. Internal pages use ordinary titles without a logo banner. Preserve the supplied full artwork and static splash. The adaptive launcher uses an original-pixel pin cutout with safe-area padding, verified on the S22 Ultra and Pixel 7. City discovery leads, with local social plans alongside it. Keep browsing clear, navigation native and the implementation understandable for students. See [design system](DESIGN.md) and [branding assets](docs/branding-assets.md).

## Evidence on hand

Version 0.8.1/code 11 passes the ARM64 Android build with zero warnings/errors and 663 automated checks. On the S22 Ultra, all six promotion cards opened correct drafts; the full bowling offer → creation → My activities → venue/offer/map → restart/edit/restart flow retained its references. Ordinary creation, place-filter retention, Home shortcut/Back navigation and 110%/130% text checks passed. Independent source and native-layout review approved the scoped change. See the [README](README.md) for the original discoverability finding and navigation steps.

Version 0.8.0/code 10 passes the ARM64 Android build with zero warnings/errors and 655 independently run checks across catalogue/persistence/promotions, location, map framing, tiles and place data. S22 tests on 14 November 2026 verified promotion-based creation, persisted editing/cancellation, confirmed deletion, capacity guards, join/leave across restarts, custom coordinates, cold-start venue relationships and nearby sorting/filtering. A final Android safe-area fix keeps the full Create/Edit Save button above system navigation at 110% text. See the [README](README.md) for verification scope and limitations.

Version 0.7.0/code 8 passes 118 domain/map-result checks, 15 tile-source checks and the ARM64 Android build with zero warnings/errors. On 13 November 2026, S22 tests covered embedded maps, filtering, marker/details navigation, creation/participation persistence and offline recovery. The final panel adjustment passed normal/130% text and navigation checks. Saved data and phone settings were preserved. See the [README](README.md) for exact test scope. No API key, billing account or GPS permission is required to browse Aarhus.

Version 0.6.0/code 7 passed the ARM64 build with zero warnings/errors and 82 source-linked checks. On the S22 Ultra, category filtering, offer/detail links, search/Back, map handoff/return, join/leave and four-field creation survived their device checks and process restarts. Original JSON data and phone settings were preserved. Priority screens stayed light with Android in dark mode at 110% and 130% text. Raw 1440×3088 poster captures use the actual WQHD+ mode at standard text. See the [verification record](docs/verification.md) for scope and remaining limits.

### Historical verification

Version 0.5.0 (code 6) passed the ARM64 debug build with zero warnings or errors and all 75 source-linked checks. On the Samsung Galaxy S22 Ultra running Android 16, the device pass covered all four tabs, category filtering, search and clearing empty results, details and Back, and handing the city map request to Android's geo chooser. It also covered joining, leaving and keeping both choices across restarts, plus creating, saving, reopening and finding a personal plan. Both original JSON files matched byte for byte after cleanup.

The independent finish review returned SHIP for the updated screens and tested S22 flows, with no material fixes outstanding. It covered the main screens in light mode at 110% text and dark mode at 130% text. Tablet layouts, formal accessibility and production readiness are outside that review. See [verification](docs/verification.md).

The owner supplied the Phase 0 brief, Technical requirements .pdf and ETE - Group Assignment 1.pdf. These are project inputs, not verified market research. At that stage no real venues, offers, photographs or events were supplied, and Sønderborg was the demonstration city. Version 0.7.0 adds sourced Aarhus venues; its activities and promotions remain unmistakably fictional.

On 23 October 2026, version 0.4.1 passed the 75 source-linked checks and ARM64 build. CrewHop displayed its new name on Home and Profile on the S22 Ultra. Both activity files were unchanged across that installation and relaunch.

Version 0.4.0 passed 75 source-linked checks: 31 catalog, 19 participation and 25 creation checks. The final ARM64 build passed with zero warnings/errors and version 0.4.0 (code 4) was installed on the S22 Ultra for that check. On the S22 Ultra in dark mode/110% text, the revised build verified required-name validation, changing native date/time values, saving all four fields alongside a joined sample, force-stop/relaunch persistence, Profile access, detail display and search; only the exact temporary test record was removed afterward. Pixel 7 light/default text passed the full creation flow before the card/night-primary corrections. Pixel 7 dark/130% text passed form, validation and native-picker checks after those corrections and before the final app-bar correction. The final S22 pass confirmed saving, the compact confirmation, the simplified personal card and restored dark status background. The reviewer returned ship for the scored fixes: native picker contrast, redundant card metadata and the resulting status-bar regression. This is a scoped fix verdict, not a whole-interface certification. The temporary plan was removed, the existing joined choice retained, and Activities left open. The inspected final app-process log had no fatal/unhandled exception or binding-error matches; the emulator was restored and stopped. Storage failure logic was checked in the source-linked suite rather than by corrupting phone data; its appearance has no device capture. See docs/verification.md for scope and limitations.

Historical version 0.3.0 passed 31 catalog and 19 participation checks, and ARM64/x64 standalone debug builds with zero warnings/errors. The S22 Ultra in dark mode/110% text retained both joined and subsequently removed choices across restarts. Pixel 7 light/default and dark/130% text checks covered readable participation, saved-list and empty states. Its independent finish review inspected twelve native captures and returned ship with no material fixes; that verdict applies to 0.3.0.

## Open decisions
Group stack approval, backend, live data sourcing, moderation and future platforms remain undecided. The tile provider is configurable; public OSM service has fair-use limits and no availability guarantee.
