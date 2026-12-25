using GiftQr;
using QRCoder.Exceptions;

return QrCommand.Run(args, Console.Out, Console.Error);

namespace GiftQr
{
    public static class QrCommand
    {
        public static int Run(string[] args, TextWriter output, TextWriter error)
        {
            if (args.Length != 2 || !IsValidUrl(args[0])
                || !TryGetPngPath(args[1], out var destination))
            {
                error.WriteLine("Usage: GiftQr <absolute-https-url> <new-output.png>");
                return 2;
            }

            try
            {
                QrImageWriter.Write(args[0], destination);
                output.WriteLine($"Saved QR code to {destination}");
                return 0;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException
                or DataTooLongException or ArgumentException or NotSupportedException)
            {
                error.WriteLine($"Could not save the QR code. {exception.Message}");
                return 1;
            }
        }

        private static bool IsValidUrl(string value)
        {
            if (!value.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                || !Uri.TryCreate(value, UriKind.Absolute, out var url)
                || !url.IsWellFormedOriginalString()
                || string.IsNullOrEmpty(url.Host))
            {
                return false;
            }

            var authority = value.AsSpan("https://".Length);
            var delimiter = authority.IndexOfAny('/', '?', '#');
            if (delimiter >= 0)
                authority = authority[..delimiter];

            return !authority.Contains('@');
        }

        private static bool TryGetPngPath(string value, out string destination)
        {
            destination = string.Empty;
            if (string.IsNullOrWhiteSpace(value)
                || !string.Equals(Path.GetExtension(value), ".png", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            try
            {
                destination = Path.GetFullPath(value);
                return string.Equals(Path.GetExtension(destination), ".png", StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception exception) when (exception is ArgumentException or NotSupportedException or PathTooLongException)
            {
                return false;
            }
        }
    }
}
