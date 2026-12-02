# ClickTo — Store listing guide for the app family

How every ClickTo listing is written, so four separate Store pages read as one family.
Applies to ClickTo: PDF, ClickTo: Images, ClickTo: Slideshow and ClickTo: Speech.

Per-app copy lives in each app's listing file in the private store notes — `listing.md` for
ClickTo: PDF, `clickto-<app>-listing.md` for the others. This document is the shared part.

## 0. Store identities

Every app is published under one Partner Center account, so they share a Publisher
(`CN=6ACAA7C7-CCDB-4E63-ABCE-1383DE9B3AE4`, display name `The Bureau of Stuff`) and the package
family name suffix `_xr5q6h7gmh0sm`. Each app's submission checklist records the full identity,
including the Package SID.

| App | Package/Identity/Name | Store ID | Status |
|---|---|---|---|
| ClickTo: PDF | `TheBureauofStuff.ClickToPDF` | `9NF364X93V6L` | Live |
| ClickTo: Slideshow | `TheBureauofStuff.ClickToSlideshow` | `9PLKC14MGC3N` | Live |
| ClickTo: Images | `TheBureauofStuff.ClickToImages` | `9NW19CXQRLL7` | Live (2026-11-21) |
| ClickTo: Speech | `TheBureauofStuff.ClickToSpeech` | `9N37B96CS0P5` | Live (2026-11-21) |

Store deep link: `ms-windows-store://pdp/?productid=<Store ID>`. Web:
`https://apps.microsoft.com/detail/<Store ID>`. Read the real values from Partner Center when an
app is reserved — don't construct them by hand.

---

## 1. The positioning, and why it changed

The original ClickTo: PDF listing argued against **Print to PDF** and against **full PDF
editors**. That is a developer's framing — it describes why the app got built. It is not why
anyone buys it.

Look instead at what someone actually does today when they need images turned into a PDF, or
pages pulled out of one: **they search the web, land on a free conversion site, and upload the
document to someone else's server.** Bank statements. Medical letters. Contracts. Passport
scans. The category is enormous, ad-funded, and most people use it slightly uneasily without
ever articulating why.

That is the competitor. Not Windows' own features.

**So every ClickTo listing leads with the alternative the reader is really weighing, and
resolves it with the thing that is genuinely true of these apps: the file never leaves the
machine.**

This is not a marketing claim to be careful with — the apps contain no networking code at all.
Say it plainly and often. **Don't** cite the manifest as proof: these are `runFullTrust` desktop
apps, which capability declarations don't sandbox, so the absence of `internetClient` shows
nothing. The proof is the code, not the package.

### The three pillars, present in every listing

1. **It starts where your files already are.** No import, no "open the app and browse." You
   right-click the selection you already made.
2. **Nothing is uploaded.** The whole job runs on your PC. No account, no sign-in, no network
   connection — the app behaves identically with the internet switched off.
3. **One job, done properly.** Not a suite, not a trial, no upgrade nag.

### Naming the competition — the hard rule

Store policy **10.1.1** forbids using other products' titles in your metadata or search terms
unless you publish them, and requires that nothing mislead customers about your relationship to
other products.

**Never name a competitor**, in the description, the search terms, or the screenshots. Write
about *the category*: "a conversion website", "free online converters", "uploading to someone
else's server". This is both policy-safe and better copy — it describes a behaviour the reader
recognises in themselves rather than picking a fight with a brand.

Cross-referencing the other ClickTo apps **is** permitted, because you publish them.

---

## 2. Standard listing structure

A guide to the sections a ClickTo description should cover, not a strict order — the live
listings already arrange them to suit their app. Sections 1, 3, 9 and 10 are near-identical
across the family; the rest are per-app.

| # | Section | Purpose |
|---|---|---|
| 1 | **The hook** | Name the upload-site alternative, resolve it in three sentences |
| 2 | **What it does** | The flow, plainly |
| 3 | **Why not a website** | Privacy, no size caps, no watermarks, no queue, works offline |
| 4 | **Why not the built-in Windows path** | Only where one exists (PDF: Print to PDF). Demoted, not deleted |
| 5 | **Why not a full suite** | Only where a heavyweight alternative exists |
| 6 | **Feature list** | Bulleted, concrete, no adjectives |
| 7 | **Output quality** | What the defaults give you without fiddling |
| 8 | **Supported formats** | Exact, with honest caveats about codecs and voices |
| 9 | **Private by design** | The pillar, stated as fact |
| 10 | **What it deliberately isn't** | Non-goals as a feature. Sets expectations, prevents bad reviews |
| 11 | **About ClickTo apps** | The family block — identical text in every live listing |

Section 10 is not modesty. Stating the non-goals up front is the single cheapest defence
against one-star reviews from people who wanted a different product.

---

## 3. The shared family block

Paste verbatim into every live listing. **List only apps that have shipped** — someone reading
a listing should be able to install everything it names. The block as it stands today:

```
ABOUT CLICKTO APPS

ClickTo apps each do one job, from the right-click menu in File Explorer, entirely on your own PC. No account, no sign-in, no upload, no network connection of any kind.

• ClickTo: PDF — combine images and scans into a single PDF
• ClickTo: Images — save the pages of a PDF as image files
• ClickTo: Slideshow — turn photos and music into a video or a PowerPoint
• ClickTo: Speech — turn documents into audio you can listen to anywhere

Each one is a separate free app. Install only the ones you need.
```

