# Organizer QR generator

From the repository root, use the local console project with two positional arguments.

```powershell
dotnet run --project tools/GiftQr -- https://example.org/ gift-test.png
```

The example checks image generation with a sample URL. For the actual gift,
use the verified production HTTPS URL after the owner walkthrough and deployment.

| Condition | Observable result |
| --- | --- |
| Valid absolute HTTPS URL and unused PNG path | Save one black-on-white PNG, report its path and exit 0. |
| Wrong argument count, missing host, embedded credentials, invalid scheme or non-PNG path | Print a concise usage message to stderr and exit nonzero. |
| Destination exists or cannot be written, or encoding fails | Report the failure to stderr and exit nonzero. Preserve existing files. |

Encode the URL as provided. Use QRCoder's PNG byte renderer with correction
level Q, 20 pixels per module and the standard quiet zone. Keep the border
clear of artwork. Render completely before saving. Use a temporary file beside
the target and move it into place without replacing an existing file.

A phone scan must decode to the supplied link. The organizer checks that the
final destination opens the first puzzle in a fresh tab before printing the
gift card. The tool needs no Azure credentials or network call to generate an image.
