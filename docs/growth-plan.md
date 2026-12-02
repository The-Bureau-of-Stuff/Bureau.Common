# ClickTo — growth and promotion plan

*Historical: kept as written in October 2026. Since then all four ClickTo apps went live (Images
and Speech on 2026-11-21), and on 2026-12-01 the app repos became public in the
`The-Bureau-of-Stuff` org, replacing the `gavinjc` showcase mirrors described in §2.1.*

Written 2026-10-01, revised 2026-10-02. Against two live Store apps (ClickTo: PDF, ClickTo:
Slideshow), two planned (Images, Speech), one paid app in development — a **local photo and file
indexer** running models on NPU/GPU/CPU for face, topic and geolocation recognition — and a mobile
game that may also go to the Store.

---

## Goals, in the owner's words

1. **As many people as possible using and *liking* the apps**
2. **Resume value** — evidence of shipping, and of judgement
3. **A paid app later**, launching from the same publisher account

These are not three separate problems. Goal 3 is what orders the list, and goal 1's emphasis on
*liking* rather than merely reaching is what sets the sequence inside it.

### The strategic frame

Once a paid app exists on this account, **every install of a free ClickTo app is a person you
can put it in front of, for free, forever.** Install base now is marketing budget later. That
single fact promotes the in-app cross-promotion panel from a nice-to-have to the most valuable
thing on this list, and it means building it properly *before* there are four apps to retrofit.

**The paid app sharpens this considerably.** A local photo indexer doing facial recognition is a
different category from a right-click converter, but it is the *same promise, escalated* — and
audience overlap is what makes cross-promotion work, not category adjacency. Someone who
installed ClickTo: PDF rather than upload a bank statement to a converter site is precisely the
person who does not want their family photos face-scanned by a cloud service.

So the free apps are not merely an install base for the paid app. They are a **pre-qualified**
one: people who have already demonstrated they will choose a local tool over a convenient cloud
one, which is exactly the disposition the paid app needs and exactly the audience that is hardest
to buy.

### The tension to respect

Reach and liking pull against each other. A Hacker News spike sends a large number of people who
are not your audience, and a fraction of them rate badly on the way out. **Driving traffic at an
app with unresolved rough edges converts attention into a permanent bad average**, and a Store
rating is very hard to move once it has settled.

So: fix, then build the loop, then reach. Never the other way round.

---

## P0 — Protect the rating. Do before any traffic.

Everything here exists to stop reach turning into one-star reviews.

*Status 2026-10-02: 0.1–0.3 are done (details in each row). 0.4 has one leftover.*

| # | Action | Why | Effort |
|---|---|---|---|
| 0.1 | **Done 2026-09-26** (Slideshow `submission-checklist.md` §8, in the private store notes; the separate §8 "Spec §7 acceptance walk" was closed 2026-10-02). Close the open verification gaps in `submission-checklist.md` §8 — real phone-camera photo with genuine EXIF, multi-track audio playlists, `.ogg`/`.opus` through the WinUI picker | These are precisely the shape of "doesn't work with my files" reviews, which are unanswerable after the fact. The EXIF one matters most: all testing so far used synthetic tags, a double-rotation bug was already found there once, and "photos appear upright" is an explicit listing claim | Half a day |
| 0.2 | **Done** — Slideshow shipped with the same About dialog and all three buttons (Slideshow commit `e727434`). Confirm ClickTo: Slideshow has the diagnostics panel ClickTo: PDF has — Copy diagnostic info / Open logs folder / Report a problem | Turns "it broke" into an email you can answer instead of a review you cannot. This is a rating feature disguised as a support feature | 1 hour |
| 0.3 | **Done** — shipped in ClickTo: PDF 1.0.1 (ClickToPDF commit `96c5eb0`); Slideshow carries the same text. Ship the HEIC message fix in ClickTo: PDF (names **both** HEIF Image Extensions and an HEVC decoder) | A user who follows the current message installs one thing, still fails, and blames the app | Already drafted as a Claude Code prompt |
| 0.4 | **Mostly done** (PDF listing revision 2; Slideshow listing verified 2026-09-26). **Leftover:** both listings say the app tells you *exactly which* component is missing, but the message always names both (`listing.md:107`, `clickto-slideshow-listing.md:82`). Re-read both listings for anything the app cannot actually do | The honest-limitation copy is a *liking* strategy, not a compliance one. The Speech honesty rule in `family-guide.md` §8 is the model: it converts a would-be one-star into a solved expectation before download | 1 hour |

