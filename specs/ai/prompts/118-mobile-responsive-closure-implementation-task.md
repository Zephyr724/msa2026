# Prompt 118 — Mobile Responsive Closure Implementation Task

## Source

Detailed implementation task for Slice 47, written by the implementation
owner after the product owner approved the contract
(`specs/implementation/47-mobile-responsive-closure.md`, prompt record
`specs/ai/prompts/117-mobile-responsive-closure.md`) and asked for the
concrete task document required by the repository workflow. Incorporates the
P0 measured baseline taken on 2026-08-08 (Playwright, four widths, three
identities, all primary routes; 61 screenshots in `/tmp/slice47-baseline/`).

## P0 measured baseline (observed facts)

Global document overflow (`scrollWidth − clientWidth`), identical on every
route including `/organizer/quests` and `/admin/reviews`:

| identity | 440 px | 412 px | 375 px | 360 px |
| --- | --- | --- | --- | --- |
| guest | 0 | 0 | 0 | 0 |
| member | 0 | 0 | 0 | +13 |
| admin | +9 | +37 | +74 | +89 |

- The source is the AppShell header right-hand cluster
  (`frontend/src/app/AppShell.tsx:136`, `div.ml-auto.flex.items-center.gap-1.5`)
  with a fixed intrinsic width of ~449 px (PlayerStatusCapsule +
  ThemeSwitcher + SoundToggle + Manage/Review + profile + sign-out). The
  product owner's "content is clipped everywhere" symptom is this
  document-level horizontal scroll shifting the page under the viewport.
- `/settings/profile` (member): the "Show my community on my private
  Passport" label row overflows +36 px at 375 and +51 px at 360.
- `/quests/:id` completed-quest stamp (`w-[190%] max-w-none`) bleeds past
  both edges but is ancestor-clipped and does not inflate `scrollWidth`;
  visually verify whether the bleed still looks intentional after P2.
- `/community` decorative span (`-inset-12 opacity-[0.08]`) bleeds ~90–99 px
  right; ancestor-clipped, cosmetic.
- Bottom nav disappearance was **not reproduced** in desktop Chrome
  emulation: `navBottom == innerHeight` at scrollY 0/mid/bottom on every
  route × width × identity, and no tab is clipped at any measured width.
  The real-device symptom is attributed to layout-viewport widening from the
  header overflow plus mobile-browser fixed-position quirks; the structural
  P1 fix proceeds as contracted.
- Guest pages are completely clean; horizontal scroll containers (home
  carousel, category chip rail) are intentional and excluded.

## Implementation tasks

### P1 — Persistent bottom navigation (D0)

1. `frontend/index.html:6` — viewport meta gains `viewport-fit=cover`.
2. `frontend/src/app/AppShell.tsx` — render the mobile bottom nav via
   `createPortal(..., document.body)` (pattern:
   `frontend/src/components/reward/RewardFeedbackProvider.tsx:146`); add
   `transform-gpu` to the nav; keep `md:hidden`, `z-40`, the safe-area
   padding, and `main`'s `pb-20 md:pb-0`. No auto-hide logic may exist.

### P2 — Header overflow (D1 primary source)

3. `frontend/src/components/BrandMark.tsx:17` — wordmark image
   `max-[359px]:hidden` → `max-sm:hidden`.
4. `AppShell.tsx` `SoundToggle` — hide below `sm`
   (`hidden sm:inline-flex`).
5. `AppShell.tsx` guest "Sign in" — replace `hidden sm:inline-flex` with a
   mobile-visible icon-only square button (text label from `sm` up).
6. Re-measure the admin header at 360 px; if it still overflows, reduce the
   cluster further (e.g. icon-only Manage/Review already; consider hiding
   the XP capsule below `sm`) until admin overflow is 0 at all four widths.
7. `frontend/src/index.css` — `body { overflow-x: clip; }` safety net;
   verify the sticky header still sticks.

### P3 — Content-level clipping

8. `frontend/src/pages/ProfileSettingsPage.tsx` — the "Show my community on
   my private Passport" label row must wrap/shrink within the viewport at
   360 px (`min-w-0`, breakable text, or responsive gap).
9. Re-run the P0 overflow scan after P2; fix any remaining measured
   offender with `min-w-0` / `minmax(0,1fr)` / truncation. Confirm the
   completed-quest stamp and community decorative span remain
   ancestor-clipped and visually acceptable.

### P4 — Interaction traps and polish

10. `frontend/src/components/maps/QuestMap.tsx:69-73` and
    `CoordinatePicker.tsx:79-83` — `gestureHandling` `greedy` →
    `cooperative`.
11. Replace `vh`-based page-shell heights with `dvh` (~18 occurrences,
    e.g. `min-h-[calc(100vh-4rem)]` → `min-h-[calc(100dvh-4rem)]`); verify
    each substitution preserves intent.
12. `frontend/src/pages/LeaderboardPage.tsx:457,511` — podium columns
    narrower on mobile (e.g. `w-[6.5rem] sm:w-28`).
13. `frontend/src/pages/QuestListPage.tsx:170` — control row below `sm`
    keeps the view toggle on the first row.
14. `frontend/src/pages/HomePage.tsx:419-430` — guest stat tiles: relieve
    label crowding at 360–440 px.

### P5 — Tests

15. Keep the existing frontend suite green; update assertions invalidated by
    class changes.
16. Add focused AppShell coverage: the portalled bottom navigation renders
    all navigation items; the guest Sign-in affordance is present.

## Verification

- Gates (`frontend/`): `npm run lint`, `npm run type-check`,
  `npm run test -- --run`, `npm run build`.
- Re-run the full P0 measurement matrix (4 widths × 3 identities × all
  primary routes): document overflow 0 everywhere; no element right of
  `innerWidth + 1` outside intentional scroll containers; bottom nav glued
  to the viewport bottom at scroll top/mid/bottom; map one-finger page
  scroll; sticky header intact. Save after-screenshots to
  `specs/implementation/evidence/47-mobile-responsive-closure/` for the
  completion report.
- Write `specs/implementation/reports/58-mobile-responsive-closure-completion.md`
  with observed facts only, then request one independent read-only review
  (fresh Kimi K3 or Codex session chosen by the product owner).
- Ask the product owner to re-verify on a real device (iOS-specific
  fixed-positioning cannot be fully reproduced locally) and report
  production-deployment freshness as a separate decision item.

## Boundaries

No backend change, no dependency change, no database migration, no visual
or information-architecture redesign, no new Cypress suite, and no commit,
push, pull request, or deployment without explicit product-owner approval.
