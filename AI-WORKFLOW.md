# AI workflow

**Tool:** AI agent in Cursor, with access to a live browser through Chrome DevTools.

## How the task was described

The agent received the Task 3 text and one user path:

> Find `The Moon [8k] VR180` from the homepage search, open the video, and start playback as a guest.

It was limited to public guest flows: no login, no payment, no security checks.

## Key prompts

These are summaries, not exact quotes.

1. Inspect the live homepage, search results, and video page before writing selectors.
2. Use stable attributes from the page, not guessed CSS classes.
3. Write one Playwright test that follows the scenario steps.
4. Run the test and fix only what the live run shows.
5. Translate the test to C# so that I can read and maintain it, and check it against the task requirements.

## What the AI did well

- Turned the user path into a short scenario with an expected result for each step.
- Found stable selectors on the live page, such as `#search-input-control` and `data-testid="first-play-btn"`.

## What had to be fixed after the first draft

| Problem | Fix |
|---|---|
| The test checked only the **Pause** button, so it could pass with a stuck video. | It now also checks that the playback time moves forward by at least 3 seconds. |
| The time label was empty when the player hid its controls. | The test reads `TextContent` instead of `InnerText`. |
| The search field and the first Play button have no accessible names. | The test finds them by the `id` and `data-testid` on the live page. |
| The player uses a canvas, and reading its pixels returned a black frame. | The test does not use the picture as proof of playback. |
| Search ranking can change. | The test looks for the exact title and checks the link, instead of opening the first result. |

## How the result was checked

The C# version was run 3 times in a row against the live site on 2026-12-31. All 3 runs passed, each in 10 to 12 seconds.
