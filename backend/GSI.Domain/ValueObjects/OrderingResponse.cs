using GSI.Domain.Common;

namespace GSI.Domain.ValueObjects;

public sealed record OrderingResponse : QuestionResponse
{
    private readonly IReadOnlyList<Guid> _orderedItemIds;

    public IReadOnlyList<Guid> OrderedItemIds => _orderedItemIds;

    public OrderingResponse(IEnumerable<Guid> orderedItemIds)
    {
        ArgumentNullException.ThrowIfNull(orderedItemIds);

        var itemIds = orderedItemIds.ToArray();

        if (itemIds.Length == 0)
            throw new DomainException(
                "At least one ordering item must be provided.");

        if (itemIds.Any(id => id == Guid.Empty))
            throw new DomainException(
                "Ordering item identifiers cannot be empty.");

        if (itemIds.Distinct().Count() != itemIds.Length)
            throw new DomainException(
                "An ordering item cannot appear more than once.");

        _orderedItemIds = Array.AsReadOnly(itemIds);
    }
}