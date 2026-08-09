# Combined authentication changes — independent Codex review

- **Date:** 2026-08-09
- **Reviewer:** New independent Codex sub-agent
- **Review mode:** Read-only
- **Implementation owner:** Primary Codex session
- **Scope:** Entire uncommitted authentication diff on
  `fix/production-email-confirmation`, covering production Resend account email
  and Development login-limit relaxation

The reviewer made no file, index, commit, or remote changes. Concurrent files
that appeared after review began were not treated as corrections or closure
evidence.

## Findings

### Blocker

None.

### Major 1 — synchronous Resend delivery creates an account-enumeration timing side channel

Files at review time:

- `backend/src/Kiwimpact.Api/Controllers/AuthController.cs:184-187`
- `backend/src/Kiwimpact.Api/Controllers/AuthController.cs:201-213`
- `backend/src/Kiwimpact.Api/Security/AccountEmailSender.cs:112`
- `backend/src/Kiwimpact.Api/Program.cs:241`

Known eligible accounts synchronously awaited the external Resend request,
while unknown or ineligible accounts returned after only local work. Although
status and body matched, latency up to the configured 15-second timeout could
distinguish account state. The per-IP rate limit reduced sampling but did not
remove the signal.

Required remediation: decouple lookup, token generation, and provider delivery
from the public request through an approved bounded background-work design so
known and unknown requests perform the same local request-path work. Add
coverage showing provider latency is not reflected in endpoint completion. Any
queue, schema, or dependency expansion requires the applicable approval.

### Major 2 — startup validation breaks the documented production-style Compose workflow

Files at review time:

- `backend/src/Kiwimpact.Api/Program.cs:156-176`
- `backend/src/Kiwimpact.Api/Program.cs:231-247`
- `docker-compose.yml:4`
- `docker-compose.yml:14-16`
- `.env.example:16-17`
- `README.md:395-425`

The documented `docker compose up --build -d` path ran with
`ASPNETCORE_ENVIRONMENT=Production`, `Email__Enabled=false`, and email
confirmation still required. The new validation therefore prevented the API
container from starting. Enabling the documented Mailpit option did not help
because every non-Development host selected Resend and lacked a Resend key and
production sender.

Required remediation: reconcile Compose, `.env.example`, and README into one
coherent path. A Development/Mailpit path must actually select SMTP; a
Production-shaped path must explicitly provide Resend configuration. Do not
bypass the accepted confirmation requirement by disabling confirmation.

### Major 3 — Production accepts a localhost HTTP frontend URL for token links

Files at review time:

- `backend/src/Kiwimpact.Api/Program.cs:156-176`
- `backend/src/Kiwimpact.Api/appsettings.json:29`
- `backend/src/Kiwimpact.Api/Controllers/AuthController.cs:653-657`
- `backend/tests/Kiwimpact.IntegrationTests/Api/ProductionRuntimeApiTests.cs:226-250`

Email provider settings were validated at startup, but
`Auth:FrontendBaseUrl` was not. Its committed fallback was
`http://localhost:5173`, and the Production Resend test succeeded without
overriding it. Production could therefore start and send unusable confirmation
or reset links. A wrong external origin could also cause a user to present a
live token to the wrong site.

Required remediation: validate the production account-link origin on startup
as an approved absolute HTTPS origin, rejecting missing, localhost or reserved,
user-info, query, and fragment forms as appropriate. Add Production startup
rejection tests and a valid-origin pass test.

### Minor 1 — no direct Production boundary regression test for login limits

Files at review time:

- `backend/src/Kiwimpact.Api/Program.cs:138-149`
- `backend/src/Kiwimpact.Api/Program.cs:285-289`
- `backend/tests/Kiwimpact.IntegrationTests/Api/AuthApiTests.cs:231-283`

The implementation correctly guarded relaxed limits with `IsDevelopment()`,
but tests proved strict behaviour only by disabling the profile in a
Development host. They did not directly prove that Production ignores
`Auth:DevelopmentLoginLimits:Enabled=true`.

Recommended remediation: add a Production-host regression test asserting five
attempts, a 15-minute lockout, and the 10-request login limiter while the
Development setting remains enabled in base configuration.

### Minor 2 — sender-validation and environment wording overstate guarantees

Files at review time:

- `backend/src/Kiwimpact.Api/Security/AccountEmailSender.cs:38-49`
- `backend/src/Kiwimpact.Api/Program.cs:165-175`
- `specs/implementation/reports/65-production-resend-email-confirmation-fix.md:15-24`

The code could reject reserved domains but could not verify that a domain was
configured in Resend. The sender was also selected for every non-Development
environment, not literally Production only.

Recommended remediation: describe the local guarantee as valid, non-reserved
sender syntax and keep Resend verification as an operational smoke gate;
describe the implementation as the non-Development provider path or explicitly
handle Production and Staging separately.

## Required assessments

- Fixed endpoint and SSRF: good. The request was constrained to
  `POST https://api.resend.com/emails`.
- Redirect handling: good. Automatic redirects were disabled.
- Secret handling: no real Resend secret was found; test keys were clearly
  fake. Application exceptions omitted provider bodies and API keys.
- Production lockout/rate-limit preservation: correct by inspection; direct
  Production regression coverage was missing.
- Development relaxation: 50 attempts for 5 minutes and 100 requests per 15
  minutes were correctly selected only under the Development guard.
