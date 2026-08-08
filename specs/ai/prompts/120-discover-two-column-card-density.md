# Discover two-column card density — implementation prompt record

- **Date:** 2026-08-08
- **Branch:** `fix/mobile-responsive-closure` (continued work; change is
  uncommitted pending review and product-owner commit approval)
- **Record type:** faithful summary of the interactive instruction and the
  approved design decision

## Instruction (reconstructed)

The product owner reported that the Discover page (`/quests`) shows quest
cards in a single column on mobile, so information density is very low and
growing quest counts require long scrolling; this does not match mobile
design conventions. The owner asked for research first — no code changes —
considering a two-column layout, a different mobile card layout, or a better
suggestion, and then a stated decision.

## Research findings presented to the owner

- The Discover grid was `grid gap-5 md:grid-cols-2 lg:grid-cols-3`
  (`frontend/src/pages/QuestListPage.tsx`); each `QuestCard` is a full
  vertical card (~480 px tall, matching the `h-[30rem]` skeleton), so a
  915 px-tall phone viewport shows fewer than 2 cards.
- `QuestCard` is also used by `HomePage` (84 vw-wide snap carousel on
  mobile); `OrganizerQuestListPage` uses its own `ManagedQuestCard` and is
  unaffected.
- Options compared: (A) two columns with a compact card (~7 cards per
  viewport, the Airbnb/AllTrails mobile pattern); (B) horizontal list rows
  (~5-6 per viewport, utility-list feel, already used by the map result
  list); (C) slimmed single column (~3 per viewport, insufficient).

## Approved decision (product owner approved option A)

1. Discover grid becomes `grid-cols-2 gap-3 sm:gap-5 lg:grid-cols-3`;
   skeletons become `h-72 sm:h-[30rem]`.
2. `QuestCard` adapts by **container query** (Tailwind v4 `@container`,
   threshold `@[14rem]` = 224 px) instead of a prop, so callers need no
   changes and the HomePage carousel card (~346 px) stays in full mode.
3. Compact mode (container < 224 px): image `h-28`, hide description, hide
   the date row, hide the registration chip, hide the source/View footer;
   keep XP badge, category emblem, category pill, title (`line-clamp-2`,
   `text-base`), location line, difficulty chip.
4. Threshold rationale: mobile two-column cards are ≤ ~193 px (compact),
   HomePage tablet three-column cards are ≥ ~234 px (full), Discover `sm`
   two-column cards are ~294 px (full).

## Verification observed by the implementation session

- `npm run lint` — 0 warnings, 0 errors (215 files)
- `npm run type-check` — passed
- `npm run test -- --run` — 61 test files, 496 tests passed
- `npm run build` — passed (pre-existing large-chunk advisory only); the
  `14rem` container query is present in the built stylesheet
- Playwright structural check against the built stylesheet with markup
  mirroring the rendered card: at 412×915 the two-column grid shows compact
  cards (~5-6 per viewport) and a wide card shows the full layout; at
  360×800 both columns render without clipping. Screenshots:
  `specs/implementation/evidence/48-discover-two-column-density/`
  (`questcard-412.png`, `questcard-360.png`).
