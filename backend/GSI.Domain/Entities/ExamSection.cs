
using GSI.Domain.Common;

namespace GSI.Domain.Entities;

public class ExamSection
{
    private ExamSection() { }

    internal ExamSection(
        Guid examId,
        string name,
        string? description,
        int position)
    {
        Id = Guid.NewGuid();
        ExamId = Guard.AgainstEmptyGuid(examId, nameof(examId));
        Name = Guard.AgainstNullOrWhiteSpace(name, nameof(name));
        Description = NormalizeOptionalText(description);
        Position = Guard.AgainstNegative(position, nameof(position));
    }

    public Guid Id { get; private set; }

    public Guid ExamId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public int Position { get; private set; }

    internal void Update(string name, string? description)
    {
        Name = Guard.AgainstNullOrWhiteSpace(name, nameof(name));
        Description = NormalizeOptionalText(description);
    }

    internal void SetPosition(int position)
    {
        Position = Guard.AgainstNegative(position, nameof(position));
    }

    private static string? NormalizeOptionalText(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}
