# Lessons learned across the ClickTo apps

Traps hit for real while building ClickTo: PDF and ClickTo: Slideshow, with the fix that
worked. Read the section for the work at hand before starting it. When a new one turns up in
any app, add it here (see `family-context.md`).

## Diagnosing a WinUI app that crashes or vanishes

- **Check the event log first:**
  `Get-WinEvent -FilterHashtable @{LogName='Application'} -MaxEvents 5`, filtered by provider.
  - **"Application Error"** gives a native crash: module, code and offset.
  - **".NET Runtime"** gives a managed exception with its stack.
  - **"Windows App Runtime"** gives a bootstrap failure as plain text.
- **`0xc000027b` in `Microsoft.UI.Xaml.dll`** is a stowed exception: something threw inside
  XAML. Causes seen so far:
  - `XamlControlsResources` not merged in `App.xaml`, so any `ThemeResource` lookup fails.
  - `ProgressRing` inside a virtualized `GridView` item template. Use a "Loading…" TextBlock.
  - A handler fired during `InitializeComponent()` (for example `ComboBox SelectedIndex="0"` →
    `SelectionChanged`) touching a field not yet assigned. Null-guard it.
  - A `StaticResource` used outside the subtree whose `.Resources` defines it.
  - An exception escaping a fire-and-forget call in a constructor (for example
    `Directory.EnumerateFiles` on a missing folder, which throws immediately, not lazily).
  - Self-contained Windows App SDK in a packaged build (see Packaging).
- **Find the cause by bisection:** remove the newest XAML first, then add pieces back one at a
  time, instead of auditing the whole file.
- **If an unrelated WinUI app (Windows Terminal) also fails to start,** the session's Windows
  App Runtime state is broken. Reboot; don't debug the code.
- **A launch that fails before the window exists leaves a headless process.** The
  unhandled-exception handler sets `Handled = true` to keep the window alive, but with no window
  there is nothing for the user to close. When the handler finds no window yet, call `Exit()`.
  ClickTo: Images and ClickTo: Speech do this; ClickTo: Slideshow doesn't yet.
- **`0xc0000005` in `Windows.ApplicationModel.Store.dll` straight after a save** is the Store
  rating prompt. `StoreContext.RequestRateAndReviewAppAsync` kills a sideloaded,
  developer-signed package outright (ClickTo: Images 0.7, before its first Store release), and
  no `catch` can stop a native access violation. `RatingPrompt` now returns early unless
  `Package.Current.SignatureKind` is `Store`, so a local test build never shows the prompt;
  only a Store install can show that it still works.

## WinUI controls and theming

- **Some controls ignore an instance `Background`/`BorderBrush`:** `ComboBox`, `Expander`,
  `NumberBox` and `TextBox` when focused. Their template reads named theme keys instead.
  - `ComboBox` and text controls: override the keys in the palette's ThemeDictionaries
    (Bureau.Common `Palette.xaml` already does this).
  - `Expander`: overrides had no effect in this SDK build, so hand-roll it from a `Button` and
    a `Border`.
  - Don't spend a second attempt guessing key names.
- **`Button`'s PointerOver state replaces a custom `Background`** and becomes unreadable over
  images. Use `IconButtonStyle`, which has no visual states.
- **The DWM title bar doesn't follow the app's theme.** It needs `DWMWA_USE_IMMERSIVE_DARK_MODE`
  (Bureau.Common `TitleBarTheme`).
- **There are three icon slots and each needs its own wiring:**
  - manifest logos for Start and the taskbar;
  - `<ApplicationIcon>` for the exe's own icon;
  - `AppWindow.SetIcon()` at runtime for the title bar, with a real `.ico` beside the exe.
- **`ContentDialog` doesn't scroll its content.** Its template's ScrollViewer has vertical
  scrolling disabled and clips. Wrap tall content in your own `ScrollViewer` without a
  `MaxHeight`. Its usable width is about 496 px: 480 fits, 500 clipped.
- **Only one `ContentDialog` can be open per window,** and `ShowAsync` throws if another is.
  - When a dialog can arrive unasked (a password prompt during a load), make every dialog wait
    its turn on one `SemaphoreSlim` instead of hiding the one the user is answering.
  - About is the exception: it only shows information, so hide it to make way.
  - The first load can start in the window's constructor, before `XamlRoot` exists, so wait for
    the root's `Loaded` first, and show nothing once the window has closed.
  (ClickTo: Images and ClickTo: Speech, 2026-11-09.)
