# CrewHop oral exam guide

CrewHop is an Android prototype for discovering a city and making social plans. The team’s product journey is **Discover → Join → Meet → Connect → Return**. The current build demonstrates discovery, local participation and personal planning. A sample place, activity or attendance count represents demonstration data. A personal activity is a record saved on the current device.

## Architecture and file walkthrough

| Files | Role and dependencies |
| --- | --- |
| [`CrewHop.csproj`](../CrewHop.csproj), [`global.json`](../global.json) | Configure the .NET 10 Android target, MAUI resources, application identity and SDK selection. |
| [`MauiProgram.cs`](../MauiProgram.cs) | Registers fonts and configures dependency injection. The catalog, search, stores and activity services are singletons. Pages and their view models are transient registrations. Shell can keep an already opened tab in memory. |
| [`App.xaml`](../App.xaml), [`App.xaml.cs`](../App.xaml.cs), [`AppShell.xaml`](../AppShell.xaml), [`AppShell.xaml.cs`](../AppShell.xaml.cs) | App loads shared resources and creates a window with Shell. Shell defines the four tabs, registers additional routes and starts loading saved participation. |
| [`Views`](../Views), [`Controls`](../Controls), [`Resources/Styles`](../Resources/Styles) | XAML defines layouts and bindings. Page code-behind handles UI events, navigation and lifecycle calls. The reusable cards render and open records. `CityMapLink` hands off to an external map app. Styles provide shared color and typography definitions. |
| [`ViewModels`](../ViewModels) | `DiscoverViewModel` filters categories. `SearchViewModel` exposes result lists and empty state. The detail view models resolve IDs. `ActivityDetailViewModel` controls join, leave and retry. `CreateActivityViewModel` validates a draft. `MyActivitiesViewModel` combines created and joined records. Home, Activities and Profile expose simple display data. |
| [`Activity.cs`](../Models/Activity.cs), [`Place.cs`](../Models/Place.cs), [`CreatedActivity.cs`](../Models/CreatedActivity.cs) | `Activity` carries display fields and observable participation. `Place` holds a sample listing. `CreatedActivity` defines the saved personal-plan fields, validates their shape and projects them into `Activity` for reuse in cards and details. |
| [`SampleCatalog.cs`](../Services/SampleCatalog.cs), [`CatalogSearch.cs`](../Services/CatalogSearch.cs) | `SampleCatalog` supplies the fictional seed data, holds the loaded personal plans and resolves stable IDs. `CatalogSearch` filters those in-memory records. |
| [`ActivityParticipation.cs`](../Services/ActivityParticipation.cs), [`CreatedActivities.cs`](../Services/CreatedActivities.cs) | Load and update saved choices. They use their respective store interfaces, serialize operations and update in-memory state after successful writes. |
| [`FileJoinedActivityStore.cs`](../Services/FileJoinedActivityStore.cs), [`FileCreatedActivityStore.cs`](../Services/FileCreatedActivityStore.cs) | Implement the store interfaces with JSON files. They deserialize and validate records, write replacements and clean up temporary files. The interfaces let the console checks supply failing or controlled stores. |
| [`tests/CatalogChecks`](../tests/CatalogChecks) | A console executable that links production source files. It tests the catalog, search, filtering, detail lookup, creation, participation and persistence without running Android UI. |

## How data moves

### Startup and navigation

1. Android starts the MAUI host. `MauiProgram.CreateMauiApp` configures shared dependencies. The two file stores receive `FileSystem.Current.AppDataDirectory`.
2. `App.CreateWindow` creates `AppShell`. The Home, Discover, Activities and Profile tabs come from `AppShell.xaml`. The Shell code registers `search`, `place-details`, `activity-details`, `my-activities` and `create-activity`.
3. Home reads the seed catalog. Shell starts reading joined IDs when it appears, and loaded sample activities notify bindings about saved participation. Personal plans load when Search or My activities opens, or when a plan is saved.
4. A Home shortcut can navigate to the Discover tab with a `category` query parameter. A card opens the corresponding detail route with a stable `id`. Detail pages implement `IQueryAttributable` and give the ID to the view model, which looks up the record and exposes a missing state if necessary.

