using GSI.Domain.Common;
namespace GSI.Domain.Entities;
//Para selección única y múltiple.
public class QuestionOption
{
    private QuestionOption() { }

    public QuestionOption(
        Guid questionId,
        string text,
        bool isCorrect,
        int position,
        string? explanation = null)
    {
        Id = Guid.NewGuid();
        QuestionId = Guard.AgainstEmptyGuid(questionId, nameof(questionId));
        Text = Guard.AgainstNullOrWhiteSpace(text, nameof(text));
        IsCorrect = isCorrect;
        Position = Guard.AgainstNegative(position, nameof(position));
        Explanation = explanation?.Trim();
    }

    public Guid Id { get; private set; }

    public Guid QuestionId { get; private set; }

    public string Text { get; private set; } = string.Empty;

    public bool IsCorrect { get; private set; }

    public int Position { get; private set; }

    public string? Explanation { get; private set; }

    public Question Question { get; private set; } = null!;
}
