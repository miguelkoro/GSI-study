using GSI.Domain.Common;
namespace GSI.Domain.Entities;

//Representa un bloque del temario. Por ejemplo, un bloque de sistemas, redes o desarrollo de sistemas.
public class Block
{
    private Block() { }

    public Block(string name, string? description = null, int position = 0)
    {
        Id = Guid.NewGuid();
        Name = Guard.AgainstNullOrWhiteSpace(name, nameof(name));
        Description = description?.Trim();
        Position = Guard.AgainstNegative(position, nameof(position));
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public int Position { get; private set; }

    public ICollection<Topic> Topics { get; private set; } = new List<Topic>();
}
