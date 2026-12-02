# Building ClickTo: Images and ClickTo: Speech in parallel

*Historical: the plan for the Images and Speech build, written October 2026. Both apps went live
on 2026-11-21. Kept as written; the §5 rule that every app's pin moves together still holds.*

A working plan for building apps #3 and #4 simultaneously with two Claude Code sessions.

**Revision 2 — 2026-10-02.** Rewritten against the reorganised repos: `Bureau.Common` now exists
as a shared submodule, `privacy-policies` as a public Pages repo, and
`Bureau.Common/docs/new-app-checklist.md` already encodes the scaffolding this plan used to
specify. Revision 1's central recommendation — *extract a shared layer first, then parallelise* —
has been **done, and done differently to what that revision assumed**. §2 explains why that
changes the plan rather than just dating it.

Also reflected here: both Store names are now reserved, both specs carry a new §0 covering the
shared-repo build rules, and ClickTo: PDF 1.0.2 is held back on purpose so the family's About list
ships complete (§4, Phase 3).

---

## 1. What actually changed, and what it costs this plan

| Revision 1 said | Reality now |
|---|---|
| "Extract the shared library in Phase 0" | Done. `Bureau.Common`, consumed as a git submodule at `external/Bureau.Common`, pinned per app |
| Scope: `AppLog`, `AppSettings`, `UndoStack`, sort comparers, save-progress UI, `App.xaml.cs` activation | **Deliberately excluded.** Bureau.Common is *chrome only*: `AboutDialog`, `BureauApps`, `RatingPrompt`, `TitleBarTheme`, `AppVersion`, `Palette.xaml`, `Styles.xaml`, chrome strings |
| "Not a submodule — more ceremony than a solo dev needs" | A submodule, on purpose: an old Store build can be rebuilt because its pin names the exact shared commit |
| "Write a `COORDINATION.md`" | Partly superseded. `family-context.md`, `app-conventions.md`, `lessons.md` and `new-app-checklist.md` carry the conventions, and `family-context.md` is imported into every app's `CLAUDE.md`. What's left to coordinate is narrower — §5 |
| "Phase 2 is serial: the desktop is one resource" | **Mostly wrong now.** `lessons.md` → "Testing the running app safely" has the method for driving and screenshotting a window *in the background*: UI Automation patterns, and `PrintWindow(hwnd, hdc, 2)`. Two sessions can each run their own app without fighting over the foreground |
| "Phase 0 is a third of the work" | Much smaller. The checklist is 5 sections of known steps, and Slideshow is the template to copy from |

Two things revision 1 didn't know about at all: the `privacy-policies` repo (a per-app folder,
with a published URL that must never be renamed), and `RELEASE_NOTES.md` as a family convention
written *in the same commit as each change*, not at release time.

---

## 2. The constraint that shapes everything — now the pin, not duplication

Revision 1's worry was that two agents would independently re-derive the same infrastructure and
produce two divergent implementations of things that should be byte-identical.

**That worry has been answered, and the answer is not a library.** Bureau.Common's own `CLAUDE.md`
keeps `UndoStack`, `AppLog`, `AppSettings` and the sort comparers *in each app* on purpose, and
`app-conventions.md` exists so they look and behave the same without being shared code. So the
divergence risk is now managed by a document, which means:

> **The agents must read `app-conventions.md` and `new-app-checklist.md` before writing anything,
> and port from `ClickToSlideshow` rather than inventing.** That is the whole mechanism. There is
> no compiler enforcing it.

The new hazard is the one the submodule introduces: **four repos, four pins, and shared changes
that have to fan out.**

It is not hypothetical. Right now:

*(These SHAs predate the 2026-12-01 history rewrite, which removed the docs-only commit between them; both are now `68d0140`.)*

```
Bureau.Common master   ae97c35  Record that Slideshow's spec §7 acceptance walk is closed
ClickToSlideshow pin   ae97c35  (current)
Img2PDF pin            58a024a  (one commit behind — docs only, harmless, but drifted)
```

One docs-only commit is nothing. The same mechanism with a `BureauApps.cs` change is not:
`new-app-checklist.md` §5 says that shipping a new app means **adding it to `BureauApps` in
Bureau.Common and then moving every app's pin so they all list it.** With two new apps shipping in
the same window, that is a four-repo fan-out, twice, and two sessions that both want to push to
Bureau.Common.

**So: Bureau.Common is the single contested resource in this build.** Not the desktop.

### What each of the three repo kinds means for parallel work

| Repo | Who writes to it | Rule |
|---|---|---|
| `ClickToImages`, `ClickToSpeech` | One session each, exclusively | Genuinely parallel. No shared files, no contention |
| `Bureau.Common` | Either session, rarely, by request | **Serialised through you.** A session that wants a shared change proposes it; you decide and make it (or let one session make it while the other is told to hold) |
| `privacy-policies` | Either session, once each, at release | Low risk — separate folders — but it is public, so review the diff |

