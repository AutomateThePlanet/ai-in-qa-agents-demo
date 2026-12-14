# AI in QA Agents Demo

From product documentation to automated tests, by talking to your AI coding agent:

1. **[SPECTRA](https://github.com/AutomateThePlanet/Spectra)** reads the docs in `docs/` and generates manual test
   cases, checking every test against the docs.
2. **[BELLATRIX Agent](https://github.com/AutomateThePlanet/BELLATRIX-Agent)** runs a test case in a real browser,
   finds stable locators and writes the BELLATRIX C# page object and test.

The app under test is the City Services Portal: a municipal service-request system with five roles (citizen, clerk,
field agent, supervisor, admin), built as a testing playground.

## What you need

- Windows, Node.js 18+, the .NET 8 SDK or later, Google Chrome
- [Claude Code](https://claude.com/claude-code) (other agents work too; see the SPECTRA and BELLATRIX Agent docs)
- The two CLIs:

```bash
dotnet tool install -g Spectra.CLI
dotnet tool install -g Bellatrix.Cli
```

## Get started

```bash
git clone --recurse-submodules <this repository>
cd ai-in-qa-agents-demo
install-and-run.bat
```

The app opens on http://localhost:5173. Log in as `john@example.com` / `password123`.

Then open Claude Code in the repository root and say, for example:

```prompt
Generate test cases for citizen-login
```
```prompt
Automate TC-100 with BELLATRIX
```

The full walkthrough, with every prompt in order, is in [DEMO-SCRIPT.md](DEMO-SCRIPT.md).

## Repository layout

| Folder | What it is |
|---|---|
| `city-services-portal/` | The app under test (UI on :5173, API on :3001) |
| `docs/` | Product documentation, the only source for test generation |
| `test-cases/` | SPECTRA test cases, one folder per suite |
| `Demo.WebTests/` | BELLATRIX C# web tests and page objects |
| `BELLATRIX/` | The BELLATRIX framework, as a git submodule |

## License

Apache 2.0. See [LICENSE](LICENSE).
