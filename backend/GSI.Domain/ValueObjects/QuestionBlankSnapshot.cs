using GSI.Domain.Common;

namespace GSI.Domain.ValueObjects;

public sealed record QuestionBlankSnapshot
{
    private readonly IReadOnlyCollection<QuestionBlankAcceptedAnswerSnapshot>
        _acceptedAnswers;

    public Guid Id { get; }
    public int Position { get; }
    public string? Placeholder { get; }

    public IReadOnlyCollection<QuestionBlankAcceptedAnswerSnapshot>
        AcceptedAnswers => _acceptedAnswers;

    public QuestionBlankSnapshot(
        Guid id,
        int position,
        string? placeholder,
        IEnumerable<QuestionBlankAcceptedAnswerSnapshot> acceptedAnswers)
    {
        Id = Guard.AgainstEmptyGuid(id, nameof(id));
        Position = Guard.AgainstNegative(position, nameof(position));

        Placeholder = string.IsNullOrWhiteSpace(placeholder)
            ? null
            : placeholder.Trim();

        ArgumentNullException.ThrowIfNull(acceptedAnswers);

        var answerArray = acceptedAnswers.ToArray();

        if (answerArray.Length == 0)
            throw new DomainException(
                "A blank must have at least one accepted answer.");

        if (answerArray.Any(answer => answer is null))
            throw new DomainException(
                "Accepted answers cannot contain null values.");

        if (answerArray.Select(answer => answer.Id)
            .Distinct()
            .Count() != answerArray.Length)
        {
            throw new DomainException(
                "An accepted answer cannot appear more than once.");
        }

        _acceptedAnswers = Array.AsReadOnly(answerArray);
    }
}