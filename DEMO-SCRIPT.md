# Demo script: from docs to automated tests with SPECTRA and BELLATRIX Agent

Target: about 25 minutes, live in Claude Code, with a rehearsed fallback for every act.

The test IDs, counts and timings below come from the rehearsal on 2026-12-14 (SPECTRA 2.7.1, BELLATRIX Agent 3.2.0).
Generation is not deterministic: a live run can give other IDs and counts, so read them from the agent's report.
See [REHEARSAL-REPORT.md](REHEARSAL-REPORT.md).

## Git states

| Name | What it holds | Use |
|---|---|---|
| tag `demo-start` | App, docs, BELLATRIX submodule (with the SetValue input-events fix), `spectra init` and `bellatrix init` done, acceptance criteria extracted. No test cases, no automated tests. | Start the live demo here (`git switch -c live demo-start`). |
| tag `demo-done-v1` | Everything from this script, done in the first rehearsal (before the fixes: `TextField` workaround in `LoginPage`, older BELLATRIX). | Fallback: if a live step hangs, `git switch --detach demo-done-v1` and show the result. |
| tag `demo-start-v1` | The first rehearsal's starting point. | Reference only. |

## Before the demo (10 minutes before)

1. `start.bat`. Check http://localhost:5173 and http://localhost:3001/api-docs. Log in once as `john@example.com` /
   `password123`, then log out.
2. `git switch -c live demo-start` (delete an old `live` branch first: `git branch -D live`).
3. Open Claude Code in the repository root. Make the terminal font large. Close other Chrome windows.
4. Keep open in tabs: the app, `docs/citizen-portal.md`, the backup video.

## Act 1: the app and the docs (2 min)

Show the login page and John's requests. Then show `docs/`: eight documents, one per role plus the API and test data.
Point out there is not a single test case and not a single automated test in the repository.

> **Talking points: docs vs app**
>
> The docs and the app disagree in four places. SPECTRA generates from the docs, so these show up as tests that fail
> or as tests that assert what the app really does. Use them to say why tests come from the documentation.
>
> 1. **Landing page after login.** The docs say a citizen is redirected to the citizen requests page (My Requests);
>    the app opens `/dashboard`, titled "All Service Requests (500)".
> 2. **Test accounts.** `docs/test-data-and-feature-flags.md` lists `agent1@city.gov` and `supervisor1@city.gov`;
>    the default seed creates `field.agent@city.gov` and `supervisor@city.gov` instead.
> 3. **Account lockout.** The docs describe a lockout after 5 failed logins; `POST /api/v1/auth/login` does not count
>    failed attempts.
> 4. **API reference.** `docs/api.md` uses `/api/auth/*` and `PUT /api/admin/feature-flags`; the app uses
>    `/api/v1/auth/*` and `PATCH /api/v1/admin/flags/:key`. The docs say tokens last 30 minutes and passwords need
>    8 characters; `.env.example` has 24 hours and 12 characters.

## Act 2: SPECTRA, test cases from the docs (8–10 min)

**Prompt 1: the acceptance criteria (already extracted at `demo-start`)**

```prompt
Show criteria for citizen-portal
```

Talking point: SPECTRA turned the citizen portal doc into 84 testable criteria (606 across all eight docs). Generation
and coverage are built on them.

**Prompt 2: generate**

```prompt
Generate test cases for citizen-login from docs/citizen-portal.md, only login and authentication, at most 6 tests, including a successful login and a login with a wrong password
```

The progress page opens. When the agent asks "Shall I proceed?", read the recommendation aloud, then:

```prompt
yes
```

Expected, from the first rehearsal, which asked for "at most 8 tests" and did not name the two login tests: about 30
seconds to the recommendation (27 tests in 4 batches; "at most 8" split it 3/2/2/1), then about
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

In the first rehearsal this run failed: `Email.SetEmail` set the value only as an attribute through JavaScript, and the
app's React inputs ignored it. BELLATRIX is now fixed (`SetValue` fires `input` and `change` events), and both
rehearsal tests pass with the generated `Email`/`Password` components, so expect a green first run.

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
| A step runs longer than 3 minutes | Say "this is the slow part", `git switch --detach demo-done-v1`, show the result. |
| Chrome does not open | Check that Chrome is not blocked by another session; `bellatrix web` reports the error as JSON. Switch to `demo-done-v1`. |
| The app is down | `start.bat`; the API needs about 10 seconds. |
| Prompt 2 or 5 runs past 4 minutes | Expected (about 6 and 4.5 minutes in the rehearsal). Keep talking over the progress page; past 6 minutes, switch to `demo-done-v1`. |
| The first test run fails with a timeout on `/dashboard` | Should not happen any more (BELLATRIX fix). Check `git -C BELLATRIX log -1` shows the SetValue fix; otherwise say "Fix it" with the error, or switch to `demo-done-v1`. |
| Anything else | Play the backup video for that act. |
