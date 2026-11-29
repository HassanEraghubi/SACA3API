using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace TVMazeAPI.Tests;

public class HomePageTests : PageTest
{
    private const string BaseUrl = "https://hassaneraghubi.github.io/SACA3API/";
    [SetUp]
    public void Setup()
    {
        SetDefaultExpectTimeout(15_000);
    }

    [Test]
    public async Task HomePage_ShowsAiringTodayHeading()
    {
        await Page.GotoAsync(BaseUrl);
        var heading = Page.GetByRole(AriaRole.Heading, new() { Name = "Airing Today" });
        await Expect(heading).ToBeVisibleAsync();
    }
}