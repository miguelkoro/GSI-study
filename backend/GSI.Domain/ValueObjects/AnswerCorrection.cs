using GSI.Domain.Common;
using GSI.Domain.Enums;

namespace GSI.Domain.ValueObjects;

public sealed record AnswerCorrection
{
    private readonly IReadOnlyCollection<AnswerElementCorrection>
        _elementCorrections;

    public AnswerEvaluationStatus Status { get; }
    public decimal PointsAwarded { get; }

    public IReadOnlyCollection<AnswerElementCorrection>
        ElementCorrections => _elementCorrections;

    public AnswerCorrection(
        AnswerEvaluationStatus status,
        decimal pointsAwarded,
        IEnumerable<AnswerElementCorrection>? elementCorrections)
    {
        Status = Guard.AgainstInvalidEnum(
            status,
            nameof(status));

        PointsAwarded = pointsAwarded;

        ArgumentNullException.ThrowIfNull(elementCorrections);

        var correctionArray = elementCorrections.ToArray();

        if (correctionArray.Any(correction => correction is null))
            throw new DomainException(
                "Element corrections cannot contain null values.");

        if (correctionArray
            .Select(correction => correction.ElementId)
            .Distinct()
            .Count() != correctionArray.Length)
        {
            throw new DomainException(
                "An element cannot be corrected more than once.");
        }

        _elementCorrections = Array.AsReadOnly(correctionArray);
    }
}