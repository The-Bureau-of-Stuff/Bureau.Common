# Bureau.Common

## What this is
Shared UI chrome for The Bureau of Stuff's Windows apps (ClickTo: PDF, ClickTo: Images,
ClickTo: Slideshow and ClickTo: Speech, all live in the Store, and later Atlas). Each app repo consumes this one as a **git
submodule** at `external/Bureau.Common`. The submodule pins an exact commit, so an old Store
build can always be rebuilt from its own tag.

**Scope: chrome only**, plus the minimum it needs:
- `About/AboutDialog`: version, the "More from The Bureau of Stuff" panel, diagnostics, and a
  slot for the app's third-party notices.
- `About/BureauApps`: the hardcoded cross-promo list.
- `RatingPrompt`: the Store review dialog, once per install, after a clean save.
- `Messages/MessageBar`: the floating bar every app shows its messages in, one row per
  message key. The app says what the message is and what its buttons do.
- `Messages/AddButton`: the round accent "+" for adding files, which rises above the
  MessageBar named in `KeepAbove` whenever a message would cover it. The app handles Click.
- `Help/`: the offline Help window, the "?" `HelpButton` and the F1 `HelpKey`. The app
  supplies the topics from its own resw (`docs/app-conventions.md` → Help).
- `TitleBarTheme`: the DWM title bar follows light or dark mode.
- `AppVersion`: the version string.
- `Themes/Palette.xaml` and `Themes/Styles.xaml`.
- The chrome strings.

App logic and general helpers stay in each app, even where they look alike: `UndoStack`,
`AppLog`, `AppSettings` and the sort comparers. Anything app-specific comes in as a property:
product name, description, log folder and third-party list. Don't move app behaviour in here.

`docs/` holds the family-wide docs:
- **`family-context.md`:** every app's CLAUDE.md imports it, and so does this file.
- **`app-conventions.md`, `lessons.md` and `new-app-checklist.md`:** the family's shared
  knowledge, read on demand.
- **`cross-promo-panel-brief.md`:** the About dialog and cross-promo list.

The family guide, growth plan, run sheet and parallel-build plan are private, in
`../bureau-internal/Bureau.Common/`.

Per-app Store copy stays private, in `../bureau-internal/<App>/store/`.

@docs/family-context.md

## Build and test
```
dotnet build
dotnet test
```
To build or run an app with the library, use that app's own solution, which includes this
project.

## Consuming it from an app
- **Submodule and references:** `git submodule add <url> external/Bureau.Common`. Add
  `src/Bureau.Common/Bureau.Common.csproj` to the app's `.sln`, and a `ProjectReference` from
  `*.App`.
- **Theme:** in the app's `App.xaml`, merge these after `XamlControlsResources`:
  `ms-appx:///Bureau.Common/Themes/Palette.xaml` and `.../Styles.xaml`.
- **Packaging:** no wapproj changes are needed. The library's `.xbf` files land at the package
  root under `Bureau.Common/`, and its strings are merged into the app's PRI. This was proven
  in both run modes by the 2026-10-02 spike.
- **Cloning an app:** clone with `--recurse-submodules`. After a pull, run
  `git submodule update`.

## Rules that are easy to break
- **No network calls, ever.** Every app's listing and privacy policy promises none. The
  cross-promo list is hardcoded for that reason, so never fetch it. The apps are `runFullTrust`,
  so the manifest enforces nothing; the promise rests on this code.
- **Strings in code use the library's own resource map.** That means
  `Strings.Get(key)`, which wraps `new ResourceLoader(GetDefaultResourceFilePath(),
  "Bureau.Common/Resources")`. A parameterless `ResourceLoader` reads the *app's* map.
- **`x:Uid` keys in this library's XAML need no prefix,** but they do need the property suffix
  (`.Text`, `.Content`). A bare key renders blank with no error. `ResourceKeyTests` checks every
  `x:Uid`.
- **Versions come from the entry assembly** (`AppVersion`). `GetExecutingAssembly()` here
  returns this library.
- **Keep the WindowsAppSDK version in step** across `Bureau.Common.csproj`,
  `ProblemReport.WindowsAppSdkVersion` and every consuming app's `PackageReference`.
- **The cross-promo list holds only apps that will be live before any build carrying the list
  reaches the Store.** Copy the Store identities from Partner
  Center (`../bureau-internal/Bureau.Common/family-guide.md` (private) §0); don't construct them by hand.
- **The rating prompt** is only called after a save the user started, when nothing has gone
  wrong this session. An error, or a file of a supported type that couldn't be read (a missing
  codec included), holds it back for the rest of the session. A skipped unsupported file and an
  "already added" duplicate don't count. (Rule of 2026-10-31; `docs/app-conventions.md` →
  Behaviour → Rating prompt.) It claims its once-per-install flag *before* asking, so a decline
  counts.

## Code style
Same as the app repos: Allman braces, 4-space indent, and comments that explain *why*. See
`.editorconfig` and ClickToPDF's `CLAUDE.md` "Code standards".
