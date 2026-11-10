# CrewHop 0.5.0 modernization report

10 November 2026. The existing Android prototype now uses the approved CrewHop identity. The standalone ARM64 build passed with zero warnings/errors, all 75 source-linked checks passed, and version 0.5.0 (code 6) is installed and running on the physical S22 Ultra. The independent Sol High review returned **ship** for the tested phone scope.

## Changes and files

| Area | Result and main files |
| --- | --- |
| Approved identity | Unchanged supplied logo in `Resources/Images` and `Resources/AppIcon`; four Plus Jakarta Sans weights and full OFL in `Resources/Fonts`; registration and packaging in `MauiProgram.cs` and `CrewHop.csproj`. No custom animation added. |
| Shared presentation | Approved palette, semantic status colors, light/dark pairs and text/control roles in `Resources/Styles`; matching native colors under `Platforms/Android/Resources`. New `Controls/BrandHeader` and revised place/activity cards and sample notice. |
| Priority screens | `Views/DiscoverPage.xaml` brings city, external map, category and search before sample places. `Views/ActivitiesPage.xaml` brings Create, My activities and Search before sample events. Roadmap content follows the catalog. Home, detail pages, creation and saved lists share the styles. |
| Small code cleanup | Discover reads the city from `SampleCatalog` via its view model. Removed the unused Home heading property replaced by the logo. Existing handlers, service boundaries and file formats remain intact. |
| Existing-code explanations | Focused comments in startup, models, catalog, search, participation, creation and view models explain lifecycle, stable IDs, local ownership, saves and retry behavior. |
| Documentation | Initial assessment, brand direction/provenance, `ORAL_EXAM_GUIDE.md`, capture instructions and this report; updated product/design records, README, development notes and versioned verification. Three genuine device screenshot exports are included. |

## Preserved behavior and decisions

The four tabs, Home shortcuts, filtering, search, details, native Back, external map link, local join/leave, My activities and personal-plan creation remain working. The app stays a small MAUI/MVVM project with built-in dependency injection and versioned JSON persistence. No new app dependency, backend or architecture layer was needed.

The Android identity remains `dk.citylink.studentprototype` so this APK updates the existing installation. Both saved activity files matched their original bytes after installation and test cleanup. Only the temporary test plan and test participation change were removed.

The supplied wide logo is preserved rather than redrawn. Its small launcher presentation is a known limitation; a separately approved square icon would improve it. App text uses the bundled font, while native Android Shell/dialog chrome remains platform-owned. Demo notices stay beside sample content; no invented offers or real attendee claims were added. City discovery remains the product focus.

## Issues resolved

- Corrected the Android manifest's icon resource references to match the newly packaged supplied icon.
- Added the complete font license to the APK after independent review identified the packaging omission; verified its packaged bytes against source.
- Removed duplicated city text and an unused heading property.
- Removed Samsung's Edge Panels overlay from the final raw captures through temporary settings, then restored the settings. The initial search-test selector was also corrected; it was a test-harness issue.

No runtime application crash was observed during the final exercised flows.

## Verification

| Check | Observed result |
| --- | --- |
| Environment | Local Windows PC, .NET 10.0.100, MAUI 10.0.20, Android SDK and Java 21; physical Samsung SM-S908E running Android 16. |
| Build/tests | ARM64 standalone debug APK: 0 warnings, 0 errors. Console suite: 31 catalog + 19 participation + 25 creation = 75 passing checks. |
| Deployment | Installed 0.5.0/code 6 over 0.4.1 without clearing data; app launched and was left on Home. |
| Browsing | Four tabs, category filtering, search, empty/Clear state, details and Back state retention passed. |
| Saved choices | Join → restart → My activities and leave → restart passed. Create with name/date/time/location → save → restart → search/detail passed. |
| Map | Android received the city `geo:` intent and opened the app chooser; Back returned. Map rendering was not re-tested. |
| Layout | Light/110% text and dark/130% priority screens, form and detail captures reviewed. Scrolling reached final records; actions wrapped at larger text. |
| Completion | Original activity files unchanged, original display/demo/Edge Panels settings restored. No fatal/unhandled/binding-diagnostic matches in the inspected app-scoped log. |

See [verification](verification.md) for commands, evidence paths and exact review limits. Workers ran as Sol Low; an independent Sol High reviewer assessed the source and capture evidence. The requested Poteto workflow kept changes tied to actual runtime flows and simple existing ownership boundaries.

## Remaining scope

Venues, sample schedules and base attendance are fictional. Personal plans and membership choices are local. Accounts, authorization, a server/database engine, real public events, attendee profiles, friends, verified deals, shared attendance and publishing are not implemented. Maps are an external city handoff, with no GPS or embedded venue pins. Editing/deleting personal plans and the team's loading animation remain deferred.

Initial participation-load errors have no Shell-level message; details and My activities provide retry. My activities currently hides the combined results if either store fails. These existing constraints are recorded in the assessment. Failure logic was tested through the console suite, not by corrupting phone data. Tablet layouts, TalkBack, other platforms, release signing, scale and production security are unverified.

## Run and capture

Use [README's Android instructions](../README.md#run-on-android) to restore, build and install with `adb -s <serial> install --user 0 -r`. Keep `EmbedAssembliesIntoApk=true` and `AndroidUseAssemblyStore=false` for the verified standalone debug configuration. Open CrewHop from the phone's launcher.

Use the original [City discovery](screenshots/city-discovery.png), [Events and activities](screenshots/events-and-activities.png) and [Join detail](screenshots/activity-details.png) PNGs for Assignment 5. They are 1080×2316 raw device captures. The [capture guide](assignment5-capture.md) explains how to repeat them and size them for print. The [oral exam guide](ORAL_EXAM_GUIDE.md) explains what the demonstrated code actually does.

## Commits

- `a85d23a` — `docs: explain CrewHop architecture and persisted activity flows`
- `fb976a7` — `feat(brand): package approved CrewHop logo and Jakarta fonts`
- `24fa5a8` — `style: apply CrewHop palette and clarify discovery and activity screens`
- Final evidence commit: `docs: record CrewHop 0.5 verification and poster screenshots` (contains this report; use `git log -1` at delivery for its hash).

Changes use the existing `main` workflow and the private `ZekiAMK/crewhop` repository, without rewritten history or force-pushing.
