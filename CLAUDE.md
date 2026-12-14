# AI in QA Agents Demo: Claude Code instructions

This repository is an end-to-end demo: product documentation → SPECTRA test cases → BELLATRIX automated web tests,
all driven by talking to the AI agent.

## Layout

| Folder | What it is |
|---|---|
| `city-services-portal/` | The app under test (React + Vite UI on :5173, Express + Prisma API on :3001). Do not change its code unless asked. |
| `docs/` | Product documentation. SPECTRA generates test cases only from these files. |
| `test-cases/` | SPECTRA test cases (Markdown with YAML frontmatter), one folder per suite. |
| `Demo.WebTests/` | BELLATRIX C# web tests (NUnit). Page objects in `Pages/`. |
| `BELLATRIX/` | BELLATRIX framework as a git submodule. Never edit it. |

## Run the app

Windows: `start.bat` (first time: `install-and-run.bat`). The UI is http://localhost:5173, the API docs are
http://localhost:3001/api-docs.

Test accounts (password `password123` for all): citizen `john@example.com`, clerk `mary.clerk@city.gov`,
field agent `field.agent@city.gov`, supervisor `supervisor@city.gov`, admin `admin@city.gov`. These are the accounts
`npm run db:seed` creates (`city-services-portal/api/prisma/seed.ts`); `docs/test-data-and-feature-flags.md` lists
some that the seed does not create (`agent1@city.gov`, `supervisor1@city.gov`).

## Build and run the tests

```bash
dotnet build Demo.WebTests/Demo.WebTests.csproj
dotnet test Demo.WebTests/Demo.WebTests.csproj --no-build --filter "FullyQualifiedName~{TestName}"
```

The app must be running before you run a test.

## Rules

- Every automated test links to its SPECTRA test case with `[ManualTestCase("TC-XXX")]`.
- Prefer `data-testid` locators (`cs-*`); the UI has them on most controls.
- Commits, tags and releases are authored by Anton only: no `Co-Authored-By`, `Claude-Session` or
  "Generated with Claude Code" lines.

# Tool instructions

@.bellatrix/bellatrix.instructions.md
