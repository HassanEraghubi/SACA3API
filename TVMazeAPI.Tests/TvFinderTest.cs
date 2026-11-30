using Microsoft.Playwright.NUnit;
using Microsoft.Playwright;

namespace TVMazeAPI.Tests;

public abstract class TvFinderTest : PageTest
{
    protected static readonly string BaseUrl = Environment.GetEnvironmentVariable("BASE_URL") ?? "http://localhost:5056/";

    protected async Task SearchFor(string query)
    {
        var input = Page.GetByRole(AriaRole.Searchbox, new() { Name = "Search for a TV show..." });
        await input.FillAsync(query);
        var searchButton = Page.GetByRole(AriaRole.Button, new() { Name = "Search" });
        await searchButton.ClickAsync();
    }

    [SetUp]
    protected void Setup()
    {
        SetDefaultExpectTimeout(30_000);
    }
}
