# Phase 0 verification

Date: 17 October 2026. This records observed checks, not a guarantee of production readiness.

## Environment

- Windows development host; .NET SDK 10.0.100.
- MAUI Android workload / Controls 10.0.20; Android SDK platform 36; Java 21.0.10.
- Isolated Pixel 7 emulator: Android 14 / API 34, x86_64, 1080×2400, 420 dpi. Stored under ignored `.local/avds` for this verification.

## Build and logic checks

- `dotnet restore CrewHop.csproj` succeeded.
- Android debug compilation succeeded with typed XAML bindings.
- Standalone x64 debug APK packaging succeeded with 0 MSBuild warnings and 0 errors. Generated Java code emits a deprecation note for `finalize()` during a full compilation; there is no corresponding application-source warning.
- A temporary console harness compiled the actual `SampleCatalog`, models and `DiscoverViewModel` without MAUI. Nine checks passed: initial list, each of three categories, dependent property notifications, invalid selection, null Picker selection, restoring All and avoiding redundant notifications.
- `git diff --check` passed. Generated output, local logs, `.env` and signing keys are ignored. A pattern scan found no matching credential/private-key strings in deliverable files. This is a basic accidental-secret check, not a security audit.

The final APK was built with:

```powershell
dotnet build CrewHop.csproj --no-restore `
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
- The final app-process log contained no matches for fatal/unhandled exceptions or binding failures. Version 0.2.0 (version code 2) was verified installed, and CrewHop was left open on Home. The phone's display settings were unchanged; the isolated emulator was restored and stopped afterward.
- An independent visual/source review inspected ten required search/detail captures and found no material UI defect. Its sole required fix was stale capability/evidence documentation; the subsequent verdict scored that documentation fix resolved. Branding tokens were preserved. This review is not a production or accessibility certification.

The earlier store-enabled debug package crashed on this phone during resource fallback. The documented standalone configuration uses separate embedded assemblies instead. This is a development packaging workaround, not a production-release test.

## Local participation update — 0.3.0

Date: 17 October 2026. User-authorized scope: join/leave, My activities with persistence after closing the app, unchanged branding and an S22 Ultra update.

- The source-linked console suite passed 31 catalog checks and 19 participation checks. Participation coverage includes first launch, repeat joins, shared counts, concurrent saves, fresh-service file reads, leaving only the selected activity, empty/list states, unknown IDs, malformed/unsupported files, blocked replacement, read/write retries and duplicate taps while saving. An initial invalid-data exception handling gap was found and corrected before the successful run.
- ARM64 and x64 standalone debug packages built with zero warnings/errors, using the existing separate embedded assembly configuration. No dependency, branding token, icon or font changed.
- Version 0.3.0 (code 3) was installed over the existing app on the S22 Ultra without clearing data. In its normal dark/110% text configuration, Activities opened My activities, the empty state returned to Activities, search found coffee, and Join activity changed to Leave activity. Search reflected the joined status and increased demo count. My activities displayed the joined sample.
- Force-stopping and reopening CrewHop retained the joined sample, reachable from Profile. Leaving it updated the detail action and emptied My activities after Back. Another force-stop/relaunch retained the empty list. The test choice was removed, and the app was left on My activities. The phone's display settings were unchanged. The final app-process log inspection found no fatal/unhandled exception or binding-error matches.
- Pixel 7 / Android 14 emulator checks repeated the join flow in light/default text and the persisted-list/leave/restart flow in dark/130% text. Wrapped attendance and the empty-state action remained readable. Native screenshots and UI assertions are retained under ignored `.impeccable/review/*participation*.png` and `.local/participation-*.log`.
- Storage failure states were verified through source-linked service/view-model checks, not injected into the physical phone. Tablet layouts, screen-reader behavior, account recovery, cross-device sync, real membership and production reliability are outside this verification.
- The independent native finish review returned **ship** with no material fixes after inspecting twelve required participation captures and the implementation evidence. It confirmed preservation of the existing visual system at the tested sizes; it did not certify untested accessibility or storage-error rendering. The isolated emulator was restored to light/default text and stopped afterward.

## Personal activity creation update — 0.4.0

Date: 17 October 2026. User-authorized scope: create activities with a name, date, time and location; retain them after closing the app; preserve branding; update the S22 Ultra.