All four are live since 2026-11-21, so this is the block for every listing. The PDF 1.0.3 and
Slideshow 1.0.2 listings published that day already carry it. Only Images 1.0.0 and Speech 1.0.0
were submitted without each other's line, so each needs a listing-only update (no new package)
to match. A new app's line goes in family order as it ships.

Keep the wording identical across listings. Repetition is what makes separate pages feel like
one family; variation just reads as sloppiness. The in-app cross-promo panel uses the same
blurbs with a capitalised first letter (see `cross-promo-panel-brief.md`).

Update this block in **every live listing** whenever an app ships. Put it on the release
checklist, because it is exactly the sort of thing that silently goes stale.

---

## 4. Visual family conventions

Cross-selling in the Store is weak — there is no suite feature that reliably surfaces a
publisher's other apps. The family has to be carried by copy and by sight.

**Icons.** All four share the rounded tile, the fanned stack of three, and one accent element
on the front sheet. They differ by tile hue, by accent hue, and by sheet orientation. Each repo
has its own `tools/generate-icons.py` — same approach, but the copies have diverged (PDF draws a
badge, Slideshow a band and a play triangle, Images a band and a photo card, Speech a band,
text lines and sound waves), so start a new app from the closest one rather than expecting a
shared file.

**The accent element says what the app does.** Slideshow set the pattern by putting a glyph
*in* the band, and the two conversion apps extend it: their mark is the source document, with
the band, plus a second object showing what it turns into. Four tiles in four colours with the
same empty band on each would carry the family and say nothing about the apps — which is the
failure mode to avoid. Never reuse another app's glyph: the play triangle is Slideshow's.

| App | Tile | Accent | Sheets |
|---|---|---|---|
| ClickTo: PDF | indigo `#31418C` | red `#E04A3F` | portrait |
| ClickTo: Slideshow | teal `#0F6E63` | amber `#F2A03D` | landscape |
| ClickTo: Images | plum `#7A2D6E` | mint `#4FC9A0` | portrait |
| ClickTo: Speech | rust `#B04F1C` | sky `#7CC8F2` | portrait |

Images and Speech picked their hues **as a set, against the first two**, not one at a time. Do
the same for any new app: the icons side by side at 48 px, as in a search results page, are the
real test — check them together before committing.

**Screenshot 1** is the most important asset in any listing, more than the icon. Across the
family it should have the same composition every time: **the app's main window, filled with
real content, mid-task.** Same light theme, same clean desktop, 100% display scaling, captured
at native size rather than downscaled from 4K. ClickTo: PDF used 1366 × 768; ClickTo: Slideshow
used 1920 × 1080 and a composed editor-plus-player shot for screenshot 1.

Screenshot 2 is always **the Explorer context menu** with the app's verb visible. It sells the
"no need to open an app first" idea, and it is the shot that most obviously ties the four
together.

---

## 5. Search terms

Limit as documented in Partner Center: **7 terms, 30 characters each, 21 words total.**
*(Verify against Partner Center at submission — the original ClickTo: PDF term list totalled 24
words and would have been rejected or truncated.)*

Search terms are invisible to shoppers, so spend them on phrases the description cannot say
naturally. Two categories, roughly half each:

- **Task intent** — what someone types when they know what they want: `jpg to pdf`,
  `pdf to jpg`, `photos to video`, `pdf to mp3`
- **Escape intent** — what someone types when they have decided *not* to use a website:
  `offline pdf converter`, `without upload`, `no account`, `works offline`

The escape-intent half is the differentiated traffic and nobody else is bidding for it.

Never include a competitor's product name (policy 10.1.1).

---

## 6. Product name

Use the plain name — `ClickTo: PDF`, `ClickTo: Images`, `ClickTo: Slideshow`,
`ClickTo: Speech` — as both the manifest `DisplayName` and the displayed listing name.

Reserving descriptive variants defensively (e.g. `ClickTo: PDF – Combine Images into a PDF`)
is free and sensible, and stops someone else taking them. **Do not display them.** Policy
10.1.1: "Your product title or name must be unique and must not contain marketing or
descriptive text, including extraneous use of keywords."

---

## 7. Shared listing fields

| Field | Value |
|---|---|
| Category | Productivity (sub-category *File managers* if offered) |
| Copyright | `© 2026 Gavin Charlesworth` |
| Additional licence terms | Blank — Standard Application License Terms apply |
| Support contact | `thebureauofstuff@gmail.com` |
| Privacy policy | One page per app under the Bureau of Stuff GitHub Pages site |
| Price | Free, no in-app purchases |

**Age rating answers** carry over unchanged between apps — none of them collect data, connect
to a network, or contain user-generated content.

**Do not** pick *Photo & video editing* as the category for any of them, including Slideshow.
These are document and file utilities, and the Productivity audience is the one described in
every spec.

---

## 8. Honesty rules

Each listing must state its own real limitations in the description, not leave them for
reviewers to discover:

- **ClickTo: PDF** — HEIC needs *both* Microsoft's free HEIF Image Extensions **and** an HEVC
  decoder, because HEIC image data is HEVC-coded. Saying only "HEIF Image Extensions" sends
  users on a fix that will not work on a clean install.
- **ClickTo: Images** — output is rasterised; text in exported images is not selectable.
- **ClickTo: Slideshow** — mentions which transitions survive into the PowerPoint export.
- **ClickTo: Speech** — voice quality depends on the voices installed in Windows, and the
  listing links Microsoft's instructions for adding more. This is the highest-leverage sentence
  in that entire listing: it converts a would-be one-star "sounds robotic" review into a
  solved expectation.

Under-promising in the listing is free. Every one of these limitations will otherwise arrive
as a review.