- **With nothing focused, WinUI puts focus on the first tab stop** when a `ContentDialog`
  closes, when the window is activated again (a file picker, the Help window, minimise and
  restore, Alt-Tab), and when the focused control is disabled or removed (Save and Cancel
  during a save, a message's Close button, the last list row, the empty state's button).
  - Until the user touches a window, `FocusManager.GetFocusedElement` is null and keys arrive
    from the root grid, so window-level Enter and Space rules work. Afterwards focus sits on
    Undo or Help, and Enter presses that button instead.
  - Fix: give the root grid focus with `IsTabStop = true; Focus(FocusState.Programmatic);
    IsTabStop = false` (no rectangle, no invisible tab stop). Do it after a dialog if nothing
    was focused before it, and in `Window.Activated` if nothing was focused when the window
    was deactivated. Do it before removing the focused control, or as focus leaves it. After a
    save, put focus back on the control that had it.
  - Speech does all of this; Images focuses the root grid at load.
  - Test with real key presses: screenshots and unit tests can't catch it.
  (ClickTo: Speech and ClickTo: Images, 2026-11-09.)
- **`ColorPicker`** in this SDK has no palette support (`IsColorPaletteVisible` does nothing).
  Slideshow hand-rolled swatches.
- **Win2D's XAML controls** (`CanvasAnimatedControl`, `CanvasControl`) don't compile in these
  apps, from Win2D 1.2.0 through 1.4.0. Off-screen `CanvasRenderTarget` rendering works:
  Slideshow shows its frames through a `WriteableBitmap` on a plain `Image`.
- **Routed events bubble through buttons:**
  - `DoubleTapped` on a container fires for two quick clicks on a child `Button`. Check
    `OriginalSource` for a Button ancestor.
  - `GridView` marks some keys handled before a `KeyDown` handler sees them (Enter,
    Ctrl+arrows). Even a `KeyboardAccelerator` loses. Use
    `AddHandler(KeyDownEvent, …, handledEventsToo: true)`.
- **A second top-level `Window` needs its own setup** (found building Help, 2026-10-30):
  - `TitleBarTheme.Follow` and the icon, like the main window. A new window has the generic
    icon; Help copies the owner's with `WM_GETICON` and `AppWindow.SetIcon(IconId)`.
  - `AppWindow.Resize` takes physical pixels. Its own `XamlRoot` doesn't exist before it is
    shown, so scale by the owner's `Content.XamlRoot.RasterizationScale`.
  - Close it from the owner's `Closed`: the process lives until its last window closes.
- **A `KeyboardAccelerator` on the main window's root grid** reaches F1 even with focus in the
  slides `GridView` (unlike Enter and Ctrl+arrows: see the GridView note above). Checked in Slideshow, 2026-10-30.
- **A `KeyboardAccelerator` brings an automatic tooltip naming its key.** A stray "Esc" tooltip
  showed over a topic in the Help window's list (2026-10-31), from the Esc accelerator on its
  root grid. Setting `KeyboardAcceleratorPlacementMode="Hidden"` on the element that owns the
  accelerator removed it (confirmed by Gavin hovering in the installed build, 2026-10-31), and
  the key still works. `HelpKey` does this for F1. The tooltip needs a real pointer hover, so
  automation can't reproduce it.
- **An editor-wide shortcut (Ctrl+Z) handled in a `GridView`'s `KeyDown`** only fires while a
  tile has focus. Put it on the root instead: a `KeyboardAccelerator`, or `AddHandler` with
  `handledEventsToo`. In its handler, leave the key alone when a `TextBox` has focus (a
  `NumberBox` holds one), so Ctrl+Z still undoes typing there. (ClickTo: Slideshow, 2026-11-04.)
- **A `SplitButton`'s main part needs its own `Click` handler.** Without one, clicking it does
  nothing and only the arrow works. Slideshow shipped 1.0.0 with this on both Save and Sort.
- **List drag-reorder arrives as Remove then Insert, never Move.** When a `ListView` or
  `GridView` reorders an `ObservableCollection`, undo tracking that waits for
  `NotifyCollectionChangedAction.Move` records nothing. `DragItemsStarting` isn't a safe
  substitute either, because a list without `CanDragItems` doesn't raise it. Record the undo step
  from the Remove: the order before the drag is the list as it is then, with the removed item
  put back at `OldStartingIndex`. (ClickTo: Slideshow and ClickTo: PDF, 2026-11-04.)
