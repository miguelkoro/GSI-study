
using GSI.Domain.Entities;
using GSI.Domain.ValueObjects;

namespace GSI.Domain.Services;

public static class QuestionSnapshotFactory
{
    public static QuestionSnapshot Create(Question question)
    {
        ArgumentNullException.ThrowIfNull(question);

        var options = question.Options
            .OrderBy(option => option.Position)
            .Select(option => new QuestionOptionSnapshot(
                option.Id,
                option.Text,
                option.Position,
                option.IsCorrect,
                option.Explanation))
            .ToArray();

        var matchPairs = question.MatchPairs
            .OrderBy(pair => pair.Position)
            .Select(pair => new QuestionMatchPairSnapshot(
                pair.Id,
                pair.LeftItem,
                pair.RightItem,
                pair.Position))
            .ToArray();

        var blanks = question.Blanks
            .OrderBy(blank => blank.Position)
            .Select(blank => new QuestionBlankSnapshot(
                blank.Id,
                blank.Position,
                blank.Placeholder,
                blank.AcceptedAnswers
                    .Select(answer => new QuestionBlankAcceptedAnswerSnapshot(
                        answer.Id,
                        answer.Answer,
                        answer.IsCaseSensitive))
                    .ToArray()))
            .ToArray();

        TrueFalseSnapshot? trueFalse = question.TrueFalse is null
            ? null
            : new TrueFalseSnapshot(
                question.TrueFalse.QuestionId,
                question.TrueFalse.CorrectAnswer,
                question.TrueFalse.Explanation);

        var orderingItems = question.OrderingItems
            .OrderBy(item => item.CorrectPosition)
            .Select(item => new QuestionOrderingItemSnapshot(
                item.Id,
                item.Text,
                item.CorrectPosition))
            .ToArray();

        return new QuestionSnapshot(
            question.Id,
            question.Statement,
            question.Type,
            question.Difficulty,
            question.Explanation,
            options,
            matchPairs,
            blanks,
            trueFalse,
            orderingItems);
    }
}
