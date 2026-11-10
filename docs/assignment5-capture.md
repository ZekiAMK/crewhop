# Assignment 5 screenshots

Use running CrewHop screens, with the sample labels visible. The roll-up can explain the concept **Discover → Join → Meet → Connect → Return**, but the demonstrated build currently implements discovery, local joining and personal plans. Real offers, public events, attendee profiles and shared social connections are not connected.

## Capture on the S22 Ultra

1. Install the verified ARM64 debug APK using the README command with `--user 0 -r`; do not uninstall or clear storage.
2. Unlock the phone, close the keyboard, and use light mode to show the approved cream/forest palette. Keep a comfortable normal text size. Wait for the page to finish loading.
3. Open **Discover** and set Category to **All**. Capture the City discovery screen with its logo, category control and real sample cards. Open city map is a working handoff to the external maps app; there is no embedded venue map.
4. Open **Activities** and capture Events & activities from the top. For a supplementary interaction image, open Coffee & conversation and capture the details with Join activity or Leave activity visible. Participation counts are explicitly demo counts.
5. Press the phone's side key and volume-down together. Use the original PNG screenshot file; do not photograph the display or stretch it to a different aspect ratio.
6. Avoid personal activity names, notifications and unrelated apps in poster exports. Android SystemUI demo mode can hide status notifications without deleting them where supported; always exit demo mode afterward. Otherwise use Do Not Disturb or dismiss only notifications you choose yourself before taking the shot. For a clean edge, temporarily turn off Samsung Edge Panels under Settings → Display, then restore it after capturing.
7. Restore your preferred theme and text size after capturing. Do not remove the app's sample-data disclosure to make the demonstration appear live.

## Files and printing

These raw PNG exports were captured from version 0.5.0 on the S22 Ultra on 10 November 2026, in light mode at 110% system text:

- [City discovery](screenshots/city-discovery.png)
- [Events and activities](screenshots/events-and-activities.png)
- [Activity details and Join action](screenshots/activity-details.png)

The exports retain the actual Android time, battery and navigation bars. Notification icons and the Samsung Edge Panels handle were hidden temporarily; the original settings were restored. The app content was not composited, retouched or replaced. Local diagnostic views are kept separately in ignored `.impeccable/review/`.

The S22 capture resolution is 1080×2316 pixels; these are native captures, not generated mockups. Keep the original files and aspect ratio in the poster layout. At 150 pixels per inch, 1080 pixels corresponds to about 18.3 cm width; confirm the final printed size with the roll-up printer. Upscaling cannot add detail.

For command-line capture, prefer a binary-safe tool such as Python calling `adb exec-out screencap -p` and writing stdout bytes to the PNG path. Older Windows PowerShell text redirection can damage binary output. Select the intended serial explicitly when more than one device is connected.

See [verification](verification.md) for which version, device states and journeys were actually checked, and [the oral exam guide](ORAL_EXAM_GUIDE.md) to explain how the demonstrated flows work.
