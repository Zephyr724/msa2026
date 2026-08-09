# Development login limits relaxation — implementation prompt

## Source

Human request received on 2026-08-09 with a screenshot of the sign-in page
showing `Too many sign-in attempts. Please wait and try again.`:

> 放宽这个尝试，输错很正常，现在是测试环境，不是正式生产环境。

## Reconstructed implementation instruction

Relax repeated sign-in failure controls for the Development/test environment
only. Address both the per-IP login rate limiter that produces HTTP 429 and
the ASP.NET Core Identity per-account lockout that occurs after repeated wrong
passwords. Keep the existing production values unchanged, do not alter the
cookie/CSRF/authentication model, add no dependency or schema change, and add
tests proving both the relaxed Development behaviour and the retained strict
behaviour when the Development relaxation is disabled.

Preserve all unrelated working-tree changes. Run the applicable backend build,
unit tests, and integration tests, and record only observed results.
