# Product
<!-- impeccable:product-schema 1 -->

## Platform
android

## Stack
C#, .NET MAUI, XAML and simple MVVM are the initial direction requested by the project owner, pending group agreement.

## Users and purpose
Students, international students and newcomers need to discover places, find activities and meet people in a new city. This SDU Experts in Teams project combines city discovery and social discovery.

## Capabilities and constraints
The local prototype has four tabs, fictional sample content, category filtering, local catalog search, place and activity details, and an external map link for the demonstration city. Version 0.3.0 adds local Join activity / Leave activity controls and My activities, reachable from Activities and Profile. Joined activity IDs are saved in a local file and remain after closing and reopening the app; leaving removes only the selected choice. Search and category state are preserved when returning from details. There is no backend, account system, real booking, contact with attendees, account recovery, cross-device sync, online search, embedded map, location access or verified offer. Android phones are the verification target. The broader functional and non-functional requirements remain tracked separately.

## Brand commitments
CityLink is temporary. Follow the clarity of Wolt's browsing experience with an original identity, readable cards and simple navigation. Do not copy branding or assets. Keep the implementation understandable for students.

## Evidence on hand
The owner supplied the Phase 0 brief, Technical requirements .pdf and ETE - Group Assignment 1.pdf. These are project inputs, not verified market research. No real venues, offers, photographs or events were supplied. Sample content must be unmistakably fictional. Sønderborg is a demonstration city, not a detected location.

Version 0.3.0 passed 31 catalog and 19 participation checks, and ARM64/x64 standalone debug builds with zero warnings/errors. The S22 Ultra in dark mode/110% text retained both joined and subsequently removed choices across restarts. Pixel 7 light/default and dark/130% text checks covered readable participation, saved-list and empty states. An independent finish review inspected twelve native captures and returned ship with no material fixes. Storage failure logic was checked in the source-linked suite; its appearance has no device capture. See docs/verification.md for scope and limitations.

## Open decisions
Final name, group stack approval, backend, data sourcing, moderation, any future embedded map provider and future platforms remain undecided. The current city-map link delegates to an installed maps app.
