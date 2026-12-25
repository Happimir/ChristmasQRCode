<!--
Sync Impact Report
Version change: 1.0.0 to 1.0.1 (editorial update for the expanded game)
Principles introduced: Phone-first play, earned reveal, original puzzles,
small application, and verified gift handoff
Sections established: Technology and Hosting, Development Workflow
Sections removed: None
The handoff rehearsal covers the full set of required puzzles as the game grows.
-->

# ChristmasQrCode Constitution

## Core Principles

### I. Phone-First Play

The recipient MUST be able to scan the organizer's QR code with a phone and play
in a mobile browser without installing an app or creating an account.
Puzzle instructions, controls, and answer feedback MUST be readable on a phone.

### II. Earned Gift Reveal

The application MUST reveal the gift message only after the recipient solves
every required puzzle. An incorrect attempt MUST leave the puzzle available
to retry and MUST preserve any puzzles already solved in that playthrough.

### III. Original Puzzles

The puzzles MUST use original wording and challenge designs inspired by
Gilmore Girls. Any media included MUST be original or cleared for use.

### IV. Small Application

The design MUST fit a single family gift exchange. Any proposed account,
database, or additional hosted service MUST have a concrete requirement
that justifies its inclusion.

### V. Verified Gift Handoff

Before the organizer uses the QR code for the exchange, verify the complete
experience on a phone. The check MUST cover scanning the code, retrying an
incorrect answer, solving every required puzzle, and seeing the reveal.

## Technology and Hosting

Prefer .NET. Consider Blazor for its learning value alongside Angular and
React. Evaluate Azure hosting and an infrastructure-as-code approach during
planning. Any Azure deployment or resource provisioning requires an explicit
go-ahead after a walkthrough with the project owner.

## Development Workflow

Use Spec Kit to define the recipient journey, clarify open decisions, plan the
solution, break down the work, check the artifacts for consistency, and verify
the implementation. Use GPT-6.2 Sol at medium for Constitution, Specify, and
Implement. Use Astra at high for Clarify and Plan. Use GPT-6.2 Sol for Tasks
and Analyze.

## Governance

Record amendments in this document with the owner's approval. Use a major
version for incompatible principle changes or removals, a minor version for
additions or material expansions, and a patch version for editorial changes.
Check the plan and implementation against these principles and document any
approved exceptions before applying them.

**Version**: 1.0.1 | **Ratified**: 2026-12-24 | **Last Amended**: 2026-12-24