- **`x:Bind` with a `Converter` doesn't compile** when the code-behind root is a `Window`. Use
  `{Binding}` there.
- **Name a list item at its `DataTemplate`'s root.** Without `AutomationProperties.Name` on the
  root element, a `ListViewItem` or `ComboBoxItem` is announced by its class name
  (`MyApp.ViewModels.DocumentItem`), and UI Automation can't find it by name. A name on an inner
  element doesn't reach the item.
- **Code after `await`, in a method started on the UI thread, resumes on the UI thread.** The
  generated `Main` installs `DispatcherQueueSynchronizationContext`, so there's no need to
  dispatch back.
- **`SemaphoreSlim.WaitAsync(token)` can still hand the turn to a waiter just cancelled** when a
  `Release` follows the cancel closely. Check the token again once the turn is held. A test
  caught this in Speech's password prompt queue. (ClickTo: Speech, 2026-11-09.)
- **`ItemsRepeater` with `StackLayout` can hit a layout cycle on a long list of uneven items.**
  Speech's text pane (one item per paragraph, 29,066 for a long book) froze when the scroll bar
  thumb was dragged into text not yet measured.
  - Cause: `StackLayout` re-estimates every unmeasured item from the average height measured so
    far. With one-line items next to tall ones, the estimate moved on every pass and the extent
    never settled, so XAML threw `LayoutCycleException`. Turning off scroll anchoring and
    stretching the repeater made no difference; fixed-height items did.
  - Fix: a custom `VirtualizingLayout` that places each item at the sum of the heights above it,
    each estimated (from its text length) until measured and then kept. Measuring the items in
    view then moves only those below them.
  - **A handled `LayoutCycleException` can't be recovered from.** Once it is raised and the
    unhandled-exception handler sets `Handled`, WinUI never lays out or draws that thread's
    windows again. The window still answers messages, so it looks like a hang, not a crash.
    Nothing tried in the process brought it back: re-creating the layout and items, emptying
    the repeater, setting `Window.Content` to null and back, maximise and restore, a second
    window on the same thread. So prevent the cycle: Speech counts the layout's measure passes
    in a round and, past 50 (WinUI gives up at 250), stops moving items until the round ends.
  - `Window.Content` set to null and back also left the window with no UI Automation tree, so
    its close prompt never appeared and the window couldn't be closed gracefully.
  (ClickTo: Speech, 2026-11-13: `Layout/BlockStackLayout`, `BlockOffsets`, `LayoutRoundPasses`.)

## Strings and resources

- **`x:Uid` keys need the property suffix** (`.Text`, `.Content`). A bare key renders blank with
  no error. In a screenshot, blank and missing look the same, so check through UI Automation
  by position, not by name.
- **`.resw` isn't picked up by default.** Add `<PRIResource Include="Strings\**\*.resw" />` or
  every lookup silently misses.
