# Demo script: from docs to automated tests with SPECTRA and BELLATRIX Agent

Target: about 25 minutes, live in Claude Code, with a rehearsed fallback for every act.

The test IDs, counts and timings below come from the rehearsal on 2026-12-14 (SPECTRA 2.7.1, BELLATRIX Agent 3.2.0).
Generation is not deterministic: a live run can give other IDs and counts, so read them from the agent's report.
See [REHEARSAL-REPORT.md](REHEARSAL-REPORT.md).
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

Talking point: SPECTRA turned the citizen portal doc into 84 testable criteria (606 across all eight docs). Generation
and coverage are built on them.

**Prompt 2: generate**

```prompt
Generate test cases for citizen-login from docs/citizen-portal.md, only login and authentication, at most 8 tests
```

The progress page opens. When the agent asks "Shall I proceed?", read the recommendation aloud, then:

```prompt
yes
```

Expected: about 30 seconds to the recommendation (27 tests in 4 batches; "at most 8" splits it 3/2/2/1), then about
6 minutes after "yes" (this is over the 4-minute mark, see "If something goes wrong"). Result in the rehearsal: 8 tests
(TC-901 to TC-908), 7 grounded (2 at first pass, 5 after one automatic repair), 1 still partial (TC-908, a server-error
test the docs do not describe), 0 hallucinated.

**Prompt 3: review**

```prompt
Show me the tests the critic did not fully ground, and why
```

Changed from "Show me the flagged tests and why they were flagged": in SPECTRA 2.7.1 a test that is still partial
after its repair is not marked `flagged_for_review`, so that prompt answered "0 flagged tests". The new wording leads to
`spectra ai audit-grounding`, which lists TC-908 as partial with the critic's reasons.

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
Automate TC-901 with BELLATRIX
```

What the audience sees: the agent opens Chrome through the `bellatrix` CLI, walks through the steps, the locator
specialist picks `data-testid` locators, then the agent writes `Pages/LoginPage` and `Pages/DashboardPage` (Map,
Actions, Assertions), `Tests/Login/LoginTests.cs` with `[ManualTestCase("TC-901")]`, sets `automated_by` in TC-901
and builds. Expected: about 4.5 minutes (over the 4-minute mark). TC-901 is the successful citizen login in the
rehearsal; if the live IDs differ, use the ID the generation reported for it.

**Prompt 6: run it**

```prompt
Run that test
```

Expected: `dotnet test` with one passed test, Chrome opening and closing, about 1 minute (the test itself is 10-16 s).
A teardown `ObjectDisposedException` stack is printed after the result; it does not fail the run.

In the rehearsal the first run failed: the generated page object filled the email and password fields with BELLATRIX
`Email`/`Password` components, which set the value through JavaScript, and the app's React inputs ignore that. Telling
the agent the failure fixed it (switch to `TextField`, about 3 minutes). Unless the BELLATRIX Agent skills are fixed
before the demo, expect the same failure live; see REHEARSAL-REPORT.md.

**Prompt 7: second test, reusing the page object**

```prompt
Automate TC-902 with BELLATRIX
```

Talking point: the second test is faster because the page object already exists. Expected: about 3.5 minutes. The
agent adds the error alert to `LoginPage` and asserts "Invalid email or password".

**Prompt 8: coverage again**

```prompt
Show test coverage
```

Talking point: automation coverage went from 0 to 2 of 8 tests (0% to 25%), linked through `automated_by` and
`[ManualTestCase]`.

## Act 4 (optional, if time allows): a bug the tests catch (3 min)

Proposed, not built or rehearsed. The flag `UI_WrongDefaultSort` breaks the default sort of the requests list (the app
sorts by title A-Z instead of newest first; the docs say "oldest first"). The test: "My Requests is sorted newest
first by default" (criterion AC-CITIZEN-PORTAL-044): log in as john, open My Requests, assert the first row is newer
than the second. It passes with the flag off; an admin turns the flag on (`PATCH /api/v1/admin/flags/UI_WrongDefaultSort`
or the Admin UI), the test fails and catches the bug. Needs one SPECTRA test (from-description) and one BELLATRIX test
(new `MyRequestsPage`), and the flag reset afterwards.

## If something goes wrong

| Symptom | Do this |
|---|---|
| A step runs longer than 3 minutes | Say "this is the slow part", `git switch --detach demo-done`, show the result. |
| Chrome does not open | Check that Chrome is not blocked by another session; `bellatrix web` reports the error as JSON. Switch to `demo-done`. |
| The app is down | `start.bat`; the API needs about 10 seconds. |
| Prompt 2 or 5 runs past 4 minutes | Expected (about 6 and 4.5 minutes in the rehearsal). Keep talking over the progress page; past 6 minutes, switch to `demo-done`. |
| The first test run fails with a timeout on `/dashboard` | The BELLATRIX `Email`/`Password` issue. Say "Fix it" with the error, or switch to `demo-done`, where it is fixed. |
| Anything else | Play the backup video for that act. |
