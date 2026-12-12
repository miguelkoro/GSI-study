
using GSI.Domain.Common;

namespace GSI.Domain.Entities;

public class QuestionTrueFalse
{
    private QuestionTrueFalse() { }

    public QuestionTrueFalse(
        Guid questionId,
        bool correctAnswer,
        string? explanation = null)
    {
        QuestionId = Guard.AgainstEmptyGuid(
            questionId,
            nameof(questionId));

        CorrectAnswer = correctAnswer;

        Explanation = string.IsNullOrWhiteSpace(explanation)
            ? null
            : explanation.Trim();
    }

    public Guid QuestionId { get; private set; }

    public bool CorrectAnswer { get; private set; }

    public string? Explanation { get; private set; }

    public Question Question { get; private set; } = null!;
}