- The source-linked suite passed 75 checks: 31 catalog, 19 participation and 25 creation checks. New cases cover blank/long fields, missing/past date/time, Unicode and whitespace, stable draft IDs, concurrent saves, all-field file round trips, fresh-service reloads, search/detail/My activities integration, preservation of joined samples, malformed/unsupported storage, blocked replacement, retained form entries and retry.
- Creation stores a separate versioned file, so the previous joined-activity file needs no migration. Personal plans remain distinct from fictional samples and omit demo attendance actions and the Sønderborg map link.
- On the S22 Ultra, required-name validation appeared, the native date and time pickers changed their values, and the four-field plan saved into My activities alongside an existing joined sample. Force-stop/relaunch retained all four fields, Profile opened the saved list, details showed the entered location/date/time, and search found the created plan. Only the exact temporary test record was removed afterward; existing choices were preserved.
- The first screenshot pass identified low-contrast native picker actions in dark mode and a confirmation action too low in the viewport. Success now replaces the form with a compact summary and My activities action. The finish review required the existing pale mint for both native night `colorPrimary` and `colorAccent`, and removal of redundant ownership metadata from personal-plan cards. Brand assets, fonts and palette values are unchanged.
- The native primary override also lightened the status surface on Android 16. `MauiAppBarLayout` now uses the existing theme-aware page color independently of picker actions. Final S22 success/list captures confirm dark status background with light icons, and another UI save confirmed the compact summary and personal card. Version 0.4.0 (code 4) is installed, the temporary record was removed, and Activities was left open. The existing `friendly-kickabout` joined choice remains intact. No fatal/unhandled exception or binding-error matches appeared in the inspected app-process log.
- The final ARM64 package built with zero warnings/errors. The preceding picker/card correction also built for x64 with zero warnings/errors. Pixel 7 light/default text passed the creation/save/restart/search flow before the last native-color/card corrections; dark/130% text passed form, validation and picker checks before the final app-bar correction. These emulator checks do not establish the final app-bar appearance on other Android versions. The isolated emulator was restored and stopped afterward.
- Independent finish review scored the picker contrast, card repetition and resulting status-bar regression resolved. Its final ship verdict covers those fixes and the supplied S22 captures, rather than certifying the entire application or emulator matrix.
- Storage failure logic was tested in the console suite rather than by corrupting phone data. Editing/deleting, publishing, invitations, geocoding, time-zone conversion, tablets and formal accessibility remain outside this version.

## CrewHop rename — 0.4.1

Date: 23 October 2026. User-authorized scope: rename the app, project folder, GitHub repository and descriptions before further feature work.

- Project folder is now `C:\Users\zekik\Documents\MyUniProjects\CrewHop`; solution, project file, C# namespaces, XAML references and visible product copy use CrewHop. GitHub is `ZekiAMK/crewhop`, remains private and uses `main`; its description and local `origin` were updated.
- The existing 75 source-linked checks passed. A standalone ARM64 rebuild of `CrewHop.csproj` succeeded with zero warnings/errors. No colors, fonts, icon, layouts or feature behavior changed.
- Version 0.4.1 (code 5) installed over the existing app on the S22 Ultra. Its application label and Home/Profile metadata show CrewHop. My activities opened successfully, and the app was left on Home after relaunch.
- SHA-256 hashes of both private activity files matched before installation, after installation and after relaunch. The installed identity remains `dk.citylink.studentprototype` specifically to retain these files and update the existing app. No uninstall or data clearing was used.
- No fatal/unhandled exception or binding-error matches appeared in the inspected app-process log. Local evidence: `.local/crewhop-rename-{build,tests,phone,runtime}.log` and `.impeccable/review/crewhop-{home,profile,my-activities}.png`.
- Earlier verification entries refer to the same application under its previous name. The historical local emulator name remains `CityLinkPhase0`; its stored path was updated for the renamed project folder. Editing and deleting personal activities remain deferred.

## Approved branding and documentation — 0.5.0

Date: 10 November 2026. Scope: modernize the existing Android app with the supplied identity, clarify Discover and Activities, document real code paths, and verify the update on the connected phone.

