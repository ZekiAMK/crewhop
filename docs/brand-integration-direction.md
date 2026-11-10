# Approved branding integration

Date: 10 November 2026. Mode: Operate. This extends the existing native MAUI screens using the owner's explicitly approved assets; it is not a new concept exploration.

## Contract

- TYPE: Plus Jakarta Sans regular 400, medium 500, semibold 600, bold 700; native control geometry and scalable text.
- GROUND: cream #F6F4ED, white cards, forest text #29352D, primary #526B58, secondary #61747A, sand #E7D0AA. Maintain readable dark variants.
- MATERIAL: simple flat native controls and existing rounded cards. No gradients or new custom animation.
- OWN-WORLD: use the exact supplied CrewHop landscape logo with its original proportions. Do not redraw its illustration. The same original is scaled into the launcher icon; a purpose-made square asset would improve small-size legibility.
- THESIS: discovery remains the primary value; social plans support it. Do not add mood matching.
- STORY: category/search → place details/map; activity details → join/leave → persistent My activities; create → save → reopen. Keep those flows real.
- FIRST VIEWPORT: branding and City discovery or Events & activities heading, concise truthful sample context, usable actions, and actual catalog content. Lower-priority roadmap prose follows results.
- FORM: existing four native tabs, simple scrolling content, native Back, reusable cards and form controls. No fake backend, distance, offer or attendee claims.

## Work decisions

The repository is Android-only .NET 10 MAUI on local Windows. Preserve the installed application ID and the two JSON formats. No authentication or backend is introduced. Existing editing/deletion work remains deferred. The supplied mood mockup informs calm spacing and surfaces, not new product functionality. Store failure behavior stays covered by source-linked tests; never corrupt the user's phone data for a screenshot.

Verification targets the connected S22 Ultra, with native light/dark screens, larger text, navigation and persistence evidence. Screenshot exports must be raw device captures with sample labels intact. Document actual results in verification.md.
