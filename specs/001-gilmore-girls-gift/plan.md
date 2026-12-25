# Implementation Plan — Gilmore Girls Secret Santa Puzzles

**Feature** `001-gilmore-girls-gift` · **Date** 2026-12-24 · [Specification](spec.md)

Spec Kit resolves the feature by directory. This workspace has no Git branch.

## Summary

A printed QR code opens a Christmas delivery game in Stars Hollow. The recipient
answers four trivia questions, repairs an inn sign, plans a route and restores
a Christmas postcard from 36 shuffled pieces.
The seventh solve displays “You may now receive your gift.” The organizer can
then hand over the present.

Build a standalone Blazor WebAssembly app, a local .NET QR generator and a
Bicep definition for one Azure Static Web App. Keep validation and game state
in the browser. The owner walkthrough and explicit approval precede all
provisioning and deployment.

## Technical Context

| Area | Decision |
| --- | --- |
| Language and version | C# on .NET 10, Razor components, CSS and a small browser storage adapter |
| Primary dependencies | Standalone Blazor WebAssembly and its development server on matching .NET 10 servicing versions. QRCoder 1.10.0 in the console project only |
| Storage | Per-tab session storage for the solved count. A local PNG for the organizer |
| Testing | xUnit with the .NET test SDK, desktop browser rehearsal and physical phone scans |
| Target platform | Current iPhone Safari and Android Chrome, portrait first. A Windows development machine for the organizer |
| Project type | Static browser application, local CLI and resource-group-scoped Bicep |
| Performance goals | Local feedback on each submission. Target a 3–5 minute first playthrough. Check cold startup on both phones |
| Constraints | One root URL, original text and artwork, independent fresh tabs, no account, no server-side secret in game assets |
| Scale | One family exchange, seven puzzles, one gift message |

The local SDK includes the standalone Blazor template. Implementation requires
NuGet restore access for the WebAssembly packages and QRCoder, which were
absent from the local cache during planning. Azure, Bicep and SWA CLIs were
absent from the shell path. The Azure tools are needed for the later walkthrough
if using the proposed CLI route.

## Constitution Check

| Principle | Before research | After design |
| --- | --- | --- |
| Phone-first play | Pass — scan and play in a mobile browser | Pass — single page, tap targets, keyboard support and portrait checks |
| Earned gift reveal | Pass — require seven unique solves | Pass — one ordered count controls advancement, retry and restore |
| Original puzzles | Pass — use familiar facts in new challenges | Pass — original prompts, hints and delivery rules in the game contract |
| Small application | Pass — one recipient and one organizer | Pass — one static host, local QR generation and tab storage |
| Verified handoff | Pass — plan a phone rehearsal | Pass — guide covers wrong answers, final print, both phone platforms and reveal |
| Technology and hosting | Pass — evaluate .NET and Azure IaC | Pass — Blazor and Bicep selected, owner approval gate in the guide |

These are design checks. The implementation and phone rehearsal supply the
runtime evidence.

## Project Structure

### Documentation (this feature)

- [Specification](spec.md) and [requirements checklist](checklists/requirements.md)
- [Research and alternatives](research.md)
- [Game state and validation rules](data-model.md)
- [Recipient UI contract](contracts/game.md) and [organizer CLI contract](contracts/qr.md)
- [Quickstart and handoff rehearsal](quickstart.md)

### Source Code (repository root)

Planned layout for implementation

```text
ChristmasQrCode.slnx
src/GiftGame/
  Components/          Razor puzzle controls and reveal
  Game/                Ordered puzzle definitions, answer checks and progress
  wwwroot/             Entry page, styles, original assets and storage adapter
tools/GiftQr/          URL-to-PNG console tool
tests/GiftGame.Tests/  Puzzle rules, transitions and QR input checks
infra/main.bicep       One Azure Static Web App
```

Keep the game rules in ordinary C# within the web project. The browser app
and QR generator build separately so the PNG package stays on the organizer's
machine. Only the published website goes to the host.

## Verification and release

- **FR-001–002** — Check PNG generation, invalid input, overwrite protection,
  decoding and the production scan on both phones.
- **FR-003–006, FR-008–010** — Test the trivia and ordering rules, all 24 route
  permutations, repeated submissions, hints, invalid storage, progress at
  counts 0–7 and the final reveal. Rehearse portrait play and timing.
- **FR-007** — Prepare and locally validate Bicep. Review the target and
  costs with the owner and obtain explicit approval before cloud actions.
  Rehearse with the final URL and printed card after deployment.

## Complexity Tracking

All design gates pass. No exceptions are required.
