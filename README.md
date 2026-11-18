# CrewHop

An Android prototype for **Experts in Teams – Exploring Entrepreneurship** at SDU. Our team consists of three Software Engineering students and two Engineering Innovation & Business students.

Moving to a new city means finding everyday places, discovering things to do and meeting people. The concept connects those tasks for students, international students and other newcomers:

- Where can I go?
- What can I do?
- Who can I do it with?

**CrewHop** is the current app name, chosen by the project owner on 23 October 2026. C# and .NET MAUI are the initial technical direction, pending agreement with the full group.

Repository: [ZekiAMK/crewhop](https://github.com/ZekiAMK/crewhop) (private). Local project: `C:\Users\zekik\Documents\MyUniProjects\CrewHop`.

## Current scope

Version **0.13.0** shows the same personal plans in Profile and My activities. CrewHop uses the approved light theme and Plus Jakarta Sans, including when the phone uses dark mode. The original full logo remains available for the static splash.

Aarhus is the default discovery city, independently of the phone’s physical location. The bundled catalogue has 90 real Aarhus places: five retained official-source venues and 85 OpenStreetMap records retrieved on 14 November 2026. The snapshot contains coordinates, source links and optional contact/opening-hours fields; missing addresses stay blank. It is not live verification of business operations. Demonstration activities, their participant counts and the six promotions are fictional. Your own plans stay on this device.

| Area | Available now | Still planned |
| --- | --- | --- |
| Navigation | Four native bottom tabs; Home shortcuts; search and detail pages with Back navigation | Account and social flows |
| Home | Branded welcome, categories, search and tappable sample cards | Actual popularity and verified student deals |
| Search | Local search across names, categories, descriptions, areas and activity schedules/locations; clear and empty states | Live listings and larger data sources |
| Discover | City selector, saved manual reference, optional foreground location, distances inside cards, nearby filtering; synchronized Mapsui Map/List, 90 Aarhus places and six illustrative offers | Live listings, actual popularity and verified deals |
| Activities | Manage local plans and discover fictional catalogue activities. Filter Upcoming, Past, Cancelled or Undated by relationship and set optional reminders. | Publishing/inviting others, public events, shared attendance and attendee profiles |
| Profile | Editable local name and interests, Created/Joined/Past counts, nearest upcoming plans, 15 preloaded personal activities, My activities, reminders and Data & Licenses | Accounts, online friends, synchronization and shared attendance |

No backend, account, messaging, remote push service, background location tracking, paid API or Business Web Portal integration is configured. Every offer is fictional and cannot be redeemed. Joined IDs and created plans remain in separate app-private JSON files. The embedded map uses Mapsui.Maui 5.1.0 and OpenStreetMap street tiles, with attribution, an application User-Agent and disk caching. Browsing Aarhus needs no location permission, API key or billing account. See [map configuration and limits](docs/maps-and-splash-assessment.md).

The map centres on the active city, manual point or GPS reference on entry and after reference/filter changes. City mode widens the viewport around that exact centre to fit every eligible marker; GPS and manual mode retain their actual reference point. An explicit venue link can focus its marker. Ordinary refreshes and Map/List switching preserve manual exploration. Counts distinguish mapped records from distinct locations; the location picker makes coincident places and activities individually accessible. Plans without coordinates stay in List view with a clear label. The catalogue contains 90 places and 16 original mapped demo activities. Additional demo occurrences and saved plans can add markers.

The top-right city selector offers **Use My Current Location**, **Choose Location on Map**, then **Copenhagen**, **Aarhus**, **Odense**, **Aalborg**, **Esbjerg**, **Randers**, **Horsens**, **Kolding**, **Vejle** and **Sønderborg**. It replaces Discovery's separate reference menu and City Centre/Info row. Aarhus remains the first-install default and the only populated bundled catalogue. Selecting a city changes the map centre and catalogue scope without requesting GPS permission. Selecting the same city restores its centre; there is no separate reset action. The selected city is saved locally.

**Use My Current Location** requests one foreground fix and shows progress in the selector, which remains available for a different city or manual choice. **Choose Location on Map** opens selection mode: tap a point, review its distinct marker and confirm it. Opening the manual picker supersedes any pending GPS result without changing the existing reference. Manual points persist locally, require no location permission and never change device GPS. A successful GPS request selects the nearest supported centre within 15 km, an approximate discovery radius rather than an administrative boundary. The reference and map use the actual fix. Farther-away fixes show **Current Location** with an empty local catalogue. Failed requests preserve the previous city and reference and explain the failure in an alert. Live GPS coordinates remain in memory: restarting restores the detected city centre, or Aarhus if the last fix matched no supported city. Explicit manual points still persist. Nearby sorting, radius filters and card distances use the active reference; distances are approximate straight-line estimates, never routes. The map's location status retains detailed reference and accuracy information.

Profile shows **Created**, **Joined** and **Past** in an equal-width row at standard phone sizes. Created shows upcoming plans you own. Joined shows upcoming catalogue activities you joined. At their scheduled start, both move into Past and keep their original relationship. Past describes the schedule and carries no attendance information. Cancelled and Undated remain accessible in My activities. The overview counts each personal activity once and previews the three nearest upcoming plans. Group lists open the existing details and management flow with native Back navigation. The overview and lists refresh on return, on app activation and as scheduled starts pass.

When Profile is first set up, CrewHop adds five upcoming owned plans, five upcoming joined activities and five historical owned plans to the existing created-plan and joined-ID stores. Existing plans and choices are preserved, so an established profile may show higher counts. App-private `profile-seed.json` records setup completion, anchored dates, stable IDs, catalogue occurrence sources and initial reminder exclusions. CrewHop reuses eligible upcoming activities from the original fixed-date catalogue and adds dated occurrences when needed. Joining and leaving update the local relationship to a catalogue ID while keeping the discovery activity available. Restarts retain the setup dates and saved choices.

## Create an activity at a place

Open Place Details and choose **Create Activity Here**. The existing form selects the venue, displays its available address, reuses coordinates and suggests a category. The saved plan retains its venue through editing and copying; no promotion is attached unless selected independently. Located plans appear on the map and all saved plans remain in My activities.

## Create your own activity

1. In Activities or My activities, tap **Create activity**.
2. Enter a title, description, category, future date/time and meeting location. Capacity is optional and includes you. Choose a known place to reuse its coordinates, or enter a custom latitude/longitude using decimal points.
3. Tap **Save activity**, then **View My activities**. Your plan also appears in local search.
4. Close and reopen CrewHop: the name, date, time and location remain saved.

Dates and times are stored as entered, with no time-zone conversion. Saving does not publish the activity, invite anyone or book a venue. A known place or valid coordinate pair gives the plan a pin; plans without coordinates remain available in List view. Legacy version 1 plans remain readable. Open your plan’s details to edit, cancel or delete it. Cancellation retains the record and relationships; deletion asks for confirmation. An unchanged historical date can be retained while editing notes; new or rescheduled plans require a future date. Uninstalling or clearing app data removes local plans; no account recovery is connected. Validation and storage errors preserve the form entries for correction or retry.

## History and similar activities

Open **My activities** from Activities or Profile. **Upcoming** contains non-cancelled plans with a future start, nearest first. At the start time a plan moves to **Past**, newest first; this does not claim attendance. **Cancelled** retains the original schedule separately. **Undated** keeps any saved entries lacking a date accessible. **All / Created / Joined** filters apply to every section without duplicating records. The page refreshes on return, on app activation and every 15 seconds while visible.

The 16 original fictional demos retain their fixed November 2026 dates and IDs. Additional demo occurrences also keep the dates assigned at setup. Joining is available before a scheduled start, while leaving a previously joined plan remains possible after it.

Open a saved plan and choose **Create similar activity**. The existing form copies its details, category, venue/coordinates and capacity into a new draft with a new ID. Both date and time start blank and must be selected. The original record stays unchanged. Expired or unavailable offers are removed; a copied offer outside the newly chosen date is also omitted, while the venue remains linked.

## Local reminders

In **My activities**, open **Reminders**, choose **24 hours before**, **1 hour before**, **Both** or **No reminders**, then tap **Save reminder settings**. No reminders is the default. Enabling them explicitly requests Android notification permission where required; denial leaves activity features usable. The setting applies to upcoming created and joined activities. A reminder whose trigger time has already passed is not newly scheduled.

Preloaded plans start with reminders suppressed. Editing or restoring a preloaded owned plan, or leaving and rejoining a preloaded catalogue activity, makes it eligible under the current reminder settings.

Successful activity and participation writes reconcile native Android alarms. Editing dates/times replaces the affected alarms; leaving, cancelling, deleting or disabling reminders cancels obsolete alarms and displayed notifications. Receivers recheck durable activity data before delivery. Preferences and scheduling/delivery keys live in a separate `activity-reminders.json` journal; existing activity files require no schema migration. A durable delivery marker prevents duplicate notifications. A process failure between that marker and displaying a notification can lose one notification rather than duplicate it.

Reminders use Android's inexact `AlarmManager` API and a notification channel, with no new package, server or exact-alarm privilege. App activation, reboot, package replacement and clock/time-zone broadcasts reconcile future alarms. Saved dates remain local wallclock values interpreted in the phone's current time zone; leads are elapsed 24/1-hour intervals. A nonexistent spring-forward time is skipped, and an ambiguous autumn time uses the later occurrence. Android battery restrictions and force-stop can delay or prevent delivery; reopening restores eligible future alarms. See [Android's alarm guidance](https://developer.android.com/develop/background-work/services/alarms/schedule). Actual device verification and its limits are recorded below.

## Try joining and leaving

1. Open an activity from Activities, Home or Search and tap **Join activity**.
2. Open **My activities** from Activities or Profile to see your saved choices.
3. Close and reopen CrewHop. Your choices remain saved on this device.
4. Open a joined activity and tap **Leave activity**. It disappears from My activities, and the choice remains removed after a restart.

These are local demo choices, not real bookings. Cards show participant counts and the local relationship; Data & Licenses explains the fictional catalogue. Uninstalling or clearing app data removes local choices; there is no account recovery or cross-device sync. A save error keeps the previous choice and offers another attempt.

## Try search and details

1. Tap **Search places & activities** on Home or **Search** on Discover or Activities.
2. Try `coffee`, `Borggade`, `football`, or a category name. Results update as you type. All words must match the same record; matching ignores case and accents.
3. Tap a result card or **View details**. Android Back returns to the same results and query.
4. Clear the search to browse all 90 places, the demonstration activities and your saved activities. A query with no matches offers **Clear search**.
5. Open the map from Discover, Search or a located detail card. Switch Map/List, select a marker and open its existing details. Both views use the same query/category results.
6. In **Discover**, select **Student deals**, find **Student bowling night**, then tap **View offer → Create activity**. You can also use **Create activity** directly on the promotion card. Venue, coordinates, category and offer reference are prefilled; change the suggested title, add details and save. The plan retains stable `PlaceId` and `PromotionId` references and links back to its offer and venue. Changing venue or explicitly removing the association clears an incompatible offer. Period labels distinguish ended/future examples, and dates outside the offer period show a warning.

Student deals lists all six demonstration offers independently of place category and nearby radius. Switch back to **Places** to resume those filters. **View example activity** opens an existing fictional activity; **Create activity** starts your own local plan.

## Technology

Real place data lives in [the bundled snapshot](Resources/Data/aarhus-places.json). It contains the bounded Overpass query, snapshot timestamp, individual OSM identifiers and source URLs. The 85 imported records are attributed to [OpenStreetMap contributors](https://www.openstreetmap.org/copyright) under ODbL; a compact linked attribution is visible beside OSM-derived discovery and place content. **Data & Licenses**, accessible from Profile and Place Details, contains the ODbL link, prototype limitations and the selected place's original source and retrieval date. Seven business categories cover restaurants, cafés, barbers/hairdressers, clothing/shopping, entertainment, fitness/sports and other useful places. The app performs no live business-data API calls. Fictional activities and promotions are defined separately in `Services/DemoCatalog.cs`.

- .NET 10, .NET MAUI 10.0.20 and C#
- XAML views with typed compiled bindings
- Simple MVVM; built-in dependency injection
- MAUI Shell for navigation
- Git and GitHub with feature-based development branches

There is one application project. Package references include MAUI Controls, the .NET debug logger and Mapsui.Maui 5.1.0. No MVVM framework is used.

## Run on Android

1. Install the .NET 10 SDK, Android SDK (including API 36), Java 21 and the MAUI Android workload. A MAUI-capable Visual Studio installation or VS Code with the .NET MAUI extension can manage these tools. `global.json` selects the 10.0.1xx SDK feature band.
2. From this folder, check `dotnet --version` and `dotnet workload list`. If needed, run `dotnet workload install maui-android` in a terminal with installation rights.
3. Start an Android emulator or connect an Android device with USB debugging enabled. Check `adb devices`.
4. Restore and build:

```powershell
dotnet restore CrewHop.csproj
dotnet build CrewHop.csproj -f net10.0-android
```

5. Open `CrewHop.sln` in your IDE, select the Android device and run. From a terminal with one device connected:

```powershell
dotnet build CrewHop.csproj -f net10.0-android -t:Run
```

If SDK discovery fails, pass your own paths as `-p:JavaSdkDirectory="C:\path\to\jdk-21"` and `-p:AndroidSdkDirectory="C:\path\to\Android\Sdk"`. Do not commit machine-specific paths.

For a standalone debug APK on an ARM64 phone such as the S22 Ultra:

```powershell
dotnet build CrewHop.csproj -t:Rebuild -f net10.0-android `
  -p:RuntimeIdentifier=android-arm64 `
  -p:EmbedAssembliesIntoApk=true -p:AndroidUseAssemblyStore=false
adb -s <device-serial> install --user 0 -r bin/Debug/net10.0-android/android-arm64/dk.citylink.studentprototype-Signed.apk
```

Use your own device serial from `adb devices`. Keep `AndroidUseAssemblyStore=false` for this verified standalone debug configuration; the store-enabled build crashed on the S22 Ultra. Rebuild when changing packaging options. The APK is a development build, not a production release. The app identifier remains `dk.citylink.studentprototype` so CrewHop updates the existing phone app and preserves saved activities; the visible app name is CrewHop.

Android is the only enabled target. The template's iOS, Mac Catalyst and Windows platform files remain as starting points, but those targets are disabled and untested. iOS work would require a compatible Mac setup.

Run the console-based regression checks from the repository root:

```powershell
dotnet run --project tests/CatalogChecks/CatalogChecks.csproj
dotnet run --project tests/MapTileChecks/MapTileChecks.csproj
dotnet run --project tests/MapViewportChecks/MapViewportChecks.csproj
dotnet run --project tests/LocationChecks/LocationChecks.csproj
dotnet run --project tests/PlaceDataChecks/PlaceDataChecks.csproj
dotnet run --project tests/ReminderChecks/ReminderChecks.csproj
```

The viewport checks use the same Mapsui version as the app to exercise framing after panning, overlapping coordinates, different canvas sizes and marker clearance around zoom controls. They complement physical-device checks of native layout, gestures and navigation.

## Project structure

```text
CrewHop/
  App.xaml, AppShell.xaml      Application resources and tab routes
  MauiProgram.cs              Fonts and dependency registrations
  Models/                    Place and activity records
  Services/SampleCatalog.cs   Catalogue access and local filtering
  Services/DemoCatalog.cs     Fictional activities and offers
  Services/Location/          Optional location and nearby discovery
  Services/Reminders/         Reminder planning and durable scheduling state
  Resources/Data/            Attributed, preloaded Aarhus places
  ViewModels/                Screen data and local filtering
  Views/                     Tab, search, detail and My activities screens
  Controls/                  Reused brand header, place/activity cards and sample notice
  Resources/                 Colors, styles, fonts, logo and original vector icons
  Platforms/Android/         Android entry points and manifest
  docs/                      Development, requirements and verification notes
```

## Development and limitations

- Visual tokens and component styles. [Design system](DESIGN.md)
- Logo, fonts, license and packaging. [Branding assets](docs/branding-assets.md)
- MVVM, navigation, content and app identity. [Development notes](docs/development-notes.md)
- Feature scope and project targets. [Requirements status](docs/requirements-status.md)
- Walkthrough and questions for the oral exam. [Oral exam guide](docs/ORAL_EXAM_GUIDE.md)
- Starting point and project assessment. [Initial assessment](docs/initial-assessment.md)
- Assignment 5 capture notes. [Assignment 5 captures](docs/assignment5-capture.md)
- Work completed for the brand update. [Modernization report](docs/modernization-report.md)
- Follow-up changes, verification and next priorities. [UI refinement report](docs/ui-refinement-report.md)
- Current implemented, partial, demo-only and missing capabilities. [MVP feature audit](docs/mvp-feature-audit.md)
- Embedded-map feasibility, opaque logo and animation boundary. [Map and splash assessment](docs/maps-and-splash-assessment.md)
- Build, device and review evidence by version. [Verification](docs/verification.md)

Historical verification: version 0.6.0 (code 7) passed the ARM64 debug build with zero warnings or errors and all 82 source-linked checks. The S22 Ultra on Android 16 passed filtering, offer links, search, details, external map handoff/return, participation and personal-plan persistence. CrewHop stayed light while Android used dark mode. Original data and phone settings were preserved. Full-resolution poster images: [City discovery](docs/screenshots/060-city-discovery.png), [Activity details with Join](docs/screenshots/060-activity-details.png), [Events & activities](docs/screenshots/060-events-and-activities.png).

The preloaded catalogue is read locally; joined activity IDs and created activities persist in separate files in the app's data directory. Storage errors are surfaced without overwriting unreadable saved data. The tile layer reports loading/failure and offers retry; List view remains available when street tiles cannot load. Cached tiles may remain usable offline, but this is not an offline-download feature. The UI uses the approved light theme and scalable text, but this is not an accessibility certification. Phone layouts are the initial scope; tablet-specific navigation and other platforms need separate work. Performance, security and the 10,000-user requirement have not been validated.

Shared accounts, live business submissions and attendance need separate backend and privacy decisions. The current promotion-to-activity journey runs locally; no Business Web Portal integration is connected.

Version **0.7.0 (code 8)** passed the ARM64 Android build with zero warnings/errors, 118 catalog/persistence/map-result checks and 15 tile-source checks on 13 November 2026. The S22 Ultra passed embedded street-map loading, marker/overlap selection, zoom controls and panning, search/category/Map–List consistency, details, join/leave restarts, and creation using both known places and manual coordinates. Offline cached tiles, uncached failure, List fallback and online Retry recovery also passed. The final APK received focused normal/130% text and navigation checks after a panel-only change that keeps **Open details** visible; the broad functional pass used the preceding build with the same data/map logic. Original saved files matched byte for byte, phone settings were restored, and no CrewHop crashes were observed. Physical pinch gestures were not automated.

Version **0.7.1 (code 9)** fixes filters retaining an offscreen camera, markers partly hidden by zoom controls, and Back navigation replaying the original category. The ARM64 Android build passed with zero warnings/errors, alongside 123 catalog checks, 35 Mapsui viewport checks and 15 tile-source checks. The final APK passed the S22 Ultra category sweep, pan/zoom followed by filtering, Map/List synchronization, overlapping-record details, Back navigation and restart checks on 13 November 2026. Search-to-map entry, fresh place/activity focus links and keyboard dismissal when opening Map also passed. Saved JSON files matched the pre-update copies byte for byte, and checked phone settings were unchanged. Zoom buttons and drag gestures were tested; physical pinch gestures were not automated.

Version **0.8.0 (code 10)** passed the ARM64 Android build with zero warnings/errors on 14 November 2026. An independent review ran all 655 checks: 509 catalogue/persistence/promotion checks, 44 location checks, 62 Mapsui viewport checks, 15 tile-source checks and 25 place-data checks. They cover the expanded source snapshot, distance/radius ordering, capacity/cancellation, failed-write preservation, legacy JSON defaults and promotion relationships through creation, reloading and editing.

The S22 Ultra passed search-to-venue navigation, promotion details and prefill, saving/restarting a promotion-linked plan, related offer/venue/map navigation, overlapping-location selection, persisted edits/cancellation, confirmed deletion, full/cancelled participation guards and join/leave restarts. Testing found a crowded map selection panel and a Save button partly covered by Android navigation; both were corrected. The final APK's only change from the broad functional candidate was the form safe-area setting. Its focused pass verified custom coordinates, capacity validation, keyboard handling, fully visible Create/Edit Save buttons at 110% text, cold-start venue relationships, nearby nearest/1 km filtering, approximate location and map pan/zoom controls. The final approximate-location request used one initial permission flow and showed the current marker while retaining Aarhus as the discovery city. Earlier location-phase tests also covered precise location, permission denial and disabled location services.

All temporary QA plans were deleted through the app. Original record IDs and field values were preserved; new optional fields contain their backward-compatible defaults. Joined choices matched the original file byte for byte. Display/settings and ungranted location permissions were restored, with location services enabled. The final app-process log had no fatal/unhandled exception or binding/XAML errors. Pinch gestures were not automated; GPS timeout/unavailable paths were checked automatically rather than forced on the final phone. Repeated approximate requests on the final APK were not retested; Android may offer a precision upgrade on a later request.

Version **0.8.1 (code 11)** improves promotion creation access. On the S22 Ultra at 110% text, the original 0.8.0 workflow needed two swipes in Discover to reach the bowling card's **View offer** action; the existing offer-detail **Create activity** button worked and was visible without further scrolling. Promotion cards had no creation action, and place filters could hide the deals section. The updated Discover page exposes **Student deals** at the top, lists all six offers independently of place filters, and gives each card a direct creation action. A Home shortcut now sends single-use category parameters so returning from an offer or draft preserves the deals view.

The 0.8.1 ARM64 Android build passed with zero warnings/errors. All 663 automated checks passed: 517 catalogue/persistence/promotion, 44 location, 62 viewport, 15 tile-source and 25 place-data checks. The S22 Ultra verified all six direct-card prefills, warnings for future/expired periods, Back from offer details and drafts, and fresh same/different Home category shortcuts. The complete bowling flow passed Discover → Student deals → offer → Create activity → save → My activities → related venue/offer/map. Both references survived a restart, a description edit and a second restart. Ordinary creation also saved and reopened without a promotion reference. Switching deals/places retained the category, 1 km radius and nearest sorting. The deals switch and last offer's Create action remained accessible at 130% text. Independent source and native-layout reviews approved the scoped change with no remaining actionable issues.

After deleting only the two temporary QA plans through the app, both original saved JSON files matched fresh pre-test backups byte for byte. Phone settings, location permissions and the original 110% text setting were restored. The final app-process log contained no fatal/unhandled exception markers. CrewHop 0.8.1 was left open on Student deals. These checks cover the requested workflow on the S22 Ultra, not a whole-app accessibility certification.

Version **0.9.0 (code 12)** passed the ARM64 Android build with zero warnings/errors on 14 November 2026. All **721 automated checks** passed: 547 catalogue/history/persistence/promotion, 28 reminder, 44 location, 62 viewport, 15 tile-source and 25 place-data checks. Coverage includes start-time boundaries, cancellation precedence, Created/Joined filtering, copying without overwriting, promotion validity, durable mutation callbacks, permission denial, duplicate delivery, delayed alarms, storage failures and daylight-saving transitions. An independent source review reran the catalogue and reminder suites; the initial native layout review found no clipped controls or navigation-bar overlap.

On the S22 Ultra, a real one-hour reminder arrived with the app process confirmed absent after Home and `am kill`, without force-stopping. Its nominal trigger was 16:14; it had arrived by 16:15:39, demonstrating a roughly 99-second inexact delay. Tapping it opened the correct activity. Permission denial kept the app usable, subsequent permission approval worked, editing the time replaced its alarm, and cancellation removed its pending reminder. This single closed-process test does not guarantee exact timing under battery restrictions; physical reboot, time-zone changes and DST transitions were not exercised.

The phone also passed Upcoming/Past/Cancelled separation, All/Created/Joined filtering, a visible-page transition to Past, and Create similar activity with blank date/time followed by saving under a new ID. All reminder choices produced the expected unique alarm counts; joining and leaving a demo added and removed its alarm. Map focus, promotion details and promotion-to-creation prefill remained functional. Cold restart preserved history and settings. Independent native review covered the history/settings, cancelled-detail and similar-activity screens at the phone's existing 110% text size; TalkBack and other screen sizes were not certified.

Both temporary QA plans were deleted through the app. The original created and joined JSON files then matched the fresh pre-test backups byte for byte. Existing display, location and time-zone settings were unchanged. Reminders were returned to No reminders, with no pending alarms or displayed reminder entries; the newly introduced notification permission was left ungranted with test decision flags cleared. The inspected runtime log contained no fatal, unhandled-exception or binding-error markers.

## Working together

Use feature-based branches such as `feature/user-location`, `feature/activity-management`, `fix/map-markers` or `refactor/activity-services`. New branches must not use tool-specific prefixes. Keep commits short, accurate and logically grouped; preserve actual authorship and existing history. Never force-push or rewrite shared history. After a normal fast-forward or merge, verify that remote `main` contains every tested commit; merged development branches may then be deleted.

Build Android before pushing. Build outputs, local diagnostic captures, signing files and `.env` files are ignored; selected public-safe poster captures live in `docs/screenshots`. Never place credentials in code or commits. Keep `main` unchanged until the branch is ready to merge.

Source inputs: the owner's Phase 0 brief, **ETE - Group Assignment 1.pdf** (concept) and **Technical requirements .pdf** (requirements). The original PDFs stay outside this repository. The concept document's market statements and assumptions are not treated as validated product claims.

## Mobile UX refinement verification

Version **0.10.0 (code 13)** passed **741 automated checks**: 560 catalogue/activity/profile checks, 51 location checks, 62 Mapsui viewport checks, 28 reminder checks, 15 tile-source checks and 25 place-data checks. Final ARM64 Debug and x64 Release builds completed with zero warnings and errors. An independent review found no remaining actionable defects in the final source and inspected device captures.

Both Samsung S22 Ultra and Pixel_7 received data-preserving updates. Both passed city selection, manual point confirmation/persistence, place-based creation, saved-plan reopening, editing, Profile summaries, map navigation, and normal/130% text checks. The S22 additionally passed promotion-based creation and related offer/venue links, cancellation, join/leave across restart, and switching to an approximate current-location reference. The original S22 created-activity, joined-choice and reminder files matched the fresh pre-test backups byte for byte after removing only temporary QA records. Pixel's temporary plan was also deleted through CrewHop. Original display settings were restored.

Both launchers show the original pin artwork without the wordmark; the full-logo splash source is unchanged. Final follow-up checks cover the display-only removal of repeated example disclaimers; the broader functional pass used the same services and persistence logic.

Pixel_7's Debug update was rejected for insufficient storage. The smaller trimmed Release APK installed without deleting unrelated applications or data. It was built with `-c Release -p:RuntimeIdentifier=android-x64 -p:RunAOTCompilation=false -p:AndroidPackageFormats=apk`; use an update install (`adb install -r`) rather than uninstalling CrewHop.

Only Aarhus has a bundled place catalogue. Other city selections provide map browsing and honest empty catalogue states. Live offers, accounts and shared attendance remain outside scope. Zoom buttons and dragging were tested; physical pinch gestures and a new timed notification delivery were not repeated in this UI release. The reminder suite and unchanged persisted schedule were checked. Profile summaries/navigation were tested; an optional Pixel profile-name persistence test was not run because automatic approval review blocked that saved-data mutation.

Version **0.10.1 (code 14)** passed **939 automated checks**: 560 catalogue/activity/profile, 133 location, 178 viewport, 28 reminder, 15 tile-source and 25 place-data checks. Final ARM64 Debug and x64 Release builds completed with zero warnings/errors. The independent source and screenshot review found no remaining actionable issues.

Both S22 Ultra and Pixel_7 received in-place updates. The S22's actual approximate location changed Copenhagen to Sønderborg and centred the GPS marker; restart restored Sønderborg City Centre. Controlled Pixel fixes selected Aarhus, Copenhagen, Odense and Sønderborg; its original Mountain View position showed Current Location and an empty catalogue. Pixel denial preserved Copenhagen, and unsupported-GPS restart restored Aarhus without a stale GPS fix. Manual Randers/Horsens map browsing, the complete ten-city selector, city-centred marker fitting and Map/List synchronization passed. Pixel's panned map canvas was identical after switching views. Original city selections, display settings, location permission choices and emulator GPS position were restored. The S22's created, joined and reminder files matched fresh backups byte for byte; Pixel Release app-private files cannot be read with `run-as`, so its preservation evidence is the in-place update and unchanged UI records. No saved activities were edited or deleted. Current-process logs contained no fatal, unhandled, XAML or binding errors. Disabled/timeout/unavailable location failures were covered by automated provider tests rather than forced on the phone.

Version **0.11.0 (code 15)** passed **962 automated checks** on 18 November 2026: 572 catalogue/activity/profile, 144 location, 178 viewport, 28 reminder, 15 tile-source and 25 place-data checks. ARM64 Debug and x64 Release builds completed with zero warnings/errors. Independent source and device-image reviews found no remaining actionable issues.

Both S22 Ultra and Pixel_7 received in-place updates and passed the combined selector order, manual city selection, GPS, manual map selection and restart persistence, map navigation, activity navigation and all 15 Profile examples at normal and 130% text size. Removing the reference row moved the category section up by 152 physical pixels on each device at its original font setting. The S22's actual approximate fix selected Sønderborg; Pixel's unchanged Mountain View fix showed Current Location with an empty catalogue. Disabled location on Pixel produced an error while preserving Copenhagen. Pending GPS cancellation, timeout and denied/unavailable results were covered by automated checks. Profile examples remained separate from actual activity counts and My activities.

Original display and location-service settings, effective location permissions and Aarhus selections were restored. No saved activity was created, edited, joined or deleted during this release's device checks. The S22's created, joined and reminder JSON files matched fresh backups byte for byte, and its saved preferences were unchanged. Pixel's Release storage is not readable with `run-as`; its unchanged empty saved-activity state was verified through the UI. Current-process logs contained no fatal, unhandled, XAML or binding errors. The examples are intentionally read-only, and only Aarhus has a bundled place catalogue. Timed notification delivery and physical pinch gestures were not repeated for this UI change.

Version **0.12.0 (code 16)** passed **982 automated checks** on 18 November 2026: 592 catalogue/activity/profile, 144 location, 178 viewport, 28 reminder, 15 tile-source and 25 place-data checks. ARM64 Debug and x64 Release builds completed with zero warnings/errors. The independent source and native-image review found no actionable issues in the changed activity flows.

Both S22 Ultra and Pixel_7 passed the three Profile destinations, native Back navigation, separate saved/example sections and all five examples per group. All three overview buttons fit at normal and 130% text size; each group's complete example list was checked at 130%. On the S22, the original historical plan remained in both Created and Past while the overview correctly counted three unique saved activities. Both devices passed general activity filtering, search, Map/List/details, join followed by restart and leave, and ordinary creation followed by restart and reopening from Created. Only the clearly named temporary QA plans and test joins were removed afterward. Reminder settings remained accessible without changing their choices.

The original S22 created, joined and reminder JSON files matched fresh backups byte for byte, and saved preferences were unchanged. Pixel's original empty saved state was confirmed through the UI; its Release app-private files cannot be read with `run-as`. Original display/location settings and effective permissions were restored on both devices. Inspected app-process logs contained no fatal, unhandled, XAML or binding errors. Timed reminder delivery and physical pinch gestures were not repeated. In 0.12.0 the profile examples were read-only and the 16 general demonstrations kept their fixed dates.

Version **0.13.0 (code 17)** passed **1,014 automated checks** on 18 November 2026: 616 catalogue/activity/profile, 144 location, 178 viewport, 36 reminder, 15 tile-source and 25 place-data checks. ARM64 Debug and x64 Release builds completed with zero warnings/errors. The independent source and native-image review found no blocking issues in the changed activity flows.

Both S22 Ultra and Pixel_7 received in-place updates. Pixel's empty local profile became 5 Created, 5 Joined and 5 Past. The S22 retained its three existing personal records, producing 6/6/6 and 18 total. All grouped records, nearest upcoming previews, My activities counts, general search, temporary join/restart/leave, temporary creation/restart/reopening/deletion, seeded plan Map-to-Details navigation and Events Map/List totals passed. Buttons are equal-width and horizontal at the original text settings, and stack without overlap at 160%; the enlarged Created lists were checked as well. Only temporary QA plans and test joins were removed. Existing data and all 15 initial records remain available.

S22 original activity fields and joined IDs were preserved. After test cleanup, its created/joined snapshots and seed metadata matched the immediate post-setup copies, its reminder journal matched the pre-update copy, and only its two original native alarms remained scheduled. All fifteen seeded IDs stayed suppressed. Pixel retained No reminders and had no CrewHop alarms. Its trimmed Release storage cannot be read with run-as, so persistence and cleanup were verified through the UI. Original display/location settings, effective permissions and S22 preferences were preserved. Inspected current-process logs had no fatal, unhandled, XAML or binding errors. Time-boundary classification and interrupted writes were covered by automated checks; wall-clock notification delivery and physical pinch gestures were not repeated. Fixed setup dates naturally become historical and are not replenished. The existing long interests placeholder can clip, outside the activity controls.
