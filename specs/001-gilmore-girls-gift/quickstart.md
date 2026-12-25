# Validation guide for the planned build

Run these checks from the repository root after implementation. Use the
.NET 10 SDK with access to the required NuGet packages, a current browser,
and a phone for scanning. Local checks need no Azure resources.

## Build and run locally

```powershell
dotnet restore ChristmasQrCode.slnx
dotnet build ChristmasQrCode.slnx -c Release --no-restore
dotnet test --project tests/GiftGame.Tests -c Release --no-build
dotnet publish src/GiftGame -c Release --no-restore -o artifacts/site
Test-Path artifacts/site/wwwroot/index.html
Test-Path artifacts/site/wwwroot/_framework
dotnet run --project src/GiftGame --no-launch-profile --urls http://127.0.0.1:5180
```

Expect a successful build and test run and two True results. Open
`http://127.0.0.1:5180/` on the development machine. Use a narrow portrait
viewport, then a wider one. Check keyboard navigation, visible focus, legible
feedback and zero horizontal overflow. A first visit should show puzzle one.
Check the loading message on a throttled cold visit and the reload action
with a blocked startup resource. Unblock the resource and retry. Check that
the browser moves focus to the new heading after each solve and that assistive
technology announces answer feedback. The loopback address is for desktop
rehearsal only.

## Rehearse the handoff

Use touch input at 320, 375 and 390 pixels wide. Tap near a corner of each
answer and action, including the space beside a letter. Each tap should
activate only that control. Check that the nine letter buttons fill a
three-by-three grid with 10 pixels between buttons. Undo and Clear should
share a full row, with Check answer and Hint directly beneath them.

1. At zero solves, reload. Submit an empty choice and a wrong choice.
   Check that both allow another attempt. Choose hardware store and check it.
2. Check each trivia hint and a wrong answer. Solve the market, dog and
   cat questions with Cornstarch, Paul Anka and Cat Kirk. Refresh after each.
3. Reload at four solves. Tap a few letters, request a hint, and check that
   the letters remain selected. Try a wrong order, undo or clear, then enter
   DRAGONFLY. Check that rapid repeat submissions advance only once.
4. Reload at five solves. Try an incorrect route. Verify progress stays at five.
   Submit bookshop, gazebo, Dragonfly Inn, Luke’s Diner.
5. At six solves, refresh and verify a scrambled 6 × 6 postcard. Select and
   deselect a piece, peek, show numbers and swap pieces into reading order.
   Correct positions lock. Check that the message stays hidden until the last
   swap. Verify “You may now receive your gift.” on completion and after refresh.
6. Open the URL independently in another tab at each count. Verify zero solves
   there and intact progress in the original. A browser's Duplicate Tab feature
   can copy the session and is a different scenario.
7. Check invalid saved data and unavailable storage per the
   [data model](data-model.md). Confirm that storage failure allows play.
8. Have a first-time fan try the game without seeing the answer key. Measure
   time from the first puzzle to the reveal, aiming for 3–5 minutes. Record
   any confusing clue or control. There is no countdown or lockout.

## Check the organizer tool

```powershell
dotnet run --project tools/GiftQr -- https://example.org/gift/sample/ gift-test.png
dotnet run --project tools/GiftQr -- https://example.org/gift/sample/ gift-test.png
dotnet run --project tools/GiftQr -- invalid bad.png
```

With unused test filenames the first succeeds. Scan its PNG and inspect
the decoded link. The second and third calls must fail without altering the
first image or leaving a partial file. See the [QR contract](contracts/qr.md).

## Review hosting together

If a local Bicep CLI is available, run `bicep build infra/main.bicep --stdout`
for a local syntax check. Review the intended subscription, resource group,
region, Free tier availability, public URL, upload method and eventual cleanup
with the owner. **Pause for explicit approval before any Azure provisioning or
deployment.** The steps below describe the joint walkthrough after approval.

Before provisioning, complete the Release checks and rehearsal on the
candidate being deployed. If the rehearsal changes the clues, rebuild,
retest, republish and repeat the affected checks.

1. Verify the approved subscription and resource group. Include creation of
   a new group in the approval if needed. Preview the Bicep changes, review
   the result and pause if it expands the agreed scope. Apply the agreed
   resource definition and record the default hostname.
2. Supply the deployment token privately to the SWA CLI and upload the tested
   `artifacts/site/wwwroot` directory to the production environment. Check
   HTTPS, initial load, framework assets, and a same-tab refresh at the site root.
3. Use the final verified URL with the [QR tool](contracts/qr.md) and a new
   filename. Test the printed or displayed code on iPhone and Android. Verify
   the intended URL, portrait layout and complete handoff on both phones
   before the exchange. Recheck the actual printed card at its final size.
