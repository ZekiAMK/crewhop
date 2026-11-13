# Development notes

## Creating personal activities

`CreateActivityViewModel` validates a name (up to 100 characters), meeting location (up to 200), and a future date/time. Native MAUI date/time pickers bind nullable values; missing values are rejected. Defaults are tomorrow at 18:00. Text is trimmed only when saving. A stable draft ID and busy/saved guards prevent duplicate submissions; a failure preserves entries for retry.

`CreatedActivities` serializes saves and loads through `ICreatedActivityStore`. `FileCreatedActivityStore` stores version 1 JSON in `created-activities.json`, separately from existing `joined-activities.json`, so no membership migration is needed. It flushes a temporary file before replacing the old file and refuses to overwrite unreadable or unsupported data. Each record stores an ID, name, `StartsAt` (an unspecified local wall-clock DateTime) and location, with optional `PlaceId`, `Latitude` and `Longitude`. Null location fields are omitted on write. Legacy version 1 records remain valid and loading never rewrites the file. No time-zone conversion is performed. Past saved plans remain visible after their date passes.

`SampleCatalog` exposes the original samples separately from created plans. My activities combines own plans with joined samples; search loads created records before refreshing its results. Own details omit fictional attendance actions. Known-place selection reuses catalog coordinates; optional manual coordinates use decimal points, paired finite values, latitude ±85.05112878 and longitude ±180. There is no geocoding. Unlocated plans stay in map/List results without a pin. Editing, deletion, publishing and invitations remain future scope.

