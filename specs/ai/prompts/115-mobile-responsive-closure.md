# Mobile responsive closure

## Reconstructed implementation instruction

The original instruction was given conversationally by the product owner on
2026-08-08 across several turns; this is a truthful reconstruction.

1. The product owner first confirmed that mobile-size responsiveness is
   necessary, then asked whether it is a hard MSA requirement. The assistant
   quoted the assessment PDF (`2026 Phase 2 - Software Assessment (1).pdf`,
   Frontend basic requirements): "Visually appealing and responsive UI. (Web
   app displays nicely on both computer and mobile)", with the desktop-only
   README-justification escape path, and the warning that neglecting any
   basic requirement results in an instant failure. The product owner
   confirmed responsiveness must be treated as mandatory.
2. The product owner reported two defects with screenshots: (a) the mobile
   bottom navigation is not persistent — it disappears when scrolling and
   reappears on reverse scroll, and the owner does not want that design;
   (b) essentially all pages are not responsive — content is cut off and the
   mobile experience is unacceptable. The owner asked for a root-cause
   investigation first, then a plan following the repository rules and ADRs,
   then implementation in one slice (two at most) on a separate branch,
   after the owner's approval of the plan.
3. After investigation, the owner clarified with further screenshots (latest
   code, iPhone 16 Pro Max 440×956 and Pixel 7 412×915 emulation): the
   navigation disappearance happens on current code, nearly all content
   renders desktop-for and incomplete, and the owner asked whether the
   assistant agrees that a good mobile design must be more than this. The
   assistant agreed, with the boundary that visual redesign is a separate
   product decision. The owner then asked to add the navigation defect to
   the plan, and finally instructed: check the ADRs and rules; the plan and
   slice must be recorded, including this conversation and its decisions,
   all in English — do that step first.

## Implementation instruction

Implement Slice 47 as specified in
`specs/implementation/47-mobile-responsive-closure.md` on branch
`fix/mobile-responsive-closure`, as the sole implementation owner: measure
the real overflow and clipping sources at 440/412/375/360 px for guest,
member, and Admin identities (P0); make the bottom navigation permanently
pinned via portal, `viewport-fit=cover`, and a compositing hint (P1);
eliminate the AppShell header overflow (P2); fix every measured
content-level clipping source (P3); apply the map-gesture, `dvh`, and minor
polish items (P4); keep the frontend suite green and add focused AppShell
coverage (P5). Run the applicable frontend gates, write the completion
report under `specs/implementation/reports/`, then request one independent
read-only review. Do not commit, push, open a pull request, or deploy
without explicit product-owner approval.
