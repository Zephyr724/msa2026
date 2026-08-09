# Project Status

Last reviewed: 2026-08-09

Current `main` baseline: `0756e64` (`Merge pull request #53 from
Zephyr724/revert-52-fix/production-email-confirmation`)

This file is a current submission-readiness snapshot. Accepted decisions and
specifications remain authoritative for intended behaviour; source, tests, and
observed runtime checks remain authoritative for implemented behaviour.

## Assessment readiness

Kiwimpact implements the MSA 2026 Phase 2 Software Stream full-stack baseline:

- React and TypeScript frontend with React Router, Tailwind CSS, daisyUI,
  TanStack Query, and Zustand.
- C# and .NET 10 backend with ASP.NET Core, Entity Framework Core, PostgreSQL,
  and Scalar/OpenAPI documentation.
- Persistent CRUD, authentication, authorization, responsive desktop/mobile
  UI, frontend tests, backend tests, and one healthy public single-origin
  deployment topology.
- Gamification through verified XP, levels, ranks, achievements, trophies,
  streaks, leaderboards, Community Challenges, and Impact Passports.
- Planning, prompts, reviews, decisions, and completion evidence under
  `specs/`.

The README nominates exactly three advanced requirements for marking:

1. Security Measures.
2. Theme Switching.
3. Dockerization.

Zustand, SignalR, and Cypress are implemented supporting capabilities but are
not nominated as additional scored requirements.

## Implemented product surface

- Public Quest discovery, search, filters, cards, Google Maps, details,
  Community stories, leaderboards, and public Passports.
- Email/password and Google authentication, account linking, Member,
  Organizer, and Admin authorization, antiforgery, validation, rate limiting,
  and HttpOnly cookie sessions.
- Organizer-owned Quest CRUD, publication lifecycle, participants, and
  Completion Codes.
- Member participation, code redemption, reviewed evidence claims,
  self-reported activity, server-authoritative rewards, progression, Passport,
  sharing, and reward feedback.
- Admin Quest operations, evidence review, and Community Challenge management.
- Responsive Light, Dark, and System themes, reduced-motion behavior, and
  optional interface sounds.

Detailed implementation evidence is indexed from `specs/README.md` and stored
under `specs/implementation/reports/`.

## Current verification

Observed on 2026-08-09 after the final correction pass:

| Check | Observed result |
| --- | --- |
| Frontend lint | Passed |
| Frontend type-check | Passed |
| Frontend Vitest | 61 files / 496 tests passed |
| Frontend production build | Passed; known large-chunk advisory remains |
| Backend build | Passed with 0 warnings and 0 errors |
| Backend unit tests | 316 passed |
| Backend PostgreSQL integration tests | 350 passed |
| Public Cypress journey | Passed |
| Authenticated Member Cypress journey | Passed after replacing stale fixed-value Passport expectations with assertions against the intercepted authoritative response |
| Docker Compose production-shaped runtime | Image built; migration exited 0; PostgreSQL and app became healthy; app, liveness, readiness, Scalar, and OpenAPI returned 200 |
| NuGet vulnerability scan | No vulnerable packages reported by configured sources |
| npm production vulnerability scan | React Router 7.18.1 reports a high-severity advisory limited to unstable RSC APIs; this client-only Vite SPA does not use the affected mode, and no dependency upgrade was approved for this pass |

Exact commands, results, and limitations are recorded in Reports 63 and 127
under `specs/implementation/reports/`.

## Public deployment observation

The public single-origin Railway deployment is reachable at
`https://kiwimpact-app-production.up.railway.app/`.

Observed on 2026-08-09:

- Homepage, nested SPA route, liveness, readiness, Scalar, and OpenAPI returned
  HTTP 200 over HTTPS; HTTP redirected to HTTPS.
- Quest discovery initially returned 31 published Quests and the Google Maps
  view rendered real map tiles and markers. After the two completed dated
  activities were archived, public discovery returned 29 and neither title was
  present.
- Community rendered 20 public assessment stories.
- The public leaderboard rendered seeded assessment personas.
- A SignalR client connected successfully using WebSocket transport and then
  disconnected cleanly.
