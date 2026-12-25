using QRCoder;

namespace GiftQr;

internal static class QrImageWriter
{
    public static void Write(string url, string destination)
    {
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
        using var renderer = new PngByteQRCode(data);
        var png = renderer.GetGraphic(20, drawQuietZones: true);

        var directory = Path.GetDirectoryName(destination)!;
        var temporaryFile = Path.Combine(directory, $".giftqr-{Guid.NewGuid():N}.tmp");
        var created = false;
        try
        {
            using (var file = new FileStream(temporaryFile, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                created = true;
                file.Write(png);
                file.Flush(flushToDisk: true);
            }

            File.Move(temporaryFile, destination, overwrite: false);
            created = false;
        }
        finally
        {
            if (created)
            {
                try
                {
                    File.Delete(temporaryFile);
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    // Preserve the original write or move error if cleanup also fails.
                }
            }
        }
    }
}
