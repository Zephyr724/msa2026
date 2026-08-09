# ADR-0010: Use Resend for production account email

- Status: Accepted
- Date: 2026-08-09
- Decider: Product owner
- Decision source: Explicit approval in the production email registration fix
- Supersedes: The deferred production-provider decision in ADR-0002

## Context

Kiwimpact requires email confirmation before normal email/password login.
Development delivers confirmation and recovery messages through Mailpit, but
the production sender deliberately refused delivery because no production
provider had been selected. This left a created production account unable to
receive its confirmation link.

The application is deployed on Railway. Railway disables outbound SMTP on
Free, Trial, and Hobby plans and recommends transactional HTTPS APIs even when
SMTP is available. Weakening the accepted confirmation requirement would make
registration appear functional at the cost of the accepted security model.

## Decision

Production account email will use the Resend HTTPS Email API. Development will
continue to use local SMTP through Mailpit.

The implementation will:

- call only the fixed `https://api.resend.com/emails` endpoint;
- authenticate with a Railway-provided secret, never a committed key;
- send confirmation and password-reset links as plain text;
- require a syntactically valid, non-reserved sender address and verify its
  domain in Resend during deployment;
- keep confirmation mandatory before normal password login;
- fail application startup when confirmation is required but email delivery is
  disabled or the selected environment's provider configuration is incomplete;
- avoid writing email tokens, message bodies, API keys, or provider response
  bodies to Kiwimpact application logs; and
- use the framework HTTP client without adding a package dependency.

## Consequences

Production registration and account recovery depend on Resend availability,
the configured API key, and verified-domain DNS. Transient send failures remain
logged against the internal user ID, and the existing non-enumerating resend
flow remains available after recovery.

Public resend and forgot-password requests enqueue a bounded in-memory work
item before returning their generic response. A background worker performs the
account lookup, eligibility check, token generation, and provider call so
provider latency does not create an account-enumeration timing signal. The
queue is deliberately not claimed as durable: a process restart can discard a
pending resend/recovery item, after which the user can safely retry.

Resend necessarily receives the email body, including a live confirmation or
reset token, and may expose request details in its provider dashboard logs.
Production operations must therefore restrict Resend team membership and log
access, and must not export or capture token-bearing provider logs.

A deployment is not operationally complete until the Resend domain and key are
configured in Railway and a real confirmation, resend, and recovery smoke test
has succeeded. No provider secret belongs in Git, chat, screenshots, or test
fixtures.
