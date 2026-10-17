# CityLink

A Phase 0 Android prototype for **Experts in Teams – Exploring Entrepreneurship** at SDU. Our team consists of three Software Engineering students and two Engineering Innovation & Business students.

Moving to a new city means finding everyday places, discovering things to do and meeting people. The concept connects those tasks for students, international students and other newcomers:

- Where can I go?
- What can I do?
- Who can I do it with?

**CityLink is a temporary working name.** C# and .NET MAUI are the initial technical direction, pending agreement with the full group.

## Current scope

This is a local demonstration, not a live service. Sønderborg is a fixed demonstration city, not a detected location. All venues, activities, times and participant counts are fictional. There are no verified offers or popularity rankings.

| Area | Available now | Still planned |
| --- | --- | --- |
| Navigation | Four native bottom tabs; Home shortcuts | Detail pages and deeper flows |
| Home | Welcome, categories, sample place/activity cards | Search, actual popularity and student deals |
| Discover | Local category filtering of three sample places | Maps, real listings, distance/popularity/deal filters |
| Activities | Four sample social activity cards | Public events, creating/joining/leaving, attendee profiles |
| Profile | Clearly labeled account/friends/settings preview | Authentication, profile management, privacy controls |

No backend, database, account, messaging, notifications, geolocation, paid API or business integration is configured. No personal data is collected by application code.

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
dotnet restore CityLink.csproj
dotnet build CityLink.csproj -f net10.0-android
```

5. Open `CityLink.sln` in your IDE, select the Android device and run. From a terminal with one device connected:

```powershell
dotnet build CityLink.csproj -f net10.0-android -t:Run
```

If SDK discovery fails, pass your own paths as `-p:JavaSdkDirectory="C:\path\to\jdk-21"` and `-p:AndroidSdkDirectory="C:\path\to\Android\Sdk"`. Do not commit machine-specific paths.

For a standalone debug APK that can be installed with `adb install -r`, build with `-p:EmbedAssembliesIntoApk=true`. The signed debug APK is under `bin/Debug/net10.0-android/`; it is not a production release. The app identifier is `dk.citylink.studentprototype`.

Android is the only enabled target. The template's iOS, Mac Catalyst and Windows platform files remain as starting points, but those targets are disabled and untested. iOS work would require a compatible Mac setup.

## Project structure

```text
CityLink/
  App.xaml, AppShell.xaml      Application resources and tab routes
  MauiProgram.cs              Fonts and dependency registrations
  Models/                    Place and activity records
  Services/SampleCatalog.cs   All fictional sample content
  ViewModels/                Screen data and local filtering
  Views/                     Four XAML screens with small code-behind files
  Controls/                  Reused place/activity cards and sample notice
  Resources/                 Colors, styles, fonts and original vector icons
  Platforms/Android/         Android entry points and manifest
  docs/                      Development, requirements and verification notes
```

## Development and limitations

See [development notes](docs/development-notes.md) for MVVM, navigation, adding content and renaming. See [requirements status](docs/requirements-status.md) for all requirements from the supplied Technical Requirements document, including targets that have not been measured. See [verification](docs/verification.md) for the actual build and runtime checks.

The sample lists are intentionally small and in memory. They reset with the process; there is no persistence or network failure handling. The UI supports light/dark resources and scalable text, but this is not an accessibility certification. Phone layouts are the initial scope; tablet-specific navigation and other platforms need separate work. Performance, security and the 10,000-user requirement have not been validated.

The next phase should agree a small end-to-end user journey and its acceptance criteria before choosing data storage, authentication or providers. Moderation, privacy and real listing provenance need design decisions before adding user or business content.

## Working together

Use small commits on `main` for now. Build Android before pushing. Build outputs, local verification captures, signing files and `.env` files are ignored. Never place credentials in code or commits. We can introduce feature branches when collaboration requires them.

Source inputs: the owner's Phase 0 brief, **ETE - Group Assignment 1.pdf** (concept) and **Technical requirements .pdf** (requirements). The original PDFs stay outside this repository. The concept document's market statements and assumptions are not treated as validated product claims.
