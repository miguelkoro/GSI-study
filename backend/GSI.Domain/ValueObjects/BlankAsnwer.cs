
using GSI.Domain.Common;

namespace GSI.Domain.ValueObjects;

public sealed record BlankAnswer
{
    public Guid BlankId { get; }
    public string Value { get; }

    public BlankAnswer(Guid blankId, string value)
    {
        BlankId = Guard.AgainstEmptyGuid(
            blankId,
            nameof(blankId));

        Value = Guard.AgainstNullOrWhiteSpace(
            value,
            nameof(value));
    }
}
