# Branding assets

Approved by the owner on 10 November 2026: forest #526B58, blue-green #61747A, cream #F6F4ED, sand #E7D0AA, forest ink #29352D and white surfaces, with the status colors recorded in `Resources/Styles/Colors.xaml`.

## Logo

`Resources/Images/crewhop_logo.png` is an unchanged copy of the supplied `8f9c0dbd-db74-4a1c-9eb4-4f589da58864.png`. SHA-256: `76f1687e7f04f24e91a517045300b310ab3fe4f725ddf7998cb7d17382eea4e6`.

The same image is copied to `Resources/AppIcon/crewhop_appicon.png` for Android packaging. Headers and the static splash preserve its aspect ratio. The supplied wide lockup has an opaque, nearly white background and substantial margins; it is not redrawn or treated as transparent. Version 0.6 uses a compact 150×60 white header tile and a white native splash background. All intentional white artwork is retained. A transparent/vector master would allow it to blend directly into cream; a separately approved square icon would improve launcher legibility. No custom loading animation is introduced. A future teammate video belongs in a separate optional in-app overlay, rather than replacing the native splash with a blocking video.

The other supplied images are design references, not application screenshots or data. In particular, the mood mockup does not add a mood recommendation feature or establish real attendance.

## Typography and license

Plus Jakarta Sans comes from [Google Fonts](https://github.com/google/fonts/tree/8b0a1d0f5983c89bc2b93f1b5fb55f9e252744b5/ofl/plusjakartasans), revision `8b0a1d0f5983c89bc2b93f1b5fb55f9e252744b5`. Its SIL Open Font License 1.1 is included in `Resources/Fonts/PlusJakartaSans-OFL.txt`.

The upright variable font was instantiated with fontTools 4.60.1 at weights 400, 500, 600 and 700. Each saved TTF has a distinct family/full/PostScript name and matching subfamily so Android can distinguish the weights. MAUI registers them as JakartaRegular, JakartaMedium, JakartaSemibold and JakartaBold. Main headings use bold, section headings and buttons semibold, body regular. The conversion tool is development-only; the application has no fontTools or network dependency.

Old Open Sans and linked-ring source files are retained for history/reference but are not selected by the project packaging or active styles.
