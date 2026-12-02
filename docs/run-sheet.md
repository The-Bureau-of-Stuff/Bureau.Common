# Run sheet — building ClickTo: Images and ClickTo: Speech in two sessions

*Historical: the run sheet for the Images and Speech build, written October 2026. Both apps went
live on 2026-11-21. Kept as written, so repo privacy, settings and SHAs reflect that time.*

The order to run things in, which window to run them in, and what to wait for. Prompts are
paste-ready. Companion to `parallel-build-plan.md`, which explains *why* the order is this way.

**Window 1 = `ClickToImages`  ·  Window 2 = `ClickToSpeech`**
Open each folder in its own VS Code window and run `claude` in that window's terminal. Each
session must resolve its own `CLAUDE.md` — a session opened at the parent folder does not get the
family context import.

Legend: **▶ run now** · **∥ run while the previous step is still going** · **⏸ wait for** · **◆ you,
by hand**

---

## ◆ Step 0 — before either window starts

Not delegatable, and painful to retrofit:

- Create both private repos under `The-Bureau-of-Stuff`: `ClickToImages`, `ClickToSpeech`.
- **Shell-extension CLSIDs, assigned centrally** so two apps can never collide. Paste these into
  the prompts below, which already carry them:

  | | CLSID |
  |---|---|
  | GUID 1 — ClickTo: Images | `{826D7E6E-085D-4C2B-9402-AC3519103B88}` |
  | GUID 2 — ClickTo: Speech | `{C04F5BA5-F164-4831-9300-A7D0CBCDBA70}` |

- **One dev certificate for the whole family**, not one per app. Every app shares the Publisher
  `CN=6ACAA7C7-CCDB-4E63-ABCE-1383DE9B3AE4`, and MSIX signing only requires the certificate's
  Subject to match that — so there is nothing app-specific about it. Import it into
  `LocalMachine\TrustedPeople` (needs elevation). If it has a password, keep the password out of
  the repos and sign by thumbprint instead: `build.ps1 -CertificateThumbprint <hash>`.
- Confirm `Bureau.Common` is at `68d0140` and that is the commit both new repos will pin.
- Decide both icon tile colours with the PDF and Slideshow icons open side by side.

**Already done for you:** every repo now has a `.claude/settings.json` with `defaultMode:
acceptEdits` and the build, test and git commands pre-approved, so a long run isn't interrupted by
approval prompts. Three guards are deliberate and should stay:

- `Add-AppxPackage` and `regsvr32` are in **ask** — these are exactly the desktop-exclusive steps,
  so the prompt doubles as the serialisation checkpoint between the two windows.
- `taskkill` and `Stop-Process` are **denied** — force-killing a WinUI app can break Windows App
  Runtime for every app on the machine until a reboot.
- `git push` is **denied** — pushes, above all to Bureau.Common, stay your decision.

Deny beats everything, including a `PreToolUse` hook, so those hold in any mode. They match the
command text Claude writes, not the underlying binary, so they are a reliable brake on the agent's
own habits rather than a security boundary.

One thing still to add during scaffold: a **`build.ps1`** wrapping the VS2022 `MSBuild.exe` call.
Its long quoted absolute path matches permission rules badly and will otherwise prompt on every
packaging build. It is in the checklist. Script execution is disabled on this machine, so it runs
as `powershell -ExecutionPolicy Bypass -File ./build.ps1` — the allow-rules carry that exact
text, because rules match the command as written.

Identity values are already in each app's listing file and `family-guide.md` §0 — the prompts
below carry them.

---

## ▶ Step 1 — Window 2 (Speech): scaffold, package, run the gate. **Alone.**

Speech goes first and by itself, because its M0 gate can kill the app and it needs a *packaged*
build to answer. Nothing else should be installing packages while this runs.

```
You are starting ClickTo: Speech, app #4 in the Bureau of Stuff ClickTo family. This repo
currently holds only clickto-speech-spec.md and docs/store/clickto-speech-listing.md.

Read in full, in this order:
1. clickto-speech-spec.md — especially §0 "Building on the family"
2. Bureau.Common\docs\new-app-checklist.md
3. Bureau.Common\docs\app-conventions.md
4. Bureau.Common\docs\lessons.md
5. Bureau.Common\CLAUDE.md

Then do checklist §1-§3, plus only as much of §4 as it takes to produce an installable MSIX:

- move the spec to docs/; git init; .gitignore, .editorconfig and Directory.Build.props
  (Version 0.1.0) copied from ClickToSlideshow
- the five projects plus tests/, with csproj/vcxproj/wapproj settings copied from
  ClickToSlideshow — NOT from Img2PDF
- Bureau.Common as a submodule at external/Bureau.Common, pinned to 68d0140, added to the .sln,
  ProjectReference from ClickToSpeech.App only
- CLAUDE.md with the family import and the shared sections copied from ClickToSlideshow
- App.xaml merge order, Strings/en-us/Resources.resw before the first button, the MainWindow
  shell, Bureau.Common's AboutDialog wired up, AppDataFolders from day one
- Package.appxmanifest: Name TheBureauofStuff.ClickToSpeech, Publisher
  CN=6ACAA7C7-CCDB-4E63-ABCE-1383DE9B3AE4, PublisherDisplayName "The Bureau of Stuff",
  runFullTrust only and no internetClient
- shell extension CLSID: {C04F5BA5-F164-4831-9300-A7D0CBCDBA70}

Stop before any app logic. Then run spec §6 M0, the voice feasibility gate, FROM THE PACKAGED
BUILD: enumerate Windows.Media.SpeechSynthesis.AllVoices and System.Speech.Synthesis voices,
synthesise one paragraph through each engine, play both, and report plainly whether SAPI5 works
from inside the MSIX package.

Never force-kill the app and never screenshot the screen — follow lessons.md "Testing the
running app safely". Do not push anything to Bureau.Common. End by stating what you guessed at,
stubbed, or could not verify.
```

