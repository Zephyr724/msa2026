# Unsaved-changes alert overflow fix — implementation prompt record

- **Date:** 2026-08-08
- **Branch:** `fix/mobile-responsive-closure`
- **Record type:** truthful reconstruction of the implementation instruction
  (the original instruction was given interactively with a screenshot; this
  record preserves its content faithfully)

## Instruction (reconstructed)

The product owner reported, with a 412×915 (Pixel 7) screenshot of the
organizer "Create quest" page, that one bug was missed in the mobile
responsive closure pass: in the "You have unsaved changes. Leave this page
and discard them?" fixed bottom alert, the red **Leave page** button
overflows outside the alert's rounded box on mobile widths.

The product owner also confirmed that the bottom navigation "disappears on
scroll" symptom — not reproducible in desktop Chrome emulation — is now
confirmed fixed on a real device, closing the known limitation recorded in
`specs/implementation/reports/58-mobile-responsive-closure-completion.md`.

The same instruction approved the single independent read-only review of the
branch's workspace changes (versus `main`) by a fresh Kimi K3 or Codex
session, with the review record to be written as number 99 under
`specs/ai/reviews/`.

## Root cause and implemented fix

daisyUI 5 renders `.alert` as `display: grid; grid-auto-flow: column`, so the
text block and the button row are forced into columns; on narrow viewports
the button column was pushed outside the alert box.

Fix in `frontend/src/components/organizer/QuestForm.tsx` (the only usage of
this blocker alert): override the alert layout with
`flex flex-col items-stretch gap-3 sm:flex-row sm:items-center`, give the
text block `min-w-0 flex-1`, and the button row `flex shrink-0 gap-2
max-sm:justify-end`. Tailwind v4 utilities are unlayered inside
`@layer utilities` and therefore override daisyUI's nested
`utilities.daisyui.*` sub-layer declarations.

## Verification observed by the implementation session

- `npm run lint` — 0 warnings, 0 errors (215 files)
- `npm run type-check` — passed
- `npm run test -- --run` — 61 test files, 496 tests passed
- `npm run build` — passed (pre-existing large-chunk advisory only)
- Playwright structural check: the exact fixed alert markup rendered against
  the built stylesheet at 412×915 shows the text stacked above the
  right-aligned Stay / Leave page buttons, both fully inside the alert box.
