# Dependency Advisory Triage and Temporary Exception — 2026-08-09

- Owner: Kiwimpact project owner (human)
- Approved: 2026-08-09, with the instruction not to upgrade when the affected
  path is absent and the upgrade does not affect the assessment runtime
- Expires: 2026-09-09
- Re-evaluate earlier if Kiwimpact adopts React Server Components, runs jsdom
  or Vite as a shared production service, or accepts untrusted build inputs
- Source command: `npm audit --json` from `frontend/`
- Observed result: 0 critical, 4 high package entries, 1 moderate package entry

This is a time-bounded triage record, not a statement that `npm audit` returned
zero findings. No dependency version or lockfile was changed in this pass.

## GHSA-qwww-vcr4-c8h2 — React Router RSC-mode CSRF bypass

- Severity: High
- Affected installed packages: direct `react-router-dom@7.18.1`, transitive
  `react-router@7.18.1`
- Scope: production dependency, affected execution path unreachable
- Affected range: React Router `>=7.12.0 <7.18.2`
- Reachability: the advisory applies to unstable React Server Components action
  handling. Kiwimpact is a browser-only Vite SPA using `createBrowserRouter`;
  its server is ASP.NET Core and it does not enable React Router RSC mode or
  React server actions.
- Mitigation: state-changing Kiwimpact APIs remain protected by ASP.NET Core
  antiforgery validation, HttpOnly/Secure/SameSite cookies, and backend
  authorization. Do not adopt RSC mode before upgrading and rerunning the full
  frontend regression gates.
- Decision: temporarily accepted until the expiry above; schedule the compatible
  patch independently rather than changing dependencies during final submission
  readiness.

## GHSA-2v37-7h3g-55p8 — nanoid zero-size custom generator loop

- Severity: High
- Affected installed package: transitive `nanoid@3.3.16`
- Scope: Development-only through `postcss@8.5.21` and `vite@8.1.5`
- Affected range: nanoid `<3.3.17`
- Reachability: Kiwimpact does not call nanoid custom generators or pass an
  attacker-controlled zero size. The dependency is used by the local/build
  toolchain and is not shipped as an application runtime dependency.
- Mitigation: builds run from the locked dependency graph with repository-owned
  source; do not run the build pipeline as a public untrusted-input service.
- Decision: temporarily accepted until the expiry above and to be rechecked with
  the next approved Vite/PostCSS maintenance update.

## GHSA-4cwx-7wf7-3272 — undici cache parsing disclosure/crash

- Severity: High
- Affected installed package: transitive `undici@7.28.0`
- Scope: Development/test-only through `jsdom@29.1.1`
- Affected range: undici `>=7.0.0 <7.29.0`
- Reachability: jsdom and its undici client execute only in isolated local/CI
  tests. They are absent from the built browser bundle and ASP.NET Core
  production runtime; Kiwimpact does not operate them as a cross-user shared
  cache or proxy.
- Mitigation: keep jsdom confined to the test process and avoid using it to
  process untrusted multi-user traffic.
- Decision: temporarily accepted until the expiry above and to be rechecked with
  the next approved jsdom maintenance update.

## Moderate findings retained for completeness

- `GHSA-fxqj-rqcc-2cmp`: `postcss@8.5.21`, Development-only through Vite.
- `GHSA-8xcm-r25x-g524`, `GHSA-m8rv-5g2x-5cg5`,
  `GHSA-jr45-8vmc-qm54`, and `GHSA-v3r7-h72x-cjcm`: additional Moderate
  advisories for the same Development-only `undici@7.28.0` test dependency.

These Moderate findings inherit the same locked-build/test-only containment and
9 September 2026 re-evaluation date. They are not presented as resolved.
