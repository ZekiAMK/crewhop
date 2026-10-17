# Development notes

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
| `Services` | The local sample catalog; future data access belongs here |
| `ViewModels` | Screen data and application logic |
| `Views` | Page layouts and UI-only navigation handlers |
| `Controls` | Reused card layouts and the sample warning |
| `Resources/Styles` | Semantic colors, text roles, spacing and control styles |
| `Resources/Images` | Small original SVG icons; MAUI converts them to PNG resources |
| `Platforms` | Platform-specific bootstrap code; only Android is enabled |
| `docs` | Decisions, requirements and verification evidence summaries |

## Navigation

`AppShell.xaml` has a `TabBar` with `home`, `discover`, `activities` and `profile` routes. Shell manages the native tab controls and page lifecycle.

Home's event handlers are deliberately small and contain only navigation. `GoToAsync("//discover?category=Restaurants")` selects the Discover tab and supplies a filter. `DiscoverPage.ApplyQueryAttributes` decodes that value and hands it to the view model, which accepts only known categories. The “browse all” action explicitly selects `All`, even when a previous visit had a filter.

`async void` is used only for UI event handlers because the event signature requires it. The handlers await Shell navigation; future service methods should return `Task` and support cancellation/error handling as needed. Sample data is already in memory, so fake asynchronous loading is unnecessary.

## Search, details and maps

Search and details use registered relative Shell routes: `search`, `place-details?id=sample-kitchen` and `activity-details?id=coffee-conversation`. The card keeps its typed model as its binding context and navigates using the stable `Id`. Detail pages implement `IQueryAttributable`, look up that ID in `SampleCatalog` and display a missing state for unknown IDs. They do not depend on a selected global record. Native Back pops the detail page, preserving the search page and query below it.

`CatalogSearch` is pure .NET logic: whitespace-separated terms must all match some field on the same record. Matching uses invariant comparison, ignoring case and accents, so the English sample catalog behaves consistently on non-English phones. `SearchViewModel` refreshes grouped results and their visibility/counts together. The tiny local catalog needs neither debounce nor asynchronous requests; revisit that when adding network or large data sources.

`CityMapLink` uses MAUI's `Map.Default.TryOpenAsync` with the real demo city's placemark. Android's manifest declares the `geo` intent query. It requests no location permission, adds no venue coordinates, disables the button during launch and shows an inline retry explanation if launch fails. An embedded Android map would need a provider/API-key setup and real location data. See [opening a map app](https://learn.microsoft.com/en-us/dotnet/maui/platform-integration/appmodel/maps?view=net-maui-10.0) and [MAUI map setup](https://learn.microsoft.com/en-us/dotnet/maui/user-interface/controls/map?view=net-maui-10.0).

Run `dotnet run --project tests/CatalogChecks/CatalogChecks.csproj` for 31 checks against the actual catalog/search/detail view models. This dependency-free console test project is excluded from the Android app's compilation. It does not replace device navigation and keyboard tests.

## Add a screen

1. Add a XAML `ContentPage` and code-behind under `Views`.
2. Add a view model only if the page needs screen data or logic.
3. Register the page and any view model in `MauiProgram`.
4. For a new top-level destination, update the Shell tab definitions deliberately. For a detail screen, register a route in Shell and navigate to it from an appropriate action.
5. Give each binding the correct `x:DataType`, then build and exercise the new route.

Keep four tabs for now; a future map does not automatically require a fifth tab.

## Add sample content

All records are in `Services/SampleCatalog.cs`. Add a place there, using a category from `Categories`. If adding a category, update `Categories` and optionally Home's shortcut buttons. Update the relevant wording and verification counts when the sample set changes.

Add an activity to `Activities`. Its schedule is a display string on purpose: “Example Friday” cannot accidentally turn into a claimed real event date. Participant counts are fixed examples. Do not add real contact details, offers, people or venues without agreeing how those records will be verified.

The Home view model selects a small preview from the same catalog, so it cannot drift into a separate dataset. `BindableLayout` is sufficient for three places and four activities; switch to a virtualized `CollectionView` before displaying a large or paginated feed.

## Connect a backend later

Start from one agreed use case. Add a data-access service for it, pass that service into the relevant view model and replace the sample access there. Only introduce an interface when a second implementation or testing seam needs it. Keep HTTP requests out of XAML and page constructors. Plan loading, empty, failure and retry states before claiming the feature works. Authentication, privacy, moderation and data retention need separate decisions.

## Rename the temporary application

For the **user-facing name**, change `ApplicationTitle` in `CityLink.csproj`. Home and Profile read `AppInfo.Current.Name`, which uses installed app metadata. Also review the working name in authored sample descriptions and the map helper text when renaming. Rebuild/reinstall to refresh the launcher label. The linked-ring icon contains no name or initials.

Renaming the displayed app does not require changing C# namespaces, the project filename or the application identifier. If the team also wants an internal rename, use an IDE rename/refactor to update `CityLink.csproj`, `CityLink.sln`, `RootNamespace`, all C# namespaces and XAML `x:Class`/`clr-namespace` declarations. Update documentation and check builds. The disabled platform templates may have their own packaging metadata to review when enabling them.

The Android identifier `dk.citylink.studentprototype` is a temporary package identity. Changing it creates a different installed application and can affect future store identity/data; agree it before distribution. Repository renaming is separate: rename it in GitHub, then update `origin` with `git remote set-url origin <new-url>`.

## Design and documentation references

See `DESIGN.md` for implemented visual tokens and `docs/interface-direction.md` for the Phase 0 screen direction. Useful framework explanations: [MAUI Shell tabs](https://learn.microsoft.com/en-us/dotnet/maui/fundamentals/shell/tabs?view=net-maui-10.0) and [compiled bindings](https://learn.microsoft.com/en-us/dotnet/maui/fundamentals/data-binding/compiled-bindings?view=net-maui-10.0).

The search/details extension is recorded in `docs/search-details-direction.md`. It preserves the existing visual tokens. Use README and `docs/requirements-status.md` for current feature coverage and `docs/verification.md` for the tests actually performed.
