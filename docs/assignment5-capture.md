# Assignment 5 screenshots

Use running CrewHop screens, with the sample labels visible. The roll-up can explain the concept **Discover → Join → Meet → Connect → Return**, but the demonstrated build currently implements discovery, local joining and personal plans. Real offers, public events, attendee profiles and shared social connections are not connected.

## Capture on the S22 Ultra

1. Install the verified ARM64 debug APK using the README command with `--user 0 -r`; do not uninstall or clear storage.
2. Unlock the phone and close the keyboard. CrewHop 0.6 defaults to light mode independently of Android's theme. For the current poster framing, temporarily choose WQHD+ screen resolution and standard text size in Samsung Display settings. Wait for the page to finish loading; restore your preferred settings afterward.
3. Open **Discover** and set Category to **All**. Capture the City discovery screen with its logo, category control and real sample cards. Open city map is a working handoff to the external maps app; there is no embedded venue map.
4. Open **Activities**, then Coffee & conversation. This is the recommended second poster image: schedule, location, count, Join/Leave action and related demo offer are visible together. Capture the event list from the top as an additional image. Participation counts are explicitly demo counts.
5. Press the phone's side key and volume-down together. Use the original PNG screenshot file; do not photograph the display or stretch it to a different aspect ratio.
6. Avoid personal activity names, notifications and unrelated apps in poster exports. Android SystemUI demo mode can hide status notifications without deleting them where supported; always exit demo mode afterward. Otherwise use Do Not Disturb or dismiss only notifications you choose yourself before taking the shot. For a clean edge, temporarily turn off Samsung Edge Panels under Settings → Display, then restore it after capturing.
7. Restore your preferred theme and text size after capturing. Do not remove the app's sample-data disclosure to make the demonstration appear live.

## Files and printing

Version **0.6.0** exports use the S22 Ultra's actual WQHD+ display mode, **1440×3088** pixels, at standard system text (1.0). These are raw device captures, not enlarged 1080-pixel images:

- **Poster A:** [City discovery](screenshots/060-city-discovery.png)
- **Poster B:** [Activity details and Join action](screenshots/060-activity-details.png)
- **Supplement:** [Events and activities](screenshots/060-events-and-activities.png)

Keep the complete sample and non-redeemable labels visible. At 150 pixels per inch, 1440 pixels is about 24.4 cm wide; at 300 pixels per inch it is 12.2 cm. Preserve the aspect ratio and agree final sizing with the printer. The app was also checked at the owner's normal 110% text and at 130%; poster text size is a capture preference, not a special app screen.

### Earlier 0.5.0 captures

These raw PNG exports were captured from version 0.5.0 on the S22 Ultra on 10 November 2026, in light mode at 110% system text:

- [City discovery](screenshots/city-discovery.png)
- [Events and activities](screenshots/events-and-activities.png)
- [Activity details and Join action](screenshots/activity-details.png)

The exports retain the actual Android time, battery and navigation bars. Notification icons and the Samsung Edge Panels handle were hidden temporarily; the original settings were restored. The app content was not composited, retouched or replaced. Local diagnostic views are kept separately in ignored `.impeccable/review/`.

These earlier files use the owner's configured FHD+ mode at 1080×2316 pixels. Keep their original files and aspect ratio. Upscaling cannot add detail.

For command-line capture, prefer a binary-safe tool such as Python calling `adb exec-out screencap -p` and writing stdout bytes to the PNG path. Older Windows PowerShell text redirection can damage binary output. Select the intended serial explicitly when more than one device is connected.

See [verification](verification.md) for which version, device states and journeys were actually checked, and [the oral exam guide](ORAL_EXAM_GUIDE.md) to explain how the demonstrated flows work.
