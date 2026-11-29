using GSI.Domain.Common;
namespace GSI.Domain.Entities;

public class QuestionMatchPair
{
    private QuestionMatchPair() { }

    public QuestionMatchPair(
        Guid questionId,
        string leftItem,
        string rightItem,
        int position)
    {
        Id = Guid.NewGuid();
        QuestionId = Guard.AgainstEmptyGuid(questionId, nameof(questionId));
        LeftItem = Guard.AgainstNullOrWhiteSpace(leftItem, nameof(leftItem));
        RightItem = Guard.AgainstNullOrWhiteSpace(rightItem, nameof(rightItem));
        Position = Guard.AgainstNegative(position, nameof(position));
    }

    public Guid Id { get; private set; }

    public Guid QuestionId { get; private set; }

    public string LeftItem { get; private set; } = string.Empty;

    public string RightItem { get; private set; } = string.Empty;

    public int Position { get; private set; }

    public Question Question { get; private set; } = null!;
}
