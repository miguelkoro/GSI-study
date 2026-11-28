using GSI.Domain.Common;

namespace GSI.Domain.Entities;

public class Topic
{
    private Topic() { }

    public Topic(
        Guid blockId,
        string name,
        string? description = null,
        Guid? parentTopicId = null,
        int position = 0)
    {
        Id = Guid.NewGuid();
        BlockId = Guard.AgainstEmptyGuid(blockId, nameof(blockId));
        Name = Guard.AgainstNullOrWhiteSpace(name, nameof(name));
        Description = description?.Trim();

        if (parentTopicId == Guid.Empty)
        {
            throw new DomainException(
                "Parent topic identifier cannot be an empty GUID.");
        }

        ParentTopicId = parentTopicId;
        Position = Guard.AgainstNegative(position, nameof(position));
    }

    public Guid Id { get; private set; }

    public Guid BlockId { get; private set; }

    public Guid? ParentTopicId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public int Position { get; private set; }

    public Block Block { get; private set; } = null!;

    public Topic? ParentTopic { get; private set; }

    public ICollection<Topic> Children { get; private set; } = new List<Topic>();

    public ICollection<Question> Questions { get; private set; } = new List<Question>();
}