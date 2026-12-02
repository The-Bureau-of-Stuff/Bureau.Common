# The ClickTo family: context for every session

Loaded into every ClickTo app's Claude sessions through that app's `CLAUDE.md`. Keep it to one
page: it costs context in every session. The detail lives in the files it points to.

## What the family is

The Bureau of Stuff (GitHub org `The-Bureau-of-Stuff`) publishes small Windows apps in the
Microsoft Store. The **ClickTo** apps each do one job, started by right-clicking files in File
Explorer:

| App | Repo (code name) | State |
|---|---|---|
| ClickTo: PDF | `ClickToPDF` | In the Store (1.0.3), live since 2026-11-21 |
| ClickTo: Slideshow | `ClickToSlideshow` | In the Store (1.0.2), live since 2026-11-21 |
| ClickTo: Images | `ClickToImages` | In the Store (1.0.0), live since 2026-11-21 |
| ClickTo: Speech | `ClickToSpeech` | In the Store (1.0.0), live since 2026-11-21 |

Store identities are in `family-guide.md` §0 (private, in `../bureau-internal/Bureau.Common/`).

## Principles every app keeps

- **One job, done well.** Say no to features that turn an app into an editor or a suite. Each
  spec's "deliberately deferred" section is that app's backlog.
- **Offline, always.** No network calls, telemetry or updater. The apps are `runFullTrust`, so the
  manifest proves nothing; the promise rests on the code containing no networking APIs.
- **Never modify, move or delete the user's source files.** Read only.
- **Looks like one family.** The same window layout, palette, About dialog and wording, so the
  apps feel designed together rather than assembled.
- **Ready for other languages.** Every UI string goes in `.resw` from day one, even though
  every app ships English only so far.

## How the repos fit together

- **One repo per app**, all public, in the `The-Bureau-of-Stuff` GitHub org. Each mounts this repo at `external/Bureau.Common` as a git
  submodule, pinned to one commit.
- **Shared code** (About dialog, cross-promo list, rating prompt, title-bar theme, palette)
  lives here. Change it here, push, then move each app's pin.
- **Similar but not shared** (shell extension, save flow, logging, settings, undo) is written
  in each app. `app-conventions.md` says how it should look and behave, so the apps don't
  drift apart.
- **Code names:** every app uses `ClickTo<Name>.*` for repos, projects and namespaces. ClickTo:
  PDF was `Img2PDF` until 2026-11-21; its manifest verb Id, that verb's dev registry key and the
  legacy `Temp\Img2PDF` folder keep the old name on purpose, because installed copies use them.

## What to read for which task

| Task | Read |
|---|---|
| Building or changing any UI, or adding a feature | `app-conventions.md` |
| Build, packaging, shell extension, WinUI trouble, testing the running app | `lessons.md` |
| Starting a new ClickTo app | `new-app-checklist.md`, then `app-conventions.md` |
| Store listing, screenshots, icons, wording | `family-guide.md` (private, in `bureau-internal`) |
| Ratings, reviews, growth work | `growth-plan.md` (private, in `bureau-internal`) |
| The About dialog or cross-promo list | `cross-promo-panel-brief.md` and this repo's `CLAUDE.md` |

## Two rules that are always in force

These are here, not only in `lessons.md`, because breaking them hurts the user, not just the
work:
- **Never force-kill a WinUI app** (`Stop-Process -Force`, `taskkill /f`, a timeout on
  `dotnet run`). It can break Windows App Runtime for every app on the machine until a reboot.
  Close windows gracefully.
- **The desktop is the user's live screen.** Don't force windows to the front, and don't
  screenshot the screen; capture the app's own window. `lessons.md` → "Testing the running app
  safely" has the method.

## Code style

### C++ (ShellExtension)
- Allman braces — `{` always on its own line, no exceptions (if, for, while, functions, namespaces, classes)
- Single-statement `if` bodies always braced — never `if (x) return y;` on one line
- 4-space indentation
- One variable declaration per line — never `Type a = x, b = y;`
- Blank lines between sequential `if` blocks that handle distinct logical concerns
- Constructor initializer list: `:` on same line as closing `)`, members indented on following lines
- Namespace: `namespace foo\n{` (brace on own line), close with `} // namespace foo`
- Comments: `//` with space after `//`; explain *why*, not *what*
- No space before `(` in function calls
- Line length: up to 100 characters before wrapping
- No multi-line comment blocks or docstrings

### C# (Core / Cli / App / Package)
- Allman braces — `{` always on its own line
- 4-space indentation
- PascalCase for types and public members; camelCase for private fields and locals
- XML doc comments (`///`) only on public API where the why is non-obvious
- No space before `(` in method calls
- Line length: up to 120 characters before wrapping

## Keep this knowledge in one place

When something learned in one app applies to others (a WinUI trap, a packaging fix, a
convention the user settles), **write it into `lessons.md` or `app-conventions.md` here, not
into that app's own notes or memory.** Commit it in Bureau.Common. Other apps see it once they
move their submodule pin.

App-specific facts (PDF's OCR quirks, Slideshow's video pipeline) stay in that app's repo and
memory. Never put secrets (certificate passwords, tokens) in these files: this repo is shared
by every app.