Entry, DatePicker and TimePicker share the 16-unit Jakarta regular input style. Persistent field labels use semibold. Android owns the dialogs and keyboard. See [DatePicker](https://learn.microsoft.com/en-us/dotnet/maui/user-interface/controls/datepicker?view=net-maui-10.0) and [TimePicker](https://learn.microsoft.com/en-us/dotnet/maui/user-interface/controls/timepicker?view=net-maui-10.0).

## Joining samples

`ActivityParticipation` coordinates shared sample membership and serializes storage operations. `FileJoinedActivityStore` writes version 1 JSON (`Version`, `ActivityIds`) to `FileSystem.Current.AppDataDirectory/joined-activities.json`. It flushes a sibling temporary file before replacing the saved file. Models change only after a successful write. Read failures disable changes and offer retry instead of treating unreadable data as an empty list; write failures preserve the previous choice. Unknown saved IDs are retained for future catalog versions but are not displayed.

`Activity` raises change notifications so attendance and membership labels stay consistent on Home, Search and Activities. Detail pages load participation before enabling their action. My activities refreshes when it appears, including when returning after leaving an activity. There is no account sync or real booking; sample attendance is a fictional base plus the device's local choice.

The dependency-free console checks source-link the actual service and view models. They cover file round trips, fresh-service restarts, serialized concurrent joins, duplicates, leave behavior, invalid data, blocked replacement, recovery and rapid taps. Run `dotnet run --project tests/CatalogChecks/CatalogChecks.csproj`.

## How the pieces fit

`App` creates a window containing `AppShell`. Shell defines the four bottom tabs. `MauiProgram` registers the pages, view models and one shared `SampleCatalog` using MAUI's built-in dependency injection. Shell resolves a page's constructor dependencies when it first needs that page.

MVVM means **Model, View, ViewModel**:

- A model describes data: `Place` and `Activity` have names, categories and display information.
- A view describes what is visible: XAML lays out controls and binds to properties.
- A view model prepares data for a screen. `DiscoverViewModel` also handles category selection.

The page assigns its view model to `BindingContext`. `x:DataType` tells the XAML compiler which type a binding expects, so misspelled property names are caught during the build. A card inherits the individual record passed by its data template; it does not create its own data source.

Most values never change during a session, so most view models need only read-only properties. Discover implements `INotifyPropertyChanged`: selecting a category creates a filtered list and notifies the view about the list, count and empty state. There is no need for a larger MVVM library yet.

## Folder guide

| Folder | Responsibility |
| --- | --- |
| `Models` | Data shapes without screen or network logic |
| `Services` | Sample catalog, search, participation coordination and local file storage |
| `ViewModels` | Screen data and application logic |
| `Views` | Page layouts and UI-only navigation handlers |
| `Controls` | Reused brand header, cards and sample notice |
| `Resources/Styles` | Semantic colors, text roles, spacing and control styles |
| `Resources/Images` | Supplied logo and original SVG icons. MAUI converts the icons to PNG resources |
| `Platforms` | Platform-specific bootstrap code; only Android is enabled |
| `docs` | Decisions, requirements and verification evidence summaries |

## Navigation

`AppShell.xaml` has a `TabBar` with `home`, `discover`, `activities` and `profile` routes. Shell manages the native tab controls and page lifecycle.

Home's event handlers are deliberately small and contain only navigation. `GoToAsync("//discover?category=Restaurants")` selects the Discover tab and supplies a filter. `DiscoverPage.ApplyQueryAttributes` decodes that value and hands it to the view model, which accepts only known categories. The “browse all” action explicitly selects `All`, even when a previous visit had a filter.

`async void` is limited to UI event handlers and native lifecycle overrides. The handlers await Shell navigation or Task-returning view-model methods. Participation performs real asynchronous file I/O; catalog search remains synchronous in memory.

## Search, details and maps

Search and details use registered relative Shell routes: `search`, `place-details?id=sample-kitchen` and `activity-details?id=coffee-conversation`. The card keeps its typed model as its binding context and navigates using the stable `Id`. Detail pages implement `IQueryAttributable`, look up that ID in `SampleCatalog` and display a missing state for unknown IDs. They do not depend on a selected global record. Native Back pops the detail page, preserving the search page and query below it.

`CatalogSearch` is pure .NET logic: whitespace-separated terms must all match some field on the same record. Matching uses invariant comparison, ignoring case and accents, so the English sample catalog behaves consistently on non-English phones. `SearchViewModel` refreshes grouped results and their visibility/counts together. The tiny local catalog needs neither debounce nor asynchronous requests; revisit that when adding network or large data sources.

`MapPageViewModel` obtains a single result set from `CatalogSearch.Search(query, category)` for both Map and List. Pins retain typed record references and stable routes; coincident venues/activities remain separately selectable. Refresh clears stale selection and reloads personal plans when returning. `CityConfiguration.Default` supplies the Aarhus viewport independently of device location. `CityMapLink` routes into this embedded screen.

`CityMapView` uses Mapsui.Maui 5.1.0 and the configurable OSM tile source. `Resources/Raw/map-tiles.json` is the bundled configuration; a private `AppDataDirectory/map-tiles.json` can override it at runtime after validation. Linked attribution, identifying User-Agent, visible-viewport requests without prefetch and HTTP-aware disk caching implement the public provider’s usage requirements. CacheDirectory survives restarts but can be evicted by Android. No billing/API key, GPS permission or offline bulk download is involved. See [map configuration and provider limits](maps-and-splash-assessment.md).

Run `dotnet run --project tests/CatalogChecks/CatalogChecks.csproj` for 118 source-linked domain/map-result checks, and `dotnet run --project tests/MapTileChecks/MapTileChecks.csproj` for 15 tile-source checks. Coverage includes shared filtering, coincident selection, stale selection clearing, valid/manual/known-place positions, unchanged legacy bytes and storage recovery. These console suites are excluded from Android compilation and do not replace device rendering/navigation tests. Version 0.7.0 also passed its Android build and S22 rendering, navigation, persistence and offline-recovery checks; see the [README](../README.md) for final-build coverage and limits.

## Add a screen

1. Add a XAML `ContentPage` and code-behind under `Views`.
2. Add a view model only if the page needs screen data or logic.
3. Register the page and any view model in `MauiProgram`.
4. For a new top-level destination, update the Shell tab definitions deliberately. For a detail screen, register a route in Shell and navigate to it from an appropriate action.
5. Give each binding the correct `x:DataType`, then build and exercise the new route.

The embedded map is a routed discovery screen; four bottom tabs remain.

## Add sample content

All records are in `Services/SampleCatalog.cs`. Add a place there, using a category from `Categories`. If adding a category, update `Categories` and optionally Home's shortcut buttons. Update the relevant wording and verification counts when the sample set changes.

Add an activity to `SampleActivities` with a stable unique ID, because saved choices refer to that ID. Its schedule is a display string on purpose: “Example Friday” cannot accidentally turn into a claimed real event date. Participant counts use fixed fictional bases plus the device's local joined choice. Verify new venue addresses and positions against official sources and retain their provenance URL. Keep activities and offers clearly fictional unless independently verified.

The Home view model selects a small preview from the same catalog, so it cannot drift into a separate dataset. `BindableLayout` is sufficient for the small five-place/four-activity catalog; switch to a virtualized `CollectionView` before displaying a large or paginated feed.

## Connect a backend later

Start from one agreed use case. Add a data-access service for it, pass that service into the relevant view model and replace the sample access there. Only introduce an interface when a second implementation or testing seam needs it. Keep HTTP requests out of XAML and page constructors. Plan loading, empty, failure and retry states before claiming the feature works. Authentication, privacy, moderation and data retention need separate decisions.

## Application name and installed identity

For the **user-facing name**, change `ApplicationTitle` in `CrewHop.csproj`. Profile reads `AppInfo.Current.Name` from the installed metadata. The supplied logo contains the CrewHop name and also appears in the Home, Discover and Activities headers, launcher and splash. A future rename needs updated artwork as well as the launcher label and authored copy.

The internal rename also updated `CrewHop.csproj`, `CrewHop.sln`, `RootNamespace`, all C# namespaces and XAML `x:Class`/`clr-namespace` declarations, including the disabled platform templates. Any future rename should update those references consistently and rerun the build and source-linked checks.

On 23 October 2026 the owner renamed the app, solution, namespaces, project folder and repository to CrewHop (`crewhop` on GitHub). The Android identifier `dk.citylink.studentprototype` deliberately remains the installed package identity: retaining it lets CrewHop update the existing app and preserve its private activity files. Changing it would install a separate app. The repository remote is `https://github.com/ZekiAMK/crewhop.git`.

## Brand resources

Version 0.6 pins the light theme in `App` and native Android day mode in `MainApplication.OnCreate`. Android 12+ also receives the app-local night-mode preference so later native launches use the same light choice. The phone's system theme is untouched. The smaller white logo tile and white native splash preserve the opaque supplied asset. A transparent/vector master is still needed to blend it into cream. No custom animation is present.

`Promotion` is a compiled demo record referencing the same `Place` and optional `Activity` objects already in `SampleCatalog`. `DiscoverViewModel` filters offers through the filtered places, while the detail view models find related offers by stable ID. `PromotionCard` opens existing routes and hides self-links in detail pages. There is no offer persistence, validity check, redemption or business identity.

Version 0.5.0 uses the brand approved on 10 November 2026. Start with the theme pairs in `Resources/Styles/Colors.xaml` and the shared text, button, card and field styles in `Resources/Styles/Styles.xaml`. Use the information, error and success labels for status text. Keep the message clear in words.

`CrewHop.csproj` packages the four static Plus Jakarta Sans fonts and the OFL at `licenses/PlusJakartaSans-OFL.txt`. `MauiProgram.cs` registers `JakartaRegular` (400), `JakartaMedium` (500), `JakartaSemibold` (600) and `JakartaBold` (700). Current app XAML styles use 400, 600 and 700. Android owns fonts in Shell chrome and picker dialogs.

`Controls/BrandHeader.xaml` places the supplied logo on white using aspect fit. The project packages the same artwork for the launcher and static splash. The wide lockup has less room at launcher size. See [branding assets](branding-assets.md) for provenance and licensing.

Android's light and night `colorPrimary` and `colorAccent` use the matching forest accents for native picker actions. `MauiAppBarLayout` uses `colorPrimaryDark` for the surface behind status icons. That resource matches the page in each theme. See the [MAUI 10.0.20 inset implementation](https://github.com/dotnet/maui/blob/10.0.20/src/Core/src/Platform/Android/MauiWindowInsetListener.cs).

## Design and documentation references

- Current tokens and components. [Design system](../DESIGN.md)
- Approved brand and first-screen direction. [Brand integration](brand-integration-direction.md)
- Earlier decisions. [Phase 0 interface](interface-direction.md), [search and details](search-details-direction.md), [participation](participation-direction.md), [activity creation](create-activity-direction.md)
- Current feature coverage and evidence by version. [README](../README.md), [requirements status](requirements-status.md), [verification](verification.md)
