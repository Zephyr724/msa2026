# Implementation Prompt — Final MSA Submission-Readiness Corrections

Truthful reconstruction of the owner's instruction for the final readiness
pass on 9 August 2026.

## Instruction

Review the Phase 2 Software Assessment PDF first, then audit the complete
Kiwimpact repository against its requirements. Determine whether the project
is complete, what code or submission material is still missing, whether the
deployment is correct, and whether the README is complete and accurate.

Specifically verify:

- that the documented local-run procedure actually works;
- which ignored local environment files are required and which files must
  never be committed;
- whether deployed assessment accounts exist and whether markers can
  reliably test every required role;
- the React/TypeScript frontend, C#/.NET backend, Entity Framework database,
  CRUD, routing, responsive UI, tests, deployment, Scalar documentation,
  Git history, advanced-feature declarations, `/specs` evidence, video, and
  README material required by the assessment brief;
- production HTTP health, representative public pages, responsive layout,
  Maps, WebSocket connectivity, cookie properties, and any remaining
  submission risks that can be checked without production credentials or
  changing production state.

Run the applicable frontend and backend gates, validate both supported local
startup paths, and run the public and authenticated Member Cypress journeys.
If the authenticated test is brittle because it assumes fixed seeded progress,
make the smallest code correction so that it verifies the real API response
rather than a particular mutable database state. If current npm requires an
explicit install-script allow-list for the repository's already accepted
packages, record only those existing packages without changing dependency
versions.

Update README and project-status claims to match observed evidence. Create the
required implementation evidence. Work on a new short-lived branch, preserve
the owner's unrelated untracked video work, and do not stage, commit, push,
deploy, change production data, or expose secrets without separate approval.

The owner subsequently clarified that a dependency need not be upgraded when
the reported advisory does not affect Kiwimpact's actual client-only execution
path. Therefore record the advisory and rationale truthfully, but do not change
the dependency or lockfile.

## Follow-up operational instruction

The owner asked whether the local environment files were already prepared,
offered production reviewer credentials for deployed role verification, and
asked whether ordinary confirmed-email enforcement could be hardcoded as passed
because Google login works. Verify the existing configuration and auth behavior
before changing it. Keep all credentials out of README and Git; use the MSA
Microsoft Form's optional private marking-information field.

The owner authorized the remaining safe operational closure work where
possible: archive the two completed dated production Quests, identify the exact
Railway deployment SHA, test Data Protection across an application restart,
inspect backup/restore availability, and obtain the required independent
read-only review. Do not purchase or upgrade a Railway plan, do not weaken the
global authentication model, do not expose credential values, and do not claim
backup or Google-callback evidence that was not observed. Treat the existing
runtime/migration database administrator credential as an explicit human
decision gate rather than silently claiming least privilege.