## ∥ Step 2 — Window 1 (Images): scaffold only, stop before packaging.

Start this as soon as Window 2 is underway. It deliberately stops short of anything that installs
or registers, so the two cannot collide.

```
You are starting ClickTo: Images, app #3 in the Bureau of Stuff ClickTo family. This repo
currently holds only clickto-images-spec.md and docs/store/clickto-images-listing.md.

Read in full, in this order:
1. clickto-images-spec.md — especially §0 "Building on the family"
2. Bureau.Common\docs\new-app-checklist.md
3. Bureau.Common\docs\app-conventions.md
4. Bureau.Common\docs\lessons.md
5. Bureau.Common\CLAUDE.md

Then do checklist §1-§3 only:

- move the spec to docs/; git init; .gitignore, .editorconfig and Directory.Build.props
  (Version 0.1.0) copied from ClickToSlideshow
- the five projects plus tests/, with csproj/vcxproj/wapproj settings copied from
  ClickToSlideshow — NOT from Img2PDF
- Bureau.Common as a submodule at external/Bureau.Common, pinned to 68d0140, added to the .sln,
  ProjectReference from ClickToImages.App only
- CLAUDE.md with the family import and the shared sections copied from ClickToSlideshow
- App.xaml merge order, Strings/en-us/Resources.resw before the first button, the MainWindow
  shell, Bureau.Common's AboutDialog wired up, AppDataFolders from day one
- Package.appxmanifest: Name TheBureauofStuff.ClickToImages, Publisher
  CN=6ACAA7C7-CCDB-4E63-ABCE-1383DE9B3AE4, PublisherDisplayName "The Bureau of Stuff",
  runFullTrust only and no internetClient
- shell extension CLSID: {826D7E6E-085D-4C2B-9402-AC3519103B88}

STOP THERE. Do not build the MSIX, do not install anything, do not register the shell extension
and do not restart Explorer — another session is using the desktop for that. Exit with the app
building and running unpackaged (dotnet run) with an empty window and a working About dialog.

Never force-kill the app and never screenshot the screen. Do not push anything to Bureau.Common.
End by stating what you guessed at, stubbed, or could not verify.
```

## ⏸ Wait for both, then decide

**If the M0 gate failed, stop here.** Speech is limited to OneCore voices, the "install a better
voice" answer disappears, and that is a product decision, not a bug to work around. Images
continues either way.

---

## ▶ Step 3 — Window 1 (Images): packaging and first sideload. **Desktop-exclusive.**

```
Finish new-app-checklist.md §4 for this app: build the MSIX, install it, right-click a real PDF
selection, and confirm the window opens in front with the files loaded. Add the unit test that
the C++ and C# supported-extension lists match. Menu text: "Export pages as images".

You have the desktop to yourself for this step — the other session has been told to stay off it.
Graceful close only; never force-kill; capture the window with PrintWindow(hwnd, hdc, 2), never
the screen.
```

## ∥ Step 4 — Window 2 (Speech): M1 Core, headless.

```
Spec §6 M1, in ClickToSpeech.Cli: extraction for .txt and .docx, segmentation, SSML synthesis,
concatenation, encode to MP3. No UI, no packaging, and stay off the desktop — the other session
is installing and registering a shell extension.

Before building any UI, listen to a full 3000-word document end to end and report on seams,
prosody at paragraph joins and heading handling. Unit tests passing is not evidence here; render
real output and listen to it.
```

**⏸ Wait for Window 1 only.** Window 2 can keep going.

---

## ▶ Step 5 — both windows, fully parallel. Core engines.

This is the stretch that actually pays. Both headless, no shared files, no desktop.

- **Window 1 (Images):** `Spec §6 M1 in ClickToImages.Cli — load a PDF, enumerate pages, render a
  page range at a given DPI and format to disk. Validate output quality against a real scanned
  document and a real vector report before any UI work; text sharpness at 150 DPI is the thing
  most likely to disappoint. Mind the §5 note that PdfDocument is not safe to render from several
  threads at once.`
