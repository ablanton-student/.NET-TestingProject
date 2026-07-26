# Test Strategy

## 1. Scope

**In scope:** Core user journeys on automationexercise.com — account creation/login,
product search and browsing, cart and checkout, and the site's public REST API
(product catalog, search, account/login endpoints).

**Out of scope:** Payment processing (site uses dummy/no real payment), any
load/security testing beyond passive, non-destructive checks against a
third-party demo site.

## 2. Approach: risk-based, in an Agile cadence

Test coverage is prioritized by a simple **impact × likelihood** view of each
user journey rather than attempting exhaustive coverage everywhere:

| Journey | Impact if broken | Coverage priority |
|---|---|---|
| Login / account creation | High — blocks all downstream flows | High: UI + API, happy + negative paths |
| Product search & browsing | Medium-high — core discovery flow | High: UI + API |
| Cart & checkout | High — revenue-critical in a real system | High: UI, data-driven |
| Static content pages | Low | Smoke-level only |

Work is planned and tracked on the repo's [Project board](../../projects) using
an Epic → Story → Task structure (a GitHub Projects stand-in for Jira/Azure
Boards), broken into weekly phases that mirror sprints. Each phase closes with
a short retro note in the board, similar to how findings against a test plan
would be communicated to a Scrum team in a real sprint review.

## 3. Test levels & suite split

- **Smoke** (`Category=Smoke`): fast, critical-path checks. Runs on every PR.
- **Regression**: fuller functional coverage across UI + API. Runs nightly on
  a schedule and on merge to `main`.
- **Non-functional**: lightweight load checks against read-only API endpoints
  (Phase 6), run manually/on-demand rather than in the standard pipeline.

## 4. Entry / exit criteria

**Entry:** Feature/phase branch merged to `main`, environment (public site)
reachable, no open blocking defects from the prior phase.

**Exit:** All smoke tests green; regression suite green or failures triaged
with a known cause; no new High-severity defects open; test report published
as a CI artifact.

## 5. Tools

| Purpose | Tool |
|---|---|
| UI automation | Playwright (.NET), Page Object Model |
| API automation | RestSharp, mirrored in a Postman collection (Newman in CI) |
| Test runner / assertions | NUnit |
| Test data & results history | SQL Server (LocalDB locally, container in CI) |
| CI/CD | GitHub Actions (primary), Azure Pipelines YAML (parity example) |
| Reporting | Allure |
| AI-assisted testing | Claude API — test scenario generation from requirements, failed-run triage summaries |

## 6. Defect management

Issues found are logged as GitHub Issues with severity/priority labels
(Critical/High/Medium/Low) and linked back to the failing test and the
journey/risk row above, so impact can be assessed quickly — mirroring how
defects would be tracked and communicated against a test plan in Jira/Azure
DevOps.

## 7. Compliance & standards awareness

This project is built against a third-party public demo site, so it cannot
demonstrate compliance testing against a real production system. It does
demonstrate awareness of the standards referenced in the role:

- **OWASP**: API tests include negative/input-validation cases aligned to the
  OWASP API Security Top 10 (e.g., improper error handling, missing input
  validation) — see `docs/security-checklist.md` (Phase 6).
- **ISO 27001 / PCI DSS**: no secrets, credentials, or payment data are
  committed to source control (`.gitignore`, environment-variable
  configuration); CI credentials are handled via GitHub Actions secrets, not
  hardcoded — the same pattern used to keep test automation compliant with an
  organization's information-security policy in a real environment.

## 8. Non-goals of this document

This is a living document. Sections for the SQL Server data strategy,
CI/CD pipeline details, and the AI-assist workflow will be expanded as those
phases land — see the phase table in the root README.
