# Independent Review 100 — Final Submission Readiness

- Date: 2026-08-09
- Reviewer: fresh Codex read-only subagent `/root/final_readonly_review`
- Implementation owner: parent Codex session on
  `fix/final-submission-readiness`
- Scope: README, project status, npm install-script policy, authenticated Member
  Cypress correction, prompt 124, completion report 63, relevant accepted
  decisions, source, and the supplied MSA assessment PDF
- Review mode: independent and read-only; reviewer changed no file
- Initial verdict: 0 Blockers, 1 Major, 2 Minors; not commit-ready before the
  Major is closed

## Major 1 — High dependency findings lacked the required exception record

The implementation report, project status, and README documented the React
Router RSC reachability conclusion, but `.clinerules/04c-dependency-security.md`
also requires every non-reachable High finding to record its advisory ID,
scope, reachability, mitigation, approval owner, expiration, and a record under
`specs/security/` or an issue tracker.

Observed High advisories were:

- `GHSA-qwww-vcr4-c8h2`: React Router production dependency, with the affected
  RSC path absent from this client-only Vite SPA;
- `GHSA-2v37-7h3g-55p8`: nanoid Development dependency through PostCSS/Vite;
- `GHSA-4cwx-7wf7-3272`: undici Development dependency through jsdom.

Initial closure status: Open.

Correction: added
`specs/security/02-dependency-advisory-triage-2026-08-09.md` with all required
fields, the human owner's no-upgrade decision, mitigations, and a fixed
9 September 2026 expiry. README, project status, and completion report now link
or accurately summarize the triage.

Targeted closure status: **Closed.** The same independent reviewer performed a
check limited to the original Major and confirmed that the security record now
satisfies every required advisory-ID, scope, reachability, mitigation, human
owner, approval-date, and fixed-expiry field. No dependency or lockfile change
is required for closure.

## Minor 1 — Member Cypress still assumed the first persona name

The test accepted any configured Development Member email/password but checked
the header against `Test Member 1`. Member 2 or 3 would therefore fail despite
valid behavior. README's documented default was Member 1, so this was not a
Blocker or Major.

Correction: the header now asserts the `displayName` returned by the successful
login response.

## Minor 2 — README checklist visually presented a fourth checked item

Although the prose clearly said Zustand was not submitted for scoring, the
Advanced checklist rendered it as a fourth `[x]` line after the selected Top 3.

Correction: only Security, Theme Switching, and Dockerization remain checked;
Zustand, SignalR, and Cypress moved to unscored supporting-capability prose.

## Other conclusions

- The MSA basic requirements, required README sections, explicit Top 3, and
  `/specs` evidence are covered.
- Environment-file boundaries are correct; `package-lock.json` did not change.
- Hardcoding email confirmation would conflict with accepted authentication
  decisions and is not recommended. Confirmed reviewer seeds and Google
  provider verification already solve assessment access without weakening the
  global policy.
- Review 79's shared Railway administrator credential is a pre-existing open
  decision, not introduced by this diff. It is not an MSA basic requirement,
  but final readiness must not claim the accepted least-privilege boundary is
  satisfied until the owner explicitly accepts a time-bounded deviation or the
  deployment is separated.
