# CrewHop

An Android prototype for **Experts in Teams – Exploring Entrepreneurship** at SDU. Our team consists of three Software Engineering students and two Engineering Innovation & Business students.

Moving to a new city means finding everyday places, discovering things to do and meeting people. The concept connects those tasks for students, international students and other newcomers:

- Where can I go?
- What can I do?
- Who can I do it with?

**CrewHop** is the current app name, chosen by the project owner on 23 October 2026. C# and .NET MAUI are the initial technical direction, pending agreement with the full group.

Repository: [ZekiAMK/crewhop](https://github.com/ZekiAMK/crewhop) (private). Local project: `C:\Users\zekik\Documents\MyUniProjects\CrewHop`.

## Current scope

Version **0.5.0** applies CrewHop’s approved logo, Plus Jakarta Sans and light and dark colors to the Android prototype. Discover puts city context, category filtering and search alongside sample places. Activities puts creation, saved plans and search ahead of the sample meetups. Both screens put roadmap copy below the catalog.

Sønderborg is the fixed demonstration city. Built-in venues, activities, times and participant counts are fictional. Your own activities contain the details you enter and stay on this device.

| Area | Available now | Still planned |
| --- | --- | --- |
| Navigation | Four native bottom tabs; Home shortcuts; search and detail pages with Back navigation | Account and social flows |
| Home | Branded welcome, categories, search and tappable sample cards | Actual popularity and student deals |
| Search | Local search across names, categories, descriptions, areas and activity schedules/locations; clear and empty states | Live listings and larger data sources |
| Discover | Local category filtering of three sample places; place details; external city map | Embedded map, real listings, distance/popularity/deal filters |
| Activities | Create a personal activity; four samples with details and local join/leave; persistent My activities | Publishing/inviting others, public events, shared attendance and attendee profiles |
| Profile | My activities entry and account/friends/settings preview | Authentication, profile management, privacy controls |

No backend, database, account, messaging, notifications, geolocation, paid API or business integration is configured. Joined sample IDs and your created activity details are saved in separate app-private JSON files on this device; no identity or account sync is connected. **Open city map** asks your installed maps app to show Sønderborg, Denmark. It does not place fictional venues or your entered locations on a map or request the phone's location. Map loading depends on the external app and its connection.

## Create your own activity

1. In Activities or My activities, tap **Create activity**.
2. Enter a name and meeting location, and choose a future date and time using the native pickers.
3. Tap **Save activity**, then **View My activities**. Your plan also appears in local search.
4. Close and reopen CrewHop: the name, date, time and location remain saved.

Dates and times are stored as entered, with no time-zone conversion. Saving does not publish the activity, invite anyone, book a venue or add a map pin. Editing/deleting created activities is not included in this version. Uninstalling or clearing app data removes local plans; no account recovery is connected. Validation and storage errors preserve the form entries for correction or retry.

## Try joining and leaving

1. Open an activity from Activities, Home or Search and tap **Join activity**.
2. Open **My activities** from Activities or Profile to see your saved choices.
3. Close and reopen CrewHop. Your choices remain saved on this device.
4. Open a joined activity and tap **Leave activity**. It disappears from My activities, and the choice remains removed after a restart.

These are local demo choices, not real bookings. Participant counts add your local choice to fictional sample attendance. Uninstalling or clearing app data removes local choices; there is no account recovery or cross-device sync. A save error keeps the previous choice and offers another attempt.

## Try search and details

1. Tap **Search places & activities** on Home or **Search** on Discover or Activities.
2. Try `coffee`, `lunch`, `football`, or a category name. Results update as you type. All words must match the same record; matching ignores case and accents.
3. Tap a result card or **View details**. Android Back returns to the same results and query.
4. Clear the search to browse all seven samples and your saved activities. A query with no matches offers **Clear search**.
5. On a sample detail page or near the top of Discover, **Open city map** opens the demonstration city in a separate maps app. Real venue pins and an embedded map are deferred.

## Technology

- .NET 10, .NET MAUI 10.0.20 and C#
- XAML views with typed compiled bindings
- Simple MVVM; built-in dependency injection
- MAUI Shell for navigation
- Git and GitHub, working directly on `main`

There is one application project. The only package references are MAUI Controls and the .NET debug logger. No MVVM framework or UI package is needed for this scope.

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

## Project structure

```text
CrewHop/
  App.xaml, AppShell.xaml      Application resources and tab routes
  MauiProgram.cs              Fonts and dependency registrations
  Models/                    Place and activity records
  Services/SampleCatalog.cs   All fictional sample content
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
- Build, device and review evidence by version. [Verification](docs/verification.md)

Version 0.5.0 (code 6) passed the ARM64 debug build with zero warnings or errors and all 75 source-linked checks. The S22 Ultra on Android 16 passed browsing, local search, details, map chooser handoff, participation and personal plan flows. The independent reviewer returned SHIP for the updated S22 screens and tested flows. [City discovery](docs/screenshots/city-discovery.png), [Events & activities](docs/screenshots/events-and-activities.png), [Activity details](docs/screenshots/activity-details.png)

The sample catalog is intentionally small and in memory; joined activity IDs and created activities persist in separate files in the app's data directory. Storage errors are surfaced without overwriting unreadable saved data. There is no network failure handling because no backend is connected. The UI supports light/dark resources and scalable text, but this is not an accessibility certification. Phone layouts are the initial scope; tablet-specific navigation and other platforms need separate work. Performance, security and the 10,000-user requirement have not been validated.

The next phase should agree a small end-to-end user journey and its acceptance criteria before choosing data storage, authentication or providers. Moderation, privacy and real listing provenance need design decisions before adding user or business content.

## Working together

Use small commits on `main` for now. Build Android before pushing. Build outputs, local verification captures, signing files and `.env` files are ignored. Never place credentials in code or commits. We can introduce feature branches when collaboration requires them.

Source inputs: the owner's Phase 0 brief, **ETE - Group Assignment 1.pdf** (concept) and **Technical requirements .pdf** (requirements). The original PDFs stay outside this repository. The concept document's market statements and assumptions are not treated as validated product claims.
