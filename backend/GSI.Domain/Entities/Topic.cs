
using GSI.Domain.Common;

namespace GSI.Domain.Entities;

public class Topic
{
    private Topic() { }

    public Topic(
        Guid blockId,
        string name,
        string? description = null,
        int position = 0)
    {
        Id = Guid.NewGuid();
        BlockId = Guard.AgainstEmptyGuid(blockId, nameof(blockId));
        Name = Guard.AgainstNullOrWhiteSpace(name, nameof(name));
        Description = description?.Trim();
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

    public ICollection<Topic> Children { get; private set; }
        = new List<Topic>();

    public ICollection<Question> Questions { get; private set; }
        = new List<Question>();

    public void SetParent(Topic parent)
    {
        ArgumentNullException.ThrowIfNull(parent);

        if (parent.Id == Id)
        {
            throw new DomainException(
                "A topic cannot be its own parent.");
        }

        if (parent.BlockId != BlockId)
        {
            throw new DomainException(
                "Parent and child topics must belong to the same block.");
        }

        // Recorrer los antepasados del nuevo padre para detectar ciclos.
        var visited = new HashSet<Guid>();
        var current = parent;

        while (current is not null)
        {
            if (!visited.Add(current.Id))
            {
                throw new DomainException(
                    "The existing topic hierarchy contains a cycle.");
            }

            if (current.Id == Id)
            {
                throw new DomainException(
                    "A topic cannot have one of its descendants as its parent.");
            }

            current = current.ParentTopic;
        }

        // Si ya tiene ese padre, no es necesario modificar nada.
        if (ParentTopicId == parent.Id)
        {
            return;
        }

        // Desvincular del padre anterior.
        ParentTopic?.Children.Remove(this);

        // Establecer la nueva relación en ambos sentidos.
        ParentTopic = parent;
        ParentTopicId = parent.Id;
        parent.Children.Add(this);
    }

    public void RemoveParent()
    {
        if (ParentTopic is null)
        {
            return;
        }

        ParentTopic.Children.Remove(this);
        ParentTopic = null;
        ParentTopicId = null;
    }
}
