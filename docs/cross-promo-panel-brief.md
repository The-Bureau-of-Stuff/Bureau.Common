# Cross-promotion panel — implementation brief

**Target:** every ClickTo app's About dialog (the `AboutDialog` ContentDialog opened by the ⓘ
button), implemented once in the shared `Bureau.Common` library
**Related:** `growth-plan.md` §1.2

---

## 1. What it is

A short section at the top of the About dialog:

```
More from The Bureau of Stuff

  [icon]  ClickTo: PDF
          Combine images and scans into a single PDF

  [icon]  ClickTo: Slideshow
          Turn photos and music into a video or a PowerPoint
```

Each row opens that app's Store page. The app you are currently in does not appear in its own
list.

**"More from The Bureau of Stuff", not "Other ClickTo apps."** **Atlas** — the local photo and
file indexer — belongs in this list and is not a ClickTo app: it is a long-running, library-scale
tool, where ClickTo means one job from the right-click menu. Labelling by publisher now means
Atlas slots in later without a relabel across five apps.

Note that Atlas already follows that naming instinct — it isn't "ClickTo: Index". Keep it that
way; the two lines share a promise, not a prefix.

---

## 2. The constraint that shapes the design

**No network calls. Ever.**

The obvious way to make this maintainable is to fetch the app list from a URL so new apps appear
without an update. **Do not.** Every listing and every privacy policy in this
family stakes out that these apps make no network connections whatsoever and behave identically
offline. One remote config call destroys a claim every product in the family is built on, and it is the single
thing that differentiates them.

The list is hardcoded. Adding an entry means a small update to each app. That is the cost of the
thing that makes you different, and it is cheap.

---

## 3. Keep the list in one place: the shared library

The painful version of "hardcoded" is several repos each with a slightly different list that
drifts. The fix is a **single copy** of the list in the shared `Bureau.Common` library, which
every app consumes as a git submodule, filtered at runtime so the same code works in every app:

The implementation is `src/Bureau.Common/About/BureauApps.cs`. Each entry is a
`BureauApp(PackageFamilyName, StoreId, NameKey, BlurbKey, IconFileName)`, and `Others()` drops
the entry whose family name matches the running package. Adding an app means:

1. Add one entry to that list.
2. Add its name and blurb keys to `src/Bureau.Common/Strings/en-us/Resources.resw`.
3. Add a 48 px icon to `src/Bureau.Common/Assets/AppIcons/`.
4. Bump the submodule in each app at its next release.

`ResourceKeyTests` fails if step 2 or step 3 is missed.

