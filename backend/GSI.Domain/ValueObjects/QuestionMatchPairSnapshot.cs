using GSI.Domain.Common;

namespace GSI.Domain.ValueObjects;

public sealed record QuestionMatchPairSnapshot
{
    public Guid Id { get; }
    public string LeftItem { get; }
    public string RightItem { get; }
    public int Position { get; }

    public QuestionMatchPairSnapshot(
        Guid id,
        string leftItem,
        string rightItem,
        int position)
    {
        Id = Guard.AgainstEmptyGuid(id, nameof(id));
        LeftItem = Guard.AgainstNullOrWhiteSpace(
            leftItem,
            nameof(leftItem));
        RightItem = Guard.AgainstNullOrWhiteSpace(
            rightItem,
            nameof(rightItem));
        Position = Guard.AgainstNegative(position, nameof(position));
    }
}