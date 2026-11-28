using GSI.Domain.Common;

namespace GSI.Domain.Entities;

public class QuestionTrueFalse
{
    private QuestionTrueFalse() { }

    public QuestionTrueFalse(Guid questionId, bool correctAnswer)
    {
        QuestionId = Guard.AgainstEmptyGuid(questionId, nameof(questionId));
        CorrectAnswer = correctAnswer;
    }

    public Guid QuestionId { get; private set; }

    public bool CorrectAnswer { get; private set; }

    public Question Question { get; private set; } = null!;
}
