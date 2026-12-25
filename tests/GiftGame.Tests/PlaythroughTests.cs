using GiftGame.Game;

namespace GiftGame.Tests;

public class PlaythroughTests
{
    [Fact]
    public async Task RestoresEveryValidCount()
    {
        Assert.Equal(18, Playthrough.StepCount);
        for (var count = 0; count <= Playthrough.StepCount; count++)
        {
            var game = new Playthrough(new MemoryStore { Saved = count.ToString() });
            await game.InitializeAsync();

            Assert.Equal(count, game.SolvedCount);
            Assert.Equal(PuzzleCatalog.All.ElementAtOrDefault(count), game.ActivePuzzle);
            Assert.Equal(count == 17, game.Postcard is not null);
            Assert.Equal(count == 18, game.IsComplete);
        }
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" 1")]
    [InlineData("01")]
    [InlineData("-1")]
    [InlineData("19")]
    [InlineData("three")]
    [InlineData("٣")]
    public async Task InvalidOrMissingStorageStartsAtZero(string? stored)
    {
        var game = new Playthrough(new MemoryStore { Saved = stored });
        await game.InitializeAsync();

        Assert.Equal(0, game.SolvedCount);
        Assert.Equal("tuition", game.ActivePuzzle?.Id);
        Assert.False(game.StorageUnavailable);
    }

    [Fact]
    public async Task RetryAndHintPreserveAttemptAndEarlierSolve()
    {
        var store = new MemoryStore { Saved = "15" };
        var game = new Playthrough(store);
        await game.InitializeAsync();

        game.Select("sign", "Y");
        game.ShowHint("sign");
        Assert.True(game.HintVisible);
        Assert.Equal(["Y"], game.Attempt);
        Assert.False(await game.SubmitAsync("sign"));
        Assert.Equal(AnswerResult.Incomplete, game.Feedback);
        foreach (var tile in new[] { "R", "G", "F", "L", "D", "A", "N", "O" })
            game.Select("sign", tile);

        Assert.False(await game.SubmitAsync("sign"));
        Assert.Equal(AnswerResult.Wrong, game.Feedback);
        Assert.Equal("YRGFLDANO", string.Concat(game.Attempt));
        Assert.Equal(15, game.SolvedCount);
        Assert.Empty(store.Writes);
        game.Undo("sign");
        Assert.Equal("YRGFLDAN", string.Concat(game.Attempt));
        game.Clear("sign");
        Assert.Empty(game.Attempt);
    }

    [Fact]
    public async Task StaleAndOverlappingSubmissionsCannotAdvanceOrWriteAgain()
    {
        var release = new TaskCompletionSource();
        var store = new MemoryStore { WriteGate = release.Task };
        var game = new Playthrough(store);
        await game.InitializeAsync();

        game.Select("tuition", "c");
        var first = game.SubmitAsync("tuition");
        Assert.False(first.IsCompleted);
        Assert.False(await game.SubmitAsync("tuition"));
        Assert.False(await game.SubmitAsync("sign"));
        release.SetResult();

        Assert.True(await first);
        Assert.False(await game.SubmitAsync("tuition"));
        Assert.Equal(["1"], store.Writes);
        Assert.Equal("shop", game.ActivePuzzle?.Id);
        Assert.Empty(game.Attempt);
        Assert.False(game.HintVisible);
        Assert.Null(game.Feedback);
    }

    [Fact]
    public async Task ReadFailureStillAllowsAllSolves()
    {
        var game = new Playthrough(new MemoryStore { FailRead = true });
        await game.InitializeAsync();

        Assert.True(game.StorageUnavailable);
        Assert.Equal(0, game.SolvedCount);
        await SolveAll(game);
    }

    [Fact]
    public async Task WriteFailureKeepsProgressAndWarns()
    {
        var store = new MemoryStore { FailWrite = true };
        var game = new Playthrough(store);
        await game.InitializeAsync();
        Assert.False(game.StorageUnavailable);
        await SolveAll(game);

        Assert.True(game.StorageUnavailable);
        Assert.Equal(["1"], store.Writes);
        Assert.Null(store.Saved);
    }

    [Fact]
    public async Task RevealRequiresTheCompletedPostcardAndRejectsMoreSubmissions()
    {
        var store = new MemoryStore();
        var game = new Playthrough(store);
        await game.InitializeAsync();
        await SolveAll(game);

        Assert.Equal(Enumerable.Range(1, 18).Select(i => i.ToString()), store.Writes);
        Assert.False(await game.PickTileAsync(0));
        Assert.False(await game.SubmitAsync("route"));
        Assert.Null(game.ActivePuzzle);
    }

    private static async Task SolveAll(Playthrough game)
    {
        Assert.False(game.IsComplete);
        foreach (var puzzle in PuzzleCatalog.All.Where(p => !p.IsOrdered))
        {
            var answer = puzzle.Choices.Single(c => puzzle.Check([c.Id]) == AnswerResult.Correct);
            game.Select(puzzle.Id, answer.Id);
            Assert.True(await game.SubmitAsync(puzzle.Id));
        }
        Assert.False(game.IsComplete);
        foreach (var tile in new[] { "D", "R", "A", "G", "O", "N", "F", "L", "Y" })
            game.Select("sign", tile);
        Assert.True(await game.SubmitAsync("sign"));
        Assert.False(game.IsComplete);
        foreach (var stop in new[] { "books", "gazebo", "inn", "diner" })
            game.Select("route", stop);
        Assert.True(await game.SubmitAsync("route"));
        Assert.False(game.IsComplete);
        var board = Assert.IsType<PostcardBoard>(game.Postcard);
        Assert.False(await game.SubmitAsync("route"));
        for (var i = 0; i < PostcardBoard.TileCount; i++)
        {
            if (board.Tiles[i] == i)
                continue;

            var source = board.Tiles.ToList().IndexOf(i);
            Assert.False(await game.PickTileAsync(source));
            Assert.False(game.IsComplete);
            var advanced = await game.PickTileAsync(i);
            Assert.Equal(board.IsSolved, advanced);
        }
        Assert.True(game.IsComplete);
    }

    [Fact]
    public void PostcardShufflesEveryPieceAndLocksCorrectPlacements()
    {
        var board = new PostcardBoard();
        Assert.Equal(36, board.Tiles.Count);
        Assert.Equal(Enumerable.Range(0, 36), board.Tiles.Order());
        Assert.Equal(0, board.PlacedCount);
        var initial = board.Tiles.ToArray();
        board.Pick(0);
        Assert.Equal(0, board.Selected);
        board.Pick(0);
        Assert.Null(board.Selected);
        Assert.Equal(initial, board.Tiles);

        board.Pick(Array.IndexOf(initial, 0));
        board.Pick(0);
        Assert.Equal(0, board.Tiles[0]);
        Assert.InRange(board.PlacedCount, 1, 2);
        board.Pick(0);
        Assert.Null(board.Selected);
        board.Pick(-1);
        board.Pick(36);
        Assert.Null(board.Selected);
    }

    private sealed class MemoryStore : IProgressStore
    {
        public string? Saved { get; set; }
        public bool FailRead { get; init; }
        public bool FailWrite { get; init; }
        public Task WriteGate { get; init; } = Task.CompletedTask;
        public List<string> Writes { get; } = [];

        public ValueTask<StoredProgress> ReadAsync() => ValueTask.FromResult(new StoredProgress(!FailRead, Saved));

        public async ValueTask<bool> WriteAsync(string value)
        {
            Writes.Add(value);
            await WriteGate;
            if (FailWrite)
                return false;

            Saved = value;
            return true;
        }
    }
}
