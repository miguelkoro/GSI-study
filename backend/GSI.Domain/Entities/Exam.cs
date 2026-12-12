
using GSI.Domain.Common;
using GSI.Domain.Enums;
using GSI.Domain.ValueObjects;

namespace GSI.Domain.Entities;

public class Exam
{
    private readonly List<ExamSection> _sections = new();
    private readonly List<ExamQuestion> _questions = new();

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

    public IReadOnlyCollection<ExamSection> Sections =>
        _sections.AsReadOnly();

    public IReadOnlyCollection<ExamQuestion> Questions =>
        _questions.AsReadOnly();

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

    // Section management

    public ExamSection AddSection(
        string name,
        string? description = null,
        int? position = null)
    {
        EnsureCanEditStructure();

        var targetPosition = position ?? _sections.Count;

        if (targetPosition > _sections.Count)
        {
            throw new DomainException(
                "Section position cannot exceed the number of existing sections.");
        }

        var section = new ExamSection(
            Id,
            name,
            description,
            targetPosition);

        foreach (var existingSection in _sections
            .Where(s => s.Position >= targetPosition))
        {
            existingSection.SetPosition(existingSection.Position + 1);
        }

        _sections.Add(section);
        UpdateTimestamp();

        return section;
    }

    public void UpdateSection(
        Guid sectionId,
        string name,
        string? description = null)
    {
        EnsureCanEditStructure();

        var section = GetSection(sectionId);
        section.Update(name, description);

        UpdateTimestamp();
    }

    public void RemoveSection(Guid sectionId)
    {
        EnsureCanEditStructure();

        var section = GetSection(sectionId);

        if (_questions.Any(q => q.ExamSectionId == sectionId))
        {
            throw new DomainException(
                "A section containing questions cannot be removed.");
        }

        _sections.Remove(section);

        foreach (var remainingSection in _sections
            .Where(s => s.Position > section.Position))
        {
            remainingSection.SetPosition(remainingSection.Position - 1);
        }

        UpdateTimestamp();
    }

    public void MoveSection(Guid sectionId, int newPosition)
    {
        EnsureCanEditStructure();

        var section = GetSection(sectionId);

        Guard.AgainstNegative(newPosition, nameof(newPosition));

        if (newPosition >= _sections.Count)
        {
            throw new DomainException(
                "Section position must be within the existing section range.");
        }

        var oldPosition = section.Position;

        if (oldPosition == newPosition)
            return;

        if (newPosition < oldPosition)
        {
            foreach (var otherSection in _sections.Where(s =>
                s.Id != sectionId &&
                s.Position >= newPosition &&
                s.Position < oldPosition))
            {
                otherSection.SetPosition(otherSection.Position + 1);
            }
        }
        else
        {
            foreach (var otherSection in _sections.Where(s =>
                s.Id != sectionId &&
                s.Position > oldPosition &&
                s.Position <= newPosition))
            {
                otherSection.SetPosition(otherSection.Position - 1);
            }
        }

        section.SetPosition(newPosition);
        UpdateTimestamp();
    }

    // Question management

    public ExamQuestion AddQuestion(
        Guid sectionId,
        QuestionForExam questionForExam,
        int? position = null)
    {
        EnsureCanEditStructure();

        ArgumentNullException.ThrowIfNull(questionForExam);

        var section = GetSection(sectionId);
        var snapshot = questionForExam.Snapshot;

        if (_questions.Any(q => q.QuestionId == snapshot.QuestionId))
        {
            throw new DomainException(
                "This question already belongs to this exam.");
        }

        EnsureQuestionCompatible(snapshot);

        var sectionQuestions = _questions
            .Where(q => q.ExamSectionId == sectionId)
            .OrderBy(q => q.Position)
            .ToList();

        var targetPosition = position ?? sectionQuestions.Count;

        if (targetPosition > sectionQuestions.Count)
        {
            throw new DomainException(
                "Question position cannot exceed the number of questions in the section.");
        }

        var examQuestion = new ExamQuestion(
            Id,
            section.Id,
            snapshot,
            targetPosition,
            DefaultCorrectPoints,
            DefaultIncorrectPoints,
            DefaultUnansweredPoints,
            DefaultPartialScoringEnabled);

        foreach (var existingQuestion in sectionQuestions
            .Where(q => q.Position >= targetPosition))
        {
            existingQuestion.SetPosition(existingQuestion.Position + 1);
        }

        _questions.Add(examQuestion);
        UpdateTimestamp();

        return examQuestion;
    }

    public void RemoveQuestion(Guid examQuestionId)
    {
        EnsureCanEditStructure();

        var examQuestion = GetQuestion(examQuestionId);

        _questions.Remove(examQuestion);

        ReindexSectionQuestions(examQuestion.ExamSectionId);
        UpdateTimestamp();
    }

    public void UpdateQuestionScoring(
        Guid examQuestionId,
        decimal correctPoints,
        decimal incorrectPoints,
        decimal unansweredPoints,
        bool partialScoringEnabled)
    {
        EnsureCanEditStructure();

        var examQuestion = GetQuestion(examQuestionId);

        examQuestion.UpdateScoring(
            correctPoints,
            incorrectPoints,
            unansweredPoints,
            partialScoringEnabled);

        UpdateTimestamp();
    }

