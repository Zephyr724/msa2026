# Completion Report — README account and local-run clarification

- Date: 2026-08-09
- Implementation owner: Codex session, prepared from merged `main` baseline
- Prompt record:
  `specs/ai/prompts/127-readme-account-and-local-run-clarification.md`
- Risk: Low — documentation-only correction
- Review status: self-checked in the active final review; no independent review
  required for this bounded documentation change

## Implemented scope

- Added one environment/account matrix to the root README covering the public
  Railway deployment, the default full Docker Compose runtime, and the Hybrid
  Development API + Vite workflow.
- Made explicit that the nine Development `.test` personas are not Railway
  credentials and are not seeded by the default Compose startup.
- Clarified that full Compose is the HTTP packaging/public-route runtime, while
  authenticated local testing uses the seeded Hybrid Development workflow.
- Preserved the current `main` verification summary of 316 unit tests and 350
  PostgreSQL integration tests; the temporarily merged 337/357 lineage was
  reverted by PR #53 and is not claimed here.
- Reconciled `PROJECT_STATUS.md` with merged `main` SHA `0756e64` and the
  observed post-merge Railway outage, revert, and recovery.
- Changed no production credential, reviewer identity, seed behavior, runtime
  configuration, application code, schema, dependency, or deployment.

## Files changed

- `README.md`
- `PROJECT_STATUS.md`
- `specs/ai/prompts/127-readme-account-and-local-run-clarification.md`
- `specs/implementation/reports/127-readme-account-and-local-run-clarification-completion.md`

## Verification commands and observed results

| Check | Observed result |
| --- | --- |
| Root README local-link existence check | 37 local links checked; none missing |
| `docker compose config --quiet` | Passed |
| `git diff --check` | Passed with no output |
| Code/config diff against `origin/main` | Empty for `backend/`, `frontend/`, `docker-compose.yml`, `.env.example`, and `specs/adr/` |

## Known limitations

- Full frontend, backend, Docker runtime, and Cypress gates were not repeated
  for this documentation-only change. Existing observed gate evidence remains
  in Report 63; this report makes no new full-gate claim.
- Railway returned HTTP 502 during the concurrent final review after PR #52
  merged. PR #53 reverted that change, and after the owner reported the issue
  fixed, the homepage, SPA deep link, liveness, readiness, Scalar, and OpenAPI
  all returned HTTP 200 at 19:13 CST. The deployed Git SHA was not independently
  observed in this recovery check.
- The owner subsequently authorized staging, committing, and pushing this
  documentation change. No deployment or submission-form change was performed.
