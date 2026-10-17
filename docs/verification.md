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

Physical devices, other Android versions, tablets, iOS, Mac Catalyst, Windows, production signing, store distribution, screen-reader usability and formal accessibility compliance have not been tested. The source PDF's timing, network reliability, privacy, security and scale requirements have not been established by this prototype.

## Manual repeat checklist

1. Launch into Home. Confirm the temporary name and demonstration city.
2. Open each tab. Return to Home and try its category shortcuts.
3. In Discover choose each category, then All. Confirm one matching place per category and three for All.
4. Scroll through Home and Activities. Confirm sample notices and no real offers/join controls.
5. Open Profile. Confirm it states that no account is connected.
6. Repeat with dark mode and larger system text. Check readability, scrolling and bottom-tab visibility.
7. Check Android logs for application exceptions and binding failures.
