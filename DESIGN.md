---
name: CrewHop
description: Native Android design tokens for city discovery and local plans.
colors:
  primary: "#526B58"
  primary-dark: "#B1CEB4"
  secondary-accent: "#61747A"
  secondary-accent-dark: "#B9CCD2"
  page-light: "#F6F4ED"
  page-dark: "#111C18"
  surface-light: "#FFFFFF"
  surface-dark: "#1E2C25"
  ink-light: "#29352D"
  ink-dark: "#EDF4EE"
  muted-light: "#505850"
  muted-dark: "#BECBC1"
  soft-light: "#E6EBE3"
  soft-dark: "#304538"
  outline-light: "#D9DED4"
  outline-dark: "#465A4D"
  sand: "#E7D0AA"
  sand-dark: "#4D3C28"
  success-light: "#496C53"
  success-dark: "#B1CEB4"
  error-light: "#A33D3D"
  error-dark: "#FFB4AA"
  info-light: "#436C79"
  info-dark: "#ACD1DD"
  disabled-light: "#E1E2DA"
  disabled-dark: "#34443A"
typography:
  display:
    fontFamily: "JakartaBold"
    fontSize: "28px"
    fontWeight: 700
  headline:
    fontFamily: "JakartaBold"
    fontSize: "26px"
    fontWeight: 700
  section-title:
    fontFamily: "JakartaSemibold"
    fontSize: "19px"
    fontWeight: 600
  card-title:
    fontFamily: "JakartaSemibold"
    fontSize: "18px"
    fontWeight: 600
  body:
    fontFamily: "JakartaRegular"
    fontSize: "15px"
    fontWeight: 400
  strong-body:
    fontFamily: "JakartaSemibold"
    fontSize: "15px"
    fontWeight: 600
  secondary:
    fontFamily: "JakartaRegular"
    fontSize: "14px"
    fontWeight: 400
  notice:
    fontFamily: "JakartaRegular"
    fontSize: "13px"
    fontWeight: 400
  button:
    fontFamily: "JakartaSemibold"
    fontSize: "14px"
    fontWeight: 600
  input:
    fontFamily: "JakartaRegular"
    fontSize: "16px"
    fontWeight: 400
rounded:
  icon: "10px"
  notice: "8px"
  control: "12px"
  card: "16px"
spacing:
  detail: "4px"
  compact: "8px"
  list: "12px"
  section: "16px"
  page: "12px 20px 24px"
components:
  button-primary:
    backgroundColor: "{colors.primary}"
    textColor: "{colors.surface-light}"
    typography: "{typography.button}"
    rounded: "{rounded.control}"
    padding: "10px 14px"
  button-secondary:
    backgroundColor: "{colors.soft-light}"
    textColor: "{colors.primary}"
    typography: "{typography.button}"
    rounded: "{rounded.control}"
    padding: "10px 14px"
  button-secondary-dark:
    backgroundColor: "{colors.soft-dark}"
    textColor: "{colors.primary-dark}"
    typography: "{typography.button}"
    rounded: "{rounded.control}"
    padding: "10px 14px"
  button-disabled:
    backgroundColor: "{colors.disabled-light}"
    textColor: "{colors.muted-light}"
    typography: "{typography.button}"
    rounded: "{rounded.control}"
    padding: "10px 14px"
  button-disabled-dark:
    backgroundColor: "{colors.disabled-dark}"
    textColor: "{colors.muted-dark}"
    typography: "{typography.button}"
    rounded: "{rounded.control}"
    padding: "10px 14px"
  button-inverse:
    backgroundColor: "{colors.surface-light}"
    textColor: "{colors.primary}"
    typography: "{typography.button}"
    rounded: "{rounded.control}"
    padding: "10px 14px"
  card:
    backgroundColor: "{colors.surface-light}"
    textColor: "{colors.ink-light}"
    rounded: "{rounded.card}"
    padding: "12px"
  card-dark:
    backgroundColor: "{colors.surface-dark}"
    textColor: "{colors.ink-dark}"
    rounded: "{rounded.card}"
    padding: "12px"
  sample-notice:
    backgroundColor: "{colors.sand}"
    textColor: "{colors.ink-light}"
    rounded: "{rounded.notice}"
    padding: "4px 8px"
    typography: "{typography.notice}"
  sample-notice-dark:
    backgroundColor: "{colors.sand-dark}"
    textColor: "{colors.ink-dark}"
    rounded: "{rounded.notice}"
    padding: "4px 8px"
    typography: "{typography.notice}"
  picker-container:
    backgroundColor: "{colors.surface-light}"
    textColor: "{colors.ink-light}"
    rounded: "{rounded.card}"
    padding: "0 12px"
    typography: "{typography.input}"
  navigation:
    backgroundColor: "{colors.surface-light}"
    textColor: "{colors.primary}"
  navigation-dark:
    backgroundColor: "{colors.surface-dark}"
    textColor: "{colors.primary-dark}"
---

# Design System: CrewHop

## Overview

**Creative North Star: "A familiar city welcome"**

CrewHop gives students and newcomers a clear way to explore a city and save plans. Cream pages, white cards and forest green actions carry the approved 10 November 2026 identity. MAUI and native Android controls use light mode. Ordinary page titles replace internal logo banners; the full supplied artwork remains reserved for splash and branding contexts.

The app uses native Android controls, a single scrolling column and a compact text hierarchy. Dark resources remain in the source. This release exposes a single light theme.

**Key Characteristics:**

- Forest actions, cream pages and sand notices.
- Plus Jakarta Sans headings and regular body text.
- Flat, rounded surfaces with a visible card outline.
- Four native tabs with labeled destinations.

