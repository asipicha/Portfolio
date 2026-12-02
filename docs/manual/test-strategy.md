# Risk-based test strategy

## Scope and risks

| Risk | Impact | Coverage |
|---|---|---|
| Incorrect login or access control | High | Positive and negative login, locked user, logout, manual direct URL checks |
| Incorrect cart and checkout | High | Add/remove, checkout confirmation, missing fields, manual totals |
| Lost or corrupted tasks | High | Add/edit/delete, persistence, filters, counters |
| Incorrect story mutations | High | Authenticated CRUD, invalid input and missing IDs |
| Visual and keyboard usability | Medium | Manual keyboard, viewport and focus checks |

Full security testing, load testing, production testing and accessibility certification are out of scope.

## Environment and test data

Selenium runs on Firefox and Playwright on Chromium. Each UI test uses a fresh browser session or context. API practice defaults to an isolated local HTTP contract double. External mode requires a dedicated authorized test account. Unique story titles and teardown protect test data.

## Execution

1. Confirm application availability and runner prerequisites.
2. Run smoke checks, then regression suites.
3. Review TRX counters, screenshot/trace artifacts and failing assertions.
4. Distinguish application defects from automation and environment failures.
5. Record reproducible issues and retest against the same target.

Entry: reachable environment, valid data, restored dependencies and installed browsers. Exit: critical smoke tests pass, regression exceptions are triaged, no unresolved critical defects in scope, and evidence is attached. Unavailable environment means blocked, not passed.
