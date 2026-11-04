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
     then Bureau.Common's **? `HelpButton`**, then the **ⓘ About button** at the far right. The
     About button uses `IconButtonStyle` and glyph `E946`; `HelpButton` draws itself to match
     (see "Help" below).
   - The primary action is the only `AccentButtonStyle` button in the toolbar: Save in PDF,
     Play in Slideshow.
   - **A `SplitButton`'s main part does its default action,** and its tooltip names that action.
     The arrow opens the full list. Slideshow: Save saves a video; Sort sorts again by the order
     chosen last (by name until one is chosen).
2. **Options panel**, collapsed by default. Hand-rolled, not an `Expander`: a `Button` header
   with a chevron (glyph `E70D`) and a `Border` body. Both use `AppPanelBackgroundBrush` and
   `AppPanelBorderBrush`, with corner radius 4.
3. **Progress row** for long operations: a `ProgressBar` and Cancel, collapsed when idle.
4. **Content area**, filling the rest. Its **empty state** is centred:
   - a 48 px glyph and one line of text, both in `TextFillColorSecondaryBrush`;
   - one accent button ("Choose images…", "Choose a folder…").
5. **Message bar**: Bureau.Common's `Messages/MessageBar`, overlaid on the bottom of the
   content rather than in a grid row, so the content never shifts when a message appears. Give
   it `VerticalAlignment="Bottom"` and `Margin="12,8"`.
   - **Every message goes through it: never loose text, never an app's own `InfoBar`.** Saved,
     skipped, copied and errors alike, so every app shows them the same way.
   - `Messages.Show(key, MessageSeverity.Warning, text, actions...)` adds a row with an icon for
     its type, the text and any buttons (`MessageAction`); a row already showing with the same
     key is replaced in place. `Messages.Close(key)` closes one row; each row also has its own
     close button. The bar hides when it has no rows.
   - Use one key per kind of message ("skipped", "saved", "error"), so a second error replaces
     the first rather than piling up. Write each message as a whole sentence: rows have no title.
   - **Skipped wording, never "(s)":** one item reads "Skipped notes.txt"; several read "2 files
     skipped: a.txt, b.png". A lone duplicate reads "Skipped report.docx: already added"; in a
     list, each duplicate is "already added: report.docx". Use separate resw strings for one and
     for many, never "(s)" or plurals built in code. (Decided by Gavin, 2026-10-29. First in
     ClickTo: Speech 0.7.14; ClickTo: Images follows it from 0.7.6, and its export warning from 0.7.7.)
   - The success message after a save carries **Open** and **Show in folder** actions.
