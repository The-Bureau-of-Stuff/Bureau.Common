# ClickTo app conventions

How a ClickTo app looks and behaves, taken from what ClickTo: PDF and ClickTo: Slideshow
actually do. A new app follows this. When an app has to differ, write down why in that app's
spec. Where only one app does something so far, this says so.

## Stack and project layout

- **C# / .NET 8 / WinUI 3**, Windows App SDK 2.3.1, framework-dependent: set
  `WindowsAppSDKSelfContained` to `false` explicitly. Use CommunityToolkit.Mvvm for observable
  properties.
- **Projects:**
  - `<Name>.Core`: UI-free engine; unit-testable.
  - `<Name>.App`: the WinUI window; `WindowsPackageType=None`, so `dotnet run` works.
  - `<Name>.ShellExtension`: native C++ (WRL) `IExplorerCommand`.
  - `<Name>.Package`: wapproj that builds the MSIX.
  - A `.Cli` is optional, for checking output without the UI.
- **Shared code:** Bureau.Common, a submodule at `external/Bureau.Common`.
- **Version:** kept in two places that must move together: `Directory.Build.props` and the
  manifest's `Identity Version`. Use `0.x` until the first Store release, then bump the patch
  for fixes.

## Window layout

Top to bottom (both apps):

1. **Toolbar row**, `Padding="12,8"`, in two groups.
   - **Left: working tools.** Undo, a Sort `SplitButton`, and app tools (PDF: a zoom slider;
     Slideshow: Open). Style them with `AppToolbarButtonBackgroundBrush`/`BorderBrush`.
   - **Right:** any status text (for example the page count), then **the primary action**,
     then the **ⓘ About button** at the far right. The About button uses `IconButtonStyle` and
     glyph `E946`.
   - The primary action is the only `AccentButtonStyle` button in the toolbar: Save in PDF,
     Play in Slideshow.
2. **Options panel**, collapsed by default. Hand-rolled, not an `Expander`: a `Button` header
   with a chevron (glyph `E70D`) and a `Border` body. Both use `AppPanelBackgroundBrush` and
   `AppPanelBorderBrush`, with corner radius 4.
3. **Progress row** for long operations: a `ProgressBar` and Cancel, collapsed when idle.
4. **Content area**, filling the rest. Its **empty state** is centred:
   - a 48 px glyph and one line of text, both in `TextFillColorSecondaryBrush`;
   - one accent button ("Choose images…", "Choose a folder…").
5. **Floating bottom stack**, overlaid on the content rather than in a grid row, so the
   content never shifts when something opens:
   - a Warning `InfoBar` for skipped files;
   - a Success `InfoBar` with **Open** and **Show in folder** buttons;
   - the error text.
   - PDF also has a round accent **+** button (corner radius 24) for adding more, stacked above
     the InfoBars so an open bar pushes it up instead of covering its close button.