    public void MoveQuestion(
        Guid examQuestionId,
        Guid targetSectionId,
        int newPosition)
    {
        EnsureCanEditStructure();

        var examQuestion = GetQuestion(examQuestionId);
        GetSection(targetSectionId);

        Guard.AgainstNegative(newPosition, nameof(newPosition));

        var sourceSectionId = examQuestion.ExamSectionId;

        var sourceQuestions = _questions
            .Where(q => q.ExamSectionId == sourceSectionId &&
                        q.Id != examQuestionId)
            .OrderBy(q => q.Position)
            .ToList();

        if (sourceSectionId == targetSectionId)
        {
            var sectionQuestionCount = sourceQuestions.Count + 1;

            if (newPosition >= sectionQuestionCount)
            {
                throw new DomainException(
                    "Question position must be within the existing section range.");
            }

            var oldPosition = examQuestion.Position;

            if (oldPosition == newPosition)
                return;

            if (newPosition < oldPosition)
            {
                foreach (var question in sourceQuestions.Where(q =>
                    q.Position >= newPosition &&
                    q.Position < oldPosition))
                {
                    question.SetPosition(question.Position + 1);
                }
            }
            else
            {
                foreach (var question in sourceQuestions.Where(q =>
                    q.Position > oldPosition &&
                    q.Position <= newPosition))
                {
                    question.SetPosition(question.Position - 1);
                }
            }
        }
        else
        {
            var targetQuestions = _questions
                .Where(q => q.ExamSectionId == targetSectionId)
                .OrderBy(q => q.Position)
                .ToList();

            if (newPosition > targetQuestions.Count)
            {
                throw new DomainException(
                    "Question position cannot exceed the number of questions in the target section.");
            }

            foreach (var question in targetQuestions
                .Where(q => q.Position >= newPosition))
            {
                question.SetPosition(question.Position + 1);
            }

            examQuestion.SetSection(targetSectionId);

            ReindexSectionQuestions(sourceSectionId);
        }

        examQuestion.SetPosition(newPosition);
        UpdateTimestamp();
    }

    public void UpdateMetadata(
        string title,
        string? description = null)
    {
        Title = Guard.AgainstNullOrWhiteSpace(
            title,
            nameof(title));

        Description = NormalizeOptionalText(description);

        UpdateTimestamp();
    }

    public void Publish()
    {
        EnsureCanEditStructure();

        if (_sections.Count == 0)
        {
            throw new DomainException(
                "An exam must contain at least one section before publishing.");
        }

        foreach (var section in _sections)
        {
            var sectionQuestions = _questions
                .Where(q => q.ExamSectionId == section.Id)
                .ToList();

            if (sectionQuestions.Count == 0)
            {
                throw new DomainException(
                    $"Section '{section.Name}' must contain at least one question before publishing.");
            }

            foreach (var question in sectionQuestions)
            {
                EnsureQuestionCompatible(question.Snapshot);
            }
        }

        Status = ExamStatus.Published;
        PublishedAt = DateTimeOffset.UtcNow;

        UpdateTimestamp();
    }

    public void Archive()
    {
        if (Status != ExamStatus.Published)
        {
            throw new DomainException(
                "Only published exams can be archived.");
        }

        Status = ExamStatus.Archived;
        ArchivedAt = DateTimeOffset.UtcNow;

        UpdateTimestamp();
    }

    // Internal helpers

    private ExamSection GetSection(Guid sectionId)
    {
        Guard.AgainstEmptyGuid(sectionId, nameof(sectionId));

        return _sections.FirstOrDefault(s => s.Id == sectionId)
            ?? throw new DomainException(
                "The specified section does not belong to this exam.");
    }

    private ExamQuestion GetQuestion(Guid examQuestionId)
    {
        Guard.AgainstEmptyGuid(
            examQuestionId,
            nameof(examQuestionId));

        return _questions.FirstOrDefault(q => q.Id == examQuestionId)
            ?? throw new DomainException(
                "The specified question does not belong to this exam.");
    }

    private void ReindexSectionQuestions(Guid sectionId)
    {
        var questions = _questions
            .Where(q => q.ExamSectionId == sectionId)
            .OrderBy(q => q.Position)
            .ToList();

        for (var i = 0; i < questions.Count; i++)
        {
            questions[i].SetPosition(i);
        }
    }

    private void EnsureQuestionCompatible(QuestionSnapshot snapshot)
    {
        if (ExamQuestionMode == ExamQuestionMode.SingleChoiceOnly &&
            snapshot.Type != QuestionType.SingleChoice)
        {
            throw new DomainException(
                "This exam only accepts single-choice questions.");
        }
    }

    private void EnsureCanEditStructure()
    {
        if (Status != ExamStatus.Draft)
        {
            throw new DomainException(
                "The exam structure can only be modified while it is in Draft status.");
        }
    }

    private void UpdateTimestamp()
    {
        UpdatedAt = DateTimeOffset.UtcNow;
    }


}
