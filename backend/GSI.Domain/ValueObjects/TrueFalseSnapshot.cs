using GSI.Domain.Common;

namespace GSI.Domain.ValueObjects;

public sealed record TrueFalseSnapshot
{
    public Guid Id { get; }
    public bool CorrectAnswer { get; }
    public string? Explanation { get; }

    public TrueFalseSnapshot(
        Guid id,
        bool correctAnswer,
        string? explanation)
    {
        Id = Guard.AgainstEmptyGuid(id, nameof(id));
        CorrectAnswer = correctAnswer;

        Explanation = string.IsNullOrWhiteSpace(explanation)
            ? null
            : explanation.Trim();
    }
}