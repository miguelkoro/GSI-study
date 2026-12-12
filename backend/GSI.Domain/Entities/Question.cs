
using GSI.Domain.Common;
using GSI.Domain.Enums;
using GSI.Domain.Validators;

namespace GSI.Domain.Entities;

public class Question
{
    private readonly List<QuestionOption> _options = new();
    private readonly List<QuestionMatchPair> _matchPairs = new();
    private readonly List<QuestionBlank> _blanks = new();
    private readonly List<QuestionOrderingItem> _orderingItems = new();
    private readonly List<QuestionSource> _sources = new();

    private Question() { }

    public Question(
        Guid topicId,
        string statement,
        QuestionType type,
        QuestionDifficulty difficulty,
        QuestionSourceType sourceType,
        decimal defaultPoints = 1.0m,
        string? explanation = null)

    {
        Id = Guid.NewGuid();
        TopicId = Guard.AgainstEmptyGuid(topicId, nameof(topicId));
        Statement = Guard.AgainstNullOrWhiteSpace(statement, nameof(statement));
        Explanation = string.IsNullOrWhiteSpace(explanation) ? null : explanation.Trim();
        Type = Guard.AgainstInvalidEnum(type, nameof(type));
        Difficulty = Guard.AgainstInvalidEnum(difficulty, nameof(difficulty));
        SourceType = Guard.AgainstInvalidEnum(sourceType, nameof(sourceType));
        Status = QuestionStatus.Draft;
        DefaultPoints = Guard.AgainstNonPositive(defaultPoints, nameof(defaultPoints));

        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = CreatedAt;
    }

    public Guid Id { get; private set; }

    public Guid TopicId { get; private set; }

    public string Statement { get; private set; } = string.Empty;

    public string? Explanation { get; private set; }

    public QuestionType Type { get; private set; }

    public QuestionDifficulty Difficulty { get; private set; }

    public QuestionSourceType SourceType { get; private set; }

    public QuestionStatus Status { get; private set; }

    public decimal DefaultPoints { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public Topic Topic { get; private set; } = null!;

    public IReadOnlyCollection<QuestionOption> Options => _options.AsReadOnly();

    public IReadOnlyCollection<QuestionMatchPair> MatchPairs => _matchPairs.AsReadOnly();

    public IReadOnlyCollection<QuestionBlank> Blanks => _blanks.AsReadOnly();

    public QuestionTrueFalse? TrueFalse { get; private set; }

    public IReadOnlyCollection<QuestionOrderingItem> OrderingItems => _orderingItems.AsReadOnly();

    public IReadOnlyCollection<QuestionSource> Sources => _sources.AsReadOnly();

    private void EnsureCanEditStructure()
    {
        EnsureStatus(QuestionStatus.Draft);
    }

    private void UpdateTimestamp()
    {
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private void EnsureQuestionType(QuestionType expectedType)
    {
        if (Type != expectedType)
        {
            throw new DomainException(
                $"This operation is only valid for questions of type '{expectedType}'.");
        }
    }

    public void AddOption(
        string text,
        bool isCorrect,
        int position,
        string? explanation = null)
    {
        EnsureCanEditStructure();

        if (Type != QuestionType.SingleChoice &&
            Type != QuestionType.MultipleChoice)
        {
            throw new DomainException(
                "Options can only be added to single-choice or multiple-choice questions.");
        }

        _options.Add(new QuestionOption(
            Id, text, isCorrect, position, explanation));
        UpdateTimestamp();
    }

    public void AddMatchPair(
        string leftItem,
        string rightItem,
        int position)
    {
        EnsureCanEditStructure();
        EnsureQuestionType(QuestionType.Matching);

        _matchPairs.Add(new QuestionMatchPair(
            Id, leftItem, rightItem, position));
        UpdateTimestamp();
    }

    public QuestionBlank AddBlank(
        int position,
        string? placeholder = null)
    {
        EnsureCanEditStructure();
        EnsureQuestionType(QuestionType.FillInTheBlanks);

        var blank = new QuestionBlank(Id, position, placeholder);

        _blanks.Add(blank);
        UpdateTimestamp();

        return blank;
    }

    public void AddAcceptedAnswer(
        Guid blankId,
        string answer,
        bool isCaseSensitive = false)
    {
        EnsureCanEditStructure();
        EnsureQuestionType(QuestionType.FillInTheBlanks);

        var blank = _blanks.FirstOrDefault(b => b.Id == blankId);

        if (blank is null)
        {
            throw new DomainException(
                "The specified blank does not belong to this question.");
        }
        UpdateTimestamp();
        blank.AddAcceptedAnswer(answer, isCaseSensitive);
    }

    public void SetTrueFalseAnswer(
        bool correctAnswer,
        string? explanation = null)
    {
        EnsureCanEditStructure();
        EnsureQuestionType(QuestionType.TrueFalse);

        if (TrueFalse is not null)
        {
            throw new DomainException(
                "A true/false question already has an answer configured.");
        }

        TrueFalse = new QuestionTrueFalse(Id, correctAnswer, explanation);
        UpdateTimestamp();
    }

    public void AddOrderingItem(string text, int correctPosition)
    {
        EnsureCanEditStructure();
        EnsureQuestionType(QuestionType.Ordering);

        _orderingItems.Add(new QuestionOrderingItem(
            Id, text, correctPosition));
        UpdateTimestamp();
    }

    public QuestionSource AddSource(
        QuestionReferenceType referenceType,
        string title,
        string? organization = null,
        int? year = null,
        string? examName = null,
        string? exercise = null,
        int? questionNumber = null,
        string? documentReference = null,
        int? pageNumber = null,
        string? url = null,
        string? notes = null)
    {
        EnsureCanEditStructure();

        var source = new QuestionSource(
            Id,
            referenceType,
            title,
            organization,
            year,
            examName,
            exercise,
            questionNumber,
            documentReference,
            pageNumber,
            url,
            notes);

        _sources.Add(source);
        UpdateTimestamp();
        return source;
    }

    public void RequestReview()
    {
        EnsureStatus(QuestionStatus.Draft);
        ChangeStatus(QuestionStatus.PendingReview);
    }

    public void Approve()
    {
        EnsureStatus(QuestionStatus.PendingReview);

        QuestionStructureValidator.Validate(this);

        ChangeStatus(QuestionStatus.Approved);
    }

    public void ReturnToDraft()
    {
        if (Status != QuestionStatus.PendingReview &&
            Status != QuestionStatus.Approved)
        {
            throw new DomainException(
                "Only questions pending review or approved can return to draft.");
        }

        ChangeStatus(QuestionStatus.Draft);
    }

    public void Archive()
    {
        EnsureStatus(QuestionStatus.Approved);
        ChangeStatus(QuestionStatus.Archived);
    }

    public void RestoreFromArchive()
    {
        EnsureStatus(QuestionStatus.Archived);
        ChangeStatus(QuestionStatus.Draft);
    }

    private void EnsureStatus(QuestionStatus expectedStatus)
    {
        if (Status != expectedStatus)
        {
            throw new DomainException(
                $"This operation requires status '{expectedStatus}', but the current status is '{Status}'.");
        }
    }

    private void ChangeStatus(QuestionStatus newStatus)
    {
        Status = newStatus;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