---

## 3. What Claude Code actually supports

Unchanged from revision 1, and still worth being precise about, because the obvious mental model —
a controlling session driving worker sessions — does not exist.

| Capability | Reality |
|---|---|
| Supervisor / master-worker sessions | **Not a thing.** No session can drive another |
| Cross-session messaging | **Real, shipped.** Windows v2.1.234+. Plain text, same machine. No files, no history, no commands — messages arrive inert. `/list-agents` or `/peers` lists reachable sessions |
| Subagents (Task tool) | Run in parallel, one-shot, **cannot spawn their own subagents**, and **share the parent session's working directory** — awkward across two repos |
| `claude -p` headless | Can receive messages; still a peer, not a subordinate |
| Agent SDK | Separate processes with their own cwd; you build all coordination yourself |
| Git worktrees | Solve parallel branches on *one* repo. Not applicable — two repos are already isolated |
| GUI contention safeguards | **None exist.** But see §4 Phase 2 — the background-capture method in `lessons.md` makes this matter much less than it looks |

**The model is two peer sessions, and you are the supervisor.**

### Running them

Two VS Code windows, one per repo:

```
Window 1:  Open Folder → ClickToImages   → Terminal → claude
Window 2:  Open Folder → ClickToSpeech   → Terminal → claude
```

Each session resolves `CLAUDE.md` from its own cwd — which matters more now than it did, because
that file carries the `@external/Bureau.Common/docs/family-context.md` import. A session started
at the parent folder does **not** get it.

A third session opened at `Bureau.Common` is now worth having, unlike in revision 1:
it is where shared-chrome changes and pin bumps get made, and it can read all four repos for
review. It still cannot dispatch work.

---

## 4. The phases

### Phase 0 — mostly serial, one session. Identity, then scaffold.

`new-app-checklist.md` is the authority for every step here; this section only says what is
different because two apps are being started at once.

**Specs refreshed 2026-10-02.** Both specs now open with a **§0 "Building on the family"**: how the
submodule is consumed, what comes from Bureau.Common versus what is written per app, the standard
behaviour required from day one (with the four items that exist only in ClickTo: PDF marked, since
they will *not* appear in a port from Slideshow), where each app deliberately differs, and the
pre-release steps. A session now gets the build rules from its own spec rather than having to
assemble them.

**Do once, by you, before either session starts** — getting these wrong is expensive and getting
them wrong *twice simultaneously* is worse:

1. ~~**Copy the reserved identities out of Partner Center.**~~ **Done, 2026-10-02.** Both names are
   reserved and both identity blocks — Package Name, Publisher, PublisherDisplayName, PFN, Package
   SID, Store ID — are recorded in each app's listing file, with the summary row in
   `family-guide.md` §0:

   | App | Store ID | PFN |
   |---|---|---|
   | ClickTo: Images | `9NW19CXQRLL7` | `TheBureauofStuff.ClickToImages_xr5q6h7gmh0sm` |
   | ClickTo: Speech | `9N37B96CS0P5` | `TheBureauofStuff.ClickToSpeech_xr5q6h7gmh0sm` |

   So both manifests can carry real identity from the first build, and the `BureauApps` entries can
   be written during the build rather than at release. Partner Center shows the deep link and web
   URL only once a product is live, but both are derivable from the Store ID.
2. **Assign both CLSIDs yourself** and write them into each repo's `Guid.h`. Two agents generating
   GUIDs is fine in theory; a collision or a copy-paste of the same GUID into both is maddening to
   diagnose through Explorer.
3. **Pick both icon tile colours together**, with the PDF and Slideshow icons in view
   (`family-guide.md` §4). Done separately they will clash.
4. **Dev certificate** — one per app, Subject matching that app's manifest Publisher, imported
   into `LocalMachine\TrustedPeople`. Needs elevation; do both in one go.
5. **Set both submodule pins to the same Bureau.Common commit**, and write that commit into each
   repo's `CLAUDE.md` or `COORDINATION.md`. Starting from the same pin is what makes a later shared
   change a single decision instead of two.

**Then, parallel is safe for the rest of Phase 0.** Each session, in its own repo:
`git init`, the five projects copied *from ClickToSlideshow, not Img2PDF* (checklist §2),
`git submodule add`, `App.xaml` merge order, `Resources.resw` before the first button, `MainWindow`
shell, About dialog wired to Bureau.Common's, `AppDataFolders` from day one.

Note the specs need moving as part of this: `clickto-images-spec.md` and `clickto-speech-spec.md`
currently sit at each repo root with nothing around them. Put them under `docs/` to match the
other two apps.

