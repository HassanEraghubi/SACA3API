using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace TVMazeAPI.Tests;

public class HomePageTests : PageTest
{
    private const string BaseUrl = "https://hassaneraghubi.github.io/SACA3API/";

    private async Task SearchFor(string query)
    {
        var input = Page.GetByRole(AriaRole.Searchbox, new() { Name = "Search for a TV show..." });
        await input.FillAsync(query);
        var searchButton = Page.GetByRole(AriaRole.Button, new() { Name = "Search" });
        await searchButton.ClickAsync();
    }

    [SetUp]
    public void Setup()
    {
        SetDefaultExpectTimeout(30_000);
    }

    [Test]
    public async Task HomePage_ShowsAiringTodayHeading()
    {
        await Page.GotoAsync(BaseUrl);
        var heading = Page.GetByRole(AriaRole.Heading, new() { Name = "Airing Today" });
        await Expect(heading).ToBeVisibleAsync();
    }

    [Test]
    public async Task EmptySearch_ShowsRequiredMessage()
    {
        await Page.GotoAsync(BaseUrl);
        var searchButton = Page.GetByRole(AriaRole.Button, new() { Name = "Search" });
        await searchButton.ClickAsync();
        var errorMessage = Page.GetByText("Enter a show name");
        await Expect(errorMessage).ToBeVisibleAsync();
    }

    [Test]
    public async Task ShortSearch_ShowsLengthMessage()
    {
        await Page.GotoAsync(BaseUrl);
        await SearchFor("a");
        var errorMessage = Page.GetByText("Search must be between 2 and");
        await Expect(errorMessage).ToBeVisibleAsync();
    }

    [Test]
    public async Task Search_ShowsResults()
    {
        await Page.GotoAsync(BaseUrl);
        await SearchFor("Simpsons");
        var result = Page.GetByRole(AriaRole.Link, new() { Name = "The Simpsons", Exact = true });
        await Expect(result).ToBeVisibleAsync();
    }

    [Test]
    public async Task Search_ShowNoResults()
    {
        await Page.GotoAsync(BaseUrl);
        await SearchFor("zzqqxx");
        var result = Page.GetByText("No shows found for \"zzqqxx\"");
        await Expect(result).ToBeVisibleAsync();
    }
}