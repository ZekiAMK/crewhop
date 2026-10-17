# Phase 0 verification

Date: 17 October 2026. This records observed checks, not a guarantee of production readiness.

## Environment

- Windows development host; .NET SDK 10.0.100.
- MAUI Android workload / Controls 10.0.20; Android SDK platform 36; Java 21.0.10.
- Isolated Pixel 7 emulator: Android 14 / API 34, x86_64, 1080×2400, 420 dpi. Stored under ignored `.local/avds` for this verification.

## Build and logic checks

- `dotnet restore CityLink.csproj` succeeded.
- Android debug compilation succeeded with typed XAML bindings.
- Standalone x64 debug APK packaging succeeded with 0 MSBuild warnings and 0 errors. Generated Java code emits a deprecation note for `finalize()` during a full compilation; there is no corresponding application-source warning.
- A temporary console harness compiled the actual `SampleCatalog`, models and `DiscoverViewModel` without MAUI. Nine checks passed: initial list, each of three categories, dependent property notifications, invalid selection, null Picker selection, restoring All and avoiding redundant notifications.
- `git diff --check` passed. Generated output, local logs, `.env` and signing keys are ignored. A pattern scan found no matching credential/private-key strings in deliverable files. This is a basic accidental-secret check, not a security audit.

The final APK was built with:

```powershell
dotnet build CityLink.csproj --no-restore `
  -p:RuntimeIdentifier=android-x64 `
  -p:EmbedAssembliesIntoApk=true `
  -p:JavaSdkDirectory="C:\Program Files\Java\jdk-21.0.10"
