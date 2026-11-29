
using GSI.Domain.Common;

namespace GSI.Domain.Entities;

// Representa cada espacio que el usuario debe completar.
public class QuestionBlank
{
    private readonly List<QuestionBlankAcceptedAnswer> _acceptedAnswers = new();

    private QuestionBlank() { }

    public QuestionBlank(
        Guid questionId,
        int position,
        string? placeholder = null)
    {
        Id = Guid.NewGuid();
        QuestionId = Guard.AgainstEmptyGuid(questionId, nameof(questionId));
        Position = Guard.AgainstNegative(position, nameof(position));
        Placeholder = placeholder;
    }

    public Guid Id { get; private set; }

    public Guid QuestionId { get; private set; }

    public int Position { get; private set; }

    public string? Placeholder { get; private set; }

    public Question Question { get; private set; } = null!;

    public IReadOnlyCollection<QuestionBlankAcceptedAnswer> AcceptedAnswers
        => _acceptedAnswers.AsReadOnly();

    internal void AddAcceptedAnswer(
        string answer,
        bool isCaseSensitive = false)
    {
        _acceptedAnswers.Add(
            new QuestionBlankAcceptedAnswer(Id, answer, isCaseSensitive));
    }
}