---

## P1 — Build the compounding assets

These pay off on every install from here on, and they get harder to add the longer you wait.

### 1.1 In-app review prompt — the single biggest lever

Store ranking and conversion both lean heavily on rating *count*. Two apps with a handful of
reviews stay invisible in search regardless of everything else on this list.

Use [`StoreContext.RequestRateAndReviewAppAsync`](https://learn.microsoft.com/en-us/uwp/api/windows.services.store.storecontext.requestrateandreviewappasync?view=winrt-22621)
— it shows the Store's own dialog in-app, with no browser trip, which is where most people
abandon.

Two implementation notes:

- In a WinUI 3 desktop app, `StoreContext.GetDefault()` needs the window handle via
  `WinRT.Interop.InitializeWithWindow.Initialize` — the same pattern both apps already use for
  `FileOpenPicker` (PDF's `PickImagesAsync`, Slideshow's `OpenButton_Click`).
- It lives in the shared `Bureau.Common` library, so it is built once for every app.
- **Timing is a satisfaction question, not just a conversion one.** Fire it after a *successful
  save*. Never at launch, never after an error, never when a codec was missing. Prompt at the
  wrong moment and you are systematically harvesting your most frustrated users. Once per
  install, and never again if they decline.

Never offer anything in exchange for a review — that is a policy violation.

### 1.2 Cross-promotion panel, built to extend

A section in the About panel listing the other ClickTo apps, each opening its Store page via
`ms-windows-store://pdp/?ProductId=…`. Policy-clean because you publish them all (10.1.1 only
prohibits using *other* publishers' product names).

Design it now to hold **more than ClickTo apps**, because the paid indexer belongs in it too.
A flat list of "other apps from The Bureau of Stuff" ages better than a list labelled "other
ClickTo apps".

**The trap:** the obvious way to make this extensible is to fetch the app list from a URL, so the
paid app can be added without updating anything. **Do not.** Your entire differentiator — staked
out in the listings and the privacy policies — is that these apps make no network
connections whatsoever and behave identically offline. One remote config call destroys a claim
every product in the family is built on. Hardcode the list; accept that adding an entry means a small update
to each app. That is the cost of the thing that makes you different, and it is cheap — cheaper
still because the list lives once, in the shared `Bureau.Common` library, rather than in each
repo.

### 1.3 Campaign IDs on every outbound link

Partner Center supports [custom promotion campaigns](https://learn.microsoft.com/en-us/windows/apps/publish/attract-customers-and-promote-your-apps):
append a CID to the Store URL and get page views and conversions reported per campaign.

Set these up **before** posting anywhere. Without them you cannot tell which channel worked, and
you will repeat the one that did not.

### 1.4 Reply to every review in Partner Center — ongoing, forever

The most underused thing available to you. Free, public, and people genuinely do revise a low
rating when the developer turns up and fixes their problem.

It is also the clearest signal to someone reading your Store page that there is a person behind
the app, which converts browsers better than any screenshot — and it is good resume evidence in
its own right.

Templates are in the appendix so you are not composing at 11pm when the first one-star lands.

---

## P2 — Owned surface and durable discovery

### 2.1 READMEs that surface the documentation — highest leverage for goal 2

**This is the part I would push hardest on, because you are sitting on something unusual and it
is currently invisible.**

Your repos contain technical specs, a decision record with rejected alternatives and the
reasoning behind them (Slideshow's `docs/clickto-slideshow-decisions.md`; ClickTo: PDF has a spec
but no decision record), submission checklists, and a `CLAUDE.md` with real engineering
standards. Almost no hobby project has that — it is evidence of judgement, not just output.

**Constraint, as of 2026-10-01:** the app repos are private, so READMEs there are invisible.
The public surface is the showcase mirrors on `gavinjc` — today only `gavinjc/ClickToPdf`
exists, and its README is out of date (still says "public, MIT" and "v1.0.0", and has the Store
link at the bottom). So the work is:

- Fix the ClickToPdf showcase README: Store link at the top, current version, no MIT claim.
- Add a showcase mirror for ClickTo: Slideshow, with its decision record — the strongest
  single document across the family.
- A pinned GitHub profile README that frames the family as one deliberate thing rather than
  unrelated repos.

`docs/` stays out of the ClickToPdf mirror by policy, so decide per document what is safe to
publish before copying a spec or decision record into a mirror.

Cost: an afternoon. Return on the resume goal: larger than several thousand extra installs.

### 2.2 AlternativeTo listings — best external fit for your positioning

Your whole argument is *don't upload your bank statement to a converter website*. AlternativeTo
is where people go when they have decided to replace exactly those sites. Listing both apps as
alternatives to the online converters captures the escape-intent traffic your Store search terms
already target. Free, durable, and a far better fit than generic app directories.

When the indexer ships, it belongs there too — against the cloud photo libraries, which is a
much larger and more motivated search than "pdf converter".

### 2.3 A landing page per app, under a promise rather than a brand

You are already serving privacy policies from GitHub Pages. A page per app on the same domain
captures search traffic the Store listing cannot rank for, gives you something to link from
Reddit that is not a Store page, and makes The Bureau of Stuff look like a thing rather than a
publisher name.

**Lead the site with the promise, not the product family.** "Everything runs on your computer.
Nothing is ever uploaded." is the line that holds ClickTo and the indexer together; "ClickTo" is
not, because the indexer is not a ClickTo app and should not pretend to be. Site structure:
the promise at the top, then two lines under it — the right-click utilities, and the indexer.

### 2.4 Cheap Store-side wins

Microsoft's own featuring guidance favours good screenshots, 16:9 hero art, **multi-market and
multi-language listings**, and a single unified app version. You have the first two. Adding
markets is clicking through Partner Center. Adding **languages** is real work: both apps ship
English only (one `Strings/en-us/Resources.resw`, `<Resource Language="en-US" />`), so each new
language means translating the UI strings and the long listing description. The UI is already
wired for localization (`x:Uid` throughout), so it is translation work, not code work.

---

## P3 — The reach plays. Two posts, in this order.

### 3.1 The MediaComposition finding — the warm-up

**Why `MediaComposition` structurally cannot produce a transition, and the Win2D →
`MediaStreamSource` → `MediaTranscoder` pipeline built instead.**

Genuinely novel: not in Microsoft's documentation, it cost a gated spike to establish, and anyone
searching for it today finds nothing. Draft exists at
`ClickToSlideshow/docs/mediacomposition-writeup-draft.md` (every code claim checked against
the source 2026-10-02); the decision record was most of it.

Audience is narrow — Windows media devs — so treat this as the piece that establishes you write
these, not as the one that moves numbers.

### 3.2 The NPU post — the one worth real effort

**What it is actually like shipping local models across NPU, GPU and CPU fallback on consumer
Windows hardware.**

This is the bigger play by some distance. Local inference on consumer NPUs is current, badly
documented, and has far more search volume and Hacker News appetite than WinUI media APIs. It
also markets the paid app *directly*, where MediaComposition only markets Slideshow obliquely.

Hold it until the indexer is close enough that the post can point somewhere. Spending the best
material before there is anything to install wastes it.

### 3.3 Then the posts

Hacker News "Show HN", then Reddit — r/Windows11, r/software, r/privacy. One post per app, not
per subreddit.

- Lead with the annoyance, not the app. *"I got annoyed that Windows can't get images out of a
  PDF without a website"* is the genre that works; a promo post is the genre that gets flagged.
- Disclose that you made it.
- Do not cross-post identical text — spam filters catch it and so do moderators.
- Read each subreddit's self-promotion rules first; they differ and they are enforced.

---

## P4 — When the paid app is close

- Add it to the cross-promotion panel in every free app.
- Check the Partner Center **acquisition report** to see which channels actually converted, rather
  than guessing from memory.
- Publish the NPU post (3.2) to coincide, not before.
- Settle the biometric-data question below — it constrains architecture, not just copy.

---

## Do not bother

- **Paid promotion of any kind.** Microsoft no longer runs its own app ad network, and promotional
  codes and sale pricing — the two main Partner Center promo tools — are both meaningless for free
  apps.
- **Video demos and YouTube.** High effort, low return for utilities at this scale.
- **Cold press outreach** to the big Windows outlets. They rarely cover free single-job utilities
  without a hook.

---

## Expectations, honestly

A free Windows utility with no budget typically does **hundreds to low thousands of installs in
its first year** unless something catches. That is not failure.

Critically, **the resume value does not depend on that number at all.** Four coherent shipped
apps with real documentation is the asset whether they do 300 installs or 30,000. Do not read a
modest install count as a verdict on the work.

---

## Open decisions

**Brand architecture — settled enough to act on.** The paid indexer is a separate product, not a
fifth ClickTo. ClickTo means *one job, from the right-click menu, instant*; an indexer is a
long-running, library-scale thing of a completely different shape, and stretching the name over
both would weaken what ClickTo currently means. What carries across is **the promise, not the
name** — so The Bureau of Stuff becomes the thing that means local-first, with ClickTo as one
line under it.

*(This supersedes the earlier "bundle or separate, cross-promotion is weaker if separate" framing,
which was wrong: the category differs but the buyer does not.)*

**Biometric data — resolve before the architecture sets.** Facial recognition carries regulatory
surface the ClickTo apps do not: biometric data is a special category under GDPR Article 9,
Illinois BIPA has real teeth, and Microsoft Store policy has its own requirements. Fully-local
processing is what makes it defensible, but that has to be stated precisely in the listing and
the privacy policy — and it constrains design. Specifically: anything that leaves the machine,
including a crash log that happens to carry a thumbnail or a face embedding, breaks the claim.
Decide this before the diagnostics path is built, not after.

**The mobile game.** Keeping it under the same publisher helps account standing, but it should not
carry the ClickTo name — the brand means *one job, from the right-click menu, nothing uploaded*,
and a game is none of those. Note also that the Store's **2:3 poster art is strongly recommended
for games** specifically, where it is not for apps.

**Before doing anything else on this list**, spend ten minutes in the Partner Center acquisition
report. It shows where installs come from and which Store searches surface you. Data before
effort.

---

## Appendix — review reply templates

Reply to everything, including the good ones. Keep replies short, specific, and never defensive.
Reviews are public and read by prospective users far more than by the reviewer.

**Five stars, no detail**
> Thanks — glad it's useful. If there's anything you'd want it to do that it doesn't, the Report
> a problem link in the app reaches me directly.

**A genuine bug**
> Thanks for the detail, that's a real bug and I can reproduce it. Fixed in the next update. If
> you'd like a note when it ships, the Report a problem link in the app reaches me directly.

*(Then actually reply again when it ships. That is what moves a rating.)*

**A missing format or codec — e.g. HEIC**
> HEIC needs two free Microsoft extensions, not one: HEIF Image Extensions and an HEVC decoder.
> That's a Windows requirement rather than an app one. Since version 1.0.1 the app names both in
> its message — if you're on an older version, updating will show it. Sorry for the runaround.

**Asking for something that is a deliberate non-goal**
> Reasonable ask, and I'm not going to do it — the app stays deliberately small and that would
> make it a video editor. [Other app] may be closer to what you want.

*Never apologise for a non-goal. Explaining the boundary reads as confidence; waffling reads as
incompetence.*

**Angry one-star, no detail**
> Sorry it didn't work for you. I'd genuinely like to fix it — the Report a problem link in the
> app opens an email with your app details already filled in, and I answer those.

*(Report a problem is a `mailto:` link, which can't attach files. From the shared
`Bureau.Common` About dialog onward it pre-fills the app, Windows and WindowsAppSDK versions in
the body and asks the user to attach the log from Open logs folder. Before that release it sends
a subject line only — don't promise more than that.)*

**A complaint that is actually about Windows**
> That one's a Windows limitation rather than something the app controls — [one-sentence
> explanation]. Here's the workaround: [...]. I'll make the app explain it better.

**Never:** argue, mention the rating, ask them to change it, or reply at length. One short
paragraph, a concrete next step, done.
