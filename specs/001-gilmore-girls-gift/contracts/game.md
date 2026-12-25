# Recipient experience

The QR link opens `/`. All seven puzzles and the reveal share this one page.
Show a short loading message while Blazor initializes and a reload action on
startup failure. The first playable screen welcomes the player to a Christmas
delivery in Stars Hollow and presents the first puzzle immediately.

## The deliveries

These are original draft prompts. The order, solutions and interaction rules
define the acceptance examples. Keep the answers in the organizer's notes
and game logic, away from the rendered prompts.

### 1. The old storefront

Ask about the old shop in Luke’s building while the recipient breaks his
rule against using phones in the diner.

Offer four single-choice answers in this order — flower shop, hardware store,
bookshop, bakery. Let the player change the selection before checking it.
Accept only hardware store. The optional hint reads “Think hammers and nails.”

### 2–4. Stars Hollow trivia

Present one question at a time with four choices. Accept cornstarch for
Rory’s accidental shoplifting, Paul Anka for Lorelai’s dog and Cat Kirk for
Kirk’s cat. Give each question its own hint and an original comic retry line.
Save each correct answer before moving to the next question.

### 5. Letters in the snow

“The first word fell off the inn’s sign. Tap the letters in order to put it
back before the holiday guests arrive.”

Display nine empty positions followed by “Inn”. Supply tiles in the order
Y R G F L D A N O. Each tap appends one unused letter. Accept DRAGONFLY.
The optional hint reads “Start with a fire-breathing creature. Finish with
a three-letter word for what a bird can do.”

### 6. The last delivery

“Four stops, one delivery run. Tap the stops in the order the parcels
should be delivered.”

Show the choices in a scrambled order — Luke’s Diner, Dragonfly Inn,
the bookshop, the gazebo. Show all three clues together.

- Visit the gazebo immediately after the bookshop.
- Visit the Dragonfly Inn before Luke’s Diner.
- The Dragonfly Inn is closed at the first stop.

The optional hint reads “Treat the bookshop and gazebo as one pair.
Which of the other stops could go first?”

Accept only bookshop → gazebo → Dragonfly Inn → Luke’s Diner. The inn
cannot be first, the diner requires the inn first, and the gazebo requires
the bookshop first. The pair must therefore lead, followed by the inn and diner.

### 7. A postcard from Kirk

The postcard arrives in 36 envelopes. Show the original Stars Hollow winter
illustration in a scrambled six-by-six grid. Tap two pieces to swap, or tap
the same piece again to cancel. Correctly positioned pieces lock and show
a check. Announce the count in place. Allow peeking at the assembled card
and toggling numbers for left-to-right reading order. The last match
automatically reveals the complete image and gift message.

## Shared behavior

- Display the number solved out of seven. Give each question a visible prompt,
  instructions, a Hint button, and a Check answer button.
- For ordered answers, show the player's current sequence and provide Undo
  and Clear. Return removed items to the available choices. Every action
  works by tap or keyboard. Use labeled controls, visible focus and text
  feedback that a screen reader announces.
- An incomplete submission asks for the remaining choices. A wrong answer
  invites another attempt. Keep the attempt editable, preserve progress
  and allow unlimited retries. Hints are optional and keep the attempt intact.
- Advance immediately on a correct submission. Move focus to the new heading.
  After the postcard solve, replace the controls with the exact message
  **You may now receive your gift.** Keep it visible for the handoff.
- Restore progress using the [playthrough rules](../data-model.md). If saving
  fails, explain that refreshing may lose progress.
- Frame the game as a Christmas delivery card with an original paper texture,
  evergreen lettering and cranberry accents. Keep the next action obvious
  on a narrow phone. Allow vertical scrolling and wrap tiles as needed.