The identities in that list come from Partner Center → Product management → Product identity
(recorded 2026-10-02 in `family-guide.md` §0 and each app's submission checklist).

**Unpackaged runs:** `Package.Current` throws when the app has no package identity, which is
the case in the `dotnet run` dev loop. `Others()` catches that (`PackageIdentity`) and returns the
full list rather than crashing the About dialog; `PackageIdentityTests` pins the exception type.

---

## 4. Opening the Store page

Each row is a `HyperlinkButton` whose Click handler calls
`Launcher.LaunchUriAsync(new Uri("ms-windows-store://pdp/?ProductId=<id>"))`. Confirmed
2026-10-02 from an installed PDF 1.0.2 test build: clicking the Slideshow row opened the Store app
on Slideshow's page.

No window handle is needed. Both shipped apps already call `Launcher.LaunchUriAsync` without
`InitializeWithWindow`, for `mailto:` (Report a problem) and for `ms-windows-store://` codec links
(`CodecFixLinks.cs`). Still click every row in an installed build before release, because a dead
button is cheap to catch and expensive to ship.

Deep-linking to the Store app rather than a web URL keeps the user in the Store, where they are
already signed in and one click from installing.

---

## 5. Strings

Into `Bureau.Common`'s `Strings/en-us/Resources.resw`, matching the family block in the Store
listings (`family-guide.md` §3) word for word. The only difference is case: the listings start
each blurb lowercase after a dash ("— combine images…"), while these start with a capital
because each one stands alone on its own line. Don't let the two drift any further than that:

| Key | Value |
|---|---|
| `BureauAppsHeader.Text` | MORE FROM THE BUREAU OF STUFF (capitals typed into the string, like Slideshow's SLIDES/AUDIO; see §8) |
| `AppPdfName` | ClickTo: PDF |
| `AppPdfBlurb` | Combine images and scans into a single PDF |
| `AppSlideshowName` | ClickTo: Slideshow |
| `AppSlideshowBlurb` | Turn photos and music into a video or a PowerPoint |
| `AppImagesName` | ClickTo: Images |
| `AppImagesBlurb` | Save the pages of a PDF as image files |
| `AppSpeechName` | ClickTo: Speech |
| `AppSpeechBlurb` | Turn documents into audio you can listen to anywhere |
| `AppAtlasName` | Atlas |
| `AppAtlasBlurb` | *(TBD — see note below)* |

Atlas needs a blurb in the same shape as the others: one line, plain, what it does rather than
how clever it is. The constraint that makes these work is that each says what you get, not what
the app contains. Something in the register of *"Find any photo or file on your PC by face,
place or what's in it"* — final wording when its own listing is written, but keep it to one line
and keep "on your PC" in it, because that is the whole argument.

---

## 6. Placement and restraint

Top of the About dialog, above the diagnostics buttons and the third-party software list.

**Nowhere else.** No banner in the main window, no prompt on save, no toast. This family's whole
character is that it does one job and gets out of the way; an app that advertises at you
contradicts the thing people liked about it, and the About panel is where someone who already
likes the app goes looking.

List only apps that have shipped. Someone should be able to install everything the panel
names.

---

## 7. Acceptance criteria

- [ ] Header reads **More from The Bureau of Stuff**
- [ ] The running app does not appear in its own list
- [ ] `BureauApps.cs` exists once, in `Bureau.Common`, and no app keeps its own copy
- [ ] Each row opens the correct Store page in the Store app, not a browser
- [ ] No network call of any kind is introduced — no networking API in the change. (The manifest
      is no proof: these are `runFullTrust` apps, which capability declarations don't sandbox.)
- [ ] The About dialog still opens in an unpackaged `dotnet run` build
- [ ] Panel appears only in the About dialog
- [ ] Blurbs match the Store listings' family block word for word, apart from the capital
      first letter
- [ ] Only shipped apps are listed

---

## 8. The About dialog around it

Mockup: `about-dialog-proposed.png` (next to this file). It shows ClickTo: Images in the list for
illustration only; the real list holds shipped apps only.

**The reported symptoms** were the scrollbar overlapping the buttons and the sections blending
together. Both are real, but the underlying problem is that **the hierarchy is inverted**: three
full-width accent buttons for *diagnostics* are the loudest thing in the dialog, and diagnostics
is its least important content. The cross-promotion panel — the part with an actual job — sits
underneath them as a quiet grey strip.

| # | Change | Why |
|---|---|---|
| 1 | Version onto the product line, right-aligned ("Version 1.0.2") | Two short lines instead of three, and the version sits where people look |
| 2 | Section headers in ClickTo: Slideshow's existing style: capitals typed into the string, SemiBold, secondary text colour, a 1 px `AppPanelBorderBrush` rule running to the right on the same line | Reusing the shipped SLIDES/AUDIO treatment is what makes the family look designed rather than assembled. (The mockup draws letter-spaced caps with full-width rules; decided 2026-10-02 to match Slideshow instead, rather than restyle both.) |
| 3 | App rows become bordered cards with a larger icon and a launch glyph (↗), with a hover state | They had no affordance suggesting they are clickable |
| 4 | Diagnostics buttons in standard style, three equal columns, text allowed to wrap inside each button; header renamed **"Having trouble?"** | Fixes the inverted hierarchy. Wrapping rather than truncating keeps longer translations readable |
| 5 | Third-party licences collapsed into an `Expander` | Legally required, never read |
| 6 | `Close` is the only accent control | One primary action per dialog |

**What actually caused the scrollbar** was a hardcoded `MaxHeight="400"` on the content's
`ScrollViewer`, inherited from PDF's original dialog. By estimate the redesigned content is around 420 px even
with the licences collapsed, so the Expander alone would not have removed it. The fix is to keep
the inner `ScrollViewer` but drop its `MaxHeight`. It can't be dropped altogether: ContentDialog's
template limits the dialog to the window but sets `VerticalScrollBarVisibility="Disabled"` on its
own ScrollViewer, so it clips rather than scrolls. A first build without the inner one left the
end of the expanded licence text unreachable (2026-10-02). Without a `MaxHeight`, the inner one
gets the visible height and only scrolls when the licences are expanded.

**Width:** content is 480 px, just inside ContentDialog's 548 px maximum (500 px, the arithmetic
limit, clipped a few pixels on the right in practice). The three trouble buttons need it; at the
old 420 px, "Copy diagnostic info" would not fit a third.

### Acceptance criteria for the dialog

- [ ] No scrollbar at the default window size with every shipped app listed
- [ ] Only `Close` uses `AccentButtonStyle`
- [ ] Section headers match the `SLIDES`/`AUDIO` treatment in ClickTo: Slideshow
- [ ] App rows show a hover state and a launch glyph, and have an accessible name
- [ ] Licence text is present and reachable, just collapsed by default
