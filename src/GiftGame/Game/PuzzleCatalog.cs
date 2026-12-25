namespace GiftGame.Game;

public enum AnswerResult
{
    Incomplete,
    Wrong,
    Correct
}

public sealed record Choice(string Id, string Label);

public sealed class Puzzle(
    string id,
    string title,
    string prompt,
    string instructions,
    string hint,
    Choice[] choices,
    string[] solution,
    string[]? clues = null,
    string? sequenceSuffix = null,
    string? retry = null,
    string? reveal = null)
{
    public string Id { get; } = id;
    public string Title { get; } = title;
    public string Prompt { get; } = prompt;
    public string Instructions { get; } = instructions;
    public string Hint { get; } = hint;
    public IReadOnlyList<Choice> Choices { get; } = Array.AsReadOnly(choices);
    public IReadOnlyList<string> Clues { get; } = Array.AsReadOnly(clues ?? []);
    public string? SequenceSuffix { get; } = sequenceSuffix;
    public string Retry { get; } = retry ?? "That answer doesn’t fit. Try again.";
    public string? Reveal { get; } = reveal;
    public bool IsOrdered => solution.Length > 1;
    public int AnswerLength => solution.Length;

    public AnswerResult Check(IReadOnlyList<string> attempt)
    {
        if (attempt.Count > AnswerLength
            || attempt.Distinct(StringComparer.Ordinal).Count() != attempt.Count
            || attempt.Any(id => !Choices.Any(choice => choice.Id == id)))
        {
            return AnswerResult.Wrong;
        }

        if (attempt.Count < AnswerLength)
            return AnswerResult.Incomplete;

        return attempt.SequenceEqual(solution, StringComparer.Ordinal)
            ? AnswerResult.Correct
            : AnswerResult.Wrong;
    }
}

