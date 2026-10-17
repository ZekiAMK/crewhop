---
name: CityLink
description: Clear, friendly browsing for a fictional city discovery prototype.
colors:
  primary: "#17624F"
  primary-dark: "#A4DBC7"
  page-light: "#F7F8F3"
  page-dark: "#111C18"
  surface-light: "#FFFFFF"
  surface-dark: "#1E2C25"
  ink-light: "#182D25"
  ink-dark: "#EDF4EE"
  muted-light: "#52645A"
  muted-dark: "#BECBC1"
  soft-light: "#E4EDE3"
  soft-dark: "#304538"
  outline-light: "#CED9D0"
  outline-dark: "#52665A"
typography:
  display:
    fontFamily: OpenSansSemibold
    fontSize: "32px"
    fontWeight: 600
  headline:
    fontFamily: OpenSansSemibold
    fontSize: "30px"
    fontWeight: 600
  section-title:
    fontFamily: OpenSansSemibold
    fontSize: "21px"
    fontWeight: 600
  card-title:
    fontFamily: OpenSansSemibold
    fontSize: "18px"
    fontWeight: 600
  body:
    fontFamily: OpenSansRegular
    fontSize: "15px"
    fontWeight: 400
  secondary:
    fontFamily: OpenSansRegular
    fontSize: "14px"
    fontWeight: 400
  button:
    fontFamily: OpenSansSemibold
    fontSize: "14px"
    fontWeight: 600
  picker:
    fontFamily: OpenSansRegular
    fontSize: "16px"
    fontWeight: 400
  notice:
    fontFamily: OpenSansRegular
    fontSize: "13px"
    fontWeight: 400
rounded:
  icon: "10px"
  control: "12px"
  card: "16px"
spacing:
  detail: "4px"
  compact: "8px"
  list: "12px"
  section: "16px"
  card: "20px"
  generous: "24px"
  page: "20px 24px 32px 24px"
components:
  button-primary:
    backgroundColor: "{colors.primary}"
    textColor: "{colors.surface-light}"
    typography: "{typography.button}"
    rounded: "{rounded.control}"
    padding: "12px 16px"
  button-secondary:
    backgroundColor: "{colors.soft-light}"
    textColor: "{colors.primary}"
    typography: "{typography.button}"
    rounded: "{rounded.control}"
    padding: "12px 16px"
  button-secondary-dark:
    backgroundColor: "{colors.soft-dark}"
    textColor: "{colors.primary-dark}"
    typography: "{typography.button}"
    rounded: "{rounded.control}"
    padding: "12px 16px"
  button-inverse:
    backgroundColor: "{colors.surface-light}"
    textColor: "{colors.primary}"
    typography: "{typography.button}"
    rounded: "{rounded.control}"
    padding: "12px 16px"
  card:
    backgroundColor: "{colors.surface-light}"
    rounded: "{rounded.card}"
    padding: "20px"
  card-dark:
    backgroundColor: "{colors.surface-dark}"
    rounded: "{rounded.card}"
    padding: "20px"
  picker-container:
    backgroundColor: "{colors.surface-light}"
    rounded: "{rounded.card}"
    padding: "4px 16px"
  sample-notice:
    backgroundColor: "{colors.soft-light}"
    typography: "{typography.notice}"
    rounded: "{rounded.control}"
    padding: "14px"
  navigation:
    backgroundColor: "{colors.surface-light}"
    textColor: "{colors.primary}"
---

# Design System: CityLink

## Overview

**Creative North Star: "A familiar city welcome"**

CityLink uses the owner's requested Wolt-inspired browsing clarity with its own deep green identity. Off-white pages, readable white cards and plain language support a small Android phone prototype. The metaphor above is descriptive shorthand for the implemented direction, not a separately approved brand concept.

The interface makes fictional content explicit. Search, maps, deals and profile features are explanatory content; working navigation and local category selection have actual controls. This document captures source evidence in `Resources/Styles`, `Views`, `Controls`, `AppShell.xaml` and the font registrations in `MauiProgram.cs`.

**Key Characteristics:**

- Deep green actions and calm neutral surfaces.
- Open Sans headings with a compact, readable hierarchy.
- Rounded cards, generous page gutters and a single scrolling column.
- Four native tabs and clearly labeled fictional content.

This source-derived record is supported by final-APK runtime checks on a Pixel 7 emulator running Android 14/API 34. All four tabs, the Home category shortcut, a Picker change to Barbershops, and Home's browse action resetting the category to All were verified; no application crash was observed. Screenshots cover all four pages in light mode/default text and Home, Activities and Profile in dark mode/130% text. Evidence is in `.impeccable/review/phone-{home,discover-filtered,activities,profile}.png` and `phone-{home,profile,activities}-dark-large.png`.

Tablet layouts, physical hardware, TalkBack, performance and measured touch-target sizes remain untested. No image comps were used; the context launcher was unavailable, and no design detector or hooks ran. Sidecar browser illustrations are not native screenshots or a second UI implementation.

## Colors

The palette pairs a forest green accent with warm paper and green-tinted neutrals. Frontmatter names map from the PascalCase keys in `Colors.xaml` to hyphenated names; source XAML remains the implementation authority.

### Primary

- **Forest green (`primary`)** anchors the Home introduction, default button style and selected light-theme navigation.
- **Pale mint (`primary-dark`)** supplies dark-theme selected navigation and secondary-action text. It is a theme counterpart, not a darker shade of forest green.

### Neutral

