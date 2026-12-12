using GSI.Domain.Common;

namespace GSI.Domain.ValueObjects;

public sealed record QuestionBlankAcceptedAnswerSnapshot
{
    public Guid Id { get; }
    public string Answer { get; }
    public bool IsCaseSensitive { get; }

    public QuestionBlankAcceptedAnswerSnapshot(
        Guid id,
        string answer,
        bool isCaseSensitive)
    {
        Id = Guard.AgainstEmptyGuid(id, nameof(id));
        Answer = Guard.AgainstNullOrWhiteSpace(
            answer,
            nameof(answer));
        IsCaseSensitive = isCaseSensitive;
    }
}