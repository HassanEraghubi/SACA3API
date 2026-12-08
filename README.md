# 📺 TV Finder

[![Build and deploy](https://github.com/HassanEraghubi/SACA3API/actions/workflows/deploy.yml/badge.svg)](https://github.com/HassanEraghubi/SACA3API/actions/workflows/deploy.yml)
[![CodeFactor](https://www.codefactor.io/repository/github/hassaneraghubi/saca3api/badge)](https://www.codefactor.io/repository/github/hassaneraghubi/saca3api)

A Blazor WebAssembly app for browsing what's on UK TV, searching for shows, and exploring their cast, episodes and ratings. All data comes live from the public [TVMaze API](https://www.tvmaze.com/api).

**Live site:** https://hassaneraghubi.github.io/SACA3API/

![TV Finder screenshot](docs/screenshot.png)

## Features

- **Airing Today** – UK shows on the schedule, shown as cards with air time and paging (8 per page). Previous day / Today / Next day buttons let you browse other days, and the heading changes to match ("Airing Tomorrow", "Airing on Thursday 10 December")
- **Search** – find any show by name from the home page or any show's page, with input validation (required, 2–100 characters). Searches are stored in the URL (?q=...), so the back button returns to your results and search links can be shared
- **Sort and filter** – sort results by relevance, name, rating or newest, and filter by genre
- **Show details** – poster, year, rating, status (Running / Ended), channel or streaming service, genres and summary for each show, with a link to the show's official site and a placeholder when there's no poster
- **Cast** – the show's cast with photos, with a show all / show less toggle beside the heading so it's always in reach
- **Episodes** – episode table split by season, showing the first 15 with a show all / show less toggle for long seasons, and fallbacks for specials and missing data
- **Rating chart** – average episode rating for each season, with the selected season highlighted and a button to sort by rating so the best seasons are at the top
- **Error handling** – loading states, friendly error messages, a "show not found" message and a custom 404 page

## Tech stack

| Area | Technology |
|---|---|
| Framework | Blazor WebAssembly (.NET 10) |
| Styling | Bootstrap 5 |
| Data | TVMaze REST API (JSON, CORS enabled, no API key) |
| Testing | Playwright for .NET with NUnit (end-to-end tests) |
| CI/CD | GitHub Actions |
| Hosting | GitHub Pages |

## Project structure

```
TVMazeAPI/                Blazor WASM app
├── Pages/                Home, ShowDetails and NotFound pages
├── Shared/               Reusable ShowCard and SearchBox components
├── Layout/               Navbar and footer layout
├── Models/               Classes matching the TVMaze JSON
└── Services/             TvMazeService – all API calls in one place
TVMazeAPI.Tests/          Playwright end-to-end tests
.github/workflows/        CI/CD pipeline
```

## Running locally

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
cd TVMazeAPI
dotnet watch
```

The app runs at http://localhost:5056.

## Running the tests

The end-to-end tests drive a real browser against a running copy of the app.

**One-time setup** (installs the Playwright browser):

```bash
dotnet tool install --global Microsoft.Playwright.CLI
dotnet build TVMazeAPI.Tests
cd TVMazeAPI.Tests && playwright install chromium
```

**Run them** – start the app in one terminal, then run the tests in a second:

```bash
cd TVMazeAPI && dotnet watch
```

```bash
dotnet test
```

By default the tests use `http://localhost:5056/`. To test a different address, such as the live site, set the `BASE_URL` environment variable:

```bash
BASE_URL=https://hassaneraghubi.github.io/SACA3API/ dotnet test
```

### What's tested

| Test | Checks |
|---|---|
| Home page | The "Airing Today" heading loads |
| Empty search | The "Enter a show name" validation message appears |
| Short search | The length validation message appears |
| Search results | Searching "Simpsons" returns *The Simpsons* |
| No results | A nonsense search shows the no-results message |
| Paging | Previous is disabled on page 1, and Next moves to page 2 (skipped automatically on days with 8 or fewer shows) |
| Day buttons | Today is disabled on today, Next day shows "Airing Tomorrow", and Today goes back to "Airing Today" |
| Open details | Clicking a result opens the correct show page |
| Cast and episodes | The details page shows both sections |
| Episode toggle | A long season shows 15 episodes, "Show all" shows every episode, and "Show less" goes back to 15 |
| Rating chart | The chart appears, and clicking a season button highlights that season's bar |
| Page not found | An invalid URL shows the custom 404 page |

## CI/CD pipeline

Every push to `main` runs the [GitHub Actions workflow](.github/workflows/deploy.yml):

1. **Publish** the app in Release mode
2. **Check formatting** with `dotnet format --verify-no-changes`
3. **Build the tests** and install Playwright's Chromium
4. **Serve the published app locally** on the build machine
5. **Run all E2E tests** against that build
6. **Deploy to GitHub Pages**, but only if every step above passed

Because the tests run against the new build *before* it's deployed, broken code never reaches the live site.

## Code quality

- Builds with **0 warnings** using .NET's `latest-recommended` code analysers
- **Warnings are treated as errors**, so any new warning fails the pipeline
- Formatting is checked automatically with `dotnet format` on every push
- All API calls live in a single injected service (`TvMazeService`), keeping pages free of HTTP code
- The TVMaze API address lives in `wwwroot/appsettings.json` instead of being hardcoded, and is set on the injected `HttpClient` in `Program.cs`
- Nullable reference types are enabled, and missing API data (no image, rating or episode number) is handled throughout

## Credits

TV data provided by [TVMaze](https://www.tvmaze.com) under [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/).

Built by Hassan Eraghubi for Software Architecture CA3, TU Dublin.