The XAML in [Resources/Styles](Resources/Styles), [Controls](Controls) and [Views](Views) defines the native UI. The CSS-sized values in the frontmatter describe MAUI device-independent measurements for the design panel. The independent 0.6.0 finish review returned SHIP for the tested S22 screens and flows. It covered the light app under Android's dark setting at 110% and 130% text, native pickers and raw WQHD+ poster captures. This is not a tablet or accessibility certification. See [verification](docs/verification.md) for the exact scope and historical results.

## Colors

### Primary

- Forest green (`primary`) fills the default button and Home welcome panel. White is their foreground.
- Pale forest (`primary-dark`) marks the selected tab and secondary action text in dark mode. Android also uses it for native picker actions and selection.

### Secondary

- Blue-green (`secondary-accent`, `secondary-accent-dark`) marks inactive Shell tabs.
- Information, error and success colors each have light and dark variants. Use them with readable text. Examples include fictional attendance, map failures and the saved-plan message.

### Tertiary

- Sand (`sand`, `sand-dark`) marks sample notices. Place icon tiles use light sand in both themes.

### Neutral

- Cream and deep green (`page-light`, `page-dark`) are the page and app-bar grounds.
- White and dark leaf (`surface-light`, `surface-dark`) are card and tab bar surfaces.
- Forest ink and pale ink carry body text. Muted ink carries supporting text and placeholders.
- Soft sage fills secondary buttons. Outline tokens define one-unit card strokes. The disabled button pairs the disabled surface with muted ink.

Android app-bar padding behind the status icons uses the theme page color through `MauiAppBarLayout`. The native picker uses the Android light accent resources.

**Content clarity.** Use concise Example activity, Example participants and Illustrative offer labels beside illustrative content. Keep local saved-state information understandable. Real venues need no repeated partnership warning. Data & Licenses carries prototype limitations and provenance, with linked OSM attribution beside derived content.

## Typography

Plus Jakarta Sans ships as four static font files. `MauiProgram.cs` registers `JakartaRegular` (400), `JakartaMedium` (500), `JakartaSemibold` (600) and `JakartaBold` (700). Medium is registered for use, with current XAML text roles using regular, semibold and bold. Android owns the typography of Shell chrome and picker dialogs. See [branding assets](docs/branding-assets.md) for provenance and license.

- Display (28, bold) is used on the Home welcome panel. Page titles (26, bold) carry level-one heading semantics.
- Section titles (19, semibold) carry level-two heading semantics. Card titles are 18, semibold.
- Body is 15, regular. Creation field labels and activity schedules use 15, semibold.
- Supporting text uses 14, regular. Compact sand notices use 13, regular. Buttons use 14, semibold. Search and form inputs use 16, regular.

## Layout

Pages use a single scrolling column with 20-unit side gutters, 12 units at the top and 24 at the bottom. Common content containers request a maximum width of 640. Card lists generally use 12 units between cards. Flex rows wrap when space is limited. Entry, SearchBar, Picker, DatePicker and TimePicker request a minimum height of 48 units. Buttons request 48 in both dimensions. Let Android scale text and let content increase in height.

## Elevation & Depth

Cards and the tab bar sit on distinct surfaces. Cards use a one-unit outline. Shared surfaces are flat, with no custom shadow or motion tokens.

## Shapes

Cards use a 16-unit radius, with 12 for buttons. Place icon tiles and the logo tile use a 10-unit radius. Compact sand notices use an 8-unit radius.

## Components

- **Buttons.** Primary and secondary variants share 14-unit horizontal and 10-unit vertical padding. Home's inverse action uses white with forest text. The shared disabled state uses the theme's disabled surface and muted ink.
- **Cards.** Places and activities share the outlined 12-unit padded card. Place titles wrap beside a compact distance inside the card; actions wrap when needed. Omit dataset boilerplate and empty optional fields. Activities distinguish examples, local join state and personal plans without repeated long warnings.
- **Fields.** Discover's category picker sits in a card. Creation fields pair persistent semibold labels with native entry and date/time controls. Android owns the picker dialogs and keyboard.
- **Notices.** The sand sample notice uses regular ink text and 8 horizontal by 4 vertical units of padding. Errors and saved confirmations pair their status color with explicit wording.
- **Discovery and details.** Keep city selection compact near the title. Sort, distance and map controls share a wrapping row. Manual reference selection uses the existing map with a visible candidate and explicit confirmation. Place Details prioritizes venue information, Create Activity Here and map access before related content.
- **Profile.** Show a local avatar placeholder, editable local name/interests, saved activity summary and a small upcoming preview. Use existing activity data and expose history filters, reminders and Data & Licenses; no account or friends preview.
- **Navigation.** Home, Discover, Activities and Profile are native Shell tabs. Search, detail, My activities and Create activity use a native title and Back bar with tabs hidden.
- **Logo.** Internal pages omit BrandHeader. Preserve the unchanged full logo and its splash proportions. The adaptive launcher uses the original pin cutout on the cream background, inset with ForegroundScale 0.63.

## Do's and Don'ts

- Do use the shared theme-aware colors, text styles and card outlines.
- Do keep the original CrewHop logo on white and use aspect-fit sizing.
- Do let labels wrap and actions stay reachable when Android text size increases.
- Don't use sample attendance, listings or deals as real-world claims.
- Don't recolor or redraw the approved artwork. A launcher cutout must use the existing pin without the wordmark, preserve proportions and respect adaptive mask safe areas.
- Don't use browser previews as evidence of Android rendering.
