
using GSI.Domain.Common;
using GSI.Domain.ValueObjects;

namespace GSI.Domain.Entities;

public class ExamQuestion
{
    private ExamQuestion() { }

    internal ExamQuestion(
        Guid examId,
        Guid examSectionId,
        QuestionSnapshot snapshot,
        int position,
        decimal correctPoints,
        decimal incorrectPoints,
        decimal unansweredPoints,
        bool partialScoringEnabled)
    {
        ArgumentNullException.ThrowIfNull(snapshot);

        Id = Guid.NewGuid();

        ExamId = Guard.AgainstEmptyGuid(
            examId,
            nameof(examId));

        ExamSectionId = Guard.AgainstEmptyGuid(
            examSectionId,
            nameof(examSectionId));

        QuestionId = Guard.AgainstEmptyGuid(
            snapshot.QuestionId,
            nameof(snapshot.QuestionId));

        Snapshot = snapshot;

        Position = Guard.AgainstNegative(
            position,
            nameof(position));

        CorrectPoints = Guard.AgainstNonPositive(
            correctPoints,
            nameof(correctPoints));

        IncorrectPoints = ValidateNonNegative(
            incorrectPoints,
            nameof(incorrectPoints));

        UnansweredPoints = ValidateNonNegative(
            unansweredPoints,
            nameof(unansweredPoints));

        PartialScoringEnabled = partialScoringEnabled;
    }

    public Guid Id { get; private set; }

    public Guid ExamId { get; private set; }

    public Guid ExamSectionId { get; private set; }

    public Guid QuestionId { get; private set; }

    public int Position { get; private set; }

    public QuestionSnapshot Snapshot { get; private set; } = null!;

    public decimal CorrectPoints { get; private set; }

    public decimal IncorrectPoints { get; private set; }

    public decimal UnansweredPoints { get; private set; }

    public bool PartialScoringEnabled { get; private set; }

    internal void UpdateScoring(
        decimal correctPoints,
        decimal incorrectPoints,
        decimal unansweredPoints,
        bool partialScoringEnabled)
    {
        CorrectPoints = Guard.AgainstNonPositive(
            correctPoints,
            nameof(correctPoints));

        IncorrectPoints = ValidateNonNegative(
            incorrectPoints,
            nameof(incorrectPoints));

        UnansweredPoints = ValidateNonNegative(
            unansweredPoints,
            nameof(unansweredPoints));

        PartialScoringEnabled = partialScoringEnabled;
    }

    internal void SetPosition(int position)
    {
        Position = Guard.AgainstNegative(
            position,
            nameof(position));
    }

    internal void SetSection(Guid examSectionId)
    {
        ExamSectionId = Guard.AgainstEmptyGuid(
            examSectionId,
            nameof(examSectionId));
    }

    private static decimal ValidateNonNegative(
        decimal value,
        string parameterName)
    {
        if (value < 0)
        {
            throw new DomainException(
                $"'{parameterName}' cannot be negative.");
        }

        return value;
    }
}
