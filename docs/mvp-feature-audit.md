# CrewHop MVP feature audit

The audit began at `4106e88` (0.5.0) before changes. The tables below reflect the refined **0.6.0** implementation. The additions are an editorial featured-place selection and one fictional student offer linked to existing place/activity details. Core local workflows and storage formats remain the same. See [verification](verification.md) for the separate results for each version.

“Implemented and working” covers a functioning workflow within the stated local scope. “Partially implemented” means some of the requested capability works. “Demo-only” describes illustrative records, counts or previews. “Missing” means there is no usable implementation.

## City Discovery

| Feature | Classification | Current behavior and scope |
| --- | --- | --- |
| Categories | Implemented and working | Home shortcuts select Discover categories. Discover supports All, Restaurants, Barbershops and Clothing stores from the fictional Sønderborg catalog. |
| Search | Implemented and working | A dedicated local search page finds places, sample activities and saved personal plans. It matches terms across multiple fields and opens details from grouped results. The source is the local catalog. |
| Filtering | Partially implemented | Category selection filters featured places, other places and related demo offers together. Distance, popularity and an offers-only filter are absent. |
| Place details | Implemented and working | A place card or search result opens its local record with the category, area and description. Venue records are fictional. |
| Popular or featured places | Demo-only | Discover features an editorially selected sample place; Home previews samples. There is no popularity tracking or ranking. |
| Maps | Partially implemented | The city shortcut hands Sønderborg to an external map app. Android reached the map-app chooser in the baseline device run. Embedded maps, venue pins and user location are absent. |
| Student deals | Demo-only | Discover shows Student coffee break with “Demo offer · not redeemable.” The category filter applies, and links open its sample place and related activity. No verified discount or redemption exists. |
| Promotions | Demo-only | A shared illustrative promotion record connects Sample kitchen and Coffee & conversation. Their details show the same offer. No commercial partnership, business account, validity feed or payment exists. |

## Events and activities

| Feature | Classification | Current behavior and scope |
| --- | --- | --- |
| Event listing | Demo-only | Activities lists fictional social plans from the bundled catalog. A public-events feed is absent. My activities separately lists actual local saves. |
| Event details | Implemented and working | Detail routes open sample activities and locally created plans and show the information stored for each. Public event records are absent. |
| Event creation | Partially implemented | A form validates name, future date/time and location, then saves a personal plan available in My activities and Search. Publishing, editing, deletion and invitations are absent. |
| Joining and leaving | Partially implemented | Join and leave change saved local membership for fictional activities and update My activities. Shared membership and booking are absent. |
| Participant counts | Demo-only | The count uses a fictional baseline and adds one when the device's local user joins. The app has no real attendance records. |
| Attendee information | Missing | There are no attendee identities, attendee profiles or privacy controls for a roster. |
| Activity persistence | Implemented and working | Created plans and joined IDs persist across restart in versioned app-private JSON files. Both stores write and flush a temporary file before replacement. Persistence is per installation. |

## Social

| Feature | Classification | Current behavior and scope |
| --- | --- | --- |
| Profiles | Demo-only | The Profile tab explains planned profile capabilities and opens My activities. No personal profile record, history or editing exists. |
| Friends | Missing | Profile mentions friends as a planned feature. There are no relationships, requests or friend actions. |
| Friend activity | Missing | There is no friend activity feed, sharing or notifications. |
| Authentication | Missing | There is no sign-up, sign-in, identity provider, session or account synchronization. |
