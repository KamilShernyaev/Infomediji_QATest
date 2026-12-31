# DeoVR guest E2E autotest

Task 3 of the QA Engineer Challenge: an end-to-end scenario for https://deovr.com and an autotest for it.

**Stack:** C#, .NET 9, Playwright, NUnit

## User path

**Find a free video → open it → start playback**

- Start page: https://deovr.com/
- Video: https://deovr.com/s4997e (The Moon [8k] VR180)

I chose this path because watching a video is the main job of the product. Search, the video page, and the player all have to work together. If any of them fails, a new visitor cannot watch anything.

## Test scenario

**Preconditions**

- Desktop Chromium, 1280x800 window
- Guest session: no account, no Premium
- https://deovr.com is available
- The free video is still published at `/s4997e`

| Step | Action | Expected result |
|---|---|---|
| 1 | Open https://deovr.com/. | The search field and **Sign In** are visible. |
| 2 | Type `The Moon [8k] VR180` in the search field and press Enter. | The **Search results** page opens. |
| 3 | Find **The Moon [8k] VR180** in the results. | The result is visible and links to `/s4997e`. |
| 4 | Open the result. | The tab title and the page heading both name this video. |
| 5 | Press Play. | The button changes to **Pause** and the time moves forward by at least 3 seconds. No Premium dialog appears, and the page stays on `/s4997e`. |

The test is in [FindOpenPlayTests.cs](FindOpenPlayTests.cs). Its comments use the same step numbers.

## How to run

You need the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) and an internet connection.

1. Build the project:

   ```
   dotnet build
   ```

2. Install the browser. This is needed only once.

   Windows:

   ```
   powershell -ExecutionPolicy Bypass -File bin/Debug/net9.0/playwright.ps1 install chromium
   ```

   macOS or Linux, with [PowerShell](https://learn.microsoft.com/powershell/scripting/install/installing-powershell) installed:

   ```
   pwsh bin/Debug/net9.0/playwright.ps1 install chromium
   ```

3. Run the test:

   ```
   dotnet test
   ```

To watch the test in a visible browser, set `HEADED=1` first. In PowerShell:

```
$env:HEADED = "1"
dotnet test
```

## Limitations

- The video title and address are hardcoded. In a real project they should come from test data or a catalog API.
- The player draws to a canvas, so the test checks the **Pause** button and the playback time, not the picture itself.
- The test runs against the live site. It can fail if the site is down or the video is removed.
- The Quest app, sign-in, comments, and payments are not covered.

## AI workflow

See [AI-WORKFLOW.md](AI-WORKFLOW.md).
