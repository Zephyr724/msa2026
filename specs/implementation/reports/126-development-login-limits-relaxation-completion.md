# Development login limits relaxation completion

- **Date:** 2026-08-09
- **Risk:** High — authentication lockout and rate-limit configuration
- **Implementation owner:** Current Codex session
- **Review status:** Independent read-only review completed; all original
  Blocker/Major findings closed

## Implemented scope

- Added explicit base/production Identity lockout values of 5 failed attempts
  and 15 minutes.
- Added a Development-only login-limit profile selected only when the host
  environment is `Development` and `Auth:DevelopmentLoginLimits:Enabled` is
  true.
- Configured that Development profile for 50 failed attempts, a 5-minute
  lockout, and 100 login requests per IP in the existing 15-minute rate-limit
  window.
- Kept the base/production login rate limit at 10 requests per IP per 15
  minutes.
- Added startup rejection for non-positive selected lockout values.
- Kept integration fixtures on the strict profile by default and added focused
  coverage for configurable values and relaxed Development behaviour.
- Added no dependency, migration, schema change, endpoint change, cookie
  change, CSRF change, or frontend change.

## Files changed for this task

- `backend/src/Kiwimpact.Api/Program.cs`
- `backend/src/Kiwimpact.Api/appsettings.json`
- `backend/tests/Kiwimpact.IntegrationTests/Api/AuthApiTests.cs`
- `backend/tests/Kiwimpact.IntegrationTests/Api/CustomWebApplicationFactory.cs`
- `specs/ai/prompts/126-development-login-limits-relaxation.md`
- `specs/implementation/reports/126-development-login-limits-relaxation-completion.md`

The working tree already contained unrelated production email-confirmation
changes, including overlapping edits in some listed files. Those changes were
preserved and are outside this report's implemented scope.

## Verification commands and observed results

From `backend/`:

1. `dotnet build Kiwimpact.slnx`
   - Final pass: 0 warnings; 0 errors.
2. `dotnet test tests/Kiwimpact.IntegrationTests/Kiwimpact.IntegrationTests.csproj --no-build --filter "FullyQualifiedName~DevelopmentLoginLimits_AllowRepeatedFailures|FullyQualifiedName~LoginLockout_UsesConfiguredValues|FullyQualifiedName~LoginFailures_AreGenericForUnknownWrongPasswordAndLockout|FullyQualifiedName~LoginRateLimit_Returns429WithoutAccountDisclosure"`
   - Passed: 4; failed: 0; skipped: 0.
3. `dotnet test tests/Kiwimpact.UnitTests/Kiwimpact.UnitTests.csproj --no-build`
   - Final pass: 337; failed: 0; skipped: 0.
4. `dotnet test tests/Kiwimpact.IntegrationTests/Kiwimpact.IntegrationTests.csproj --no-build`
   - Final pass: 357; failed: 0; skipped: 0.

## Known limitations and operational notes

- Changing configuration does not retroactively clear an Identity
  `LockoutEnd` already stored for an account. A previously locked account
  remains locked until its stored lockout expires or an authorized operator
  clears it.
- The ASP.NET Core fixed-window limiter is in memory. The new permit limit is
  applied after the Development API restarts; restart also clears the current
  in-memory 429 window.
- No browser-level verification or deployment/restart of a shared test
  environment was performed in this session.

## Review status

The independent combined authentication review is recorded in
`specs/ai/reviews/102-combined-auth-independent-codex-review.md`. It found no
Blockers. Its three original Major findings across the shared authentication
diff were all closed by the concentrated correction pass and targeted closure
checks. Commit preparation is allowed.