- Evidence truthfulness: observed test counts matched, but Production-only,
  verified-domain validation, completion status, and non-enumeration wording
  required correction.
- Branch/base risk: `HEAD` was the merge base of `origin/main`; it was two merge
  commits behind with no content diff and no unique commits, so no content-level
  base conflict was observed.

## Observed verification

From `backend/`:

- `dotnet build Kiwimpact.slnx --no-restore --verbosity minimal` — passed, 0
  warnings, 0 errors.
- Unit tests — passed 328/328.
- Integration tests — passed 355/355.
- `git diff --check` — passed for tracked changes.
- Explicit trailing-whitespace scan of the untracked implementation and
  evidence files — no matches.

## Conclusion

- Original Blocker findings: **0**
- Original Major findings: **3**
- Original Minor findings: **2**
- Commit preparation: **Not allowed** until all three original Major findings
  are corrected and receive the repository's targeted closure check.

The concurrent
`specs/ai/reviews/101-production-resend-email-confirmation-independent-review.md`
covered only the Resend scope and did not include Major 3 or the login-limit
review, so this combined record remains the authoritative full review for the
combined diff.

## Targeted closure check — 2026-08-09

This check was limited strictly to the three original Major findings. The
reviewer made no file, index, commit, or remote changes.

### Major 1 — CLOSED

`AuthController` now gives known and unknown resend and recovery requests the
same bounded local enqueue path and returns without awaiting lookup, token
generation, or provider delivery
(`backend/src/Kiwimpact.Api/Controllers/AuthController.cs:173-200`). The
bounded queue and background scoped processor perform eligibility checks and
delivery outside the request
(`backend/src/Kiwimpact.Api/Security/AccountEmailDelivery.cs:24-75,152-187`;
`backend/src/Kiwimpact.Api/Program.cs:248-252`).

`ResendResponseDoesNotWaitForProviderDelivery` verifies that the HTTP response
completes while provider delivery remains blocked
(`backend/tests/Kiwimpact.IntegrationTests/Api/AuthApiTests.cs:561-595`).

### Major 2 — CLOSED

Compose now consistently uses Development semantics with enabled SMTP
delivery, a local sender, and Mailpit (`docker-compose.yml:3-17`). The
application waits for Mailpit, and Mailpit is part of the default stack
(`docker-compose.yml:33-37,96-100`). The obsolete optional email switch was
removed from `.env.example`, and README documents the same Development and
Mailpit path without disabling confirmation (`README.md:395-440`).

`docker compose config --quiet` completed successfully; rendered configuration
selected Development, enabled email, configured Mailpit SMTP, and included the
Mailpit dependency.

### Major 3 — OPEN

Production still had no startup validation for `Auth:FrontendBaseUrl`. The
email validation chain validated only `AccountEmailOptions`
(`backend/src/Kiwimpact.Api/Program.cs:156-176`), while account-email links
fell back to `http://localhost:5173`
(`backend/src/Kiwimpact.Api/Security/AccountEmailDelivery.cs:142-149`;
`backend/src/Kiwimpact.Api/appsettings.json:29`).

`ProductionUsesResendWhenConfirmationEmailDeliveryIsConfigured` still started
a Production host without overriding `Auth:FrontendBaseUrl`
(`backend/tests/Kiwimpact.IntegrationTests/Api/ProductionRuntimeApiTests.cs:226-250`).
No Production rejection tests for missing, HTTP, localhost or reserved,
user-info, query, or fragment origins were present.

### Closure verification observed by the reviewer

- `dotnet build Kiwimpact.slnx --no-restore --verbosity minimal` — passed, 0
  warnings, 0 errors.
- Focused integration filter covering asynchronous resend and Production email
  startup — passed 4/4.
- `docker compose config --quiet` — passed.
- `git diff --check` — passed.

### Closure conclusion at this checkpoint

- Original Blockers closed: **0/0**
- Original Majors closed: **2/3**
- Major 3 remained open, so commit preparation was still **not allowed**.

## Ultra-narrow Major 3 closure recheck — 2026-08-09

This recheck was performed by the same independent reviewer and was limited to
the original Major 3 correction that landed concurrently after the preceding
checkpoint.

### Major 3 — CLOSED

Production and other non-Development startup now validates
`Auth:FrontendBaseUrl` whenever email delivery is enabled
(`backend/src/Kiwimpact.Api/Program.cs:169-173`).

`FrontendAccountLinkBuilder.HasValidProductionBaseUrl` requires an absolute
HTTPS origin and rejects credentials, paths, queries, fragments,
loopback/localhost, and reserved local/test domains
(`backend/src/Kiwimpact.Api/Security/FrontendAccountLinkBuilder.cs:5-27`). Its
focused theory covers valid public origins and the required invalid forms
(`backend/tests/Kiwimpact.UnitTests/Api/FrontendAccountLinkBuilderTests.cs:7-24`).

The valid Production Resend host explicitly supplies
`https://kiwimpact.nz`
(`backend/tests/Kiwimpact.IntegrationTests/Api/ProductionRuntimeApiTests.cs:226-251`),
and Production startup rejection for the insecure localhost HTTP origin is
covered at lines 254-276.

Observed focused verification:

- Production-base-URL unit tests — passed 9/9.
- Production valid/rejection integration tests — passed 2/2.

### Final closure conclusion

- Original Blockers closed: **0/0**
- Original Majors closed: **3/3**
- Commit preparation: **Allowed**, subject to normal final evidence and gates.
