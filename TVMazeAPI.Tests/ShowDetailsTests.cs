using Microsoft.Playwright;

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
        await Expect(Page).ToHaveURLAsync(BaseUrl+"show/83");
    }

    [Test]
    public async Task ShowDetails_ShowsCastAndEpisodes()
    {
        await Page.GotoAsync(BaseUrl+"show/83");
        var cast = Page.GetByRole(AriaRole.Heading, new() { Name = "Cast" });
        var episodes = Page.GetByRole(AriaRole.Heading, new() { Name = "Episodes" });
        await Expect(cast).ToBeVisibleAsync();
        await Expect(episodes).ToBeVisibleAsync();
    }

    [Test]
    public async Task InvalidUrl_ShowsPageNotFound()
    {
        await Page.GotoAsync(BaseUrl+"show/asdf");
        var unknown = Page.GetByRole(AriaRole.Heading, new() { Name = "Page not found" });
        await Expect(unknown).ToBeVisibleAsync();
    }
}