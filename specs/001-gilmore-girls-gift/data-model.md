# Game data and transitions

## Puzzles

The game owns one fixed, ordered collection of six questions. Each has a stable
ID, a prompt, instructions, allowed choices, a hint, and a rule for checking
a complete attempt. Display labels can change independently of the IDs.

| ID | Attempt | Correct result |
| --- | --- | --- |
| `shop` | One option ID | `hardware` |
| `market` | One option ID | `starch` |
| `dog` | One option ID | `paul` |
| `cat` | One option ID | `kirk` |
| `sign` | Ordered sequence of nine distinct supplied letters | `DRAGONFLY` |
| `route` | Ordered permutation of four stop IDs | `books, gazebo, inn, diner` |

The [game contract](contracts/game.md) defines the choices and clues. Reject
incomplete attempts, unknown IDs, duplicate tiles or stops, and extra entries.
A wrong attempt never consumes a puzzle or changes progress.

## Postcard

After the route, shuffle one copy of each tile numbered 1 to 36 with zero
correct placements. The first tap selects a position and tapping it again
deselects it. A second distinct movable position swaps the pair. Correctly
placed pieces lock. The solve occurs exactly once when every tile matches its
row-major position. Preview and numbering preserve the arrangement.

## Playthrough

| Value | Lifetime and invariant |
| --- | --- |
| Solved count | Integer 0 through 7. The first N puzzles are solved. |
| Active puzzle | Derived from the count as a zero-based index below 6. At 6, show the postcard. |
| Reveal | Derived only from a count of 7. |
| Current attempt, hint, feedback | In memory for the active puzzle. Reset on advance or reload. |
| Storage availability | In memory. Show a warning if progress cannot survive refresh. |

Use the session storage key `christmasqr:gilmore:v2` with a single ASCII
digit from 0 to 7. Missing or invalid values start at zero. Change the key
version if the puzzle order or solutions change. A fresh independent tab
has separate storage. Never read progress from the URL.

1. Load saved progress before showing any puzzle or the reveal. If storage is
   unavailable, start at zero and keep playing in memory.
2. On a hint request, expose the hint and retain the selected options.
3. On a submit, check the submitted puzzle ID against the current ID. Ignore
   stale submissions, a second submit in flight and any submit after completion.
4. Invalid or wrong answers retain the current puzzle and allow editing.
5. On success, advance exactly once, persist the new count and render the
   next puzzle or reveal. Serialize transitions so writes cannot arrive out of
   order. If a write fails, retain the new count in memory and warn the player.
6. On refresh, restore the saved count. An unfinished postcard shuffles again.

## Gift QR code

The organizer supplies an absolute HTTPS game URL and a destination PNG path.
The image encodes the supplied URL, including its path and any trailing slash.
The console tool owns the output file. The game stores neither the URL nor the
image. See the [QR contract](contracts/qr.md).
