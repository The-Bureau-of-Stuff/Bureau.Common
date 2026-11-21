# Starting a new ClickTo app

The steps to go from a spec to a first working window, in order. Each step says where the
detail lives. `<Name>` is the app's code name, for example `ClickToImages`.

## 1. Before any code

- [ ] **Read the app's spec, then `family-context.md` and `app-conventions.md`.** Where the spec
      differs from the conventions, settle it with the user before building.
- [ ] **Reserve the name in Partner Center.** Copy the identity values (Package Name, Publisher,
      PublisherDisplayName, Package Family Name, Store ID) into `family-guide.md` §0 and the app's
      listing file. Don't construct them by hand.
- [ ] **Choose the icon tile and accent colours** with the other apps' icons in view
      (`family-guide.md` §4).
- [ ] **`git init` the repo.** Create it private under `The-Bureau-of-Stuff`, with `.gitignore`,
      `.editorconfig` and `Directory.Build.props` (`<Version>0.1.0</Version>`) copied from
      ClickToSlideshow.

## 2. Solution skeleton

- [ ] **Projects:** `<Name>.Core`, `<Name>.App`, `<Name>.ShellExtension`, `<Name>.Package`,
      plus `tests/`. Copy the csproj, vcxproj and wapproj settings from ClickToSlideshow (the
      newest), not from ClickToPDF.
- [ ] **`<Name>.App.csproj` needs:**
  - `WindowsAppSDKSelfContained=false`;
  - `WindowsPackageType=None`;
  - `<RuntimeIdentifier>win-x64</RuntimeIdentifier>`;
  - the `Microsoft.WindowsAppSDK` and `Microsoft.WindowsAppSDK.Runtime` package references at
    the family version;
  - `<PRIResource Include="Strings\**\*.resw" />`.
- [ ] **Publish profile:** add `Properties/PublishProfiles/win-x64.pubxml` with
      `WindowsAppSdkBootstrapInitialize=false`.
- [ ] **Bureau.Common submodule:**
  - `git submodule add https://github.com/The-Bureau-of-Stuff/Bureau.Common.git external/Bureau.Common`;
  - add its project to the `.sln`;
  - add a `ProjectReference` from `<Name>.App`.
- [ ] **`.claude/settings.json`:** copy from ClickToSlideshow. It sets `defaultMode` to
      `acceptEdits` and pre-approves the build, test and git commands, so a long run isn't
      interrupted. Keep its three guards: `Add-AppxPackage` and `regsvr32` stay in **ask**,
      because those are the steps that must not run in two sessions at once; `taskkill` and
      `Stop-Process` are **denied**, because force-killing a WinUI app can break Windows App
      Runtime machine-wide; `git push` is in **ask**, so every push is a human decision. Deny
      beats everything else, including a hook.
- [ ] **`.claude/hooks/format-and-lint.sh` and `.clang-tidy`:** copy both from ClickToSlideshow,
      and the `hooks` block in its `settings.json` with them. The hook formats and lints the one
      file just edited, on every Edit/Write; every tool it calls is guarded by `command -v`, so
      it is repo-agnostic and copies unchanged. Its linter output reaches the session as context
      in the same turn, which is the point of running it per edit rather than per commit.
- [ ] **`build.ps1` at the repo root:** a thin wrapper around the VS2022 `MSBuild.exe` invocation
      for the vcxproj and wapproj. The long quoted absolute path matches permission rules badly,
      so wrapping it is what stops MSBuild prompting on every build — and it keeps both sessions
      building identically.
- [ ] **App `CLAUDE.md`:**
  - Copy the "Shared code: Bureau.Common", "Key Conventions" and "Code standards" sections from
    an existing app.
  - Add the family import near the top: `@external/Bureau.Common/docs/family-context.md`.

## 3. First window

- [ ] **`App.xaml`:** merge `XamlControlsResources`, then Bureau.Common's `Palette.xaml` and
      `Styles.xaml`. Don't set `RequestedTheme`.
- [ ] **`App.xaml.cs`:**
  - prune old logs;
  - add the unhandled-exception handlers;
  - parse `--list`/`--skipped` and delete the temp files after reading.
- [ ] **`Strings/en-us/Resources.resw`:** create it before the first button, and put every
      string there from the start (`app-conventions.md` → Localization).
- [ ] **`MainWindow`:**
  - the toolbar layout, the Options panel, the empty state and the floating InfoBar stack
    (`app-conventions.md` → Window layout);
  - `TitleBarTheme.Follow(this, RootGrid)` and `AppWindow.SetIcon(...)`.
- [ ] **About button and dialog:** an ⓘ button at the toolbar's far right opens Bureau.Common's
      `AboutDialog`. Set `ProductName`, `Description` and `LogDirectoryPath`, and the third-party
      notices for every bundled package.
- [ ] **Data folders:** settings, logs and temp files go through package-aware folders from day
      one (copy Slideshow's `AppDataFolders`), not raw `%LOCALAPPDATA%`.
- [ ] **Behaviour from day one:** Enter for the primary action, the unsaved-changes prompt on
      close, and the folder name in the window title (`app-conventions.md` → Behaviour).

## 4. Shell extension and packaging

- [ ] **Shell extension:** start from ClickToSlideshow's `ExplorerCommand.cpp`. Change the
      CLSID (a new GUID), the title, the supported extensions and the temp folder name.
- [ ] **Extension-list test:** add a unit test that the C++ and C# supported-extension lists
      match.
- [ ] **`Package.appxmanifest`:**
  - the identity from Partner Center;
  - the `Microsoft.WindowsAppRuntime.2` `PackageDependency`;
  - the `com:SurrogateServer` with the subfolder path;
  - `desktop5:ItemType` for `*` and `Directory`;
  - `runFullTrust` only. Don't add `internetClient`.
- [ ] **Dev certificate:** create one whose Subject matches the manifest Publisher. The user
      imports it into `LocalMachine\TrustedPeople` (needs elevation).
- [ ] **First install and check:** build the MSIX, install it, right-click a real selection, and
      confirm the window opens in front with the files loaded.

## 5. Before the first Store release

- [ ] **Add the app to `BureauApps`** in Bureau.Common (only once it will be live before any build carrying the list reaches the Store), and move every app's
      submodule pin so they all list it.
- [ ] **Privacy policy:** a folder for the app in the `privacy-policies` repo.
- [ ] **Listing:** follows `family-guide.md`. Screenshots are taken in the clean VM.
- [ ] **Version:** go to `1.0.0` in both `Directory.Build.props` and the manifest.
- [ ] **`RELEASE_NOTES.md`:** add a `1.0.0` "First release on the Microsoft Store" entry
      listing the features, worded to match the listing (`app-conventions.md` → Release
      notes). Fill in the date once the app is live.
- [ ] **Store submission:** read `lessons.md` → Store submission before filling in Partner
      Center.
