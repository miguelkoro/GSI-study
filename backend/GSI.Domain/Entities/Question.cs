using GSI.Domain.Common;
using GSI.Domain.Enums;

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
}