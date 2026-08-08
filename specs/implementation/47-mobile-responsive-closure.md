# Slice 47 — Mobile Responsive Closure

- **Status:** Approved by the product owner for implementation
- **Approval date:** 2026-08-08
- **Implementation owner:** Current Kimi CLI session
- **Database migration:** None
- **Dependency change:** None
- **Branch:** `fix/mobile-responsive-closure`

## Product intent

The MSA 2026 Phase 2 assessment lists a responsive UI as a basic requirement
("Web app displays nicely on both computer and mobile"; neglecting any basic
requirement results in an instant failure). The product owner has confirmed
that mobile-size responsiveness is a hard requirement, and has rejected the
desktop-only-with-README-justification escape path offered by the assessment
brief.

The product owner tested the application at handset widths (iPhone 16 Pro Max
440×956, Pixel 7 412×915, plus 375 px and 360 px classes) and reported two
defects:

1. **D0 — The mobile bottom navigation is not persistent.** It disappears
   while scrolling and reappears on reverse scroll. The product owner does
   not want hide-on-scroll behaviour; the bottom navigation must remain
   permanently visible.
2. **D1 — Page content is cut off on the right on essentially every page.**
   Passport region badges, member Home copy, and the Community masonry right
   column are all clipped at the viewport edge. The product owner's position,
   accepted here: a good mobile design is more than the absence of
   overflow — every page must render complete, mobile-composed content at
   handset widths.

## Root-cause findings (investigation before this contract)

- The current `main` source contains no hide-on-scroll logic for the bottom
  navigation (no scroll listeners, no `translate-y-full`, no headroom
  library, nothing in `AppShell` history). The nav is written as
  `fixed inset-x-0 bottom-0 z-40 md:hidden` in
  `frontend/src/app/AppShell.tsx`.
- The product owner's screenshots show the bottom navigation itself clipped
  at the right edge (the Leaderboard tab cut in half). A `fixed inset-x-0`
  element rendering wider than the visible viewport indicates the fixed
  element is pinned to the layout viewport rather than the visual viewport.
- The primary suspected source of layout-viewport widening is a horizontal
  overflow in the AppShell header: the BrandMark wordmark image
  (`frontend/src/components/BrandMark.tsx:17`, `h-8 w-auto`, ~111 px wide)
  is only hidden below 360 px, and the signed-in right-hand control cluster
  (~188 px for a member, more for Organizer/Admin with Manage/Review
  buttons) pushes the non-wrapping header flex row past the
  343 px content width available at 375 px. This makes every page
  horizontally scrollable for signed-in users at 360–440 px.
- `frontend/index.html:6` lacks `viewport-fit=cover`, so the bottom
  navigation's `env(safe-area-inset-bottom)` padding is dead code and the
  area below the nav shows body background on notched devices.
- iOS-class mobile browsers have known quirks where `position: fixed`
  elements mis-place during scroll in the presence of a permanently visible
  `backdrop-filter` layer (the sticky header uses `backdrop-blur-xl`).
- `frontend/src/components/maps/QuestMap.tsx` and
  `frontend/src/components/maps/CoordinatePicker.tsx` use
  `gestureHandling="greedy"`, so one-finger touch pans the full-width map
  instead of scrolling the page (scroll trap).
- ~18 page shells use `vh`-based heights instead of `dvh`, causing layout
  jumps under mobile dynamic toolbars.
- A full audit of all 20 pages found page-level code is otherwise largely
  mobile-considered; remaining minor items: Leaderboard podium column width,
  QuestListPage control-row wrapping below `sm`, and guest Home stat-tile
  crowding.

## Decisions recorded from the product-owner conversation

1. Mobile-size responsiveness is a mandatory acceptance condition, per the
   MSA basic requirements.
2. The bottom navigation must be permanently visible at every scroll
   position and in every scroll direction; no auto-hide design is accepted.
3. Acceptance is upgraded from "no horizontal scrollbar" to: every page at
   360–440 px renders complete, unclipped, mobile-composed content
   (single column or sensible two-column), with no gesture traps and a
   persistent bottom navigation.
4. This Slice adapts the existing design to handset widths. A visual or
   information-architecture redesign is a product-scope change and is
   explicitly out of scope pending separate approval.
5. Test widths: 440×956 (iPhone 16 Pro Max), 412×915 (Pixel 7), 375×812,
   360×800. 440 px sits below the `sm` (640 px) breakpoint, so all `sm:`/
   `md:`-prefixed styles are inactive there; audits must cover all four
   widths, not just 375 px.
