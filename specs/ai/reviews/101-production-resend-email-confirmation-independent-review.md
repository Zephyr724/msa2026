# Production Resend email confirmation — independent Codex review

- Date: 2026-08-09
- Reviewer: Fresh independent Codex session
- Review mode: Read-only
- Implementation owner: Primary Codex session
- Scope: Production Resend account-email fix on
  `fix/production-email-confirmation`

## Findings

### Blocker

None.

### Major 1 — synchronous delivery exposes an account-enumeration timing side channel

Files:

- `backend/src/Kiwimpact.Api/Controllers/AuthController.cs:184-187,201-213`
- `backend/src/Kiwimpact.Api/Security/AccountEmailSender.cs:112`

Although resend and forgot-password return the same status and body, an
existing eligible account synchronously waits for Resend while an unknown
account returns immediately. Repeated latency measurements can distinguish an
unconfirmed or confirmed account from an unknown account; provider delay or
timeout can increase the difference to roughly 15 seconds. Per-IP rate limits
reduce samples but do not remove the signal.

Recommended correction: make both public endpoints perform the same bounded
local action and submit an internal work item whose background handler performs
the account lookup, eligibility decision, token generation, and delivery. An
alternative equal-time design requires separate security justification. Tests
must cover that provider latency is not part of the public request duration.

### Major 2 — startup validation breaks the documented Docker Compose path

Files:

- `backend/src/Kiwimpact.Api/Program.cs:156-176,231-247`
- `docker-compose.yml:4,14-16`
- `.env.example:16-17`
- `README.md:400-425`

The documented `docker compose up --build -d` path uses Production with email
disabled while confirmation remains required, so startup now fails. Enabling
the documented Mailpit values does not help because Production selects Resend
and lacks a Resend key/valid sender.

Recommended correction: make Compose, `.env.example`, and README describe one
coherent path. A local Development/Mailpit path must actually select SMTP; a
Production-shaped path must explicitly require Resend. Do not silently disable
the accepted confirmation requirement.

### Minor 1 — local validation cannot prove Resend domain verification

Files:

- `backend/src/Kiwimpact.Api/Security/AccountEmailSender.cs:38-49`
- `backend/src/Kiwimpact.Api/Program.cs:165-175`

The implementation rejects several reserved suffixes but cannot establish that
the domain is verified in Resend. A syntactically valid typo or unverified
domain still passes. Rename the validation/error wording to the guarantee it
actually provides and leave provider verification as an explicit deployment
and smoke-test gate.

### Minor 2 — no-token/body logging claim must be limited to application logs

Files:

- `backend/src/Kiwimpact.Api/Security/AccountEmailSender.cs:99-105`
- `specs/adr/ADR-0010-use-resend-for-production-account-email.md:31-37`
- `specs/implementation/r1-railway-production-runbook.md:266-267`

Kiwimpact does not log the API key, message body, or provider response body,
but the confirmation/reset token must be sent to Resend in the email body.
Provider-side request logs are a necessary trust boundary and may expose the
body to authorized Resend team members. Documentation should say “Kiwimpact
application logs” and require minimal provider membership/log access plus no
token screenshots or exports. Reference:
<https://resend.com/docs/dashboard/logs/introduction>.

## Positive observations

- The Resend contract correctly uses fixed
  `POST https://api.resend.com/emails`, Bearer authentication, and the required
  `from`, `to`, `subject`, and `text` fields.
- Redirects are disabled, the timeout is 15 seconds, and thrown provider
  failures do not contain the API key or response body.
- Development selects SMTP and non-Development selects Resend.
- `ValidateOnStart` is used; no real key, dependency, or schema change was
  found.
- The existing evidence truthfully records 328 unit and 355 integration tests,
  and the reviewer observed `git diff --check` pass.

## Conclusion

- Original Blocker findings: **0**
- Original Major findings: **2**
- Commit preparation: **Not allowed** until both Major findings are closed.
- Live Resend domain, Railway key, inbox confirmation/resend/recovery smoke, and
  provider access controls remain deployment work.

## Targeted closure check

The same independent fresh Codex session performed one targeted check limited
to the three original relevant Major findings after the concentrated correction
pass. It made no file, index, commit, or remote changes.

### Major 1 — closed

`AuthController` now gives resend and forgot-password the same non-waiting local
queue-write path. `AccountEmailDeliveryHostedService` performs account lookup,
eligibility, token generation, and provider delivery in a background scope.
`ResendResponseDoesNotWaitForProviderDelivery` proves the HTTP response
completes while the provider remains blocked.

### Major 2 — closed

The standard Compose path now selects Development, enables Mailpit SMTP, starts
Mailpit by default, and declares the application dependency. `.env.example`
and README describe that same path, and `docker compose config --quiet` passed.

### Additional combined-review Major — closed

When non-Development email is enabled, startup validation now requires a
public HTTPS `Auth:FrontendBaseUrl` without credentials, path, query, or
fragment and rejects loopback/localhost and reserved domains. Unit cases and
Production valid/rejection integration tests cover the boundary.

### Closure conclusion

- Original Blocker findings: **0 — closed**
- Original relevant Major findings: **3 — all closed**
- Commit preparation: **Allowed subject to final evidence and explicit human
  approval before staging or committing**
- Live Resend/Railway configuration and inbox smoke remain operational work.
