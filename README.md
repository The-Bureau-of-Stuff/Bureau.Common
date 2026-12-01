# Bureau.Common

The shared UI layer behind the four **ClickTo** apps for Windows, all published on the
Microsoft Store:
[ClickTo: PDF](https://github.com/The-Bureau-of-Stuff/ClickToPDF),
[ClickTo: Images](https://github.com/The-Bureau-of-Stuff/ClickToImages),
[ClickTo: Slideshow](https://github.com/The-Bureau-of-Stuff/ClickToSlideshow) and
[ClickTo: Speech](https://github.com/The-Bureau-of-Stuff/ClickToSpeech).

Each app pulls this repo in as a git submodule at `external/Bureau.Common`, pinned to an exact
commit. That way every Store build can be rebuilt from its own tag, and a change here reaches an
app only when that app moves its pin.

## What's in it

**Only the chrome**, meaning the parts that make four separate apps look and behave like one
family:

| Area | What it does |
|---|---|
| `About/AboutDialog` | Version, a "More from The Bureau of Stuff" panel linking to the other apps' Store pages, diagnostics (copy info, open logs, report a problem) and a slot for each app's third-party notices |
| `About/BureauApps` | The cross-promotion list. It is built into the app, so nothing is fetched online |
| `About/ProblemReport` | Builds the "Report a problem" email, with app, Windows and runtime versions filled in |
| `RatingPrompt` | Asks for a Store rating once per install, only after a save that went cleanly |
| `Messages/MessageBar` | The floating message bar every app uses, one row per message, each with its own buttons |
| `Messages/AddButton` | The round "+" for adding files, which lifts itself above the message bar when a message would cover it |
| `TitleBarTheme` | Makes the native (DWM) title bar follow light or dark mode |
| `Themes/` | The shared palette and control styles |

Each app keeps its own logic, even where the apps look alike (undo stacks, settings,
logging, sort orders). Anything app-specific, such as the product name, description, log folder
or third-party list, comes in as a property. The boundary is written down in
[`CLAUDE.md`](CLAUDE.md), and the conventions every app follows are in
[`docs/app-conventions.md`](docs/app-conventions.md).

## Tech stack

C# / .NET 8, WinUI 3 (Windows App SDK 2.3.1), xUnit. It is a class library, so there is nothing
to run on its own.

## Building

Open `Bureau.Common.sln` in Visual Studio 2022 with the ".NET desktop development" and "Windows
application development" workloads, then build and run the tests. In normal use it is built as
part of whichever ClickTo app includes it.

## License

All rights reserved — see [LICENSE](LICENSE). The source is shared here for portfolio purposes;
no rights to reuse, modify or redistribute it are granted.
