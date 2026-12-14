# Demo script: from docs to automated tests with SPECTRA and BELLATRIX Agent

Target: about 25 minutes, live in Claude Code, with a rehearsed fallback for every act.

The values marked `<…>` (test IDs, counts, timings) come from the rehearsal run and are filled in by it.
See [REHEARSAL-REPORT.md](REHEARSAL-REPORT.md).

## Git states

| Name | What it holds | Use |
|---|---|---|
| tag `demo-start` | App, docs, BELLATRIX submodule, `spectra init` and `bellatrix init` done, acceptance criteria extracted. No test cases, no automated tests. | Start the live demo here (`git switch -c live demo-start`). |
| tag `demo-done` | Everything from this script, done in the rehearsal. | Fallback: if a live step hangs, `git switch --detach demo-done` and show the result. |

## Before the demo (10 minutes before)

1. `start.bat`. Check http://localhost:5173 and http://localhost:3001/api-docs. Log in once as `john@example.com` /
   `password123`, then log out.
2. `git switch -c live demo-start` (delete an old `live` branch first: `git branch -D live`).
3. Open Claude Code in the repository root. Make the terminal font large. Close other Chrome windows.
4. Keep open in tabs: the app, `docs/citizen-portal.md`, the backup video.

## Act 1: the app and the docs (2 min)

Show the login page and John's requests. Then show `docs/`: eight documents, one per role plus the API and test data.
Point out there is not a single test case and not a single automated test in the repository.

## Act 2: SPECTRA, test cases from the docs (8–10 min)

**Prompt 1: the acceptance criteria (already extracted at `demo-start`)**

```prompt
Show criteria for citizen-portal
```

Talking point: SPECTRA turned the docs into `<N>` testable criteria. Generation and coverage are built on them.

**Prompt 2: generate**

```prompt
Generate test cases for citizen-login from docs/citizen-portal.md, only login and authentication, at most 8 tests
```

The progress page opens. When the agent asks "Shall I proceed?", read the recommendation aloud, then:

```prompt
yes
```

Expected: about `<time>`. Result: `<n>` tests, `<g>` grounded, `<f>` flagged, `<h>` hallucinated and deleted.

**Prompt 3: review**

```prompt
Show me the flagged tests and why they were flagged
```

Talking point: every test is checked against the docs by an independent critic. Open one test file and show
`source_refs`.

**Prompt 4: coverage**

```prompt
Show test coverage and generate the dashboard
```

Talking point: the citizen login area is covered; the clerk, field agent, supervisor and admin docs have none yet.

## Act 3: BELLATRIX Agent, automate the test cases (8–10 min)

**Prompt 5: first test**

```prompt
Automate <TC-login-success> with BELLATRIX
```

What the audience sees: the agent opens Chrome through the `bellatrix` CLI, walks through the steps, the locator
specialist picks `data-testid` locators, then the agent writes `Pages/<LoginPage>` and the test with
`[ManualTestCase("<TC-login-success>")]` and builds. Expected: about `<time>`.

**Prompt 6: run it**

```prompt
Run that test
```

Expected: `dotnet test` with one passed test, Chrome opening and closing.

**Prompt 7: second test, reusing the page object**

```prompt
Automate <TC-login-invalid-password> with BELLATRIX
```

Talking point: the second test is faster because the page object already exists. Expected: about `<time>`.

**Prompt 8: coverage again**

```prompt
Show test coverage
```

Talking point: automation coverage went from 0 to `<n>` tests, linked through `automated_by`.

## Act 4 (optional, if time allows): a bug the tests catch (3 min)

Only if the rehearsal produced it: `<details from the rehearsal, or "skipped">`.

## If something goes wrong

| Symptom | Do this |
|---|---|
| A step runs longer than 3 minutes | Say "this is the slow part", `git switch --detach demo-done`, show the result. |
| Chrome does not open | Check that Chrome is not blocked by another session; `bellatrix web` reports the error as JSON. Switch to `demo-done`. |
| The app is down | `start.bat`; the API needs about 10 seconds. |
| Anything else | Play the backup video for that act. |
