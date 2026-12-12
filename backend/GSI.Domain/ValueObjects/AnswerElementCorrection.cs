using GSI.Domain.Common;
using GSI.Domain.Enums;

namespace GSI.Domain.ValueObjects;

public sealed record AnswerElementCorrection
{
    public Guid ElementId { get; }
    public AnswerEvaluationStatus Status { get; }
    public decimal PointsAwarded { get; }

    public AnswerElementCorrection(
        Guid elementId,
        AnswerEvaluationStatus status,
        decimal pointsAwarded)
    {
        ElementId = Guard.AgainstEmptyGuid(
            elementId,
            nameof(elementId));

        Status = Guard.AgainstInvalidEnum(
            status,
            nameof(status));

        PointsAwarded = pointsAwarded;
    }
}