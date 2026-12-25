using System.Buffers.Binary;
using GiftQr;

namespace GiftGame.Tests;

public class GiftQrTests
{
    private const string Url = "https://example.org/gift/sample/";

    [Fact]
    public void ValidUrlAndPngPathProduceOneImage()
    {
        using var folder = new TempFolder();
        var destination = Path.Combine(folder.Path, "gift.PNG");

        var result = Run(Url, destination);

        Assert.Equal(0, result.ExitCode);
        Assert.Contains(destination, result.Output);
        Assert.Empty(result.Error);
        Assert.Equal([destination], Directory.GetFileSystemEntries(folder.Path));
        var bytes = File.ReadAllBytes(destination);
        Assert.Equal(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }, bytes[..8]);
        var width = BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(16, 4));
        var height = BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(20, 4));
        Assert.Equal(width, height);
        Assert.True(width >= 29 * 20);
        Assert.Equal(0, width % 20);
    }

    [Fact]
    public void NoArgumentsPrintsUsage()
    {
        var result = Run();

        Assert.NotEqual(0, result.ExitCode);
        Assert.Empty(result.Output);
        Assert.Contains("Usage:", result.Error);
    }

    [Theory]
    [InlineData("invalid")]
    [InlineData("http://example.org/")]
    [InlineData("https:///gift")]
    [InlineData("https://santa@example.org/")]
    [InlineData("https://@example.org/")]
    [InlineData(" https://example.org/")]
    public void InvalidUrlPrintsUsageAndCreatesNoFile(string url)
    {
        using var folder = new TempFolder();

        var result = Run(url, Path.Combine(folder.Path, "gift.png"));

        Assert.NotEqual(0, result.ExitCode);
        Assert.Empty(result.Output);
        Assert.Contains("Usage:", result.Error);
        Assert.Empty(Directory.GetFileSystemEntries(folder.Path));
    }

    [Fact]
    public void NonPngDestinationPrintsUsageAndCreatesNoFile()
    {
        using var folder = new TempFolder();

        var result = Run(Url, Path.Combine(folder.Path, "gift.jpg"));

        Assert.NotEqual(0, result.ExitCode);
        Assert.Empty(result.Output);
        Assert.Contains("Usage:", result.Error);
        Assert.Empty(Directory.GetFileSystemEntries(folder.Path));
    }

    [Fact]
    public void ExistingImageStaysByteForByteIdentical()
    {
        using var folder = new TempFolder();
        var destination = Path.Combine(folder.Path, "gift.png");
        Assert.Equal(0, Run(Url, destination).ExitCode);
        var original = File.ReadAllBytes(destination);

        var result = Run("https://example.org/other/", destination);

        Assert.NotEqual(0, result.ExitCode);
        Assert.Empty(result.Output);
        Assert.NotEmpty(result.Error);
        Assert.Equal(original, File.ReadAllBytes(destination));
        Assert.Equal([destination], Directory.GetFileSystemEntries(folder.Path));
    }

    [Fact]
    public void FailedMoveLeavesExistingDirectoryAndNoTemporaryFile()
    {
        using var folder = new TempFolder();
        var destination = Directory.CreateDirectory(Path.Combine(folder.Path, "gift.png")).FullName;

        var result = Run(Url, destination);

        Assert.NotEqual(0, result.ExitCode);
        Assert.Empty(result.Output);
        Assert.NotEmpty(result.Error);
        Assert.True(Directory.Exists(destination));
        Assert.Equal([destination], Directory.GetFileSystemEntries(folder.Path));
    }

    [Fact]
    public void FailedWriteToMissingDirectoryLeavesNoOutput()
    {
        using var folder = new TempFolder();
        var destination = Path.Combine(folder.Path, "missing", "gift.png");

        var result = Run(Url, destination);

        Assert.NotEqual(0, result.ExitCode);
        Assert.Empty(result.Output);
        Assert.NotEmpty(result.Error);
        Assert.Empty(Directory.GetFileSystemEntries(folder.Path));
    }

    [Fact]
    public void EncodingFailureLeavesNoOutput()
    {
        using var folder = new TempFolder();
        var destination = Path.Combine(folder.Path, "gift.png");

        var result = Run(Url + new string('x', 8_000), destination);

        Assert.NotEqual(0, result.ExitCode);
        Assert.Empty(result.Output);
        Assert.NotEmpty(result.Error);
        Assert.Empty(Directory.GetFileSystemEntries(folder.Path));
    }

    private static (int ExitCode, string Output, string Error) Run(params string[] args)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var exitCode = QrCommand.Run(args, output, error);
        return (exitCode, output.ToString(), error.ToString());
    }

    private sealed class TempFolder : IDisposable
    {
        public string Path { get; } = Directory.CreateTempSubdirectory("GiftQrTests-").FullName;
        public void Dispose() => Directory.Delete(Path, recursive: true);
    }
}
