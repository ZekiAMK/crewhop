# CrewHop initial assessment

The audit started on a clean `main` at `6feeeaa`. It covered the Android project configuration, Shell routes, pages and controls, view models, catalog, persistence services and console checks. [Verification history](verification.md) records earlier emulator and Samsung S22 Ultra runs. Use the current verification report for results from this modernization.

| Area | What was in the repository |
| --- | --- |
| App | Android-only .NET 10 MAUI single project. C# handles behavior and XAML defines the UI and shared styles. Other platform folders are scaffold files. `global.json` selects the 10.0.100 SDK feature band. The project references MAUI Controls 10.0.20 and Microsoft.Extensions.Logging.Debug 10.0.0. |
| Architecture | Pages and reusable controls bind to view models. MAUI dependency injection supplies pages and view models and shares the in-process catalog, search and persistence services. Shell owns navigation. |
| Navigation | Home, Discover, Activities and Profile tabs. Search, place details, activity details, My activities and the create form open as additional pages. |
| Discovery | Home links to categories in Discover. Search finds fictional places and activities and locally created plans. The map button opens Sønderborg in an external map app. There is no embedded map, device location, distance calculation, verified business listing or active promotion. |
| Activities | Users can view fictional sample details, join and leave locally, create a personal plan and reopen saved choices in My activities. Counts are demonstration values. Personal plans have no publishing, editing or deletion flow. |
| Identity and social | Profile links to local saved activities. Accounts, sign-in, authorization, attendee lists, privacy settings, friends and cross-device sharing are absent. |
| Storage and backend | There is no server, API or database engine. Two versioned JSON files in the app data directory store joined sample IDs and created plans. The app writes a temporary file and replaces the saved file after the write succeeds. |
| Verification | `tests/CatalogChecks` is a .NET console suite that compiles the actual model, service and selected view-model files. The previous rename pass recorded 75 passing checks. [README](../README.md) documents Android build and installation. |

Preserve the four-tab structure, sample labeling, stable IDs, JSON formats and Android application ID `dk.citylink.studentprototype`. Keep a shared source for participation so detail, cards and My activities agree. Preserve the practice of rejecting malformed or unsupported data without overwriting it.

Local files contain plain JSON in the Android app data directory. They provide device-local persistence and depend on the platform's app isolation. A failed initial participation read has no message in the Shell startup path. Detail and My activities provide a retry. My activities hides the combined results if either store fails. Search scans the local catalog on each query change, and saving replaces a whole JSON file. Those choices fit the small demonstration dataset. The project has no production data recovery, throughput or security evidence.

Within the semester, focus on the approved brand, coherent Discover and Activities screens, a reliable discover → details → join → My activities demonstration, and real Android screenshots. Verify create and restart on the physical target and keep the exam guide aligned with that build. Live venue data, accounts, shared events, friends and business promotions need separate scope and ownership decisions. Keep adaptive recommendations secondary to recurring city discovery.
