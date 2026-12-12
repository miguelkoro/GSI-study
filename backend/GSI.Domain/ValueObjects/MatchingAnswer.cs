
using GSI.Domain.Common;

namespace GSI.Domain.ValueObjects;

public sealed record MatchingAnswer
{
    public Guid LeftItemId { get; }
    public Guid RightItemId { get; }

    public MatchingAnswer(Guid leftItemId, Guid rightItemId)
    {
        LeftItemId = Guard.AgainstEmptyGuid(
            leftItemId,
            nameof(leftItemId));

        RightItemId = Guard.AgainstEmptyGuid(
            rightItemId,
            nameof(rightItemId));
    }
}
