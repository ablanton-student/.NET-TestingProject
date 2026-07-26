# PawFolio QA Framework

A C#/.NET test automation portfolio project demonstrating UI, API, data-driven,
and AI-assisted testing practices against [automationexercise.com](https://automationexercise.com) —
a public, purpose-built practice site with both a web UI and a documented REST API.

Built to demonstrate skills relevant to Automated QA Engineer roles: Playwright,
NUnit, RestSharp/Postman, SQL Server-backed test data, CI/CD (GitHub Actions +
an Azure Pipelines equivalent), and practical LLM-assisted testing.

## Status

🚧 Work in progress, built in public, phase by phase. See [docs/TestStrategy.md](docs/TestStrategy.md)
for the overall approach and [Project board](../../projects) for current sprint status.

| Phase | Area | Status |
|---|---|---|
| 0 | Solution scaffold + smoke tests | ✅ |
| 1 | UI automation (Playwright, Page Object Model) | 🔜 |
| 2 | API automation + Postman collection | 🔜 |
| 3 | SQL Server test data & results layer | 🔜 |
| 4 | CI/CD (GitHub Actions + Azure Pipelines) | 🔜 |
| 5 | AI-assisted test generation & triage | 🔜 |
| 6 | Non-functional (load) & security checks | 🔜 |

## Solution structure

```
src/
  Core/       Shared configuration and utilities used by both test projects
  UiTests/    Playwright + NUnit UI test suite (Page Object Model)
  ApiTests/   RestSharp + NUnit API test suite
docs/         Test strategy, test plan, and traceability documentation
postman/      Postman collection mirroring the API test suite
pipelines/    CI/CD pipeline definitions
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download) or newer
- Visual Studio 2022/2026 (Community edition is fine) with the **.NET desktop
  development** workload, or the `dotnet` CLI alone

## Getting started

```bash
# Restore dependencies
dotnet restore

# Install Playwright's browser binaries (one-time, per machine)
dotnet build src/UiTests/UiTests.csproj
pwsh src/UiTests/bin/Debug/net10.0/playwright.ps1 install
# macOS/Linux without pwsh: install PowerShell first (`dotnet tool install --global PowerShell`)

# Run everything
dotnet test

# Run just the UI smoke suite
dotnet test src/UiTests --filter Category=Smoke

# Run just the API smoke suite
dotnet test src/ApiTests --filter Category=Smoke
```

## Configuration

Settings live in `src/Core/appsettings.json` (base URLs, timeouts, browser
choice). For machine-specific overrides, create `src/Core/appsettings.local.json`
(gitignored) or set environment variables, e.g.:

```bash
export TestSettings__BaseUrl="https://automationexercise.com"
```

## Why this target site

automationexercise.com is a purpose-built practice site for automation
learning, with a documented public API and a full e-commerce UI flow. All
testing here is read-only or uses the site's own designated test-data
endpoints (account creation, login) — no destructive or high-volume traffic.

## License

MIT — this is a portfolio/demonstration project.
