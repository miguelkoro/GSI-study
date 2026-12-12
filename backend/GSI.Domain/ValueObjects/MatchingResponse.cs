
using GSI.Domain.Common;

namespace GSI.Domain.ValueObjects;

public sealed record MatchingResponse : QuestionResponse
{
    private readonly IReadOnlyCollection<MatchingAnswer> _pairs;

    public IReadOnlyCollection<MatchingAnswer> Pairs => _pairs;

    public MatchingResponse(IEnumerable<MatchingAnswer> pairs)
    {
        ArgumentNullException.ThrowIfNull(pairs);

        var pairArray = pairs.ToArray();

        if (pairArray.Length == 0)
            throw new DomainException(
                "At least one matching pair must be provided.");

        if (pairArray.Any(pair => pair is null))
            throw new DomainException(
                "Matching pairs cannot contain null values.");

        if (pairArray
            .Select(pair => pair.LeftItemId)
            .Distinct()
            .Count() != pairArray.Length)
        {
            throw new DomainException(
                "A left item cannot be matched more than once.");
        }

        if (pairArray
            .Select(pair => pair.RightItemId)
            .Distinct()
            .Count() != pairArray.Length)
        {
            throw new DomainException(
                "A right item cannot be matched more than once.");
        }

        _pairs = Array.AsReadOnly(pairArray);
    }
}
