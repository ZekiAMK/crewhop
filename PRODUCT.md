# Product
<!-- impeccable:product-schema 1 -->

## Platform
android

## Stack
C#, .NET MAUI, XAML and simple MVVM are the initial direction requested by the project owner, pending group agreement.

## Users and purpose
Students, international students and newcomers need to discover places, find activities and meet people in a new city. This SDU Experts in Teams project combines city discovery and social discovery.

## Capabilities and constraints
The local prototype has four tabs, fictional sample content, category filtering, local catalog search, place and activity details, and an external map link for the demonstration city. Local Join activity / Leave activity controls save sample choices in My activities, reachable from Activities and Profile. Version 0.4.0 adds Create activity from Activities and My activities: enter a name, date, time and meeting location, then save a personal plan on this device. My activities combines created plans with joined samples; search and details include created plans. Required fields and a future date/time are validated before saving; a compact confirmation links to My activities. Created records and joined sample IDs persist in separate private JSON files after closing and reopening the app. Failed saves retain form entries; unreadable saved data is preserved for retry. Leaving removes only the selected sample choice. Search and category state are preserved when returning from details. There is no editing/deletion of created plans, publishing, invitation system, backend, account system, real booking, contact with attendees, account recovery, cross-device sync, online search, embedded map, geocoding, location access or verified offer. Entered date/time is local wall-clock time without time-zone conversion; saved plans remain visible after their date passes. Android phones are the verification target. The broader functional and non-functional requirements remain tracked separately.

## Brand commitments
CrewHop is the name chosen by the project owner on 23 October 2026. The rename retains the existing green palette, Open Sans typography and linked-ring icon. Follow the clarity of Wolt's browsing experience with an original identity, readable cards and simple navigation. Do not copy branding or assets. Keep the implementation understandable for students.

## Evidence on hand
The 23 October 2026 name update is version 0.4.1: CrewHop is installed on the S22 Ultra, the existing 75 checks and ARM64 build passed, and both activity files were unchanged across installation and relaunch. Home and Profile display CrewHop. The following 0.4.0 evidence records the earlier creation-feature checks.

The owner supplied the Phase 0 brief, Technical requirements .pdf and ETE - Group Assignment 1.pdf. These are project inputs, not verified market research. No real venues, offers, photographs or events were supplied. Sample content must be unmistakably fictional. Sønderborg is a demonstration city, not a detected location.

Version 0.4.0 passed 75 source-linked checks: 31 catalog, 19 participation and 25 creation checks. The final ARM64 build passed with zero warnings/errors and version 0.4.0 (code 4) is installed on the S22 Ultra. On the S22 Ultra in dark mode/110% text, the revised build verified required-name validation, changing native date/time values, saving all four fields alongside a joined sample, force-stop/relaunch persistence, Profile access, detail display and search; only the exact temporary test record was removed afterward. Pixel 7 light/default text passed the full creation flow before the card/night-primary corrections. Pixel 7 dark/130% text passed form, validation and native-picker checks after those corrections and before the final app-bar correction. The final S22 pass confirmed saving, the compact confirmation, the simplified personal card and restored dark status background. The reviewer returned ship for the scored fixes: native picker contrast, redundant card metadata and the resulting status-bar regression. This is a scoped fix verdict, not a whole-interface certification. The temporary plan was removed, the existing joined choice retained, and Activities left open. The inspected final app-process log had no fatal/unhandled exception or binding-error matches; the emulator was restored and stopped. Storage failure logic was checked in the source-linked suite rather than by corrupting phone data; its appearance has no device capture. See docs/verification.md for scope and limitations.

Historical version 0.3.0 passed 31 catalog and 19 participation checks, and ARM64/x64 standalone debug builds with zero warnings/errors. The S22 Ultra in dark mode/110% text retained both joined and subsequently removed choices across restarts. Pixel 7 light/default and dark/130% text checks covered readable participation, saved-list and empty states. Its independent finish review inspected twelve native captures and returned ship with no material fixes; that verdict applies to 0.3.0.

## Open decisions
Final name, group stack approval, backend, data sourcing, moderation, any future embedded map provider and future platforms remain undecided. The current city-map link delegates to an installed maps app.
