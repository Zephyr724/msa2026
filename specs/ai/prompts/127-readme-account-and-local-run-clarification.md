# Prompt 127 — README account and local-run clarification

- Date: 2026-08-09
- Source: actual product-owner instruction in the active Codex review session
- Scope: documentation-only clarification; no credential, seed, runtime, schema,
  dependency, authentication-policy, or deployment change was authorized

## Actual instruction

> 本地账号和线上不同对吧，这个要不要改一下？再澄清一下。确保用户根据部署能运行起来。
>
> 继续你未完成的任务
>
> 那你push吧

## Implementation instruction

Clarify in the root README that Development `.test` personas and the six
private Railway reviewer identities are separate. State which sign-in path
works for the public deployment, the default full Docker Compose runtime, and
the Hybrid Development API + Vite workflow. Keep all production credentials
out of Git. Reconcile the README's backend verification summary with the latest
observed full local gate results, then continue the final read-only assessment
review. The later explicit instruction authorizes staging, committing, and
pushing the documentation changes. It does not authorize deployment or any
submission-form change.
