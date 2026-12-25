using System.Globalization;

namespace GiftGame.Game;

public readonly record struct StoredProgress(bool Available, string? Value);

public interface IProgressStore
{
    ValueTask<StoredProgress> ReadAsync();
    ValueTask<bool> WriteAsync(string value);
}

public sealed class Playthrough
{
    private readonly IProgressStore _store;
    private readonly List<string> _attempt = [];

    public Playthrough(IProgressStore store)
    {
        _store = store;
        Attempt = _attempt.AsReadOnly();
    }

    public int SolvedCount { get; private set; }
    public bool IsReady { get; private set; }
    public static int StepCount => PuzzleCatalog.All.Count + 1;
    public bool IsComplete => IsReady && SolvedCount == StepCount;
    public PostcardBoard? Postcard { get; private set; }
    public bool IsSubmitting { get; private set; }
    public bool StorageUnavailable { get; private set; }
    public bool HintVisible { get; private set; }
    public AnswerResult? Feedback { get; private set; }
    public Puzzle? ActivePuzzle => IsReady && SolvedCount < PuzzleCatalog.All.Count ? PuzzleCatalog.All[SolvedCount] : null;
    public IReadOnlyList<string> Attempt { get; }

    public async Task InitializeAsync()
    {
        if (IsReady)
            return;

        var saved = await _store.ReadAsync();
        StorageUnavailable = !saved.Available;
        if (saved.Available && int.TryParse(saved.Value, NumberStyles.None, CultureInfo.InvariantCulture, out var count)
            && count <= StepCount && saved.Value == count.ToString(CultureInfo.InvariantCulture))
            SetProgress(count);

        IsReady = true;
    }

    public void Select(string puzzleId, string choiceId)
    {
        if (!CanEdit(puzzleId) || ActivePuzzle is not { } puzzle
            || !puzzle.Choices.Any(choice => choice.Id == choiceId))
            return;

        if (!puzzle.IsOrdered)
            _attempt.Clear();

        if (_attempt.Contains(choiceId))
            return;

        _attempt.Add(choiceId);
        Feedback = null;
    }

    public void Undo(string puzzleId)
    {
        if (!CanEdit(puzzleId) || _attempt.Count == 0)
            return;

        _attempt.RemoveAt(_attempt.Count - 1);
        Feedback = null;
    }

    public void Clear(string puzzleId)
    {
        if (!CanEdit(puzzleId))
            return;

        _attempt.Clear();
        Feedback = null;
    }

    public void ShowHint(string puzzleId)
    {
        if (CanEdit(puzzleId))
            HintVisible = true;
    }

    public async Task<bool> SubmitAsync(string puzzleId)
    {
        if (!CanEdit(puzzleId) || ActivePuzzle is not { } puzzle)
            return false;

        Feedback = puzzle.Check(_attempt);
        if (Feedback != AnswerResult.Correct)
            return false;

        await AdvanceAsync();
        return true;
    }

    public async Task<bool> PickTileAsync(int position)
    {
        if (IsSubmitting || Postcard is null)
            return false;

        Postcard.Pick(position);
        if (!Postcard.IsSolved)
            return false;

        await AdvanceAsync();
        return true;
    }

    private void SetProgress(int count)
    {
        SolvedCount = count;
        Postcard = count == PuzzleCatalog.All.Count ? new PostcardBoard() : null;
    }

    private async Task AdvanceAsync()
    {
        IsSubmitting = true;
        try
        {
            var nextCount = SolvedCount + 1;
            if (!StorageUnavailable && !await _store.WriteAsync(nextCount.ToString(CultureInfo.InvariantCulture)))
                StorageUnavailable = true;

            SetProgress(nextCount);
            _attempt.Clear();
            Feedback = null;
            HintVisible = false;
        }
        finally
        {
            IsSubmitting = false;
        }
    }

    private bool CanEdit(string puzzleId) => !IsSubmitting && ActivePuzzle?.Id == puzzleId;
}