6. All specification records for this Slice are written in English, per the
   product owner's instruction.
7. The freshness of the production deployment is uncertain (one earlier
   screenshot showed a four-tab bottom navigation without Leaderboard).
   Deployment is an approval boundary; this Slice only verifies and reports
   deployment freshness and requests a separate decision.

## Scope

### P0 — Measured baseline (drives the fix list)

- Run the local backend with seed data plus the built frontend. At the four
  test widths, for guest, member, and Admin identities, visit every primary
  route; capture screenshots; measure `scrollWidth` vs `clientWidth`; and
  enumerate every element whose `getBoundingClientRect().right` exceeds
  `innerWidth` so the true clipping sources are known before fixing.
- Record the measured findings in the completion report.

### P1 — Persistent bottom navigation (D0)

- Add `viewport-fit=cover` to the viewport meta in `frontend/index.html`.
- Render the mobile bottom navigation through `createPortal` to
  `document.body` (the established `RewardToastHost` pattern in
  `frontend/src/components/reward/RewardFeedbackProvider.tsx`) and add a
  GPU-compositing hint (`transform-gpu`), making it structurally immune to
  ancestor and compositing quirks.
- Acceptance: at all four widths, at any scroll position and direction, the
  navigation stays glued to the visual viewport bottom with all five tabs
  fully visible (none clipped).

### P2 — Header overflow (D1 primary suspect)

- Hide the BrandMark wordmark image below `sm` (keep the leaf roundel).
- Hide the sound toggle below `sm`.
- Give guests a mobile-visible icon-only Sign-in affordance (the current
  text button is `hidden sm:inline-flex`).
- Add `overflow-x: clip` on `body` in `frontend/src/index.css` as a safety
  net, and verify the sticky header still works.

### P3 — Content-level clipping

- Fix every overflow source measured in P0 (known suspects: the Passport
  region-badge row, member Home cards, the Community masonry container).
  Preferred tools: `min-w-0`/`max-w-full` on containers, `minmax(0,1fr)`
  grid tracks, truncation for long badges, breakable long text.

### P4 — Interaction traps and polish

- `gestureHandling="greedy"` → `"cooperative"` in `QuestMap.tsx` and
  `CoordinatePicker.tsx`.
- Replace `vh`-based page-shell heights with `dvh` (~18 occurrences,
  verifying each substitution is semantics-preserving).
- Leaderboard podium columns: narrower on mobile
  (`frontend/src/pages/LeaderboardPage.tsx`).
- QuestListPage control row below `sm`: stop the view toggle dropping onto
  its own row.
- Guest Home stat tiles: relieve label crowding.

### P5 — Tests

- Keep the existing frontend suite green; update assertions invalidated by
  class changes.
- Add focused AppShell coverage: the portalled bottom navigation renders
  all navigation items, and the guest Sign-in affordance is present.

## Verification contract

- Frontend gates from `AGENTS.md`: `npm run lint`, `npm run type-check`,
  `npm run test -- --run`, `npm run build` (no backend changes; backend
  gates not applicable).
- Measured matrix at 440×956, 412×915, 375×812, 360×800 for guest, member,
  and Admin on every primary route:
  - `document.documentElement.scrollWidth <= clientWidth`;
  - no element with `rect.right > innerWidth + 1`;
  - bottom navigation `getBoundingClientRect().bottom` equals the visual
    viewport height at every tested scroll position and direction;
  - map areas scroll the page with one finger and pan with two;
  - the sticky header still sticks with `overflow-x: clip` applied.
- Before/after screenshots attached as report evidence.
- One independent read-only review after implementation evidence exists
  (fresh Kimi K3 or Codex session chosen by the product owner), followed by
  at most one concentrated correction pass and a targeted closure check for
  original Blocker/Major findings.
- Real-device re-verification by the product owner is requested because
  iOS-specific fixed-positioning behaviour cannot be fully reproduced
  locally.

## Explicit exclusions

- No visual, colour, or information-architecture redesign.
- No backend changes, no dependency changes, no database migration.
- No new Cypress end-to-end suite.
- No commit, push, pull request, or deployment without explicit product
  owner approval.

## Risks

- P0 measurement may reveal more clipping sources than the static audit
  found. If the measured workload stays small, one Slice closes everything;
  otherwise split into Slice A (breakage: P0–P3) and Slice B (polish: P4),
  informing the product owner first.
- iOS Safari real-device behaviour cannot be reproduced locally; mitigated
  by the structural fix plus product-owner device verification.
