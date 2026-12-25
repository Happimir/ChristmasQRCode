# Tasks for Gilmore Girls Secret Santa Puzzles

Use the [specification](spec.md), [implementation plan](plan.md),
[data model](data-model.md), [game contract](contracts/game.md),
[QR contract](contracts/qr.md), and [verification guide](quickstart.md).
Paths in tasks are relative to the repository root. `[P]` marks work that can
run alongside the other indicated tasks once their prerequisites are complete.

The Release build uses Blazor 10.0.16. NuGet resolved Microsoft.Extensions.Validation
10.0.16 in both the game and its tests, which addresses the
[validation advisory](https://github.com/advisories/GHSA-rqwp-67g9-2w53).
The local checks below used this patched build.

## Phase 1 — Setup

- [X] T001 [P] Scaffold the empty standalone .NET 10 Blazor WebAssembly project in `src/GiftGame/GiftGame.csproj` with matching WebAssembly and development-server packages.
- [X] T002 [P] Scaffold the .NET 10 console project in `tools/GiftQr/GiftQr.csproj` with QRCoder 1.10.0.
- [X] T003 [P] Scaffold the .NET 10 xUnit project in `tests/GiftGame.Tests/GiftGame.Tests.csproj` with the .NET test SDK.
- [X] T004 Add the three projects to `ChristmasQrCode.slnx`, reference the game and CLI from `tests/GiftGame.Tests/GiftGame.Tests.csproj`, remove generated sample content, and attempt the baseline restore and build.

## Phase 2 — Foundational prerequisites

- [X] T005 Configure the root page and static bootstrapping in `src/GiftGame/App.razor`, `src/GiftGame/Program.cs`, and `src/GiftGame/wwwroot/index.html`. When the Blazor dependencies are available, confirm the empty app opens at `/` with a loading message and a reload action on startup failure.

## Phase 3 — US1 · Solve the puzzles and earn the gift (P1)

**Goal** — Play the seven puzzles in order, recover progress on refresh,
and reveal the handoff message upon the seventh solve.

**Independent test** — Open the game directly on a phone. Request a hint while
building an attempt, submit a wrong answer after a solve, then solve all seven.
Check that the wrong answer preserves progress and the final solve shows the
message. Recheck refresh at every solve count and a fresh independent tab.

### Tests

Write the story tests first and confirm the missing behavior fails when the
test dependencies are available.

- [X] T006 [P] [US1] Write the game contract and answer-rule tests in `tests/GiftGame.Tests/PuzzleTests.cs` for each correct solution, incomplete and malformed attempts, and the unique valid answer across all 24 route permutations.
- [X] T007 [P] [US1] Write progress tests in `tests/GiftGame.Tests/PlaythroughTests.cs` for hint and retry preservation, stale or overlapping submissions, restore at counts zero through seven, invalid stored values, storage read and write failures, and reveal gating.

### Implementation

- [X] T008 [P] [US1] Implement the fixed ordered puzzle set and answer checks in `src/GiftGame/Game/PuzzleCatalog.cs`. Use the IDs, prompts, choices, hints, attempts, and solutions from the Puzzles section of `specs/001-gilmore-girls-gift/data-model.md` and use the original prompts, choices, hints, and rules in the game contract.
- [X] T009 [P] [US1] Implement the tab-storage adapter in `src/GiftGame/Game/SessionProgressStore.cs` and `src/GiftGame/wwwroot/session-progress.js`. Use the key, count format and storage failure behavior from the Playthrough section of `specs/001-gilmore-girls-gift/data-model.md`.
- [X] T010 [P] [US1] Create the original delivery-card styling, wrapping tiles, portrait layout, and visible focus styles in `src/GiftGame/wwwroot/css/app.css`.
- [X] T011 [US1] Implement the ordered state transitions in `src/GiftGame/Game/Playthrough.cs`. Use the state fields and transition rules from the Playthrough section of `specs/001-gilmore-girls-gift/data-model.md`, including its startup, retry and serialized persistence rules.
- [X] T012 [US1] Build the single-choice and ordered-answer controls in `src/GiftGame/Components/PuzzleAnswer.razor`, with keyboard and touch selection, available items, current sequence, Undo, and Clear as appropriate.
- [X] T013 [US1] Connect the game screen in `src/GiftGame/Components/GamePage.razor` and `src/GiftGame/App.razor`. Show the welcome, progress, instructions, hints, accessible feedback, and storage warning. Move focus after each solve and display the exact final message only at completion.
- [X] T014 [US1] Run the US1 tests and exercise the local game using the portrait, keyboard, retry, hint, refresh, and storage scenarios in `specs/001-gilmore-girls-gift/quickstart.md`.

## Phase 4 — US2 · Prepare and scan the gift QR code (P2)

**Goal** — Give the organizer a local command that saves a printable QR image
for the chosen game link.

**Independent test** — Generate a PNG for a supplied HTTPS URL and use a phone
camera to confirm the exact decoded destination. Exercise invalid inputs and
an existing destination file. A sample URL is sufficient for checking the CLI.
The final game scan is part of the approved release.

### Tests

Write the CLI contract tests first and confirm the missing behavior fails when
the test dependencies are available.

- [X] T015 [P] [US2] Write contract tests in `tests/GiftGame.Tests/GiftQrTests.cs` for valid and invalid arguments, exit status and output streams, PNG creation, existing-file preservation, and failed writes without partial output.

### Implementation

- [X] T016 [US2] Implement CLI argument validation and diagnostics in `tools/GiftQr/Program.cs`. Use the URL and destination rules in the Gift QR code section of `specs/001-gilmore-girls-gift/data-model.md` and the input and failure cases in the QR contract.
- [X] T017 [US2] Implement PNG generation and atomic, non-replacing output in `tools/GiftQr/QrImageWriter.cs`, and connect it in `tools/GiftQr/Program.cs`. Implement the image requirements in the Gift QR code section of `specs/001-gilmore-girls-gift/data-model.md` and apply the renderer, correction level, size, and quiet-zone settings in the QR contract.
- [X] T018 [US2] Run the US2 tests and the sample commands in `specs/001-gilmore-girls-gift/quickstart.md`. Scan or decode the sample PNG and compare it with the exact argument, including the path and trailing slash. Verify the overwrite attempt leaves the original intact.

## Phase 5 — Local release preparation

- [X] T019 [P] Author `infra/main.bicep` for one resource-group-scoped Azure Static Web App using the API version, inputs, Free SKU and hostname output specified in `specs/001-gilmore-girls-gift/research.md`.
- [X] T020 Compile `infra/main.bicep` locally with the compiler from the quickstart and review the compiled resource and outputs. Record a concrete blocker if the compiler is unavailable.
- [X] T021 Run the complete Release build, xUnit suite, and static publish for `ChristmasQrCode.slnx` and verify `artifacts/site/wwwroot/index.html` and `artifacts/site/wwwroot/_framework` per `specs/001-gilmore-girls-gift/quickstart.md`.
- [X] T022 Rehearse the handoff from the local game using `specs/001-gilmore-girls-gift/quickstart.md`. Record first-time play time and friction with a first-time fan, and adjust clues if needed while preserving the unique solutions. Record the timing check as pending if a first-time fan is unavailable.

### Local verification record

| Task | Evidence and remaining checks |
| --- | --- |
| T004, T021 | Verified 10.0.16 in the dependency graphs and restored assets for the game, browser runtime and test project. Restore recorded zero diagnostics. The Release build with warnings treated as errors completed with zero warnings and zero errors. All 34 tests passed with zero skips. Published to a fresh `artifacts/site/wwwroot` and checked the entry page, fingerprinted framework script and game assembly. |
| T005, T014 | Headless Chrome loaded the published standalone WebAssembly files using local request interception at 320, 390 and 412 px. Both normal and denied session storage allowed complete play. Verified startup retry with the framework blocked, keyboard submission, focus, wrong and incomplete answers, hints, undo, clear, final reveal, reload and fresh tabs at counts 0–3, malformed progress and portrait overflow. Physical phones and screen reader announcements still need a manual check. |
| T018 | QRCoder 1.10.0 generated a PNG. An independent reader extracted the masked payload and decoded the exact URL including the trailing slash, https://example.org/gift/sample/. The CLI refused an overwrite and preserved the file hash. Invalid input left no output. |
| T020 | 2026-12-24 — Owner confirmed CLI 0.50.24. The sandbox could not access that executable, so the VS Code Bicep 0.50.24 compiler built a hash-verified copy of `infra/main.bicep` locally. Reviewed `artifacts/bicep-review/main.json` (template hash 16235337842674958973). Two required string parameters, one Free Microsoft.Web/staticSites resource (2024-11-01), one hostname output from defaultHostname. No Azure operations. |
| T022 | 2026-12-24 — Archived 30 obsolete fingerprinted files outside wwwroot under `artifacts/previous-framework-files`. The remaining 133 paths match the Release endpoint manifest. Chrome touch emulation at 375 × 812 passed all seven solves, retries, hints, Undo/Clear, postcard preview and numbered swaps, same-tab reload and independent fresh tabs at counts 0–7. Verified the final message after refresh. Owner confirmed 3–5 minutes and reported no concerns. Independent first-time fan timing remains pending and does not block the approved provisioning. |
| T023 | Owner confirmed Azure CLI 2.94.1 login and enabled default Pay-As-You-Go subscription `Christmas_Sub`. Microsoft.Web lists East US 2 for staticSites and now reports Registered. The approved resource group deployment succeeded. Owner approved provisioning the reviewed Free site and retrieving its hostname after the owner rehearsal. Production publishing was approved separately under T025. |

## Mobile layout follow-up

- [X] T027 [US1] Fill the letter grid and action rows with finger-sized controls in `src/GiftGame/wwwroot/css/app.css`. Rehearse all three puzzles using touch near the edges of the controls.

The published game passed Chrome touch emulation at widths of 320, 352, 360,
375, 390, 430, 480, 768 and 1280 CSS pixels. The phone letter tiles measured
84 × 56 to 138 × 72 CSS pixels with a 10-pixel gap. Edge taps selected the
expected items and activated the intended controls. All 34 Release tests passed.

## Trivia and postcard expansion

- [X] T028 [US1] Add three more single-choice questions with original jokes, hints and retries in `src/GiftGame/Game/PuzzleCatalog.cs`. Verify each solution and v2 session recovery.
- [X] T029 [US1] Build the original 36-piece Christmas postcard, two-tap swaps, placement locks, optional preview and numbers. Test the final reveal in `tests/GiftGame.Tests/PlaythroughTests.cs` and rehearse touch play on the published build.

All 43 tests passed in Release. Chrome touch emulation completed seven solves
at 320, 390, 412 and 1024 pixels wide, including a run with storage blocked.
The board loaded the WebP image and the smallest tile measured 48.3 CSS
pixels per side. See T022 for the owner rehearsal and pending independent timing.

## Phase 6 — Owner approval and release

Stop after the local work for the owner walkthrough. T024 through T026 require
the owner's explicit go-ahead after T023 and successful T021 and T022 on the
release candidate. If rehearsal changes the clues, rebuild, retest, republish,
and repeat the affected rehearsal steps before release.

- [X] T023 Walk through `infra/main.bicep` and the hosting section of `specs/001-gilmore-girls-gift/quickstart.md` with the owner. Review the subscription, existing resource group or proposed group creation, region, Free tier availability and costs, public access, deployment method and token handling, and cleanup. Obtain explicit approval before proceeding to any provisioning or deployment.
- [X] T024 After T021–T023, confirm the agreed scope, preview `infra/main.bicep` changes, review the preview, provision the approved resource, and record the site hostname. Pause for owner approval if the preview or required setup expands the agreed scope.
- [X] T025 After T024, upload `artifacts/site/wwwroot` to the approved production site using the SWA CLI and a privately supplied, process-scoped deployment token. Verify the final HTTPS root, framework load, and same-tab refresh using `specs/001-gilmore-girls-gift/quickstart.md`.
- [ ] T026 After T025, generate the final image with `tools/GiftQr/Program.cs`. Follow `specs/001-gilmore-girls-gift/quickstart.md` to cold-scan the printed or displayed code on iPhone and Android, confirm the intended URL, rehearse portrait play with a wrong answer and all seven solves on both phones, and check the final-size card before the exchange.

### Approved preparation scope

The owner approved Microsoft.Web registration, creation of `rg-christmas-gift-2026`
in East US 2 and a site what-if preview only. The separate subscription template
`infra/resource-group.bicep` compiled locally with Bicep 0.50.24 and declares
only the group. The owner ran the subscription what-if and confirmed one proposed
creation, `rg-christmas-gift-2026` in `eastus2`, with no other changes. The owner
reported `Succeeded` for the `christmas-gift-rg` deployment and verified with
`az group show` that `rg-christmas-gift-2026` is in `eastus2` with state `Succeeded`.
The owner verified that Microsoft.Web reports `Registered`. The group what-if
for `infra/main.bicep` matched the template and proposed only one creation,
`Microsoft.Web/staticSites/swa-christmas-gift-2026` (API 2024-11-01) in
`eastus2` with SKU name and tier `Free`. No modifications or deletions.
The owner confirmed the 3–5 minute rehearsal and approved creating the site as previewed and retrieving its hostname.

T024 — Owner reported the hostname `green-hill-06d062f0f.5.azurestaticapps.net`
from the site deployment. The deployment state was not separately reported.
The owner confirmed Azure's default placeholder loaded in the browser.
The initial placeholder was replaced by the production game. Live game
verification passed under T025.

T025 preparation — Owner confirmed SWA CLI 2.1.0. All 133 paths under
`artifacts/site/wwwroot` still match the Release endpoint manifest.
Owner approved private token retrieval and production upload of the rehearsed
Release build to `swa-christmas-gift-2026`. SWA CLI reported a successful production deployment. Edge loaded the running
Blazor game at https://green-hill-06d062f0f.5.azurestaticapps.net/ in a fresh tab.
Solving the first challenge advanced to The getaway. Same-tab refresh retained
1 of 7 solved and the original tab remained at zero.

T026 — The Release GiftQr executable generated the 900 × 900 PNG at
`artifacts/Christmas-Gift-2026.png`. Independent decoding recovered the exact
verified HTTPS root including its trailing slash. The four-module quiet zone
was present. Physical iPhone and Android cold scans, portrait playthroughs
and final printed card verification remain pending.

## Dependencies and execution order

- T001–T003 can proceed together. T004 joins those projects, and T005 establishes
  the app shell. With the foundation authored, the story code and offline
  checks can proceed while any restore or runtime checks are pending.
- In US1, T006 and T007 can run together. After the tests are drafted, T008
  through T010 can proceed together. T011 follows T008 and T009, T012 follows
  the puzzle definitions, and T013 joins the state, controls and styling before
  T014 verifies the story.
- US2 can begin after the foundation and has no dependency on US1 for local
  verification. T015 can run alongside US1's tests, and T016–T018 follow in
  order. The final QR code depends on the deployed and verified US1 site.
- T019 can run alongside local story work. T020 requires T019. T021 follows
  both stories, and T022 uses the tested local game.
- Complete the available local work and report any blocked checks before the
  T023 walkthrough. T024–T026 run in order after both local release checks and
  owner approval are complete.

## Parallel examples

- **US1** — Draft the puzzle-contract tests in T006 and the playthrough tests
  in T007 together. Afterward, work on the puzzle catalog, storage adapter,
  and styles (T008–T010) in separate files.
- **US2** — Draft the QR contract tests in T015 while US1 tests or implementation
  are underway. The CLI files remain independent from the game; wire the CLI
  and writer in order before running T018.

## Implementation strategy

Build and verify US1 locally as the MVP. Add US2 and verify the tool independently
with a sample URL. Finish local Bicep and Release checks, then pause for the owner
walkthrough and approval. Once approved, deploy the tested build and complete the
final phone rehearsal before sharing the code.