### Discover and search

Discover filters the fixed Sønderborg sample places by category. The search bar binds to `SearchViewModel.Query`. `CatalogSearch` splits the input on whitespace and requires each term to appear in at least one searchable field of a record. Matching ignores case and accents. Empty input returns all catalog entries. Search refreshes after local plans are loaded so saved plans can appear alongside samples.

The city map action asks MAUI’s map launcher to open a placemark for Sønderborg. The app does not request the user's coordinates, calculate distance, plot sample locations or verify venues. If Android cannot open a map app, the control shows an error and enables the button again.

### Join or leave a sample activity

1. Open an activity card. `ActivityDetailViewModel` resolves the sample and waits for participation to load. Its busy state blocks repeat taps while work is in progress.
2. Tapping Join or Leave calls `ActivityParticipation.SetJoinedAsync` with the stable ID and the desired state. The service uses a `SemaphoreSlim` so overlapping requests cannot both write stale copies. If the requested state is already saved, it returns success without rewriting the file.
3. The service copies the set of IDs and persists that copy. Once the write succeeds, it updates the shared catalog objects. `Activity` raises `PropertyChanged`, and bound cards can display the new local status and count. A join adds one to the fictional baseline count on this device.
4. My activities reloads its view from the services when it appears. It shows personal plans and the samples joined on this device. A write failure preserves the previous choice and displays a retryable message in the detail view.

### Create a personal activity

1. Open the create page from Activities or My activities. The form collects name, date, time and meeting location. The view model trims text, checks length limits and requires a future start time. It treats the entered date and time as local clock values with no timezone conversion.
2. The view model generates one `local-` GUID per draft. `CreatedActivities.SaveAsync` recognizes the ID on retry, so the same draft cannot be appended twice. The service validates the record, loads existing plans and saves the new list before it updates the catalog.
3. The page shows a success summary and opens My activities on request. A failed save keeps the form entries so the user can try again. The plan is searchable after loading and its detail page displays the saved time and meeting place. The plan has no public attendees, join action or publishing flow.

## Theme and demo offers in 0.6.0

`App.UserAppTheme` selects light resources. `Platforms/Android/MainApplication.cs` sets app-local native day mode before MAUI startup, keeping picker and system-bar resources consistent even when the phone uses dark mode. The phone's system preference is unchanged. Dark resource pairs remain in source but there is no theme selector. The static native splash uses white to match the opaque supplied artwork; a future video overlay is a separate, optional in-app concern.

`Place.IsFeatured` identifies an editorial sample selection, not a popularity score. Discover partitions the filtered list into featured and other places, so each place appears once. The new `Promotion` model references existing catalog place/activity objects. Names and route IDs derive from those objects; category filtering applies to the offers too. Place and activity details find offers through those stable IDs, while unrelated or missing IDs return no offer. `PromotionCard` reuses the existing detail routes and prevents rapid double taps from opening duplicate pages.

The student offer is explicitly non-redeemable demo content. There is no promotion server, validity check, commercial partnership or entitlement. The new checks verify the section partition, filter behavior, shared record relationships and stale-offer clearing. Existing storage checks still exercise the actual persistence code. See the [feature audit](mvp-feature-audit.md) and [map/splash assessment](maps-and-splash-assessment.md).

## Storage, accounts and error handling

| File in the app data directory | Version 1 structure |
| --- | --- |
| `joined-activities.json` | `Version` and `ActivityIds`. The IDs refer to sample activities bundled in `SampleCatalog`. |
| `created-activities.json` | `Version` and `Activities`. Each activity has `Id`, `Name`, `StartsAt` and `Location`. |

There is no database engine, schema server, frontend-to-backend request, login, token, account identity or authorization layer. The Profile tab presents local app information and an entry point to My activities. Android’s app data directory keeps the files scoped to this app under normal platform isolation. The app applies no encryption of its own and has no cross-device sync. Keep the installed package ID `dk.citylink.studentprototype` and the same signing identity for an in-place Android update that retains the app’s saved files.

