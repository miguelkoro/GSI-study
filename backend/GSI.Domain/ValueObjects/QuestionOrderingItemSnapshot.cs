using GSI.Domain.Common;

namespace GSI.Domain.ValueObjects;

public sealed record QuestionOrderingItemSnapshot
{
    public Guid Id { get; }
    public string Text { get; }
    public int CorrectPosition { get; }

    public QuestionOrderingItemSnapshot(
        Guid id,
        string text,
        int correctPosition)
    {
        Id = Guard.AgainstEmptyGuid(id, nameof(id));
        Text = Guard.AgainstNullOrWhiteSpace(text, nameof(text));
        CorrectPosition = Guard.AgainstNegative(
            correctPosition,
            nameof(correctPosition));
    }
}