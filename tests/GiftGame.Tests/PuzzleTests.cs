using GiftGame.Game;

namespace GiftGame.Tests;

public class PuzzleTests
{
    [Fact]
    public void CatalogUsesContractOrderAndChoices()
    {
        Assert.Equal(["tuition", "shop", "cat", "feedback", "dog", "lane", "car", "wallet",
            "paris", "breakup", "proposal", "april", "brigade", "michel", "finale", "sign", "route"], PuzzleCatalog.All.Select(puzzle => puzzle.Id));
        Assert.Equal(["flower", "hardware", "books", "bakery"], PuzzleCatalog.All[1].Choices.Select(choice => choice.Id));
        Assert.Equal("YRGFLDANO", string.Concat(PuzzleCatalog.All[^2].Choices.Select(choice => choice.Id)));
        Assert.Equal(["diner", "inn", "books", "gazebo"], PuzzleCatalog.All[^1].Choices.Select(choice => choice.Id));
        Assert.All(PuzzleCatalog.All, puzzle =>
        {
            Assert.False(string.IsNullOrWhiteSpace(puzzle.Prompt));
            Assert.False(string.IsNullOrWhiteSpace(puzzle.Instructions));
            Assert.False(string.IsNullOrWhiteSpace(puzzle.Hint));
        });
    }

    [Fact]
    public void TriviaAcceptsOnlyHardwareStore()
    {
        var puzzle = PuzzleCatalog.All[1];
        Assert.Equal(AnswerResult.Correct, puzzle.Check(["hardware"]));
        Assert.Equal(AnswerResult.Incomplete, puzzle.Check([]));
        Assert.Equal(AnswerResult.Wrong, puzzle.Check(["bakery"]));
        Assert.Equal(AnswerResult.Wrong, puzzle.Check([""]));
        Assert.Equal(AnswerResult.Wrong, puzzle.Check(["hardware", "bakery"]));
    }

    [Fact]
    public void AllTriviaHasFourChoicesOneAnswerAndAReveal()
    {
        var trivia = PuzzleCatalog.All.Where(p => !p.IsOrdered).ToList();
        Assert.Equal(15, trivia.Count);
        const string answers = "CBDACBDABCDACBC";
        for (var i = 0; i < trivia.Count; i++)
        {
            var puzzle = trivia[i];
            Assert.Equal(4, puzzle.Choices.Count);
            Assert.Equal(4, puzzle.Choices.Select(c => c.Label).Distinct().Count());
            var answer = Assert.Single(puzzle.Choices, choice => puzzle.Check([choice.Id]) == AnswerResult.Correct);
            Assert.Equal(puzzle.Choices[answers[i] - 'A'], answer);
            Assert.False(string.IsNullOrWhiteSpace(puzzle.Reveal));
        }
        string[] endings = ["engaged", "unemployed", "pregnant", "leaving"];
        Assert.Equal(endings.Select(word => $"\"Mom?\" \"Yeah?\" \"I'm {word}.\""),
            trivia[^1].Choices.Select(c => c.Label));
        Assert.Contains("Answer: C.", trivia[^1].Reveal);
    }

    [Fact]
    public void SignRequiresNineDistinctTilesInOrder()
    {
        var puzzle = PuzzleCatalog.All[^2];
        Assert.Equal(AnswerResult.Correct, puzzle.Check(["D", "R", "A", "G", "O", "N", "F", "L", "Y"]));
        Assert.Equal(AnswerResult.Incomplete, puzzle.Check(["D", "R"]));
        Assert.Equal(AnswerResult.Wrong, puzzle.Check(["D", "D"]));
        Assert.Equal(AnswerResult.Wrong, puzzle.Check(["X"]));
        Assert.Equal(AnswerResult.Wrong, puzzle.Check(["Y", "R", "G", "F", "L", "D", "A", "N", "O"]));
        Assert.Equal(AnswerResult.Wrong, puzzle.Check(["D", "R", "A", "G", "O", "N", "F", "L", "Y", "Y"]));
    }

    [Fact]
    public void RouteHasExactlyOneValidPermutation()
    {
        var puzzle = PuzzleCatalog.All[^1];
        var routes = Permutations(puzzle.Choices.Select(choice => choice.Id).ToArray()).ToArray();
        Assert.Equal(24, routes.Length);
        var onlySolution = Assert.Single(routes, route => puzzle.Check(route) == AnswerResult.Correct);
        Assert.Equal(["books", "gazebo", "inn", "diner"], onlySolution);
        Assert.Equal(AnswerResult.Incomplete, puzzle.Check(["books", "gazebo"]));
        Assert.Equal(AnswerResult.Wrong, puzzle.Check(["books", "books", "inn", "diner"]));
        Assert.Equal(AnswerResult.Wrong, puzzle.Check(["unknown", "gazebo", "inn", "diner"]));
        Assert.Equal(AnswerResult.Wrong, puzzle.Check(["books", "gazebo", "inn", "diner", "books"]));
    }

    private static IEnumerable<string[]> Permutations(string[] stops)
    {
        if (stops.Length == 0)
            return [Array.Empty<string>()];

        return stops.SelectMany(stop => Permutations(stops.Where(other => other != stop).ToArray())
            .Select(tail => new[] { stop }.Concat(tail).ToArray()));
    }
}