**Section headers** (Slideshow's SLIDES/AUDIO, and the About dialog):
- SemiBold text in `TextFillColorSecondaryBrush`, with the capitals typed into the string.
- A 1 px `Rectangle` in `AppPanelBorderBrush` fills the rest of the line, 12 px from the text.

**Tiles over images:**
- Use `IconButtonStyle` for their buttons; it has no hover states, so the buttons stay legible
  over busy pictures.
- Show and hide the tile's buttons from `PointerEntered`/`Exited` on the tile's root, not
  per button, to avoid flicker.
- A double-tap handler on the tile must ignore taps that started inside a button.

## Theme

- **Follow the Windows theme.** Never set `RequestedTheme`.
- **Merge the shared resources** in `App.xaml`, in this order: `XamlControlsResources`, then
  Bureau.Common's `Themes/Palette.xaml` and `Themes/Styles.xaml`.
- **Title bar:** call `TitleBarTheme.Follow(window, rootGrid)` once, so the title bar follows
  live theme changes.
- **Window icon:** call `AppWindow.SetIcon("Assets\\<App>.ico")`, with the `.ico` copied to the
  output folder. The manifest logos don't set the running window's icon.
- **Colour:** use the `App*` palette brushes (`AppCanvasBackgroundBrush`, `AppPanel*`,
  `AppToolbarButton*`, `AppThumbnailEdgeBrush`) rather than literal colours.
  - New brushes go in Bureau.Common's palette, with Light and Dark values.
  - Each app's own colour lives in its icon and Store assets, not in the window
    (`family-guide.md` §4).
- **One accent control per surface.** In the toolbar that is the primary action; in a dialog,
  its default button.

## The About dialog

Use Bureau.Common's `AboutDialog`; don't build one. The app sets four things:
- **`ProductName`**, the Store name, which is not localized;
- **`Description`**, one localized line;
- **`LogDirectoryPath`**;
- **`ThirdPartyNotices`**, which lists every bundled package with its copyright line and
  licence text.

Check each package's real upstream LICENSE file. A nuspec's `licenseUrl` can be stale: Win2D's
pointed at a dead page but the project is MIT.

Only one `ContentDialog` can be open per window, so `Hide()` the About dialog before showing
any other dialog.

## Behaviour

**In both apps:**
- **Loading:** pages or slides load in natural filename order (IMG_2 before IMG_10). Sort can
  change it to date taken or date modified, or reverse it, and the last choice is remembered.
  Thumbnails decode at most 4 at a time.
- **Rotation:** EXIF rotation becomes the item's starting rotation. Rotation is applied in
  exactly one place (a transform), never baked into decoded pixels as well.
- **Undo:** 20 steps. A sort, append or multi-item edit is a single step.
- **Keyboard:**
  - Ctrl+Z undo, Delete remove, R rotate clockwise (Shift+R anticlockwise);
  - Ctrl+←/→ moves the selection, Ctrl+A selects all;
  - in the preview overlay, ←/→ steps and Esc closes.
  - Wire keys with `AddHandler(KeyDownEvent, …, handledEventsToo: true)`, because GridView
    swallows some keys first.
- **File pickers:**
  - Each picker gets its own `SettingsIdentifier`, so Windows remembers where the user last
    was.
  - Never derive a suggested file name from a folder name: the Save dialog then opens that
    folder instead of saving. Use a date stamp.
- **Bad files:** a file that can't be read becomes an error item with a reason, never a crash.
  - A missing codec (HEIC, HEIF, WEBP, RAW) names what to install and links to
    `ms-windows-store://assoc/?FileExt=<ext>`.
  - Files skipped at launch are listed in the Warning InfoBar.
- **Local diagnostics:** an unhandled-exception handler logs the error and keeps the window
  alive. The log is a daily file, the newest 14 are kept, it is never sent anywhere, and About
  → Open logs folder opens it.
- **Rating prompt:** `RatingPrompt.RequestOnceAsync` is called only after a save the user
  started that had no errors and no skipped files.

**So far only in ClickTo: PDF; bring these to the others:**
- **Enter** anywhere in the window runs the primary action.
- **Closing with unsaved changes** asks Save / Don't save / Cancel. Handle
  `AppWindow.Closing`, cancel it, show the dialog, then close.
- **The window title** shows the source folder first ("Holiday — ClickTo: PDF"), so several
  windows can be told apart. The apps are multi-instance: each right-click opens a new window.
- **Saving writes a sibling temp file**, then moves it over the target, so a cancelled or
  failed save never damages an existing file. It also removes the empty placeholder file the
  Save picker creates when a save fails.

**Data folders (both apps, `AppDataFolders`):**
- When packaged, settings, logs and temp files go to `ApplicationData` (LocalState,
  TempState), which Windows removes on uninstall. When unpackaged, they go to plain folders.
- Raw `%LOCALAPPDATA%` is **not** redirected for a packaged full-trust app and survives an
  uninstall.
- ClickTo: PDF used raw `%LOCALAPPDATA%` until 1.0.2. Its first packaged launch now moves the
  old settings across and deletes the old folder.

## Shell extension

- **C++ WRL `IExplorerCommand`,** registered through the manifest: a `com:SurrogateServer` and
  `desktop5:ItemType` entries for `*` and `Directory`. It must never throw; every method
  catches and degrades to hidden.
- **`GetState` must return fast:** show the command if any selected item is usable, without
  scanning folder contents.
- **`Invoke`:**
  - Expand folders one level deep.
  - Write the paths to `%LOCALAPPDATA%\Temp\<AppCodeName>\{guid}.list` (and a `.skipped` file)
    as UTF-8, one per line.
  - Launch with `--list <file> [--skipped <file>]`. Never put paths on the command line.
  - The app deletes both files after reading them.
- **Activation:**
  - Packaged: `IApplicationActivationManager` with the AUMID, after
    `CoAllowSetForegroundWindow`, or the window opens behind Explorer.
  - Unpackaged dev loop: `ShellExecute` on the exe beside the DLL.
- **Menu text:**
  - PDF: "Combine to PDF", or "Convert to PDF" for one item.
  - Slideshow: "Create slideshow", one fixed title, and it only shows for folders that may
    contain a supported file (`FolderMayContainSupportedFile`).
  - **Start new apps from Slideshow's extension.**
- **Keep the supported-extension list in step:** one copy in C++ and one in C#. A unit test
  fails if they differ (`SupportedExtensionsSyncTests` in PDF).

## Localization

Every app is built ready for other languages, but all ship English only.
- **Every user-facing string goes in `Strings/en-us/Resources.resw`,** from the first window.
  That includes tooltips and `AutomationProperties.Name`.
  - In XAML, use `x:Uid` keys with the property suffix (`Key.Text`, `Key.Content`); a bare key
    renders blank with no error.
  - Attached properties use the qualified form:
    `Key.[using:Microsoft.UI.Xaml.Automation]AutomationProperties.Name`.
  - In code, use `Microsoft.Windows.ApplicationModel.Resources.ResourceLoader`, not the old UWP
    one, which fails when unpackaged.
  - Give the csproj `<PRIResource Include="Strings\**\*.resw" />`; it isn't included by
    default.
- **Not localized:** product names and Store names.
- **Icon-only buttons** must have an `AutomationProperties.Name` (from resw), which is also
  their screen-reader label.
- **Adding a language later:**
  - Copy each `.resw` (the app's *and* Bureau.Common's) to `Strings/<lang>/` and translate.
  - Add `<Resource Language="<lang>"/>` to the manifest.
  - Translate the Store listing.
- **Not decided yet:** how translations get made and checked. Decide that once for the family,
  not per app.

## Release notes

Every app keeps a user-facing `RELEASE_NOTES.md` at the repo root (see ClickTo: PDF's):
- **Format:** one `## <version> — <date>` section per release, newest first. Use
  `## <version> — unreleased` until it ships, then put the real date in.
- **Grouping:** under **Fixes** and **Improvements**. The first release is a single list
  headed "First release on the Microsoft Store."
- **Write for users, not developers:** what changed for them, in plain words, with no class
  names or commit hashes. These notes are the source for the Store's "What's new" text.
- **Add the entry in the same commit as the change,** not at release time. By release time the
  details are forgotten.

## Code style

The C# and C++ conventions (Allman braces, 4-space indent, comments that explain why) are in
`family-context.md` → "Code style". General code standards (naming, function splitting, comments,
tests, etc.) load from user scope; each app's `CLAUDE.md` keeps only repo-specific additions
(sibling repos to search, the jscpd command).
