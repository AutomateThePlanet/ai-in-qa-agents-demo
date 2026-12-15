# Demo script: from docs to automated tests with SPECTRA and BELLATRIX Agent

Target: about 25 minutes, live in Claude Code, with a rehearsed fallback for every act.

The IDs, counts and timings below come from the rehearsal on 2026-12-15 (SPECTRA 2.7.1, BELLATRIX Agent 3.2.0,
BELLATRIX master 75698e8c). The repository is now on SPECTRA 2.8.0 and BELLATRIX master 920d878a, so check the
numbers again when you rehearse: generation is not deterministic, so read the IDs and counts from the agent's report.
Every live prompt ran in a fresh headless Claude Code session started in the repository root, so the installed skills and subagents load exactly as they will live.

## Git states

| Name | What it holds | Use |
|---|---|---|
| tag `demo-start` | App, docs, BELLATRIX at master, 606 acceptance criteria, **77 test cases in 8 suites** (everything except citizen login), **11 BELLATRIX tests** across 5 roles (all passing), one SPECTRA execution run, the dashboard. | Start the live demo here: `git switch -c live demo-start`. |
| tag `demo-done` | `demo-start` plus the live part: suite `citizen-login` (TC-900…TC-905) and the BELLATRIX tests for TC-900 and TC-901 (13 tests, all passing). | Fallback: `git switch --detach demo-done`. |

## Before the demo (15 minutes before)

1. `git switch -c live demo-start` (delete an old `live` branch first: `git branch -D live`), then
   `git submodule update --init` and `dotnet build Demo.WebTests/Demo.WebTests.csproj`.
2. `start.bat`. Check http://localhost:5173 and http://localhost:3101/api-docs. Log in once as `john@example.com` /
   `password123`, then log out.
   The API runs on port 3101 because VS Code (its built-in browser and port forwarding) can hold 3000/3001. If you run
   Claude Code from VS Code, set `remote.autoForwardPorts` to `false` so it does not forward the app's ports.
3. The generation progress page is `.spectra-progress.html` in the repository root; SPECTRA opens it by itself when a
   generation starts and updates it as the flow runs. Nothing else needs to run for it.
4. Open the dashboard: `start site\index.html`.
5. Open Claude Code in the repository root. Make the terminal font large. Close other Claude Code and Chrome windows.

## Act 1: the app, the docs and the baseline (3 min)

Show the login page and John's requests, then `docs/` (eight documents, one per role plus the API and test data). Then
the dashboard: 8 suites, 77 test cases, 11 automated, one execution run. Point out that one area has no tests at all:
citizen login.

> **Talking points: docs vs app.** The docs and the app disagree in several places; SPECTRA generates from the docs,
> so these show up as failing runs or as tests that assert what the app really does.
>
> 1. **Landing page after login.** The docs say a citizen goes to the citizen requests page; the app opens
>    `/dashboard` ("All Service Requests").
> 2. **Public board.** The docs describe a list of public requests with filters; `/public` is a static placeholder.
>    The execution run on the dashboard shows it: 4 failed, 2 blocked.
> 3. **Sorting.** The docs say the clerk inbox and My Requests sort by ID descending; the app sorts newest first by
>    creation date (TC-402 stays manual for that reason).
> 4. **Account lockout.** The docs describe a lockout after 5 failed logins; the API does not count failed attempts.
> 5. **API reference.** `docs/api.md` uses `/api/auth/*` and `PUT /api/admin/feature-flags`; the app uses
>    `/api/v1/auth/*` and `PATCH /api/v1/admin/flags/:key`.

## Act 2: SPECTRA, test cases from the docs (6–8 min)

**Prompt 1: the acceptance criteria**

```prompt
Show criteria for citizen-portal
```

Rehearsal: 39 s. 84 criteria for the citizen portal (606 across all eight docs), 39 already covered (46.4%) by the
baseline suites; the login criteria (011–016) are not.

**Prompt 2: generate**

```prompt
Generate test cases for citizen-login from docs/citizen-portal.md, only login and authentication, at most 6 tests, including a successful login and a login with a wrong password
```