6. **Add button**: every list that takes files gets Bureau.Common's `Messages/AddButton`, the
   round accent **+**, and drag-and-drop of those files onto the window.
   - **Adding never replaces.** The +, the empty state's choose button and a drop all add to
     what is loaded, after it, keeping its edits.
   - **Duplicates are skipped, with a message:** a file already loaded (same full path, ignoring
     case) isn't added again, and the skipped row lists it ("already added: report.pdf"). Never
     silently: the user should know why nothing appeared. (Decided by Gavin for every app, 0.7.4.)
     - A duplicate skip doesn't hold back the rating prompt (see Behaviour → Rating prompt).
     - **Exception: ClickTo: Slideshow allows repeats.** The same photo or music track twice in
       a show can be deliberate (a photo that opens and closes it, a track played again), so
       Slideshow adds a repeat as a new item and says nothing. It is the family's only
       exception, and on purpose: don't "fix" it to skip duplicates.
   - **Folders expand one level, like the shell menu:** a dropped or added folder gives the
     supported files directly inside it. Its other files go to the skipped row, subfolders are
     ignored (not listed as skipped), and a folder with nothing usable directly inside is skipped
     by its own name. Mirror the app's own shell extension so every route agrees.
   - Dropped files the app can't take go to the skipped row of the message bar, as at launch.
   - Hidden on the empty state, which has its own choose button; shown once anything is loaded.
   - **It sits above the message bar, never under it.** Place it where it rests with no message
     (bottom-right of its list; `Margin="0,0,24,8"` clears a full-width list's scroll bar,
     `Margin="0,0,12,8"` a file-list column's) and set
     `KeepAbove="{x:Bind Messages}"`. When a message would cover it, it rises to 8 px above the
     bar and settles back when the bar closes. Because it measures the bar rather than sharing a
     stack with it, it works over one panel (Speech's Documents column) as well as over the
     whole window. Declare it before the bar in XAML.
   - Give it its own tooltip and name through `x:Uid` ("Add PDFs"); the default is "Add files".
   - First in ClickTo: Images 0.7.3; PDF's own hand-built + predates it.
7. **File list on the left** for apps whose files each hold a lot of content (Speech's documents,
   Images' PDFs). Once anything is loaded, the content area splits into a fixed 340 px column
   holding the file list and the content on the right; the empty state stays as in item 4, with
   no list. Apps whose files are the content (PDF's and Slideshow's tiles) keep one grid.
   - The list sits under a section header ("DOCUMENTS", "PDFS") and is a `ListView` with
     `CanReorderItems`. Each row is a tile-coloured card (`AppTileBackgroundBrush`, corner radius
     6): a drag handle (glyph `E76F`), the file name in SemiBold, a detail line in
     `TextFillColorSecondaryBrush`, and a remove ✕ (`IconButtonStyle`, glyph `E711`).
   - Dragging a row reorders the files and whatever depends on their order (Images' grid
     sections and " (2)" naming). Reorder and remove are undo steps.
   - **The shared + sits at the bottom-right of the list,** not over the content, and still
     rises above the message bar, which spans the whole window. Give the list enough bottom
     padding that its last row can scroll clear of the +.
   - The list itself isn't shared: the apps' rows differ (Speech shows a format badge).
   - First in ClickTo: Speech; Images 0.7.4 follows it.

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

## Help

Every app ships offline Help: the **?** button beside About and **F1**, both opening Bureau.Common's
`Help/HelpWindow`. Its topics are listed on the left and the chosen one's text shows on the right.
It is a separate window, not a dialog, so it can stay open beside the app while the user works.
(Decided by Gavin for every app; first in ClickTo: Slideshow 1.0.2.)

**Adopting it:**
- In the toolbar, put `<help:HelpButton Click="HelpButton_Click"/>` just before the About
  button (`xmlns:help="using:Bureau.Common.Help"`). It brings its own glyph (`E9CE`), style,
  tooltip and screen-reader name ("Help (F1)").
- Keep the topic keys in a small public static class of their own (Slideshow's `HelpTopicKeys`),
  not on the window class, so a test can read them without starting WinUI.
- Show it from one method that both the button and F1 call:
  ```csharp
  private void ShowHelp() => HelpWindow.Show(
      this,
      ResourceLoader.GetString("WindowTitle"),    // the product name; the title reads "<name> Help"
      HelpTopics.Load(ResourceLoader.GetString, HelpTopicKeys.InOrder));
  ```
- After `InitializeComponent`, call `HelpKey.Attach(RootGrid, ShowHelp)` on the **main window
  only**.

**Topics:**
- Every topic is two strings in the **app's own** `Strings/en-us/Resources.resw`:
  `<Key>Title` and `<Key>Body` (for example `HelpGettingStartedTitle`). The list shows them in
  the order of the keys passed in. Bureau.Common's resw holds only the window's chrome.
- Bodies are plain text. Line breaks are kept, and a blank line separates paragraphs. No links:
  Help never opens a browser or anything online.
- **Keyboard shortcuts go in a table,** written as `keys | action` lines (space, bar, space).
  The text line directly above a run of rows, with no blank line between, is that group's
  heading; leave a blank line before the next group. The window shows the keys as key caps in
  one column, aligned across the whole topic, and a screen reader reads each row as "keys,
  action". A bar without the spaces round it stays prose.
  ```
  In the editor
  F1 | Open Help
  Ctrl+Z | Undo

  While playing fullscreen
  Space | Pause or resume
  ```
- **Alternative keys are joined with "or":** `Ctrl+Up or Ctrl+Down | Move up or down`, never
  `Ctrl+Up, Ctrl+Down`. A row is read as "keys, action", so a comma inside the keys runs into
  the action for a screen reader. (ClickTo: Speech 0.7.22.)
- **End the table with the Help window's own key,** since the window closes on Esc and nothing
  else tells the user:
  ```
  In the Help window
  Esc | Close Help
  ```
- A topic with either string missing is left out, rather than shown as a blank page. Each app
  keeps a test that loads its keys against its resw and expects every topic back
  (`HelpTopicKeysTests` in Slideshow), so a mistyped key fails the build instead of vanishing.
- Write for users, in the same plain words as the release notes. Keep the topic list in the
  app's PROGRESS, one task per topic.

**Behaviour:**
- One Help window per app process. Pressing ? or F1 again brings it back to the front instead
  of opening another. It closes when its owner window closes, so it never keeps the app running
  alone. Esc closes it.
- **F1 belongs to the main window only.** A window where a key press must not interrupt
  anything (Slideshow's fullscreen player) gets no `HelpKey` (decided by Gavin, 2026-10-28).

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
  - Files skipped at launch are listed in a Warning row of the message bar.
- **Same-named sources into one folder:** when two source files with the same name (from
  different folders) would write into one output folder, tell them apart the way Explorer does:
  the first keeps its name, the second gets " (2)", the third " (3)", in load order. If outputs
  still clash, the message must only suggest a fix that would actually work for the pair that
  clashes: "add {name}" is no help when the names are already the same. (ClickTo: Images 0.7.1.)
- **Local diagnostics:** an unhandled-exception handler logs the error and keeps the window
  alive. The log is a daily file, the newest 14 are kept, it is never sent anywhere, and About
  → Open logs folder opens it.
- **Rating prompt:** `RatingPrompt.RequestOnceAsync` is called only after a save the user
  started, and only if nothing has gone wrong this session.
  - **Rejecting an unsupported file is not an error.** A skipped unsupported file (notes.txt in
    an image app) doesn't hold the prompt back: the app never claimed to take it.
  - **An unreadable file and any other error do.** A file of a supported type that couldn't be
    opened (corrupt, missing, a codec not installed), or a failed load or save, holds the prompt
    back for the rest of the session, even after a later clean add or a cleared message.
  - An "already added" duplicate doesn't count either: it isn't a failure.
  - (Decided by Gavin, 2026-10-31, replacing the 2026-10-29 rule that also counted skipped
    unsupported files. Slideshow follows it from 1.0.2 (`MainViewModel.HadProblemThisSession`);
    PDF 1.0.3, Images and Speech are being changed to match. Slideshow allows repeats, so has no
    duplicate skips.)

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
  - Speech: "Convert to audio or read aloud", one fixed title for one document or many.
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