public static class PuzzleCatalog
{
    public static IReadOnlyList<Puzzle> All { get; } = Array.AsReadOnly<Puzzle>(
    [
        new("tuition", "The fine print",
            "Nothing says \"I love you, daughter\" like a loan with the crippling interest rate of ________.",
            "Choose one answer.", "Emily expects them at the table once a week.",
            [new("a", "Sunday brunches"), new("b", "Annual family portraits"), new("c", "Friday night dinners"), new("d", "Monthly DAR meetings")],
            ["c"],
            reveal: "Friday night dinners. Emily and Richard's price for paying Rory's Chilton tuition."),
        new("shop", "The old storefront",
            "Luke's Diner: come for the coffee, stay for the unprocessed grief. What was it before it was a diner?",
            "Choose one answer.", "Think hammers and nails.",
            [new("flower", "His mom's flower shop"), new("hardware", "His dead dad's hardware store"), new("books", "His uncle's bookshop"), new("bakery", "His aunt's bakery")],
            ["hardware"],
            reveal: "His dead dad's hardware store. The sign is still up. He's fine. Stop asking."),
        new("cat", "A new roommate",
            "Kirk got a cat. In a dazzling display of mental wellness, he named it ________.",
            "Choose one answer.", "They could share a monogram.",
            [new("a", "Taylor"), new("b", "Lulu"), new("c", "Mick"), new("d", "Kirk")],
            ["d"],
            reveal: "Kirk. They did not get along."),
        new("feedback", "Career advice",
            "Logan's dad said Rory didn't have \"it.\" She calmly processed this feedback by ________.",
            "Choose one answer.", "The getaway required a dock.",
            [new("a", "Stealing a yacht"), new("b", "Buying a newspaper"), new("c", "Egging the Huntzberger estate"), new("d", "Joining the Coast Guard")],
            ["a"],
            reveal: "Stealing a yacht. Then she dropped out of Yale. White-collar crime, but make it nautical."),
        new("dog", "A room for two",
            "Which beloved crooner did Lorelai honor by naming a deeply neurotic dog after him?",
            "Choose one answer.", "His first name is Paul.",
            [new("a", "Billy Joel"), new("b", "Tony Bennett"), new("c", "Paul Anka"), new("d", "Frank Sinatra")],
            ["c"],
            reveal: "Paul Anka. The dog has more phobias than a therapist's waiting room."),
        new("lane", "Contraband",
            "Under Lane Kim's floorboards lies something so filthy it would kill her mother instantly.",
            "Choose one answer.", "You could play it through headphones.",
            [new("a", "A stash of bacon"), new("b", "Rock music"), new("c", "A tattoo kit"), new("d", "Love letters from Dave")],
            ["b"],
            reveal: "Rock music. Somewhere, a tofurkey weeps."),
        new("car", "A labor of love",
            "Dean lovingly built Rory a car. Jess lovingly turned it into ________.",
            "Choose one answer.", "It never made it home in one piece.",
            [new("a", "A getaway car"), new("b", "A mobile library"), new("c", "A convertible"), new("d", "Scrap metal")],
            ["d"],
            reveal: "Scrap metal. He swerved to miss an animal, and Rory fractured her wrist. The animal remains the best boyfriend candidate."),
        new("wallet", "A keepsake",
            "What did Luke keep in his wallet for eight years, like a romantic or a serial killer?",
            "Choose one answer.", "It was written in the stars.",
            [new("a", "The horoscope Lorelai gave him the day they met"), new("b", "The receipt for Lorelai's first coffee"), new("c", "A photo of Lorelai at the inn"), new("d", "The napkin with Lorelai's number")],
            ["a"],
            reveal: "The horoscope Lorelai gave him the day they met."),
        new("paris", "Required reading",
            "Paris Geller's college romance had it all: passion, literature, and a man who could die at any moment. And then he did. Who was he?",
            "Choose one answer.", "Think Yale faculty, with the initials A.F.",
            [new("a", "Professor Max Medina"), new("b", "Professor Asher Fleming"), new("c", "Professor Richard Gilmore"), new("d", "Professor David Hafler")],
            ["b"],
            reveal: "Professor Asher Fleming. Paris hosted the wake. There was a keg."),
        new("breakup", "Public humiliation",
            "What's the most humiliating way to get dumped in Stars Hollow?",
            "Choose one answer.", "Everyone had sore feet and Kirk had a trophy.",
            [new("a", "At a televised town meeting"), new("b", "During the Festival of Living Art"), new("c", "At a 24-hour dance marathon, in front of the entire town"), new("d", "Mid-bid at the basket auction")],
            ["c"],
            reveal: "At a 24-hour dance marathon, in front of the entire town. Dean finally noticed the Jess thing. Kirk won, then took a victory lap over the corpse of the relationship."),
        new("proposal", "A grand gesture",
            "Max Medina proposed to Lorelai with 1,000 of these. She responded by fleeing the state.",
            "Choose one answer.", "Picture a flower the color of sunshine.",
            [new("a", "Red roses"), new("b", "White lilies"), new("c", "Pink tulips"), new("d", "Yellow daisies")],
            ["d"],
            reveal: "Yellow daisies. Nothing says \"forever\" like a bachelorette road trip with no wedding at the end."),
        new("april", "A surprise delivery",
            "Luke discovered he was a father thanks to the miracle of ________.",
            "Choose one answer.", "A young researcher needed a hair sample.",
            [new("a", "A child's science fair project"), new("b", "A town census"), new("c", "A Father's Day card"), new("d", "A hospital mix-up")],
            ["a"],
            reveal: "A child's science fair project. April DNA-tested his hair. Second place got a volcano. Luke got 12 years of back child support guilt."),
        new("brigade", "Take the leap",
            "What's the Life and Death Brigade's motto, best shouted by a trust fund falling off scaffolding?",
            "Choose one answer.", "The Latin phrase begins with In.",
            [new("a", "Carpe diem"), new("b", "Alea iacta est"), new("c", "In omnia paratus"), new("d", "Veni, vidi, vici")],
            ["c"],
            reveal: "\"In omnia paratus.\" It's Latin for \"ready for anything,\" except consequences."),
        new("michel", "Guest relations",
            "Michel hates guests, children, joy, and you. Name the one woman he truly loves.",
            "Choose one answer.", "Her heart will go on.",
            [new("a", "Barbra Streisand"), new("b", "Celine Dion"), new("c", "Cher"), new("d", "Madonna")],
            ["b"],
            reveal: "Celine Dion. His chow chows are a close second. You're not on the list."),
        new("finale", "The last four words",
            "After years of waiting, fans finally heard the legendary last four words. They were ________.",
            "Choose one answer.", "A new generation is on the way.",
            [new("a", "\"Mom?\" \"Yeah?\" \"I'm engaged.\""), new("b", "\"Mom?\" \"Yeah?\" \"I'm unemployed.\""), new("c", "\"Mom?\" \"Yeah?\" \"I'm pregnant.\""), new("d", "\"Mom?\" \"Yeah?\" \"I'm leaving.\"")],
            ["c"],
            reveal: "Answer: C. It's the circle of life, but with more caffeine and less health insurance. (B was also true, just not news.)"),
        new("sign", "Letters in the snow",
            "The first word fell off the inn’s sign. Michel is taking it personally.",
            "Tap the letters in order to put it back before the holiday guests arrive.",
            "Start with a fire-breathing creature. Finish with a three-letter word for what a bird can do.",
            [new("Y", "Y"), new("R", "R"), new("G", "G"), new("F", "F"), new("L", "L"), new("D", "D"), new("A", "A"), new("N", "N"), new("O", "O")],
            ["D", "R", "A", "G", "O", "N", "F", "L", "Y"],
            sequenceSuffix: "Inn"),
        new("route", "The last delivery",
            "Four stops. One delivery run. Kirk has volunteered to be all four drivers.",
            "Tap the stops in the order the parcels should be delivered.",
            "Treat the bookshop and gazebo as one pair. Which of the other stops could go first?",
            [new("diner", "Luke’s Diner"), new("inn", "Dragonfly Inn"), new("books", "The bookshop"), new("gazebo", "The gazebo")],
            ["books", "gazebo", "inn", "diner"],
            [
                "Visit the gazebo immediately after the bookshop.",
                "Visit the Dragonfly Inn before Luke’s Diner.",
                "The Dragonfly Inn is closed at the first stop."
            ])
    ]);
}