*Exit: both repos build, both sideload, both show their context-menu entry, both open an empty
window with a working About dialog. No app logic.*

### Phase 1 — genuinely parallel. The two Core engines.

Still the best phase for this, and for the same reason: **neither app needs a window.**

- **Images** — `Windows.Data.Pdf` → render page at DPI → encode PNG/JPEG/TIFF. Spec §4.2.
- **Speech** — dual voice engine (`Windows.Media.SpeechSynthesis` + `System.Speech`), text
  extraction, SSML segmentation, concatenation, encode. Spec §4.2–4.4.

Both specs call for a CLI harness as M1, and `ClickToSlideshow.Cli` is the pattern to copy. Two
sessions, two repos, `dotnet build` and `dotnet test` with nothing shared.

**Speech's gate goes first.** Spec §6 M0: confirm SAPI5 (`System.Speech.Synthesis`) works from
inside an MSIX-packaged app. If it doesn't, the app's main differentiator evaporates and the plan
needs rethinking — so run it before any other Speech work, not alongside it.

### Phase 2 — now largely parallel. UI, run, screenshot, verify.

This is the biggest change from revision 1, which assumed the desktop was a single exclusive
resource. `lessons.md` → "Testing the running app safely" says otherwise:

- **Driving the app:** UI Automation `InvokePattern`, `ExpandCollapsePattern` and `ScrollPattern`
  work on a window **in the background**. Controls are found by `AutomationProperties.Name` — which
  every icon-only button has anyway, because `app-conventions.md` requires it for screen readers.
- **Screenshots:** `PrintWindow(hwnd, hdc, 2)` (`PW_RENDERFULLCONTENT`) captures the window's own
  content while it sits behind other windows. `CopyFromScreen` is banned for exactly the reason
  revision 1 feared.

So two apps can be running and under test at the same time. Three rules keep that true:

1. **Before touching any window handle, confirm it belongs to that app's process**
   (`GetWindowThreadProcessId`). This was already a rule because a stale handle once pointed at the
   browser; with two apps up it is the rule that stops session A driving session B's window.
2. **Never force a window to the front.** No `SetForegroundWindow` tricks, no `AttachThreadInput`.
3. **Never force-kill.** Graceful close only — `WindowPattern.Close()`, `CloseMainWindow()`, or
   `WM_CLOSE` to each top-level window. A force-kill can break Windows App Runtime for *every*
   app on the machine until a reboot, which would take out the other session's work too.

**What still has to be serialised** — one session at a time, announced over cross-session messaging:

- `Add-AppxPackage` / MSIX install, shell-extension registration, and anything that restarts
  Explorer. Two concurrent Explorer bounces produce failures that look exactly like code bugs.
- WACK runs.
- The clean Windows 11 VM — one machine, and only you can reach it.
- Any push to Bureau.Common, and any pin bump (§5).

### Phase 3 — serial, by you. Release.

Checklist §5 is a cross-repo step and does not parallelise:

- `BureauApps` gains the new app **only when it ships** (the list shows installable apps only) —
  so Images and Speech enter it at different times, and each entry means moving **four** pins.
- A `privacy-policies/<App>/privacy-policy/` folder each, URL submitted to Partner Center, never
  renamed afterwards.
- `RELEASE_NOTES.md` `1.0.0` entries — written during the build, dated at release.
- Version to `1.0.0` in both `Directory.Build.props` *and* the manifest.
- Listing, screenshots in the VM, submission per `lessons.md` → Store submission.

### The release ordering, and why ClickTo: PDF 1.0.2 waits

**1.0.2 is held deliberately**, so that when it does go out its About list is already complete and
there is no second release just to add Images and Speech. That is the right call and it saves a
submission: `BureauApps` lists installable apps only, so shipping 1.0.2 now would list Slideshow
alone and need a 1.0.3 the moment app #3 went live.

It does have two consequences worth planning around:

- **Slideshow 1.0.1 is unavoidable.** It is already live with a two-app list, so it needs a release
  when #3 and #4 ship regardless. So the end state is a batch: *Images 1.0.0, Speech 1.0.0,
  PDF 1.0.2, Slideshow 1.0.1*, all carrying the same four-app list.
- **Order inside the batch matters, because certification time is not predictable.** If the two
  updates go in alongside the two new apps and clear first, a user installs an About panel linking
  to a Store page that does not exist yet. So: **submit the new apps first, wait until both are
  actually live, then submit the two updates with the full list.** A few days, and it is the
  difference between a complete cross-promo panel and a dead link in two shipped products.
- **The cost of waiting** is that whatever 1.0.2 fixes stays unshipped for the length of this
  build. Worth a look at its `RELEASE_NOTES.md` entry with that in mind: if anything in there is a
  user-facing bug rather than groundwork, holding it for two app builds is a real price. If it is
  all plumbing — the Bureau.Common adoption and the settings migration — then holding costs
  nothing and the plan stands as is.

