using GSI.Domain.Entities;
using GSI.Domain.Enums;

namespace GSI.Domain.Validators;

public static class QuestionStructureValidator
{
    public static void Validate(Question question)
    {
        ArgumentNullException.ThrowIfNull(question);

        switch (question.Type)
        {
            case QuestionType.SingleChoice:
                ValidateSingleChoice(question);
                break;

            case QuestionType.MultipleChoice:
                ValidateMultipleChoice(question);
                break;

            case QuestionType.Matching:
                ValidateMatching(question);
                break;

            case QuestionType.FillInTheBlanks:
                ValidateFillInTheBlanks(question);
                break;

            case QuestionType.TrueFalse:
                ValidateTrueFalse(question);
                break;

            case QuestionType.Ordering:
                ValidateOrdering(question);
                break;

            default:
                throw new InvalidOperationException(
                    $"Unsupported question type: {question.Type}");
        }
    }

    private static void ValidateSingleChoice(Question question)
    {
        if (question.Options.Count < 2)
        {
            throw new InvalidOperationException(
                "A single-choice question must have at least two options.");
        }

        if (question.Options.Count(option => option.IsCorrect) != 1)
        {
            throw new InvalidOperationException(
                "A single-choice question must have exactly one correct option.");
        }

        ValidateUniquePositions(
            question.Options,
            option => option.Position,
            "Option");
    }

    private static void ValidateMultipleChoice(Question question)
    {
        if (question.Options.Count < 2)
        {
            throw new InvalidOperationException(
                "A multiple-choice question must have at least two options.");
        }

        if (question.Options.All(option => !option.IsCorrect))
        {
            throw new InvalidOperationException(
                "A multiple-choice question must have at least one correct option.");
        }
        ValidateUniquePositions(
            question.Options,
            option => option.Position,
            "Option");
    }

    private static void ValidateMatching(Question question)
    {
        if (question.MatchPairs.Count < 2)
        {
            throw new InvalidOperationException(
                "A matching question must have at least two pairs.");
        }
        ValidateUniquePositions(
        question.MatchPairs,
        pair => pair.Position,
        "Matching pair");
    }

    private static void ValidateFillInTheBlanks(Question question)
    {
        if (question.Blanks.Count == 0)
        {
            throw new InvalidOperationException(
                "A fill-in-the-blanks question must have at least one blank.");
        }

        if (question.Blanks.Any(blank => blank.AcceptedAnswers.Count == 0))
        {
            throw new InvalidOperationException(
                "Every blank must have at least one accepted answer.");
        }
        ValidateUniquePositions(
        question.Blanks,
        blank => blank.Position,
        "Blank");
    }

    private static void ValidateUniquePositions<T>(
        IEnumerable<T> items,
        Func<T, int> positionSelector,
        string itemName)
    {
        var positions = items.Select(positionSelector).ToList();

        if (positions.Distinct().Count() != positions.Count)
        {
            throw new InvalidOperationException(
                $"{itemName} positions must be unique.");
        }
    }

    private static void ValidateTrueFalse(Question question)
    {
        if (question.TrueFalse is null)
        {
            throw new InvalidOperationException(
                "A true/false question must have a correct answer.");
        }
    }

    private static void ValidateOrdering(Question question)
    {
        var items = question.OrderingItems;

        if (items.Count < 2)
        {
            throw new InvalidOperationException(
                "An ordering question must have at least two items.");
        }

        var positions = items
            .Select(item => item.CorrectPosition)
            .OrderBy(position => position)
            .ToList();

        var expectedPositions = Enumerable.Range(0, items.Count);

        if (!positions.SequenceEqual(expectedPositions))
        {
            throw new InvalidOperationException(
                "Ordering positions must be unique and consecutive, starting at zero.");
        }
    }
}