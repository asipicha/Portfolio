# QA Automation Portfolio

**Hristiyan Georgiev | Junior QA Automation Engineer**

[![QA portfolio tests](https://github.com/asipicha/Portfolio/actions/workflows/ci.yml/badge.svg)](https://github.com/asipicha/Portfolio/actions/workflows/ci.yml)

C# · .NET 8 · Selenium · Playwright · NUnit · RestSharp · Manual QA · GitHub Actions

A consolidated, AI-assisted refactor of my SoftUni QA exercises, demonstrating test design, browser automation, API testing, test isolation and failure diagnosis.

## Portfolio overview

| Suite | Framework | Designed test methods |
|---|---|---:|
| SauceDemo UI | Selenium / Firefox | 12 |
| TodoMVC UI | Selenium / Firefox | 14 |
| SauceDemo UI | Playwright / Chromium | 7 |
| TodoMVC UI | Playwright / Chromium | 6 |
| Story-Spoiler API practice | RestSharp / NUnit | 7 |
| **Total** | | **46** |

Manual QA: **67 original test cases** and **16 historical defect entries** in two original workbooks. A new scenario catalogue maps the automated tests to 36 distinct scenario IDs.

## Recruiter quick tour

- [Test strategy](docs/manual/test-strategy.md)
- [Scenario traceability catalogue](docs/manual/scenarios.csv)
- [Selenium page objects and tests](tests/Selenium)
- [Playwright page objects and tests](tests/Playwright)
- [REST API tests](tests/Api) and [API setup guide](docs/api.md)
- [Original manual QA evidence](docs/historical/README.md)
- [Defect reporting template](docs/manual/defect-report.md)
- [CI workflow and evidence](.github/workflows/ci.yml)

## Run locally

Prerequisites: .NET 8 SDK, PowerShell 7, Firefox and network access to the demo sites.

```bash
dotnet build Portfolio.sln -c Release
pwsh tests/Playwright/bin/Release/net8.0/playwright.ps1 install chromium
dotnet test Portfolio.sln -c Release --no-build
```

On Linux, use `install --with-deps chromium` if system browser libraries are missing. Run individual suites with `dotnet test tests/Api/Api.csproj -c Release` (replace Api with Selenium or Playwright). Run Selenium smoke tests with `dotnet test tests/Selenium/Selenium.csproj --filter TestCategory=Smoke`. Visual Studio 2022 Test Explorer is also supported.

| Variable | Purpose |
|---|---|
| HEADLESS | Default true; false to display browser |
| SAUCE_BASE_URL | Defaults to https://www.saucedemo.com/ |
| TODO_BASE_URL | Defaults to https://demo.playwright.dev/todomvc/ |
| STORY_MODE | local (default) or external |
| STORY_BASE_URL, STORY_USER, STORY_PASSWORD | Authorized external test environment only |

## Evidence and limitations

See [GitHub Actions](https://github.com/asipicha/Portfolio/actions) for actual run results and TRX reports. Designed test counts are not pass counts. API tests default to a local contract double, not the original external service. Public UI demos may change. Historical manual outcomes are not current execution evidence; sample defects and placeholder retests are clearly identified.

## Original projects

[QA2](https://github.com/asipicha/QA2) · [Story-Spoiler](https://github.com/asipicha/Story-Spoiler) · [SoftUni-Courses](https://github.com/asipicha/SoftUni-Courses) · [SoftUni-Courses2](https://github.com/asipicha/SoftUni-Courses2).

The first two contain the substantive QA exercises; the last two contain introductory Git/README material. The originals remain unchanged.