- **Window 2 (Speech):** `Spec §6 M2 — PdfPig extraction plus the de-hyphenation, header/footer
  and page-number suppression from §4.2. Validate against a real report, a real book scan and a
  two-column paper.`

**⏸ Wait for both.**

---

## ▶ Step 6 — both windows, parallel. The UI.

Background UI Automation and `PrintWindow` mean both apps can be up at once. Add this line to
each prompt:

> *The other session has its own app running. Before touching any window handle, confirm it
> belongs to this app's process with GetWindowThreadProcessId. Never bring a window to the front.*

- **Window 1 (Images):** `Spec §6 M2 — port MainWindow and the grid half of MainViewModel. Page
  thumbnails, checkbox selection, select all/none/invert/odd/even, range entry, rotate, per-tile
  preview, multi-document grouping. Meet the §5 thumbnail budget, including visibility-priority
  loading, which is new work.`
- **Window 2 (Speech):** `Spec §6 M3 — document list, extraction preview pane, voice panel with
  instant preview, live runtime estimate.`

**⏸ Wait for both.**

## ▶ Step 7 — both windows, parallel. Save flows.

- **Window 1 (Images):** `Spec §6 M3 — options panel, output location and naming pattern with
  live example, progress, cancellation with partial-output deletion, success InfoBar,
  copy-to-clipboard per tile. Then M4, password-protected documents.`
- **Window 2 (Speech):** `Spec §6 M4 — options panel, output naming, per-segment progress with a
  running time estimate, cancellation that leaves no temp or partial files, metadata tagging,
  success InfoBar.`

**⏸ Wait for both.**

---

## ▶ Step 8 — Window 2 (Speech): shell extension and packaging. **Desktop-exclusive.**

```
Spec §6 M5 and M6, and the rest of new-app-checklist.md §4: shell extension ported from
ClickToSlideshow's with this app's CLSID and extension list, the extension-list sync test, MSIX
packaging, install, and a right-click on a real selection. Menu text: "Convert to audio".

You have the desktop to yourself. The other session has been told to stay off it.
```

**◆ Tell Window 1 to hold off the desktop** — a one-line cross-session message is enough:
*"taking the desktop for packaging, no installs or Explorer restarts until I say."*

**⏸ Wait for Window 8 to finish before anything reinstalls.**

---

## ▶ Step 9 — acceptance, one app at a time

Run each spec's §7 acceptance list as its own prompt, in whichever window owns that app, and do
them **sequentially** rather than together — each ends up installing and right-clicking.

```
Walk spec §7 acceptance criteria one by one. For each: say how you verified it, and mark it only
on evidence from a real run, not from reading the code. Anything you could not verify stays
unticked with a reason. Render real output and look at it.
```

---

## ◆ Step 10 — Bureau.Common, by you. **One sitting, four repos.**

Nothing else should be running.

- Add **both** apps to `BureauApps.cs` with their real PFNs and Store IDs:
  - `TheBureauofStuff.ClickToImages_xr5q6h7gmh0sm` / `9NW19CXQRLL7`
  - `TheBureauofStuff.ClickToSpeech_xr5q6h7gmh0sm` / `9N37B96CS0P5`
- Add the four name/blurb strings to Bureau.Common's `Resources.resw`, matching the listings word
  for word.
- Commit, push, then **move all four pins** — `Img2PDF`, `ClickToSlideshow`, `ClickToImages`,
  `ClickToSpeech` — and update the pin ledger in the same sitting. A half-done fan-out is how the
  apps end up listing different families.

---

## ▶ Step 11 — release, in this order

1. Both windows: `docs/store` scaffolding, `RELEASE_NOTES.md` 1.0.0 entry, version to 1.0.0 in
   **both** `Directory.Build.props` and the manifest, privacy-policy folder in the
   `privacy-policies` repo.
2. **◆ Screenshots in the clean VM** — one app at a time, only you can reach it.
3. **◆ WACK** — one at a time.
4. **◆ Submit ClickTo: Images and ClickTo: Speech. Wait until both are actually live.**
5. **◆ Only then** submit ClickTo: PDF 1.0.2 and ClickTo: Slideshow 1.0.1 with the full four-app
   About list. Shipping those first risks a live app linking to a product that is still in
   certification.

---

## The three rules you enforce by hand, throughout

- **One session installs, registers or restarts Explorer at a time.** Nothing enforces this, and
  the failures it causes look exactly like code bugs. Installing over a package of the same
  version fails with `0x80073CFB` — `Remove-AppxPackage` the old one first; a spike build left
  installed is the usual cause.
- **No session pushes to Bureau.Common.** They propose; you decide and do it.
- **`/checkpoint` after each unit of work, in both windows.** Two streams of work drifting from
  the conventions at once is the failure mode that costs most to unpick.
