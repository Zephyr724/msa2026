# Production Resend email confirmation fix — completion report

## Status

Production implementation and applicable local verification are complete on
`fix/production-email-confirmation`. No commit, push, deployment, Railway
variable change, Resend account change, or live email send was performed.
An independent fresh Codex read-only review found 0 Blocker and 2 Major
findings. A concurrent combined-auth review identified one additional relevant
Major concerning the Production link origin. One concentrated correction pass
implemented all three corrections; the same reviewer closed all three in the
bounded targeted closure checks.

## Implemented scope

- Kept ASP.NET Core Identity email confirmation mandatory before normal local
  password login.
- Kept Development account email on Mailpit SMTP.
- Added a non-Development Resend provider path used by Production, with the fixed
  `https://api.resend.com/emails` HTTPS endpoint and the framework HTTP client;
  no package dependency was added.
- Added bounded provider behavior: a 15-second request timeout, no automatic
  redirects, Bearer authentication, plain-text messages, and provider failures
  that omit the API key and response body from the thrown exception.
- Added typed email configuration and startup validation. The application now
  refuses to start when confirmation is required but email is disabled, or
  when enabled delivery lacks a valid sender/provider configuration. Production
  also rejects the committed local/test sender domains.
- Preserved the existing non-enumerating resend/recovery responses and token
  generation flows. After independent review, resend and recovery now enqueue
  the same bounded local work-item path; account lookup and provider delivery
  run in a background scope so provider latency does not enter the response.
- Recorded the approved provider decision in ADR-0010 and updated Railway
  variables, smoke checks, secret handling, and README limitations.

## Files changed for this task

### Production

- `.env.example`
- `docker-compose.yml`
- `backend/src/Kiwimpact.Api/Controllers/AuthController.cs`
- `backend/src/Kiwimpact.Api/Program.cs`
- `backend/src/Kiwimpact.Api/Security/AccountEmailDelivery.cs`
- `backend/src/Kiwimpact.Api/Security/AccountEmailSender.cs`
- `backend/src/Kiwimpact.Api/Security/FrontendAccountLinkBuilder.cs`
- `backend/src/Kiwimpact.Api/appsettings.json`

### Tests

- `backend/tests/Kiwimpact.UnitTests/Api/AccountEmailSenderTests.cs`
- `backend/tests/Kiwimpact.UnitTests/Api/FrontendAccountLinkBuilderTests.cs`
- `backend/tests/Kiwimpact.IntegrationTests/Api/AuthApiTests.cs`
- `backend/tests/Kiwimpact.IntegrationTests/Api/ProductionRuntimeApiTests.cs`
- `backend/tests/Kiwimpact.IntegrationTests/Persistence/SeedConfigurationTests.cs`

### Decisions, deployment documentation, and evidence

- `README.md`
- `specs/adr/ADR-0002-use-identity-cookie-authentication.md`
- `specs/adr/ADR-0010-use-resend-for-production-account-email.md`
- `specs/implementation/r1-railway-production-runbook.md`
- `specs/ai/prompts/125-production-resend-email-confirmation-fix.md`
- `specs/ai/reviews/101-production-resend-email-confirmation-independent-review.md`
- `specs/ai/reviews/102-combined-auth-independent-codex-review.md` (concurrent
  combined-auth review; includes one additional relevant Major)
- `specs/implementation/reports/65-production-resend-email-confirmation-fix.md`

The shared working tree also acquired concurrent, unrelated Development login
limit/lockout changes in overlapping authentication files. Those changes were
preserved and are not claimed as this task's implementation.

## Verification commands and observed results

| Command | Observed result |
| --- | --- |
| `dotnet test tests/Kiwimpact.UnitTests/Kiwimpact.UnitTests.csproj --filter FullyQualifiedName~AccountEmailSenderTests` | Passed: 12 tests |
| Targeted registration/resend and Production configuration integration filter | Passed: 3 tests |
| Targeted lifecycle and Production seed-fixture regression filter | Passed: 5 tests |
| Corrected sender/link unit-test filter | Passed: 23 tests |
| Corrected queue, Production provider, and HTTPS-origin integration filter | Passed: 6 tests |
| `docker compose config --quiet` | Passed with no output after Compose/Mailpit correction |
| `dotnet build Kiwimpact.slnx` | Final source build passed: 0 errors; reported 5 pre-existing EF1002 warnings in unrelated integration-test SQL. An earlier incremental correction build reported 0 warnings, 0 errors. |
| `dotnet test tests/Kiwimpact.UnitTests/Kiwimpact.UnitTests.csproj --no-build` | Final correction pass: 337 tests |
| `dotnet test tests/Kiwimpact.IntegrationTests/Kiwimpact.IntegrationTests.csproj --no-build` | Final correction pass: 357 tests |
| `git diff --check` | Passed during final commit preparation |

The first full integration pass reported six failures. Five were newly exposed
test fixtures that constructed Production or confirmation-required hosts
without an explicit email policy; those fixtures were corrected and their
focused regression set passed. The sixth belonged to concurrent lockout work
and was corrected by its separate owner before the later 357-test pass. The
initial failures are not reported as product passes.

## Known limitations and deployment work

- No real Resend API key or verified sending domain was available, so no live
  provider or inbox delivery claim is made.
- The resend/recovery work queue is bounded and in-memory, not durable. A
  process restart can discard a pending item; the generic flow is safe to
  retry. Initial post-registration confirmation still attempts delivery
  synchronously.
- Railway still requires `Email__Enabled=true`, a verified-domain
  `Email__From`, and a sealed `Email__Resend__ApiKey`, followed by the runbook's
  confirmation, resend, and password-recovery smoke checks.
- A configured but revoked/unauthorized key or a transient Resend outage can
  still make an individual send fail. The existing registration remains
  created and the user can use the non-enumerating resend flow after service
  recovery; the internal log identifies only the user ID.
- No database schema, cookie/CSRF model, Identity token lifetime, rate-limit
  policy, frontend behavior, dependency, or deployment was changed by this
  task.

## Review status

- Independent read-only review: **Completed**
- Original Blocker findings: **0**
- Original relevant Major findings: **3 — all closed**
- Commit readiness: **Yes**, with final verification gates observed; explicit
  human approval is still required before staging, committing, or pushing.
