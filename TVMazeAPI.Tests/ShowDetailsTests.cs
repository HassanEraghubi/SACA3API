using Microsoft.Playwright;
using System.Text.RegularExpressions;

namespace TVMazeAPI.Tests;

public class ShowDetailsTests : TvFinderTest
{
    [Test]
    public async Task ClickingResult_OpensShowDetails()
    {
        await Page.GotoAsync(BaseUrl);
        await SearchFor("Simpsons");
        var card = Page.GetByRole(AriaRole.Link, new() { Name = "The Simpsons", Exact = true });
        await card.ClickAsync();
        var heading = Page.GetByRole(AriaRole.Heading, new() { Name = "The Simpsons" });
        await Expect(heading).ToBeVisibleAsync();
        await Expect(Page).ToHaveURLAsync(BaseUrl + "show/83");
    }

    [Test]
    public async Task ShowDetails_ShowsCastAndEpisodes()
    {
        await Page.GotoAsync(BaseUrl + "show/83");
        var cast = Page.GetByRole(AriaRole.Heading, new() { Name = "Cast" });
        var episodes = Page.GetByRole(AriaRole.Heading, new() { Name = "Episodes" });
        await Expect(cast).ToBeVisibleAsync();
        await Expect(episodes).ToBeVisibleAsync();
    }

    [Test]
    public async Task InvalidUrl_ShowsPageNotFound()
    {
        await Page.GotoAsync(BaseUrl + "show/asdf");
        var unknown = Page.GetByRole(AriaRole.Heading, new() { Name = "Page not found" });
        await Expect(unknown).ToBeVisibleAsync();
    }

    [Test]
    public async Task RatingChart_HighlightsSelectedSeason()
    {
        await Page.GotoAsync(BaseUrl + "show/83");
        var heading = Page.GetByRole(AriaRole.Heading, new() { Name = "Average rating by season" });
        await Page.GetByRole(AriaRole.Button, new() { Name = "Season 5", Exact = true }).ClickAsync();
        var progressbar = Page.GetByRole(AriaRole.Progressbar, new() { Name = "Season 5 rating" });
        var season1Bar = Page.GetByRole(AriaRole.Progressbar, new() { Name = "Season 1 rating" });
        await Expect(heading).ToBeVisibleAsync();
        await Expect(season1Bar).ToBeVisibleAsync();
        await Expect(progressbar).ToHaveClassAsync(new Regex("bg-primary"));
    }

    [Test]
    public async Task EpisodeToggle_ShowAllThenLess()
    {
        await Page.GotoAsync(BaseUrl + "show/793");
        var episodesRows = Page.Locator("tbody tr");
        await Expect(episodesRows).ToHaveCountAsync(15);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Show all 91 episodes" }).ClickAsync();
        await Expect(episodesRows).ToHaveCountAsync(91);

        await Page.GetByRole(AriaRole.Button, new() { Name = "Show less" }).ClickAsync();
        await Expect(episodesRows).ToHaveCountAsync(15);
    }
}