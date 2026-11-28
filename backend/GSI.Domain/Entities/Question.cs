using GSI.Domain.Common;
using GSI.Domain.Enums;
using GSI.Domain.Validators;

namespace GSI.Domain.Entities;

public class Question
{
    private Question() { }

    public Question(
        Guid topicId,
        string statement,
        QuestionType type,
        QuestionDifficulty difficulty,
        QuestionSourceType sourceType,
        decimal defaultPoints = 1.0m)
    {
        Id = Guid.NewGuid();
        TopicId = Guard.AgainstEmptyGuid(topicId, nameof(topicId));
        Statement = Guard.AgainstNullOrWhiteSpace(statement, nameof(statement));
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

    public QuestionType Type { get; private set; }

    public QuestionDifficulty Difficulty { get; private set; }

    public QuestionSourceType SourceType { get; private set; }

    public QuestionStatus Status { get; private set; }

    public decimal DefaultPoints { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    public Topic Topic { get; private set; } = null!;

    public ICollection<QuestionOption> Options { get; private set; } = new List<QuestionOption>();

    public ICollection<QuestionMatchPair> MatchPairs { get; private set; } = new List<QuestionMatchPair>();

    public ICollection<QuestionBlank> Blanks { get; private set; } = new List<QuestionBlank>();

    public QuestionTrueFalse? TrueFalse { get; private set; }

    public ICollection<QuestionOrderingItem> OrderingItems { get; private set; } = new List<QuestionOrderingItem>();

    private void EnsureCanEditStructure()
    {
        EnsureStatus(QuestionStatus.Draft);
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

        Options.Add(new QuestionOption(
            Id, text, isCorrect, position, explanation));
    }
    public void AddMatchPair(
        string leftItem,
        string rightItem,
        int position)
    {
        EnsureCanEditStructure();
        EnsureQuestionType(QuestionType.Matching);

        MatchPairs.Add(new QuestionMatchPair(
            Id, leftItem, rightItem, position));
    }

    public QuestionBlank AddBlank(
        int position,
        string? placeholder = null)
    {
        EnsureCanEditStructure();
        EnsureQuestionType(QuestionType.FillInTheBlanks);

        var blank = new QuestionBlank(Id, position, placeholder);

        Blanks.Add(blank);

        return blank;
    }

    public void SetTrueFalseAnswer(bool correctAnswer)
    {
        EnsureCanEditStructure();
        EnsureQuestionType(QuestionType.TrueFalse);

        if (TrueFalse is not null)
        {
            throw new DomainException(
                "A true/false question already has an answer configured.");
        }

        TrueFalse = new QuestionTrueFalse(Id, correctAnswer);
    }

    public void AddOrderingItem(string text, int correctPosition)
    {
        EnsureCanEditStructure();
        EnsureQuestionType(QuestionType.Ordering);

        OrderingItems.Add(new QuestionOrderingItem(
            Id, text, correctPosition));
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

    public ICollection<QuestionSource> Sources { get; private set; }
    = new List<QuestionSource>();
}