- **Paper / night (`page-light`, `page-dark`)** provide page backgrounds.
- **White / deep leaf (`surface-light`, `surface-dark`)** distinguish cards and bottom navigation.
- **Ink (`ink-light`, `ink-dark`)** carries primary reading text.
- **Quiet ink (`muted-light`, `muted-dark`)** carries secondary descriptions and inactive tab colors.
- **Soft sage (`soft-light`, `soft-dark`)** supports notices and secondary actions.
- **Outline (`outline-light`, `outline-dark`)** exists in the resource palette but is currently unused. Do not infer a visible border system from these declarations.

Most semantic surfaces and text use `AppThemeBinding`; the page style applies to derived `ContentPage` classes. Android `colorPrimaryDark` matches `page-light` in `Platforms/Android/Resources/values/colors.xml` and `page-dark` in `values-night/colors.xml`, with native theme-aware status icons. The green introduction and default primary button retain forest green with white text in both themes. Place icon backgrounds retain light sage in both themes. Dark-mode screenshots cover Home, Activities and Profile at 130% text size.

**The Sample Clarity Rule.** Keep sample notices and fictional labels readable alongside the content they qualify.

## Typography

The bundled fonts are Open Sans Regular and Semibold, registered as `OpenSansRegular` and `OpenSansSemibold`. The frontmatter records those exact aliases. No custom line height, letter spacing or alternate fallback stack is declared in XAML.

The display role belongs to the Home introduction. Headline styles identify page headings, section titles divide the scrolling page, and card titles name places and activities. Body text is regular; secondary text supplies supporting information. Implicit and keyed label styles explicitly inherit `BodyLabel`, preserving theme-aware text colors. Buttons use a semibold base style; the native category picker has its own text size. Notices have the smallest explicitly styled copy.

Page headings declare semantic heading level 1 and section titles level 2. Do not mistake these declarations for a completed screen-reader audit.

## Layout

Each page contains one `ScrollView` with a vertical stack and a maximum width request of 640 device-independent units. Page padding is left/right 24, top 20 and bottom 32; frontmatter expresses that in CSS top/right/bottom/left order. The main gap is 16, with 20 on Profile. Card lists generally use 12; card contents generally use 8. Profile feature descriptions use 24 between groups.

The Home category buttons wrap in a `FlexLayout`. Place headings use a 40-unit icon column beside a flexible text column, separated by 12. No tablet grid, orientation breakpoint, adaptive split view or explicit large-screen centering behavior is implemented.

All `px` values in this portable token file represent the numeric MAUI logical-unit values, not measured screen pixels. Actual text size also depends on platform font scaling. Buttons request at least 48 by 48 and pickers request at least 48 high. The implicit button style and keyed secondary style explicitly inherit `BaseButton`, preserving these declared minimums, typography, padding and corner radius. Emulator screenshots cover the configurations listed above; touch targets were not measured and physical-device layouts remain untested.

## Elevation & Depth

The custom XAML is flat: no shadows or explicit animation tokens are declared. Depth comes from contrasting page, card and soft notice surfaces. Native Shell, Button and Picker platform behavior may supply feedback that cannot be established from these style files alone. Do not introduce shadow or motion tokens as if they already exist.

## Shapes

Cards and the Home introduction use rounded rectangles; notices and the default button style use the smaller control radius. Place icon tiles use the smallest radius. Card and notice strokes are disabled. The interface uses no pill-shaped filter chips or photographic card crops.

## Components

### Buttons

The shared `BaseButton` style defines forest green and white, semibold text, a control radius, internal padding and minimum dimensions. The visible Home introduction overrides this to white and forest green. Secondary buttons inherit that base and supply light/dark soft backgrounds and accent text; they are used for category navigation and list navigation.

No custom pressed, focus, hover, disabled or loading visual states are declared. Platform feedback is not documented as an app-specific design token. The sidecar's browser focus outline is a preview convenience only.

### Cards / Containers

The shared card style uses theme-aware surfaces, no stroke, rounded corners and a 20-unit inset. `PlaceCard` combines a small category icon, title/category, description, area and fictional-content label. `ActivityCard` presents name, category, schedule, location, kind, sample attendance and a no-booking statement. Both are read-only; they do not imply tappable detail pages.

### Inputs / Fields

Discover's category `Picker` is the implemented input. It sits within a card with 16 horizontal and 4 vertical padding and exposes a semantic description. Category selection is bound two-way. The Home search block is static explanatory text, not an `Entry` or a disabled search input. No custom validation or error visual is implemented.

### Navigation

Native Shell provides Home, Discover, Activities and Profile tabs with text and outline icon assets. Flyout and top navigation bar are hidden. Theme-aware surface, selected accent and unselected muted colors are declared; platform typography, geometry and interaction states are not overridden here. There is no bespoke browser-style navigation component in the application.

### Sample notice and planned content

`SampleNotice` is a compact sage panel shown on Home, Discover and Activities. It explains that places, activities and attendance are fictional. Profile has its own prototype disclosure. Planned features use readable text in cards or simple stacked groups rather than misleading active controls.

## Do's and Don'ts

### Do:

- **Do** reuse the existing theme-aware resources and shared card styles.
- **Do** preserve the distinction between working controls and explanatory planned content.
- **Do** keep fictional-content labels near sample places and activities.
- **Do** repeat Android light/dark and text-scaling checks after changes, and verify touch targets on physical hardware.

### Don't:

- **Don't** copy Wolt branding or assets.
- **Don't** present demonstration content as verified listings, live events or available offers.
- **Don't** invent shadows, motion, responsive breakpoints or interaction states as existing tokens.
- **Don't** treat sidecar browser previews as evidence of native rendering.
