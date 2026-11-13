# Requirements status

Source: **Technical requirements .pdf**, supplied by the project owner, pages 1–3 (page 4 is blank). Labels below are local tracking IDs, not IDs printed in the PDF. Each source requirement has a row. The owner initially requested Phase 0 and subsequently authorized local search, details, a small map first step, joining/leaving and creating personal activities; the PDF describes the broader product, not blanket authorization to build every feature.

Statuses: **Not started** = no functional implementation; **Placeholder** = visible representation only; **Partially implemented** = some real behavior exists, with remaining scope stated; **Implemented** = the whole requirement has working behavior and appropriate verification. A screen or sample record alone never earns Implemented.

## Core functional requirements

| ID | Source requirement | Status | Evidence / remaining work |
| --- | --- | --- | --- |
| UA-1 | Create an account, log in and manage a basic profile | Placeholder | Profile explains the future account area; no auth or editable profile. |
| CD-1 | Organize places into categories such as restaurants, barbershops and clothing stores | Partially implemented | Five sourced Aarhus venues and local category filtering work; no live catalog or business management. |
| CD-2 | Display places on a map so users can see what is around them | Partially implemented | Mapsui/OSM embedded Aarhus map, verified venue/activity meeting-point pins and shared Map/List filtering passed Android build and S22 interaction checks. No current-location feature. |
| CD-3 | Identify/display popular places based on actual visits, saves or interactions | Placeholder | Home previews venues and Discover features an editorial selection; no activity collection or ranking. |
| CD-4 | Display current deals and discounts for specific locations | Placeholder | One explicitly fictional, non-redeemable student offer links a real venue and demo activity. No current verified deals. |
| CD-5 | Allow users to add new places | Not started | No creation, persistence or moderation. |
| CD-6 | Search for places and activities | Partially implemented | Working search across sourced venues, fictional samples and locally created activities, grouped results, empty/clear states and details. No live catalog or backend search. |
| CD-7 | Filter by category, distance, popularity and available deals | Partially implemented | Category/query filtering shares the same place/activity results between Map and List; Discover also filters featured selection and demo offers. Distance, popularity and offers-only criteria are not implemented. |
| EC-1 | See public events happening in the city | Placeholder | Separate public-events empty state; no feed or public-event records. |
| EC-2 | Create social activities for others to join | Partially implemented | Create a named plan with date, time and location, optional known place or valid manual coordinates; persist locally and find it in My activities/search. Publishing, invitations and other users joining are absent. |
| EC-3 | Display the number attending an activity | Partially implemented | Fictional base count adds the saved local choice and updates across screens. No real shared attendance. |
| EC-4 | Show who is attending, subject to privacy settings | Not started | No attendee identities or privacy rules. |
| EC-5 | Adaptive recommendations based on energy level or social feeling | Not started | No preference input, matching or algorithm. |
| EC-6 | Join and leave activities | Partially implemented | Join/leave works for samples; My activities persists choices locally across process restarts. No account, server membership or real booking. |
| EC-7 | Distinguish public events from private/social activities | Placeholder | Social examples are labeled and public events have a separate empty state; no public/private access behavior. |
| SN-1 | Add each other as friends after meeting through an activity | Placeholder | Friends is listed in Profile; no friend relationships. |
| SN-2 | Mark plans to visit a restaurant or place | Not started | No visit planning. |
| SN-3 | Notify friends when a user plans to visit a place | Not started | No notification system. |
| SN-4 | Message friends, show interest or ask to join a friend's plan | Not started | No messaging or social actions. |
| SN-5 | Profiles show previous activities, places visited and uploaded photos | Placeholder | Profile describes future history; no user records, history or upload. |
| SN-6 | Block and report other users | Not started | No user safety workflow. |
| BI-1 | Allow businesses to promote their venues | Not started | No business tools. |
| BI-2 | Allow businesses to create offers and student discounts | Not started | No offer creation or verification. |
| BI-3 | Support promoted listings and special offers from businesses | Placeholder | Illustrative offer display and related navigation exist; no business-submitted or verified promotion system. |

## Non-functional requirements

| ID | Source requirement | Status | Evidence / acceptance still needed |
| --- | --- | --- | --- |
| U-1 | Simple/easy navigation for non-technical and first-time users | Partially implemented | Four labeled native tabs and clear sample notices; representative usability testing still needed. |
| U-2 | Find a place, activity or event within 3 minutes | Not started | Needs a defined task and timed tests with representative users/data. |
| U-3 | Create or join an activity in at most 5 steps | Partially implemented | A visible sample can be opened and joined in two taps. Creation is a single form, but a five-interaction target and usability have not been established. |
| P-1 | Pages and data load within 3 seconds under average network conditions | Not started | OSM street tiles use the network, but there is no timed benchmark or defined connection profile. |
| P-2 | Activity/friend notifications arrive within 10 seconds | Not started | No notifications or delivery measurements. |
| P-3 | User actions provide a visible response within 1 second | Partially implemented | Tab/filter actions visibly respond; no instrumented timing or device coverage yet. |
| PS-1 | Users control personal information visibility in settings | Placeholder | Settings preview only; no stored personal information or visibility controls. |
| PS-2 | Encrypt app/server communication | Partially implemented | Tile requests use HTTPS with normal certificate validation. No CrewHop backend communication is implemented. |
| R-1 | Avoid losing user data during normal operation | Partially implemented | Local choices use replace-after-write JSON storage; restart and simulated failure checks cover preservation/retry. Broader reliability, backup and account recovery are unverified. |
| R-2 | Show errors during network problems and allow retry | Partially implemented | Cached offline viewing, uncached tile failure, List fallback and Retry after restoring connectivity passed on the S22. No backend flow. |
| S-1 | Handle at least 10,000 users without major changes | Not started | No backend, load test or capacity evidence. |
| S-2 | Support multiple cities/countries | Partially implemented | Central CityConfiguration defaults to Aarhus; no city picker or additional city catalog yet. |

Current 0.7.0 evidence: 118 domain/map-result checks, 15 tile-source checks and the ARM64 Android build pass. S22 map, persistence and offline recovery checks passed; the final layout-only build also passed focused normal/130% text and navigation checks. See the [README](../README.md) for scope and limits, and [verification](verification.md) for historical versions.

## Source assumptions to validate

These are hypotheses in the requirements document, not verified facts or implemented requirements:

1. Primary users want to discover places and meet others.
2. Users have smartphones with internet and location services.
3. Information comes from businesses and users and may need verification/moderation.
4. Users want places, events, deals and social features in one app.
5. Users want to see attendees before joining.
6. Users are comfortable meeting new people through an app.
7. Users would add people they meet and follow future activities.
8. Discounts increase the likelihood of trying a place/activity.
9. Businesses may pay for promotion once there are enough active users.
10. Businesses are willing to create student-focused deals.
11. Energy/social-comfort recommendations are useful.

Keep validation notes separately from implementation statuses. The concept document motivates the project but does not make these assumptions proven.