---

## 5. Coordination

Most of what revision 1 wanted in a `COORDINATION.md` now lives in Bureau.Common and is imported
into every session automatically. What is left is small and specific, so keep it small:

**A pin ledger**, in Bureau.Common's `docs/`, as the one file that answers "are we on the same
shared commit?":

*(These SHAs predate the 2026-12-01 history rewrite, which removed the docs-only commit between them; both are now `68d0140`.)*

```
| Repo             | Pin      | Moved      | Why
| Img2PDF          | 58a024a  | 2026-09-28 | release-notes convention
| ClickToSlideshow | ae97c35  | 2026-10-02 | spec §7 closed
| ClickToImages    | ae97c35  | ...        | scaffold
| ClickToSpeech    | ae97c35  | ...        | scaffold
```

Three short rules on top of it:

- **No session pushes to Bureau.Common without asking you first.** It is one repo with four
  consumers; a shared change is a decision, not a task.
- **When a pin moves, every repo's pin moves, in one sitting**, and the ledger is updated in the
  same commit. A half-done fan-out is how `BureauApps` ends up listing different apps in different
  products.
- **Decisions made mid-build that affect both apps go into `app-conventions.md`,** not into the
  app's own notes — `family-context.md` says this explicitly, and it is the rule most likely to be
  quietly skipped when two sessions are busy.

Use cross-session messaging for the short signals only — *"installing the MSIX, hold Explorer
work"*, *"pin moving to <sha>, re-run submodule update before you build"* — and nothing else.
Messages arrive inert; files do the real coordination.

### The rules you have to enforce by hand

1. **One session installs/registers/bounces Explorer at a time.** Nothing enforces it.
2. **One session pushes to Bureau.Common at a time**, and only with your say-so.
3. **Both sessions ran `/checkpoint` after each unit of work** — it is in both existing apps'
   `CLAUDE.md` and it is the cheapest defence against two streams of work drifting from the
   conventions at once.

---

## 6. Honest assessment of the payoff

Better than revision 1's estimate, because the two phases it wrote off as serial have shrunk:

- Phase 0's shared-layer extraction is **gone** — already done, and `new-app-checklist.md` turns
  the rest into a known list. What remains serial is the identity work, which is hours, not days.
- Phase 2 is now **mostly parallel**, because background UIA and `PrintWindow` mean the desktop is
  no longer exclusive. Only install/registration/WACK/VM steps serialise.
- Phase 3 is irreducibly serial and now slightly bigger than revision 1 knew, because of the
  four-repo pin fan-out and the privacy-policies repo.

Call it **1.6–1.7×** rather than revision 1's 1.3–1.4×. Still not 2×, and the ceiling is you:
reviewing two streams of work is the real cost, and `/checkpoint` discipline is what keeps that
cost from arriving all at once at the end.

The qualitative argument has changed too. Revision 1's reason to parallelise was *"it forces the
shared layer out"*. That has already happened. The reason now is narrower and more honest:
**Bureau.Common and `app-conventions.md` have never been tested against a new app.** Building two
at once is the strongest possible test of whether the shared layer and the conventions actually
carry a new app, or whether they only describe the two that already exist. Whatever breaks will
break twice, visibly, in the same week — which is exactly when it is cheapest to fix.

---

## 7. Open questions

- **Which app leads into Phase 2?** Images is still the lower-risk build — no third-party
  dependencies, no gates, stronger Store positioning. Suggested unchanged: let Images reach the UI
  phase first, keep Speech in Core until its M0 gate is clearly passed.
- **Does Bureau.Common need anything new for these two apps?** Worth deciding *before* Phase 1,
  not during. Likely candidates: a palette brush for Speech's playback accent (Slideshow needed
  `AppAudioAccentBrush` and kept it local), and whether the floating InfoBar stack plus round `+`
  button — now written twice — is the first thing to graduate from convention to shared code.
  Deciding it up front avoids two sessions both asking to push to Bureau.Common in week one.
- **Where does the pin ledger live?** `Bureau.Common/docs/` is the obvious home, but it means every
  pin move is a Bureau.Common commit, which is itself a pin move. A ledger in the Bureau.Common
  README that is allowed to lag by one commit is probably the pragmatic answer.
- **Do the specs move under `docs/`?** Both currently sit at their repo root
  (`clickto-images-spec.md`, `clickto-speech-spec.md`) with only `docs/store/<listing>.md` beside
  them. Both siblings keep the spec in `docs/`. Worth doing as the first commit of Phase 0, while
  nothing references the path yet.
- **Is anything in ClickTo: PDF 1.0.2 a user-facing fix?** If yes, holding it for the length of
  this build has a cost worth weighing (Phase 3). If it is all plumbing, the hold is free.