```

The Java path is specific to the verification machine. Use your own installed Java 21 path.

## Runtime checks

- The final signed debug APK installed and launched successfully on the isolated emulator.
- All four tabs opened their corresponding pages. Home's Restaurants shortcut selected Discover, showed Restaurants and displayed the single matching sample kitchen.
- The native Picker changed All to Barbershops and displayed the matching sample barber. Home's Explore action reset a prior selection to All, showing three samples.
- Sample activity names, example schedules and attendance labels rendered. Profile stated that no account was connected. Scrollable content remained accessible at larger text settings.
- Captured all four screens in light mode/default text, and Home, Profile and scrolled Activities in dark mode/130% system text. Fixed derived-page style inheritance and status-bar contrast, rebuilt and refreshed those captures. A separate visual review confirmed both findings resolved within this phone scope.
- No application crash or matching binding-failure messages were observed in the inspected app-process log. This is not exhaustive runtime coverage.

Local capture evidence is under ignored `.impeccable/review/`; build and runtime logs are under ignored `.local/`. Screenshots and emulator images are not committed.

The test emulator was stopped after verification. To reuse its local device from this project folder, set `$env:ANDROID_AVD_HOME = Join-Path (Get-Location) '.local\avds'` in a PowerShell session, then run the Android SDK's `emulator.exe -avd CityLinkPhase0`. This local test device is not included in a Git clone; other team members can use their own emulator.

## Environment issues encountered

The existing Pixel 7 emulator rejected installation with `Requested internal only, but not enough space`. Its data was preserved. An isolated emulator was created using an already installed API 34 image. Standalone debug packaging was initially interrupted while appearing idle; diagnostic output later showed that assembly wrapping was progressing. A subsequent full package build succeeded. Neither issue justified changing application behavior.

## Not verified

At the end of Phase 0's emulator pass, physical devices, other Android versions, tablets, iOS, Mac Catalyst, Windows, production signing, store distribution, screen-reader usability and formal accessibility compliance had not been tested. Subsequent S22 Ultra checks are recorded below. The source PDF's timing, network reliability, privacy, security and scale requirements have not been established by this prototype.

## Search and details update — 0.2.0

Date: 17 October 2026. User-authorized scope: working local search, place/activity details, unchanged branding, a small map first step and installation on the connected S22 Ultra.

- `dotnet run --project tests/CatalogChecks/CatalogChecks.csproj`: 31 checks passed against the actual source. Covers empty/whitespace search, case and accent handling, descriptions/categories/locations/schedules, multiple terms, Turkish culture, empty/clear state, notifications, stable record lookup, invalid IDs and existing category filtering.
- Standalone ARM64 debug build succeeded with 0 warnings and 0 errors. Packaged with `EmbedAssembliesIntoApk=true` and `AndroidUseAssemblyStore=false`; no new package dependency or API key.
- Installed on a Samsung S22 Ultra (SM-S908E), Android 16, main Android user 0. The app remained alive and foreground after cold launch. The device's normal display configuration was dark mode and font scale 1.1.
- A hardware Enter test initially opened the first result because the search handler moved keyboard focus. Replaced `Unfocus()` with MAUI's keyboard-hide API, which keeps focus in the field. Repeating the same Enter test on both the S22 Ultra and Pixel 7 emulator kept the search page open with the matching results.
- On the final S22 Ultra build, `lunch` found Sample kitchen through its description; tapping its card opened the matching details. `coffee` found the activity; its View details button opened the matching schedule, description and sample attendance. Android Back returned to each original query and result. The activity's lower location/map section was reachable by scrolling.
- A no-match query showed the empty state; Clear search restored all three places and four activities. Home's Restaurants shortcut still selected the correct category. Opening a place from Discover and returning preserved the category. Search also opened from Activities and Back returned to that tab.
- Pixel 7 emulator checks covered light mode/default text and dark mode/130% text. Search, detail content, wrapped attendance text and lower map actions remained readable and scrollable. Device UI-tree assertions and native screenshots are retained locally in `.impeccable/review/`, not committed.
- The city map launch sent a `geo` intent containing Sønderborg, Denmark. Google Maps subsequently displayed Sønderborg. No location permission or fictional venue coordinates were added. The unavailable-map-app failure path has not been simulated on the user's phone.
- The final app-process log contained no matches for fatal/unhandled exceptions or binding failures. Version 0.2.0 (version code 2) was verified installed, and CityLink was left open on Home. The phone's display settings were unchanged; the isolated emulator was restored and stopped afterward.
- An independent visual/source review inspected ten required search/detail captures and found no material UI defect. Its sole required fix was stale capability/evidence documentation; the subsequent verdict scored that documentation fix resolved. Branding tokens were preserved. This review is not a production or accessibility certification.

The earlier store-enabled debug package crashed on this phone during resource fallback. The documented standalone configuration uses separate embedded assemblies instead. This is a development packaging workaround, not a production-release test.

## Local participation update — 0.3.0

Date: 17 October 2026. User-authorized scope: join/leave, My activities with persistence after closing the app, unchanged branding and an S22 Ultra update.

- The source-linked console suite passed 31 catalog checks and 19 participation checks. Participation coverage includes first launch, repeat joins, shared counts, concurrent saves, fresh-service file reads, leaving only the selected activity, empty/list states, unknown IDs, malformed/unsupported files, blocked replacement, read/write retries and duplicate taps while saving. An initial invalid-data exception handling gap was found and corrected before the successful run.
- ARM64 and x64 standalone debug packages built with zero warnings/errors, using the existing separate embedded assembly configuration. No dependency, branding token, icon or font changed.
- Version 0.3.0 (code 3) was installed over the existing app on the S22 Ultra without clearing data. In its normal dark/110% text configuration, Activities opened My activities, the empty state returned to Activities, search found coffee, and Join activity changed to Leave activity. Search reflected the joined status and increased demo count. My activities displayed the joined sample.
- Force-stopping and reopening CityLink retained the joined sample, reachable from Profile. Leaving it updated the detail action and emptied My activities after Back. Another force-stop/relaunch retained the empty list. The test choice was removed, and the app was left on My activities. The phone's display settings were unchanged. The final app-process log inspection found no fatal/unhandled exception or binding-error matches.
- Pixel 7 / Android 14 emulator checks repeated the join flow in light/default text and the persisted-list/leave/restart flow in dark/130% text. Wrapped attendance and the empty-state action remained readable. Native screenshots and UI assertions are retained under ignored `.impeccable/review/*participation*.png` and `.local/participation-*.log`.
- Storage failure states were verified through source-linked service/view-model checks, not injected into the physical phone. Tablet layouts, screen-reader behavior, account recovery, cross-device sync, real membership and production reliability are outside this verification.
- The independent native finish review returned **ship** with no material fixes after inspecting twelve required participation captures and the implementation evidence. It confirmed preservation of the existing visual system at the tested sizes; it did not certify untested accessibility or storage-error rendering. The isolated emulator was restored to light/default text and stopped afterward.

## Manual repeat checklist

1. Launch into Home. Confirm the temporary name and demonstration city.
2. Open each tab. Return to Home and try its category shortcuts.
3. In Discover choose each category, then All. Confirm one matching place per category and three for All.
4. Scroll through Home and Activities. Confirm sample notices and no real offers. Open an activity, join it, and find it under My activities from Activities or Profile.
5. Open Profile. Confirm it states that no account is connected.
6. Repeat with dark mode and larger system text. Check readability, scrolling and bottom-tab visibility.
7. Check Android logs for application exceptions and binding failures.
8. Force-stop and reopen the app; confirm joined choices remain. Leave an activity, return to My activities and restart again; confirm it stays removed without affecting other choices.