- **Environment and deployment:** this was the local Windows development computer, not a cloud host. The repository targets `net10.0-android` with C#/XAML and MAUI 10.0.20. The .NET 10.0.100 SDK, Android SDK and Java 21 supported ARM64 deployment. The connected Samsung S22 Ultra (SM-S908E, Android 16) initially needed USB debugging authorization; the owner authorized it before deployment. Version 0.5.0 (code 6) installed over 0.4.1 using the existing `dk.citylink.studentprototype` identity. No uninstall or data clearing occurred.
- **Build and logic:** the standalone ARM64 debug build succeeded with zero warnings and zero errors. The source-linked suite passed all 75 checks: 31 catalog, 19 participation and 25 creation. The final signed APK contains all four static Jakarta fonts and the complete OFL at `assets/licenses/PlusJakartaSans-OFL.txt`; the license matches the source file.
- **Navigation and discovery:** all four tabs opened. Restaurant filtering survived a place-detail visit and Back, as well as a search visit and Back. The `lunch` query found Sample kitchen, retained its query after details, and the no-match/Clear search states worked. Lists scrolled to their last records.
- **Participation:** Coffee & conversation was joined through its real detail action, appeared in My activities after force-stop/relaunch, then was left through details and remained absent after another restart. The original joined choices were preserved.
- **Creation:** a temporary name, future date, time and location were entered through the real form and native pickers. Saving displayed the confirmation and My activities record. Force-stop/relaunch retained all four fields; search found the plan and opened its matching details. Only the exact temporary record was removed. Both original private activity files were byte-identical after cleanup, as they were immediately after installation.
- **Maps:** Open city map sent Android's `ACTION_VIEW` with a `geo:` URI and reached the map-app chooser. Back returned to CrewHop. No map provider was selected in this pass, so this proves the handoff, not map rendering, geolocation, venue pins or unavailable-provider behavior.
- **Visual verification:** the priority screens were captured in light mode at 110% system text and dark mode at 130%. Cards, controls, typography, wrapping, scrolling and system bars were inspected. The create form and activity details were also reviewed. Android owns Shell and dialog chrome; the app's styled XAML text uses Jakarta. The independent Sol High reviewer returned **ship**, with no outstanding material findings for the supplied S22 screen and runtime evidence. This is not a tablet, full accessibility or production certification.
- **Real screenshots:** the three raw 1080×2316 exports are [City discovery](screenshots/city-discovery.png), [Events and activities](screenshots/events-and-activities.png) and [Activity details](screenshots/activity-details.png). They contain actual sample labels and working controls. The Samsung Edge Panels handle and status notification icons were temporarily hidden. Native clock/battery values remain; no app content was edited into the images.
- **Fixes and review:** Android manifest icon references were corrected after the supplied icon changed the generated resource name. Review found the font license was present in source but initially absent from the APK; it is now explicitly packaged and verified. The city subtitle now reads the catalog's city value, and unused replaced heading copy was removed. An initial device harness used the wrong Android search-widget class; correcting its selector allowed the affected flows to pass. That harness issue was not an application defect.
- **Completion:** the phone was left on Home. Its original dark theme, 1.1 font scale, SystemUI demo setting and Edge Panels settings were restored. The inspected app-UID log since installation contained no fatal signal, fatal exception, unhandled exception or binding-diagnostic matches. This log scan is limited to the exercised session.

Local evidence: `.local/branding-build.log`, `.local/branding-tests.log`, `.local/s22-050-device-recheck.log` (passing final run), and `.impeccable/review/s22-050-*.png`. The earlier `.local/s22-050-device-checks.log` retains the first harness failure and is not the final verdict. Private data snapshots and diagnostic logs remain ignored.

The final build used:

```powershell
dotnet build CrewHop.csproj -f net10.0-android `
  -p:RuntimeIdentifier=android-arm64 `
  -p:EmbedAssembliesIntoApk=true -p:AndroidUseAssemblyStore=false `
  -p:JavaSdkDirectory="C:\Program Files\Java\jdk-21.0.10"
