# AI in QA Agents Demo

From product documentation to automated web tests, by talking to your AI coding agent:

1. **[SPECTRA](https://github.com/AutomateThePlanet/Spectra)** reads the documentation in `docs/` and generates manual
   test cases (Markdown with YAML frontmatter), checking every test against the text it cites.
2. **[BELLATRIX Agent](https://github.com/AutomateThePlanet/BELLATRIX-Agent)** runs a test case in a real browser,
   finds stable locators and writes the [BELLATRIX](https://github.com/AutomateThePlanet/BELLATRIX) C# page object and
   NUnit test, linked back to the test case with `[ManualTestCase("TC-XXX")]`.

The app under test is the City Services Portal: a municipal service-request system with five roles (citizen, clerk,
field agent, supervisor, admin), built as a testing playground. Its documentation and its behaviour differ in places; the demo shows how those differences
surface as failing runs or as tests that assert what the app really does.

## What you need

- Windows (the scripts `start.sh` and `install-and-run.sh` are included for macOS and Linux but were not tried)
- Node.js 18+, the .NET 8 SDK or later, Google Chrome
- [Claude Code](https://claude.com/claude-code) (other agents work too; see the SPECTRA and BELLATRIX Agent docs)
- The two command-line tools:

```bash
dotnet tool install -g Spectra.CLI
dotnet tool install -g Bellatrix.Cli
```

## Get started

```bash
git clone --recurse-submodules https://github.com/AutomateThePlanet/ai-in-qa-agents-demo.git
cd ai-in-qa-agents-demo
install-and-run.bat
```

`install-and-run.bat` installs the dependencies, creates and seeds the database and starts the app (use `start.bat`
for later runs). The UI is on http://localhost:5173 and the API docs are on http://localhost:3101/api-docs.

Test accounts (password `password123` for all):

| Role | Email |
|---|---|
| Citizen | `john@example.com` |
| Clerk | `mary.clerk@city.gov` |
| Field agent | `field.agent@city.gov` |
| Supervisor | `supervisor@city.gov` |
| Admin | `admin@city.gov` |

To build and run the automated tests (the app must be running):

```bash
dotnet build Demo.WebTests/Demo.WebTests.csproj
dotnet test Demo.WebTests/Demo.WebTests.csproj --no-build
```

Then open Claude Code in the repository root and say, for example:

```prompt
Generate test cases for citizen-login
```
```prompt
Automate TC-900 with BELLATRIX
```

The dashboard with the test cases, the coverage and the recorded execution run is a static page: open
`site/index.html` in a browser (`start site\index.html` on Windows). The full walkthrough, with every prompt in
order, is in [DEMO-SCRIPT.md](DEMO-SCRIPT.md).

## Two tags: start and result

| Tag | What it holds |
|---|---|
| `demo-start` | Everything except the citizen login: the app, the documentation, 77 test cases in 8 suites and 11 BELLATRIX tests. Start the live part here: `git switch -c live demo-start`. |
| `demo-done` | `demo-start` plus the live part: the `citizen-login` suite (TC-900 to TC-905) and the BELLATRIX tests for TC-900 and TC-901, 13 tests in total. |

Both tags build with SPECTRA 2.8.0 and BELLATRIX master (`920d878a`), and their automated tests were run against the seeded database.
Generation by an AI agent is not deterministic, so a live run will not reproduce the same test case IDs and wording.

## Repository layout

| Folder | What it is |
|---|---|
| `city-services-portal/` | The app under test (UI on :5173, API on :3101) |
| `docs/` | Product documentation, the only source for test generation |
| `test-cases/` | SPECTRA test cases, one folder per suite |
| `Demo.WebTests/` | BELLATRIX C# web tests and page objects |
| `BELLATRIX/` | The BELLATRIX framework, as a git submodule (do not edit) |
| `site/` | The generated SPECTRA dashboard |

## License

Apache 2.0. See [LICENSE](LICENSE).
