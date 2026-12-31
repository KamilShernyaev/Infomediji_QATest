using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

namespace DeoVR.E2E;

// PageTest starts the browser and gives each test a clean guest page (Page).
public class FindOpenPlayTests : PageTest
{
    // Hardcoded on purpose for this challenge.
    // In a real suite the video should come from a fixture or a catalog API.
    private const string VideoTitle = "The Moon [8k] VR180";
    private const string VideoPath = "/s4997e";

    public override BrowserNewContextOptions ContextOptions() => new()
    {
        BaseURL = "https://deovr.com",
        ViewportSize = new ViewportSize { Width = 1280, Height = 800 }
    };

    [SetUp]
    public void SetTimeouts()
    {
        SetDefaultExpectTimeout(20_000); // Expect(...) checks
        Page.SetDefaultTimeout(20_000); // clicks and typing
        Page.SetDefaultNavigationTimeout(45_000); // page loads
    }

    [Test]
    public async Task Guest_can_find_open_and_play_free_video()
    {
        // Step 1. Open the homepage as a guest.
        await Page.GotoAsync("/");
        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "Sign In" })).ToBeVisibleAsync();
        var search = Page.Locator("#search-input-control");
        await Expect(search).ToBeVisibleAsync();

        // Step 2. Search for the video.
        await search.FillAsync(VideoTitle);
        await search.PressAsync("Enter");
        await Expect(Page).ToHaveURLAsync(new Regex(@"/search\?q="));
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Search results" })).ToBeVisibleAsync();

        // Step 3. Find the result by its exact title, because search ranking can change.
        var result = Page.GetByRole(AriaRole.Link, new() { Name = VideoTitle, Exact = true }).First;
        await Expect(result).ToBeVisibleAsync();
        await Expect(result).ToHaveAttributeAsync("href", VideoPath);

        // Step 4. Open the result and check that it is the right video.
        await result.ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex($"{VideoPath}/?$"));
        await Expect(Page).ToHaveTitleAsync($"{VideoTitle} | DeoVR");
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = VideoTitle, Level = 1 })).ToBeVisibleAsync();

        // Step 5. Start playback.
        await Page.GetByTestId("first-play-btn").ClickAsync();
        var pause = Page.GetByTestId("play-pause-btn");
        await Expect(pause).ToBeVisibleAsync();
        await Expect(pause).ToHaveAttributeAsync("title", "Pause");

        // The Pause button could also appear while the video is stuck,
        // so the displayed time must move forward too.
        await WaitForPlaybackToAdvanceAsync(seconds: 3);

        await Expect(pause).ToHaveAttributeAsync("title", "Pause");
        await Expect(Page.GetByText("Unlock DeoVR Premium")).ToHaveCountAsync(0);
        await Expect(Page).ToHaveURLAsync(new Regex($"{VideoPath}/?$"));
    }

    // Waits up to 20 seconds for the playback time to grow by the given number of seconds.
    private async Task WaitForPlaybackToAdvanceAsync(int seconds)
    {
        var start = await GetPlaybackSecondsAsync();
        var current = start;
        var deadline = DateTime.UtcNow.AddSeconds(20);

        while (DateTime.UtcNow < deadline)
        {
            current = await GetPlaybackSecondsAsync();
            if (current >= start + seconds)
                return;

            await Task.Delay(500);
        }

        Assert.Fail($"Playback did not advance by {seconds} s: started at {start} s, stopped at {current} s.");
    }

    // Converts a label such as "00:07/10:00" to 7.
    private async Task<int> GetPlaybackSecondsAsync()
    {
        // TextContent works even when the player hides its control bar. InnerText would be empty.
        var label = await Page.GetByTestId("time-display").TextContentAsync() ?? "";
        var current = label.Split('/')[0].Trim();

        return !Regex.IsMatch(current, @"^\d+(:\d{2})+$")
            ? throw new FormatException($"Unexpected playback time label: \"{label}\"")
            : current.Split(':').Aggregate(0, (total, part) => total * 60 + int.Parse(part));
    }
}