dotnet run --project tests/CatalogChecks/CatalogChecks.csproj
```

Java's path is machine-specific. No emulator was needed for this pass. Storage failure handling was exercised in the console suite, without corrupting the user's phone files. Authentication, backend access, real attendance, live offers, embedded maps, editing/deleting plans and the custom loading animation remain absent. Other devices/platforms, TalkBack and production signing were not verified. See the [modernization report](modernization-report.md) and [capture guide](assignment5-capture.md).

## Light-theme refinement and demo offers — 0.6.0

Date: 10 November 2026. Dedicated branch `codex/ui-refinement-mvp`, baseline `4106e88`. The local Windows host, .NET 10.0.100/MAUI 10.0.20, Android SDK and Java 21 supported building and updating the connected S22 Ultra. The owner reauthorized USB debugging before deployment.

- **Build:** ARM64 standalone debug packaging succeeded with zero warnings and zero errors in 1 minute 41 seconds. It uses the same separate embedded assembly flags documented for 0.5.0. No dependency or storage format changed.
- **Logic:** 82 source-linked checks passed: 38 catalog, 19 participation and 25 creation. The seven new checks verify the featured/other partition, offer route identity, category exclusion/restoration, shared detail offers and clearing offers from unrelated/missing records.
- **Installation and appearance:** 0.6.0 (code 7) installed over 0.5.0 without uninstalling or clearing data. The S22 Ultra (SM-S908E, Android 16) remained in system dark mode while MAUI pages and native Android date/time dialogs rendered light. The original two data files matched immediately after installation.
- **Browsing:** all four tabs, category filtering, featured/offer exclusion for Barbershops, restoration for Restaurants/All, both offer links and related-detail navigation passed. Search found Sample kitchen, preserved its query after Back, and displayed the no-match/Clear states correctly.
- **Participation:** joining a previously unjoined sample, finding it after restart, leaving and confirming its removal after restart passed without changing original memberships.
- **Creation:** the real form and native pickers saved a temporary plan's name, date, time and location. Force-stop/relaunch retained all fields, search found the plan and details showed the saved values. Only the exact test plan was removed; both original JSON files matched their baseline bytes afterward.
- **Harness correction:** the first creation assertion expected the old “Your plan” label. The new detail copy is “Saved on this device.” The corrected creation-only rerun passed. `.local/s22-060/verification.log` retains this first harness failure; `.local/s22-060/creation-recheck.log` is its passing follow-up.
- **Layout:** priority screens were checked in light mode at 110% and 130% text while Android stayed dark. The larger-text pages scrolled to their final records and controls. Home, Profile, the create form, both native pickers and details were inspected. There were no material layout findings in this phone scope.
- **Poster exports:** the physical display was temporarily switched from configured FHD+ to supported WQHD+ and captured at **1440×3088** with font scale 1.0. These PNGs are actual renders, not upscaled FHD+ screenshots. [Discover](screenshots/060-city-discovery.png), [Activity details](screenshots/060-activity-details.png) and [Activities](screenshots/060-events-and-activities.png) include real controls and demo labels. Notification icons and the Edge Panels handle were temporarily hidden; clock and battery remain actual. The original resolution, density, font scale, system theme and temporary settings were restored.
- **Map and completion:** the relocated Discover action handed off to Android's map handler and Back returned to Discover. This establishes launch/return only, not map rendering or venue pins. Home was left in the foreground, both original data files still matched, and the Android crash buffer had no CrewHop entry since installation. This is a scoped crash check, not an exhaustive runtime diagnostic or binding-log audit.
- **Independent review:** Sol High returned **ship** with no material fixes outstanding after source, log and visual inspection. It independently confirmed the three final 1440×3088 exports match the raw captures byte for byte, retain approved cream and demo disclosures, and have no notification overlay. The verdict covers the tested S22 screens and flows, not a full production or accessibility audit.

Build/logic evidence: `.local/refinement-build.log`, `.local/refinement-tests.log`. Device evidence: `.local/s22-060/{verification,creation-recheck,native,status-recheck,final}.log` and raw diagnostic images in `.local/s22-060/evidence/`. Private baseline files and logs remain ignored. No emulator was needed. Storage failures remain covered through source-linked checks, not by corrupting phone data.

The current [feature audit](mvp-feature-audit.md), [refinement report](ui-refinement-report.md) and [capture guide](assignment5-capture.md) separate working local flows from demo data and missing product features. This pass does not certify tablets, TalkBack, production signing, other platforms, live services or an animated splash.

## Manual repeat checklist

1. Launch into Home. Confirm CrewHop branding and the demonstration city.
2. Open each tab. Return to Home and try its category shortcuts.
3. In Discover choose each category, then All. Confirm one matching place per category and three for All.
4. Scroll through Home and Activities. Confirm sample notices and no real offers. Open an activity, join it, and find it under My activities from Activities or Profile.
5. Open Profile. Confirm it states that no account is connected.
6. Repeat with dark mode and larger system text. Check readability, scrolling and bottom-tab visibility.
7. Check Android logs for application exceptions and binding failures.
8. Force-stop and reopen the app; confirm joined choices remain. Leave an activity, return to My activities and restart again; confirm it stays removed without affecting other choices.
9. Open Create activity from Activities and My activities. Try a blank name and a past date/time; then enter all four fields and save. Open My activities and the created detail page, restart, and find the plan by name/location in search. Confirm existing joined samples remain.
