using GSI.Domain.Common;

namespace GSI.Domain.ValueObjects;

public sealed record QuestionOptionSnapshot
{
    public Guid Id { get; }
    public string Text { get; }
    public int Position { get; }
    public bool IsCorrect { get; }
    public string? Explanation { get; }

    public QuestionOptionSnapshot(
        Guid id,
        string text,
        int position,
        bool isCorrect,
        string? explanation)
    {
        Id = Guard.AgainstEmptyGuid(id, nameof(id));
        Text = Guard.AgainstNullOrWhiteSpace(text, nameof(text));
        Position = Guard.AgainstNegative(position, nameof(position));
        IsCorrect = isCorrect;
        Explanation = string.IsNullOrWhiteSpace(explanation)
            ? null
            : explanation.Trim();
    }
}