The stores treat a missing file as a first run and reject malformed data or unsupported versions. They write to a temporary file in the same directory, flush it, then replace the destination. Each service awaits the file operations and returns a readable error for expected storage failures. A failed read stays retryable and prevents a subsequent save from treating existing data as empty. Busy flags return to normal in `finally` blocks. Shell starts participation loading without a visible error message, so opening activity details or My activities is where the user can see and retry that failure.

These choices keep the semester prototype small. MAUI provides native Android controls, Shell and XAML binding in the same C# project. One shared catalog keeps participation coherent across pages. Store interfaces separate policy from file operations and make failure paths testable. Whole-file JSON writes suit a handful of local records. A shared multi-user product would need a data owner, identity, access rules and a server that enforces them.

## Questions you may be asked

- **How does the frontend communicate with the backend?** All current application data calls stay in the MAUI process. View models invoke services, and the stores read or write app-private JSON. The map action is an Android handoff to another app.
- **What happens when a user joins an event?** The detail view model asks the service to save the sample ID. After a successful write the shared activity updates its participation and demo count, and My activities includes it. No reservation or shared membership is created.
- **How is the database structured?** Explain the two file layouts above. A joined ID refers to the bundled sample list, while created records store their own fields. There is no database engine or relational constraint.
- **How does the user log in and who can view the attendees?** There is no login flow or real attendee roster. The prototype has a local participation flag and a fictional count. Any future visibility rules must be enforced wherever shared records are served.
- **How does nearby discovery work?** The fixed city and category filters illustrate discovery. The map button opens the demo city externally. The app has no GPS-based search, distance ranking or live venue feed.
- **How would you debug a failed API request?** There are no CrewHop API calls today. For a current storage failure, reproduce the action, identify the file and service, inspect the exception and schema in a safe test environment, and run the failure/retry checks. If a backend is added, reproduce the request in development and use its status, correlation ID and server log to distinguish network, validation and authorization failures.
- **What makes a repeated tap safe?** The view model guards in-flight work. The service serializes changes and checks the requested participation state or draft ID before persisting.
- **Why preserve these boundaries?** You can explain and test the persistence rules without starting Android. A future real data source would also have a clear place to enter the app.
- **Are the student offers real?** No. The one bundled promotion illustrates a relationship between a place and activity. The card labels it as a non-redeemable demo, and its actions open related details only.

## Run and test

Use the .NET 10 SDK selected by `global.json`, the MAUI Android workload, Android SDK and Java 21. Start an emulator or connect a USB-debuggable phone. From the repository root in PowerShell run:

```powershell
dotnet --version
dotnet workload list
adb devices
dotnet restore CrewHop.csproj
dotnet build CrewHop.csproj -f net10.0-android
dotnet build CrewHop.csproj -f net10.0-android -t:Run
dotnet run --project tests/CatalogChecks/CatalogChecks.csproj
```

See the [README](../README.md) for the standalone ARM64 debug APK flags and device-specific installation command. On a phone with existing plans, use an in-place update. Create a temporary plan only on an emulator or designated test device if you need a clean saved list afterward, since there is currently no delete action in the app.

For a demonstration, open Discover from a Home category, switch back to All, open a place and try the city map. Open the demo offer's place/activity links and check Back. Then open Activities, view a sample detail, join it and confirm My activities shows it. Force-stop and relaunch, confirm the joined status, leave the sample and verify that it stays removed after another restart. Separately validate an empty form, save a future plan, and confirm the plan appears in My activities and Search after relaunch. Check that CrewHop stays light while Android uses dark mode, and repeat at larger text. These manual checks cover UI, navigation and the Android lifecycle that the console suite cannot exercise. See the [verification history](verification.md) for recorded device results.

## Scope to state in the demo

Local discovery, joining and creation demonstrate how the product could help newcomers decide what to do. Real places, verified deals, public events, attendee privacy, friends, shared activities, account recovery, editing and deleting personal plans, and adaptive recommendations remain outside the current implementation. No live offer or real attendance claim should appear on the poster.