- **To see what reached the PRI,** run `makepri.exe dump /if <App>.pri /of dump.xml /dt
  detailed` (Windows SDK, `…\Windows Kits\10\bin\<ver>\x64\`) against the wapproj's output. A
  key being present doesn't prove it renders: check the running app too.
- **A class library's strings sit under its own resource map** (`<Library>/Resources`). Its
  code must use the two-argument `ResourceLoader` constructor. Its XAML `x:Uid` needs no
  prefix.
- **A static `ResourceLoader` field breaks unit tests for the whole class:** it throws under
  the test host, and C# runs all static initializers together. Put pure, testable logic in its
  own static class.
- **Reported versions are often wrong:**
  - The Windows App SDK version can't be read at runtime; `Microsoft.UI.Xaml`'s assembly
    version is stuck. Keep a hand-maintained constant (`ProblemReport.WindowsAppSdkVersion`).
  - The app version must come from the entry assembly. In a library, `GetExecutingAssembly()`
    returns the library.
- **Release builds embed every `.xbf` in `resources.pri`,** so missing `.xbf` files in a
  Release MSIX are normal.

## Images

- **Decode with `ExifOrientationMode.IgnoreExifOrientation`** wherever the app applies rotation
  itself; otherwise EXIF rotation happens twice. Mirrored EXIF values (2, 4, 5, 7) are treated
  as unrotated.
- **The WinRT JPEG encoder accepts only `Bgra8`.** For greyscale, convert to Gray8 and back.
- **Missing optional codecs fail with `0x88982F50`** (`WINCODEC_ERR_COMPONENTNOTFOUND`). HEIC
  needs two Store packages (HEIF Image Extensions *and* an HEVC decoder); WEBP needs one.

## Files, pickers and data

- **The Save picker creates an empty file the moment a location is picked.** Remove it if the
  save fails or is cancelled, but only if it's still empty.
- **A suggested file name that matches a visible folder name** makes the Save dialog open that
  folder instead of saving. Use date stamps.
- **`%LOCALAPPDATA%` is not redirected for a packaged full-trust app** and survives uninstall.
  This was verified in both apps. Use `ApplicationData` when packaged (`AppDataFolders` in each
  app). An app that already shipped with the raw path needs a one-time move on first launch
  (ClickTo: PDF 1.0.2 has one).
- **`Remove-AppxPackage` deletes the package's `LocalState`.** It doesn't touch raw
  `%LOCALAPPDATA%`.
- **`File.GetLastWriteTimeUtc` throws on a malformed path** (`IOException`), though it returns a
  default date for a missing file. A path typed on a command line can be malformed, so an item
  constructor that reads the date unguarded ends the launch instead of making an error item.
  ClickTo: Slideshow's `SlideItem` constructor has this unguarded call.
- **`StorageFile.GetFileFromPathAsync` with a relative path** throws `ArgumentException` "path
  too long ... maximum length of -17xxxxxxxx", which points nowhere near the cause. Always pass
  an absolute path.
- **Decoding audio to WAV with `MediaTranscoder`:** `MediaEncodingProfile.CreateWav(High)` with
  `ChannelCount = 1` fails at prepare with `FailureReason.Unknown`. The default profile (48 kHz
  stereo) works; downmix afterwards.

## Packaging (MSIX) and deployment

These form one chain; each fix's symptom led to the next.
1. **Set `WindowsAppSDKSelfContained` to `false` explicitly.** Leaving it out means true, and
   the packaged app crashes with `0xc000027b`.
2. **Framework-dependent mode needs** a `PackageReference` to `Microsoft.WindowsAppSDK.Runtime`
   at the same version.
3. **`WindowsPackageType=None`** (kept for the `dotnet run` loop) turns on the unpackaged
   bootstrapper, and the packaged app then exits silently. Set
   `WindowsAppSdkBootstrapInitialize=false` in the wapproj's publish profile (`win-x64.pubxml`).
4. **The manifest needs a `PackageDependency`** on `Microsoft.WindowsAppRuntime.2`, or startup
   fails with `REGDB_E_CLASSNOTREG`.

Also:
- **The wapproj puts each project in its own subfolder** of the package, not one flat folder.
  The manifest's `com:Class Path` and the shell extension's exe lookup must include the
  subfolder.
- **`Add-AppxPackage` refuses the same version with different contents** (`0x80073CFB`), and
  `-ForceUpdateFromAnyVersion` doesn't help. Bump the version, or `Remove-AppxPackage` then
  `Add-AppxPackage`.
  - Check the *installed* version with `Get-AppxPackage`; it can be ahead of git.
  - The usual culprit is a spike or earlier build left installed. The error names neither fact.
- **`0x80073D02` naming unrelated running apps** is a false alarm caused by passing VCLibs as a
  dependency. Drop it. Never close the user's apps to get past it.
- **`Add-AppxPackage -Register <loose>\AppxManifest.xml`** installs without signing: a quick
  "does it work packaged" check.
- **A signed install needs the dev cert in `LocalMachine\TrustedPeople`,** which needs
  elevation. The Claude session isn't elevated, so hand that one command to the user. The cert
  password is not kept in this repo.
- **One dev certificate covers the whole family.** Every app is published under the same
  Publisher (`CN=6ACAA7C7-…`), and MSIX signing only requires the certificate's Subject to match
  the manifest's Publisher — so there is nothing app-specific about it. Don't create one per app:
  that just leaves several certs with identical Subjects and no way to tell them apart.
- **If the `.pfx` has a password,** the build can't use it unquestioned and the password must not
  go in the repo. Import the cert into `CurrentUser\My` and sign by thumbprint instead
  (`build.ps1 -CertificateThumbprint <hash>`). Find it with
  `Get-ChildItem Cert:\CurrentUser\My | Where-Object Subject -match '6ACAA7C7'`.

## Shell extension

- **Register for every item and decide in `GetState`.** A verb registered per file type is
  dropped by Explorer for mixed selections before `GetState` runs. Use `ItemType Type="*"` plus
  `Type="Directory"`.
  - `Directory` is only valid under the `desktop5` schema, not `desktop4`.
- **A packaged full-trust exe can't be started with `ShellExecute`** (`ERROR_NOT_SUPPORTED`).
  Activate it by AUMID through `IApplicationActivationManager`, after
  `CoAllowSetForegroundWindow`, or it opens behind Explorer.
- **A stale `regsvr32` (HKCU) registration of the same CLSID hides the packaged one.**
  `regsvr32 /u` the dev DLL before testing an installed MSIX.
- **"The menu does nothing":** check these in order.
  1. Was a `.list` file written to `%LOCALAPPDATA%\Temp\<AppCodeName>\`? That shows `Invoke`
     ran.
  2. The event log (see the top of this file).
  3. Start the app directly, outside Explorer: the exe when unpackaged,
     `shell:AppsFolder\<AUMID>` when packaged.

  This separates a shell-extension problem from an app problem.
- **Testing it:**
  - Call the COM object directly from a small C# harness (`CoCreateInstance`, then
    `GetTitle`/`GetState`/`Invoke`); that beats clicking Explorer menus. It works only against
    an HKCU dev registration, not a packaged one (`REGDB_E_CLASSNOTREG`).
  - Declare `IShellItemArray` as a real `[ComImport]` interface, not `object`.
  - **To confirm a packaged verb appears** without touching Explorer's window, ask the shell:
    `Shell.Application` → `NameSpace(folder).ParseName(file).Verbs()` lists it (its `GetState`
    runs), headlessly, against the installed package.
- **Rebuilding the DLL while Explorer has it loaded** fails with `LNK1168`. Restarting Explorer
  is fine.

## Build toolchain

- **`.csproj` projects build with `dotnet`.** The `.vcxproj` and `.wapproj` need VS2022's own
  `MSBuild.exe` (`…\2022\Community\MSBuild\Current\Bin\MSBuild.exe`).
- **Never run `-t:Restore` on the wapproj** (`NU1201`).
- **The wapproj build doesn't restore the vcxproj's `PackageReference`s** (WIL), so the shell
  extension fails with `C1083` on `wil/resource.h`. Restore the vcxproj on its own first; still
  never the wapproj.
- **`error NETSDK1047` from the wapproj build is harmless** if the `… -> ….msix` line appears.
  It comes back after a plain `dotnet build`; `dotnet restore <App>.csproj -r win-x64` before
  MSBuild avoids it.
- **In Git Bash,** use `-p:`/`-t:` switches, not `/p:` (path conversion mangles them), or set
  `MSYS_NO_PATHCONV=1`.
- **Windows paths through the Bash tool get mangled:** quoted paths with spaces fail, and
  unquoted backslashes are eaten. Launch apps with arguments from the PowerShell tool instead,
  passing each argument as a separate array element to `Start-Process -ArgumentList`.
- **`error C1853` after a VS update** means stale precompiled headers. `/t:Clean` the vcxproj.
- **A Release MSIX** lands in `AppPackages\<Package>_<ver>_x64_Test\`. Upload only the `.msix`
  to Partner Center, which re-signs it.
- **Line endings:** repo files are LF. Python text-mode writes on Windows, and PowerShell
  `Get-Content | Set-Content`, turn them into CRLF and the diff into a whole-file rewrite. Use
  the Edit tool, or `newline=""`, and check `git diff --stat`.
- **`\uXXXX` escapes in C# source become the literal character** when written through the
  Edit/Write tools or a Python heredoc: an invisible soft hyphen, or a private-use icon glyph.
  After writing one, check with `grep -nP "[^\x00-\x7F]"`. Repairing with GNU `sed` has its own
  trap: a backslash before `u` in a sed replacement means "uppercase the next character", so
  escape the backslash, and check the bytes again afterwards.
- **Script execution is disabled on this machine.** Run repo scripts as
  `powershell -ExecutionPolicy Bypass -File ./build.ps1`. A bare `powershell -File ./build.ps1`
  fails, and the permission allow-rule has to contain the `-ExecutionPolicy Bypass` text too,
  because rules match the command as written.
- **Windows PowerShell 5 reads a BOM-less UTF-8 `.ps1` as ANSI,** so any non-ASCII character in
  a script comes out mangled. Keep `.ps1` files ASCII-only, or save them as UTF-8 with BOM.
  PowerShell 7 doesn't have this problem, which is how it survives a local test and fails later.

## Testing the running app safely

The user's real desktop is live. Mistakes here have screenshotted their browser and their
email.
- **Never force-kill a WinUI process.** It can corrupt the session's Windows App Runtime state
  for every app until a reboot. Close gracefully: UI Automation `WindowPattern.Close()`,
  `CloseMainWindow()`, or `WM_CLOSE` to *each* top-level window. Don't put a timeout on
  `dotnet run`.
- **Drive the app without focusing it:** UI Automation `InvokePattern`, `ExpandCollapsePattern`
  and `ScrollPattern` work on a window in the background. Find controls by
  `AutomationProperties.Name` or AutomationId.
- **Attach UI Automation by handle, not by searching the desktop.**
  `RootElement.FindFirst(Children, ProcessIdProperty)` took about 15 s per call on the dev
  machine; `AutomationElement.FromHandle(process.MainWindowHandle)` took about 70 ms. A search by
  name also returns the first match, often a label rather than the slider or list item beside it,
  so pick the first match that supports the pattern you need (`TryGetCurrentPattern`).
- **Screenshots:** use `PrintWindow(hwnd, hdc, 2)` (`PW_RENDERFULLCONTENT`). It captures the
  window's full content even while it is behind other windows.
  - Don't use `CopyFromScreen`. It captures whatever is on top.
  - Never force a window to the front (`SetForegroundWindow` tricks, `AttachThreadInput`). If
    you must, ask first.
- **Testing a key press (F1, Esc)** needs real input, which goes to whatever is in front. A
  freshly launched window, or the player it opens, usually comes to the front by itself: check
  `GetForegroundWindow()` is that window (and its process is the app's) before
  `SendKeys.SendWait`, and skip the key test otherwise.
- **Drag-to-reorder in a WinUI list** needs injected touch input (`InjectTouchInput`).
  `mouse_event` and `SendInput` mouse input never started the drag. (ClickTo: Slideshow,
  2026-11-02.)
- **A drop from outside the app** can be driven by a small WinForms helper calling
  `DoDragDrop`, but only once `GetAsyncKeyState` shows the injected mouse button is down. Start
  the drag before that and it ends at once with `None`. (ClickTo: Slideshow, 2026-11-02.)
- **Before touching any window handle,** confirm it belongs to the app's process
  (`GetWindowThreadProcessId`). A stale handle has pointed at the user's browser.
- **Launching:**
  - The installed app: `shell:AppsFolder\<PackageFamilyName>!App`.
  - With arguments: `IApplicationActivationManager`.
  - Check which build is running from `Get-Process … .Path`: `WindowsApps` is the installed
    one, `bin\…` is the dev one.
- **The wapproj's own build output (`bin\x64\<Config>\…`) won't run unpackaged**
  (`0x80040154` for `IApplicationStatics`). For unpackaged runs, use plain `dotnet build`
  output (`bin\<Config>\…`, no `x64\`).
- **A second top-level window** (such as Slideshow's player) can come back from a by-process
  UIA search instead of the main one. Snapshot the process's window handles before the action
  that opens it, and take the new one.
- **The Microsoft Store window** belongs to `ApplicationFrameHost`. Find it by its title, not
  by process name.
- **Clean, stock-PC checks** (missing codecs, Store screenshots) happen in the user's clean
  Windows 11 VM, which only the user can reach.

## Store submission (Partner Center)

- **Copy identity values from Product identity** byte for byte: Name, Publisher (shared by all
  ClickTo apps) and PublisherDisplayName.
- **Properties:**
  - Untick "PC" under Windows Mixed Reality.
  - Set Keyboard and Mouse under *Recommended* only.
- **Keywords:** at most 21 words across all 7 terms.
- **The support email field rejects a trailing space.**
- **The `runFullTrust` justification box** cuts off silently at about 400 characters.
- **Notes for Certification** has its own easy-to-miss "Save description" link. Put the
  reviewer's test steps there.
- **Privacy policies** live in the public `The-Bureau-of-Stuff/privacy-policies` repo, one
  folder per app, served by GitHub Pages. Before pasting a URL, grep for stale code names.
