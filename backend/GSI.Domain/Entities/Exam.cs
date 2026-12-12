
using GSI.Domain.Common;
using GSI.Domain.Enums;

namespace GSI.Domain.Entities;

public class Exam
{
    private Exam() { }

    public Exam(
        string title,
        string? description = null,
        ExamQuestionMode examQuestionMode = ExamQuestionMode.SingleChoiceOnly,
        CorrectionMode correctionMode = CorrectionMode.OnSubmission,
        int? timeLimitMinutes = null,
        int? maxAttempts = null,
        decimal defaultCorrectPoints = 1.0m,
        decimal defaultIncorrectPoints = 0.333333m,
        decimal defaultUnansweredPoints = 0m,
        bool defaultPartialScoringEnabled = false)
    {
        Id = Guid.NewGuid();

        Title = Guard.AgainstNullOrWhiteSpace(title, nameof(title));
        Description = NormalizeOptionalText(description);

        ExamQuestionMode = Guard.AgainstInvalidEnum(
            examQuestionMode,
            nameof(examQuestionMode));

        CorrectionMode = Guard.AgainstInvalidEnum(
            correctionMode,
            nameof(correctionMode));

        ValidateCorrectionConfiguration(
            examQuestionMode,
            correctionMode);

        TimeLimitMinutes = ValidatePositiveNullable(
            timeLimitMinutes,
            nameof(timeLimitMinutes));

        MaxAttempts = ValidatePositiveNullable(
            maxAttempts,
            nameof(maxAttempts));

        DefaultCorrectPoints = Guard.AgainstNonPositive(
            defaultCorrectPoints,
            nameof(defaultCorrectPoints));

        DefaultIncorrectPoints = ValidateNonNegative(
            defaultIncorrectPoints,
            nameof(defaultIncorrectPoints));

        DefaultUnansweredPoints = ValidateNonNegative(
            defaultUnansweredPoints,
            nameof(defaultUnansweredPoints));

        DefaultPartialScoringEnabled = defaultPartialScoringEnabled;

        Status = ExamStatus.Draft;

        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = CreatedAt;
    }

    public Guid Id { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public ExamStatus Status { get; private set; }

    public ExamQuestionMode ExamQuestionMode { get; private set; }

    public CorrectionMode CorrectionMode { get; private set; }

    public int? TimeLimitMinutes { get; private set; }

    public int? MaxAttempts { get; private set; }

    public decimal DefaultCorrectPoints { get; private set; }

    public decimal DefaultIncorrectPoints { get; private set; }

    public decimal DefaultUnansweredPoints { get; private set; }

    public bool DefaultPartialScoringEnabled { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public DateTimeOffset? PublishedAt { get; private set; }

    public DateTimeOffset? ArchivedAt { get; private set; }

    private static string? NormalizeOptionalText(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    private static int? ValidatePositiveNullable(
        int? value,
        string parameterName)
    {
        if (value.HasValue && value.Value <= 0)
        {
            throw new DomainException(
                $"'{parameterName}' must be greater than zero.");
        }

        return value;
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

    private static void ValidateCorrectionConfiguration(
        ExamQuestionMode questionMode,
        CorrectionMode correctionMode)
    {
        if (questionMode == ExamQuestionMode.Mixed &&
            correctionMode == CorrectionMode.Immediate)
        {
            throw new DomainException(
                "Mixed question mode only supports correction on submission.");
        }
    }
}
