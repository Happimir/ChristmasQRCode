# Feature Specification: Gilmore Girls Secret Santa Puzzles

**Feature Branch**: No branch assigned

**Created**: 2026-12-24

**Status**: Draft

**Input**: Create a scannable Secret Santa QR code leading to seven Gilmore Girls
puzzles. Reveal a message after all seven are solved so the giver knows when to
hand over the physical gift. Review hosting with the project owner before deployment.

## Clarifications

### Session 2026-12-24

- Q: What kind of Gilmore Girls challenges would your recipient enjoy most? → A: A mix of trivia, a word puzzle, and a logic puzzle with familiar references.
- Q: How challenging should the whole game feel during the gift exchange? → A: Aim for 3–5 minutes, with optional hints and unlimited retries.
- Q: What happens on refresh or a fresh scan? → A: Restore solved puzzles on a same-tab refresh and start over in a fresh tab.

## User Scenarios & Testing

### User Story 1 - Solve the puzzles and earn the gift (Priority: P1)

As the gift recipient, I want to solve seven Gilmore Girls puzzles on my phone
and see a message telling me when I can receive my gift.

**Why this priority**: Solving the puzzles is the gift experience, and the
message cues the giver to hand over the gift.

**Independent Test**: Open the game directly on a phone, submit an incorrect
answer, solve the seven puzzles, and observe the reveal.

1. **Given** a new playthrough, **When** the recipient opens the game, **Then**
   they can start the first puzzle without signing in or installing an app.
2. **Given** an unsolved puzzle, **When** they submit an incorrect answer,
   **Then** the game offers a retry and preserves any earlier solves.
3. **Given** that fewer than seven puzzles are solved, **When** they check
   their progress, **Then** the gift message is still hidden.
4. **Given** that six puzzles are solved, **When** they finish the postcard,
   **Then** the game displays “You may now receive your gift.”
5. **Given** an unsolved puzzle, **When** the recipient asks for a hint,
   **Then** a clue appears, their current answer stays in place, and the
   puzzle still requires a correct solution.

### User Story 2 - Prepare and scan the gift QR code (Priority: P2)

As the Secret Santa, I want to generate a QR code from the game's final link so
I can share it with the recipient on a card or screen.

**Why this priority**: The QR code turns the gift exchange into the entry
point for the game.

**Independent Test**: Generate the code for a reachable game URL, display or
print it, and scan it using a phone's standard camera.

1. **Given** the game URL, **When** the organizer generates the QR code,
   **Then** they can save an image to print or display.
2. **Given** a printed or displayed code, **When** the recipient scans it,
   **Then** it opens the game in their mobile browser.

### Edge Cases

- An empty answer, where text entry is used, prompts the player to enter an
  answer and leaves the solve count unchanged.
- An incorrect answer after an earlier solve leaves that earlier solve intact.
- Repeated submissions cannot count the same puzzle as more than one solve.
- Refreshing a completed game in the same tab restores the reveal.
- A fresh tab opened from a scan starts a new playthrough at zero solves.

## Requirements

### Functional Requirements

- **FR-001** — The organizer MUST be able to generate and save a QR image
  that encodes the game URL.
- **FR-002** — Scanning the QR image MUST open a playable game on a phone
  without an account or installation.
- **FR-003** — The game MUST provide seven original challenges using
  familiar Gilmore Girls references. Include four single-choice trivia questions with
  playful feedback, an anagram, a delivery route and a six-by-six picture puzzle.
  Each challenge has instructions and a unique solution.
- **FR-004** — The game MUST indicate how many puzzles have been solved,
  allow unlimited retries, and count each puzzle at most once.
- **FR-005** — The game MUST display “You may now receive your gift.”
  once all seven puzzles are solved and keep the message hidden beforehand.
- **FR-006** — Puzzle instructions, answer controls, and feedback MUST work
  in portrait orientation on a phone without horizontal scrolling. Each
  answer and action MUST respond across its full visible surface. The nine
  letters MUST fill three equal columns and three rows, with each tile at
  least 80 by 56 CSS pixels on phones 320–480 CSS pixels wide at default zoom.
- **FR-007** — The project owner MUST review the hosting approach and approve
  any provisioning or deployment before it begins.
- **FR-008** — Each puzzle MUST offer an optional hint on request. Using a
  hint MUST preserve progress and the current attempt. Play is untimed.
- **FR-009** — With browser session storage available, a same-tab refresh MUST restore solved puzzles and resume at
  the first unsolved puzzle or the completed reveal. A fresh tab MUST start
  independently. Unsubmitted answers and visible hints may reset on refresh.
  If saving progress fails, play MUST continue and warn that refreshing may
  lose progress.

- **FR-010** — Tapping two movable pieces MUST swap them. A second tap on
  the selected piece cancels the selection. Correct pieces lock in place.
  Previewing the postcard and showing piece numbers MUST preserve the board.
  The 36 pieces MUST be at least 48 CSS pixels square at 320–480 CSS pixels
  wide in portrait at default zoom.

### Key Entities

- **Puzzle** — A challenge with instructions and a rule for a correct solution.
- **Playthrough** — The sequence of solved puzzles for one browser tab.
- **Gift QR code** — The shareable image that points to the game URL.

## Success Criteria

### Measurable Outcomes

- **SC-001** — A printed or displayed QR code opens the intended game on one
  iPhone and one Android phone using their standard cameras.
- **SC-002** — On both phones, the recipient can read the puzzle, submit an
  answer, and read the feedback in portrait orientation without horizontal
  scrolling.
- **SC-003** — At counts zero through six, the message is absent. It appears
  immediately after all 36 postcard pieces reach their correct positions.
- **SC-004** — An organizer can complete a rehearsal with at least one
  incorrect answer and confirm that the game preserves earlier solves and
  ends with the on-screen handoff message.
- **SC-005** — Target 3–5 minutes from the first puzzle to the reveal for
  a first-time player familiar with the show. Time a rehearsal, record any
  sticking points and adjust clues if needed. Players can continue past five
  minutes.
- **SC-006** — With session storage enabled, at each solved count from zero to seven, refresh in
  place and verify the same progress. Open the link independently in a new
  tab and verify that the first puzzle appears with zero solves. With storage
  unavailable, verify that the warning appears and all seven puzzles are playable.

## Assumptions

- The first release serves one family gift exchange. The organizer hands over
  the physical gift after the reveal.
- The recipient has internet access and a phone with a camera and browser.
- A playthrough presents the seven puzzles in sequence. Cross-device progress
  and organizer reporting are outside the initial scope.
- The organizer generates the code for the final reachable game URL before
  printing or sharing it.
