# Mobile responsive closure completion report

- **Date:** 2026-08-08
- **Slice:** 47 — Mobile Responsive Closure
  (`specs/implementation/47-mobile-responsive-closure.md`,
  `specs/ai/prompts/117-mobile-responsive-closure.md`,
  `specs/ai/prompts/118-mobile-responsive-closure-implementation-task.md`)
- **Branch:** `fix/mobile-responsive-closure`
- **Implementation status:** Complete locally; production code changes are
  uncommitted pending independent review and product-owner commit approval

## Implemented scope

- **D0 — persistent bottom navigation.** The mobile bottom navigation now
  renders through `createPortal` to `document.body` with `transform-gpu`,
  structurally immune to ancestor influence and compositing quirks, and the
  viewport meta gained `viewport-fit=cover` so the existing safe-area
  padding takes effect. No auto-hide behaviour exists.
- **D1 — header overflow (the measured root cause of "every page clips").**
  The BrandMark wordmark is hidden below `sm` (leaf roundel remains), the
  sound toggle is hidden below `sm`, guests get a mobile-visible icon-only
  Sign-in button, and `body` gained `overflow-x: clip` as a non-scroll-
  container safety net.
- **Content-level clipping.** The "Show my community on my private Passport"
  settings label now wraps within the viewport.
- **Interaction traps.** Both Google Maps surfaces use
  `gestureHandling="cooperative"` (one finger scrolls the page, two fingers
  pan the map).
- **Polish.** ~20 page shells moved from `vh` to `dvh` heights; the
  Leaderboard podium columns are narrower on mobile; the QuestList control
  row keeps the view toggle on the first row below `sm`; guest Home stat
  tiles use smaller mobile padding/label.
- **Unsaved-changes alert overflow (follow-up fix).** The QuestForm blocker
  alert no longer lets the "Leave page" button escape the alert box on
  narrow viewports: daisyUI 5's `.alert` grid-column layout is overridden
  with `flex flex-col items-stretch gap-3 sm:flex-row sm:items-center`, the
  text block uses `min-w-0 flex-1`, and the button row uses `flex shrink-0
  gap-2 max-sm:justify-end` (prompt record
  `specs/ai/prompts/119-unsaved-changes-alert-overflow-fix.md`).
- **Tests.** Two focused AppShell integration tests: the portalled bottom
  navigation mounts at `document.body` with all items (member and guest),
  and the guest Sign-in affordance is present.

## Files changed

- `frontend/index.html`
- `frontend/src/app/AppShell.tsx`, `frontend/src/app/ErrorBoundary.tsx`
- `frontend/src/components/BrandMark.tsx`
- `frontend/src/components/community/CommunityProfileCard.tsx`
- `frontend/src/components/maps/QuestMap.tsx`,
  `frontend/src/components/maps/CoordinatePicker.tsx`
- `frontend/src/index.css`
- `frontend/src/pages/` (17 files: vh→dvh shells plus the Leaderboard
  podium, QuestList control row, and Home stat-tile polish)
- `frontend/src/components/organizer/QuestForm.tsx` (blocker alert layout)
- `frontend/tests/integration/AppShell.test.tsx`
- `specs/implementation/evidence/47-mobile-responsive-closure/` (51
  post-fix screenshots)
- Specification records listed in the header

No backend file, dependency, schema, or migration changed.

## Verification commands and observed results

| Command | Observed result |
| --- | --- |
| `npm run lint` | Passed: 0 warnings, 0 errors (215 files) |
| `npm run type-check` | Passed |
| `npm run test -- --run` | Passed: 61 test files, 496 tests |
| `npm run build` | Passed; pre-existing large-chunk advisory only |

Measured matrix (Playwright; 440×956, 412×915, 375×812, 360×800; guest,
member, admin; every primary route; local backend + dev server):

- `documentElement.scrollWidth === clientWidth` on every route × width ×
  identity (baseline before the fix: admin +9/+37/+74/+89 px and member
  +13 px at 360 px, on every route).
- Bottom navigation `getBoundingClientRect().bottom === innerHeight` at
  scroll top/middle/bottom on every route; `parentElement === document.body`
  confirmed; no tab clipped at any width.
- Admin header overflow 0 at all four widths (baseline +89 px at 360 px).
- `/settings/profile` overflow 0 at 360/375 px (baseline +51/+36 px).
- Leaderboard podium fits at 360/375 px; QuestList view toggle shares the
  first control row at 375 px; guest Sign-in icon visible inside the
  viewport at 360 px.
- Sticky header still sticks (`rect.top === 0` at scrollY 500) with
  `overflow-x: clip` applied.
- Map view loads without document overflow; `gestureHandling="cooperative"`
  is source-verified (one-finger-page-scroll behaviour itself not
  script-verified).

Follow-up alert fix (2026-08-08, same gates re-run after the change, all
passed with the same observed results as the table above): the fixed
blocker-alert markup was rendered against the built stylesheet in Playwright
at 412×915; the text stacks above the right-aligned Stay / Leave page
buttons and both buttons sit fully inside the alert box.

Evidence: `specs/implementation/evidence/47-mobile-responsive-closure/`.

## Known limitations

- ~~Real-device re-verification of the bottom navigation is still
  required.~~ **Closed 2026-08-08:** the product owner confirmed on a real
  device that the bottom navigation no longer disappears on scroll. (The
  symptom had never been reproducible in desktop Chrome emulation, before or
  after the structural fix.)
- The completed-quest "MISSION COMPLETE" stamp and the Community decorative
  topography span still bleed past the viewport edges by design; both are
  ancestor-clipped and produce no document overflow (measured).
- The freshness of the production deployment relative to `main` was not
  verified; deployment remains a separate approval item.

## Review status

Implementation evidence (this report, the contract, the prompt records
including `specs/ai/prompts/119-unsaved-changes-alert-overflow-fix.md`, and
the screenshot evidence directory) exists. The single independent read-only
review was performed on 2026-08-08 by a fresh Kimi K3 sub-agent, independent
of the implementation owner; the record is
`specs/ai/reviews/99-mobile-responsive-closure-k3-review.md`. Verdict:
approve — commit-ready; Blocker 0, Major 0, Minor 4 (all deliberate-behavior
or process notes requiring no correction). The reviewer independently re-ran
all four frontend gates with passing results. No production file was staged,
committed, pushed, deployed, or added to a pull request when this report was
written.