Rehearsal: 46 s to the recommendation (6 tests: valid login, wrong password, unregistered email, empty fields, lockout
after 5 attempts, protected page when logged out). Read it aloud, then:

```prompt
yes
```

Rehearsal: 3 min 18 s. Result: TC-900 to TC-905; 4 grounded (TC-900 first pass, TC-901, TC-902, TC-904 after one
automatic repair), 2 partial (TC-903 empty fields 0.70, TC-905 session timeout 0.60), none dropped. **TC-900 is the
successful login, TC-901 the wrong password.** IDs come from the suite's range (citizen-login: TC-900–TC-999, set in the
customized `test-generation` prompt template).

**Prompt 3: review**

```prompt
Show me the citizen-login tests the critic did not fully ground, and why
```

Rehearsal: 21 s. Lists TC-903 and TC-905 with the critic's reasons per step (the docs say nothing about empty fields;
"session timeout" is not defined as idle or absolute). Talking point: an independent critic checks every test against
the docs; open `test-cases/citizen-login/TC-900.md` and show `source_refs` and `grounding`.

**Prompt 4: coverage**

```prompt
Show test coverage and generate the dashboard
```

Rehearsal: 37 s. Documentation 87.5% (7 of 8), criteria 19.0% (115 of 606), automation 13.3% (11 of 83; citizen-login
0 of 6). Refresh the dashboard tab: the new suite appears.

## Act 3: BELLATRIX Agent, automate the test cases (6–8 min)

**Prompt 5: first test**

```prompt
Automate TC-900 with BELLATRIX
```

Rehearsal: 3 min 17 s. The agent walks through the login in Chrome through the `bellatrix` CLI, resolves
`data-testid` locators, reuses the existing `LoginPage`, writes `Tests/CitizenLogin/CitizenLoginTests.cs` with
`[ManualTestCase("TC-900")]`, sets `automated_by` in TC-900 and builds. It asserts `/dashboard` (what the app does)
and says that the docs expect `/citizen/requests`: talking point 1.

**Prompt 6: run it**

```prompt
Run that test
```

Rehearsal: 40 s, 1 passed (the test itself about 5 s).

**Prompt 7: second test, reusing the page object**

```prompt
Automate TC-901 with BELLATRIX
```

Rehearsal: 1 min 54 s (faster: the page object exists). Adds the error alert to `LoginPage` and asserts the error text,
staying on `/login` and no saved token. Then:

```prompt
Run both login tests
```

Rehearsal: 50 s, 2 passed (6 s and 7 s).

**Prompt 8: coverage again**

```prompt
Show test coverage and generate the dashboard
```

Rehearsal: 33 s. Automation 15.7% (13 of 83), citizen-login 2 of 6. Refresh the dashboard tab.

Total agent time for Prompts 1–8 in the rehearsal: about 13 minutes.

## Act 4: not built

The planned "bug the tests catch" with `UI_WrongDefaultSort` cannot be shown through the UI: the API applies the
flag only when a request asks for `sort=createdAt:desc`, and every list page in the UI sends `id:desc`. TC-114 ("My
Requests is newest first") passed with the flag off and with it on. If time
is left, show the public-board execution run on the dashboard instead (talking point 2).

## If something goes wrong

| Symptom | Do this |
|---|---|
| A step runs past 5 minutes | Say "this is the slow part", then `git stash -u` (the live changes block the switch) and `git switch --detach demo-done`; show the result. |
| The progress page does not open | Open `.spectra-progress.html` from the repository root in a browser (`start .spectra-progress.html`). |
| Chrome does not open for BELLATRIX | Close other Chrome windows; `bellatrix web list-sessions --json`. Switch to `demo-done`. |
| The app is down | `start.bat`; the API needs about 10 seconds. |
| Generation gives other IDs | Use the IDs from the report (the successful login and the wrong-password test). |
| A run fails | Say "Fix it" with the error (the BELLATRIX feedback loop), or switch to `demo-done`, where all 13 tests pass. |
