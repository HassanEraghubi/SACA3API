using Microsoft.Playwright;

namespace TVMazeAPI.Tests;

public class HomePageTests : TvFinderTest
{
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
    public async Task Search_ShowsNoResultsMessage()
    {
        await Page.GotoAsync(BaseUrl);
        await SearchFor("zzqqxx");
        var result = Page.GetByText("No shows found for \"zzqqxx\"");
        await Expect(result).ToBeVisibleAsync();
    }

    [Test]
    public async Task Paging_NextButtons()
    {
        //Skip if there aren't enough shows to page.

        var response = await Page.APIRequest.GetAsync("https://api.tvmaze.com/schedule?country=GB");
        var shows = await response.JsonAsync();
        int count = shows?.GetArrayLength() ?? 0;

        if (count <= 8)
        {
            Assert.Ignore("8 or fewer shows today, nothing to page.");
        }
        await Page.GotoAsync(BaseUrl);
        var pageOne = Page.GetByText("Page 1 of");
        await Expect(pageOne).ToBeVisibleAsync();
        var previousButton = Page.GetByRole(AriaRole.Button, new() { Name = "Previous", Exact = true });
        await Expect(previousButton).ToBeDisabledAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = "Next", Exact = true }).ClickAsync();
        var pageTwo = Page.GetByText("Page 2 of");
        await Expect(pageTwo).ToBeVisibleAsync();
        await Expect(previousButton).ToBeEnabledAsync();
    }

    [Test]
    public async Task DayButtons_NextDayThenBackToToday()
    {
        await Page.GotoAsync(BaseUrl);
        var todayButton = Page.GetByRole(AriaRole.Button, new() { Name = "Today", Exact = true });
        await Expect(todayButton).ToBeDisabledAsync();

        await Page.GetByRole(AriaRole.Button, new() { Name = "Next day" }).ClickAsync();
        var tomorrowHeading = Page.GetByRole(AriaRole.Heading, new() { Name = "Airing Tomorrow" });
        await Expect(tomorrowHeading).ToBeVisibleAsync();

        await todayButton.ClickAsync();
        var todayHeading = Page.GetByRole(AriaRole.Heading, new() { Name = "Airing Today" });
        await Expect(todayHeading).ToBeVisibleAsync();
    }
}