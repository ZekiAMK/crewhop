# CrewHop 0.6.0 UI refinement

10 November 2026. Follow-up to 0.5.0 on dedicated branch `codex/ui-refinement-mvp`, starting at `4106e88`.

## Current feature status

The [feature audit](mvp-feature-audit.md) classifies every requested discovery, event and social feature. Local categories, search, details and persistence work. Category filtering, creation, joining/leaving and maps implement only part of the broader multi-user product. Listings, featured selection, attendee counts, the Profile preview and the student offer are demo-only. Authentication, friends, attendee identities, real public events, verified deals and shared activity state remain missing.

## Changes implemented

- Set MAUI and native Android controls to light mode independently of the phone's system setting. Dark resource pairs remain available to developers; the app has no theme selector.
- Kept the approved palette, Plus Jakarta Sans and original logo. The supplied artwork is fully opaque; a smaller 150×60 white tile and white native splash preserve its intentional white details. No background pixels were removed or artwork redrawn.
- Reduced oversized headings and spacing, aligned reusable cards and kept touch controls at least 48 units. Home, Discover, Activities, Profile, search, detail, saved-list and creation pages share the refinements.
- Partitioned category results into featured and other places without duplicates. The featured selection is editorial demo content, not a popularity ranking.
- Added one explicitly fictional, non-redeemable student offer. It references existing catalog place/activity objects, respects category filtering and opens their real detail routes. The same offer appears on related details. There is no redemption, promotion service or commercial partnership.
- Moved schedule, location, sample attendance and Join/Leave ahead of supporting activity text. Smaller notices retain the demo disclosure without repeating oversized warnings.
- Updated the oral exam guide, design records, README, requirements tracking, asset provenance and screenshot instructions.

The work preserves the Android package ID, existing records/IDs, two JSON storage formats, search behavior and persistence services. No new package dependency or backend was added. New source is limited to the simple promotion relationship and reusable navigation card; seven focused checks cover filtering, shared references and stale detail state.

## Build and physical-device verification

The local Windows environment supports the Android-only .NET 10 MAUI project. The ARM64 standalone debug build completed with **0 warnings and 0 errors**. All **82 source-linked checks** passed: 38 catalog, 19 participation and 25 creation. Build flags remain `EmbedAssembliesIntoApk=true` and `AndroidUseAssemblyStore=false` with Java 21.

Version **0.6.0/code 7** installed over 0.5.0 on the Samsung S22 Ultra (SM-S908E), Android 16. The app stayed light while Android used dark mode. Device checks exercised four tabs, category filtering across all discovery sections, offer links in both directions, search, empty/Clear states, details and Back. Joining, reopening and leaving passed across process restarts. Creating a name/date/time/location, saving, restarting, searching and opening details passed. Test cleanup retained both original private JSON files byte for byte.

The priority pages were checked at the owner's normal 110% and at 130% text. Native date/time dialogs, Home, Profile, the form and detail pages were visually inspected. The final poster captures use the actual WQHD+ panel mode at standard text; they are not enlarged copies of the FHD+ images. The relocated map link launched Android's map handler and Back returned to Discover; map rendering was not established. The app was left on Home with the original phone settings restored and no CrewHop crash-buffer entry since installation. See [verification](verification.md) for log paths and final session scope.

The first phone harness used the old created-detail label “Your plan.” Updating that assertion to the actual “Saved on this device.” and rerunning the creation flow passed. This was a harness mismatch, not a lost or broken plan. Review also removed a stale Home claim that no offers existed and ensured offers without a related activity cannot show a dead action.

Sol Low workers implemented and verified the changes under the requested Poteto workflow. The independent Sol High reviewer returned **ship**, with no outstanding material fixes for the tested S22 scope. It confirmed the final exports match raw captures byte for byte. The animation video was unavailable, so the splash review is limited to packaged static artwork/background and the implementation assessment.

## Assignment 5 files

Use these raw **1440×3088** PNGs, preserving the demo labels:

- [Poster A — City discovery](screenshots/060-city-discovery.png)
- [Poster B — Activity details with Join and related offer](screenshots/060-activity-details.png)
- [Additional event listing](screenshots/060-events-and-activities.png)

The [capture guide](assignment5-capture.md) explains the standard-text framing, restoring phone settings and print sizing. The older 0.5.0 captures remain available for comparison.

## Limits and next priorities

The [map/splash assessment](maps-and-splash-assessment.md) records the platform requirements. An embedded map is feasible but needs a provider setup and verified coordinates; this update preserves the external city link. The teammate's animation video was not attached, so its visual treatment could not be reviewed. Keep the native splash independent and any future in-app animation short, optional and dismissible when content is ready.

A transparent/vector logo master and a square launcher asset would improve integration. Tablets, other Android versions, TalkBack, release signing and production reliability are unverified. Real listings, promotions, accounts, friends, shared attendance, publishing and editing/deleting personal plans are not part of this update.

Recommended next work: first add editing/deleting to the existing local-plan flow; then agree a small verified place dataset and its ownership. Follow with one account-backed shared-activity journey, including privacy and failure handling, before expanding social or business features. Add embedded maps after the team has suitable location data and provider credentials.

## Git

- `5f99396` — `feat: link demo student offers with places and activities`
- `441021a` — `style: default CrewHop to light and compact key screens`
- Evidence/documentation commit: `docs: record CrewHop refinement audit and device evidence` (contains this report).

The branch is intended for the private `ZekiAMK/crewhop` repository. `main` remains at the completed 0.5.0 revision; no history is rewritten.