- The Google sign-in start route redirected to Google's OAuth endpoint.
- The anonymous CSRF cookie was `Secure`, `HttpOnly`, and `SameSite=Lax`.
- Desktop and 390 px mobile discovery screens rendered without observed
  browser console warnings or errors.

Railway identified the active deployment as Git SHA
`48375e8f4a40cd64093d2c730d8a228a0818c095` and deployment
`123d592e-9f4a-4c71-908a-6e7db21b1965`. All six configured reviewer passwords
were accepted through the deployed UI. Representative Member, Organizer, and
Admin Passport access and positive/negative role boundaries passed. After an
authorized Railway container restart, readiness returned 200/`Ready` and the
pre-restart authenticated Passport session remained valid, proving the mounted
Data Protection keys were reused.

The Railway Trial plan reports no Backups/PITR for the PostgreSQL or Data
Protection volumes. No backup/restore drill is claimed. Google sign-in start is
configured and the owner reports that Google login works, but this pass did not
independently complete the callback.

## Deployment recovery through PR #53

PR #52 merged to `main` as `59202a8` on 9 August 2026, and its GitHub CI run
completed successfully. Repeated public checks between 18:43 and 19:03 CST
after that merge did not reach the application. The homepage initially returned
HTTP 502, and `/health/ready` later returned Railway's fallback HTTP 502 response
with `Application failed to respond`; homepage, Scalar, and OpenAPI checks also
timed out or failed.

PR #53 then merged a full revert of the PR #52 production-email change to
`main` as `0756e64`. After the owner reported the issue fixed, a fresh public
check at 19:13 CST observed HTTP 200 from the homepage, `/quests`, liveness,
readiness, Scalar, and OpenAPI. Readiness returned `{"status":"Ready"}`; the
public quests, Community Challenges, people leaderboard, and regions APIs
returned HTTP 200; anonymous user and organizer endpoints correctly returned
HTTP 401; and the CSRF endpoint returned HTTP 200 with a Secure, HttpOnly,
SameSite=Lax cookie. HTTP redirected to HTTPS with 301. The transient startup
failure is closed, but the deployed Git SHA was not independently observed in
this recovery check.

## Remaining submission work

The repository is feature-complete for the explicit MSA basic requirements,
but the submission is not yet ready to send until the following are closed:

- Copy the six verified reviewer credentials into the submission form's private
  marking field without adding them to Git.
- Keep production email registration/recovery and an independently completed
  Google callback out of claims unless those paths are separately observed.
- Decide whether to purchase/enable provider backups or explicitly accept that
  the assessment deployment has no backup/restore evidence.
- Resolve or explicitly accept the open Railway runtime/migration database
  credential-isolation decision recorded in the production runbook and Review
  79.
- Independent Review 100 is complete: 0 Blockers, 1 Major, and 2 Minors; the
  corrections are applied and the same reviewer closed the original Major in a
  targeted closure check.

## Environment boundaries

- Root `.env` is ignored and required only for local Docker Compose. Copy
  `.env.example` and replace both `REPLACE` values with separate secrets.
- `frontend/.env.local` is ignored and optional; use it for locally restricted
  Google Maps values.
- `backend/src/Kiwimpact.Api/appsettings.Development.local.json` is ignored and
  enables Development-only test personas when copied from its example.
- Production and assessment credentials belong in Railway's secret manager and
  the MSA form's private field, never in the repository.

## Accepted architecture baseline

| Area | Decision |
| --- | --- |
| Database | `specs/adr/ADR-0001-use-postgresql.md` |
| Authentication | `specs/adr/ADR-0002-use-identity-cookie-authentication.md` |
| Backend structure | `specs/adr/ADR-0003-use-clean-architecture-lite.md` |
| Frontend stack | `specs/adr/ADR-0004-use-react-vite-tailwind-daisyui.md` |
| Client/server state | `specs/adr/ADR-0005-use-tanstack-query-and-zustand.md` |
| Maps | `specs/adr/ADR-0006-use-google-maps.md` |
| Integration tests | `specs/adr/ADR-0007-use-postgresql-integration-tests.md` |
| Community scope | `specs/adr/ADR-0008-community-identity-local-leaderboards-and-virtual-economy-scope.md` |
| Deployment topology | `specs/adr/ADR-0009-use-single-origin-deployment.md` |
