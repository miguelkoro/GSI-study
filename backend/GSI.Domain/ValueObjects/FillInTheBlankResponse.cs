
using GSI.Domain.Common;

namespace GSI.Domain.ValueObjects;

public sealed record FillInTheBlanksResponse : QuestionResponse
{
    private readonly IReadOnlyCollection<BlankAnswer> _answers;

    public IReadOnlyCollection<BlankAnswer> Answers => _answers;

    public FillInTheBlanksResponse(
        IEnumerable<BlankAnswer> answers)
    {
        ArgumentNullException.ThrowIfNull(answers);

        var answerArray = answers.ToArray();

        if (answerArray.Length == 0)
            throw new DomainException(
                "At least one blank answer must be provided.");

        if (answerArray.Any(answer => answer is null))
            throw new DomainException(
                "Blank answers cannot contain null values.");

        if (answerArray
            .Select(answer => answer.BlankId)
            .Distinct()
            .Count() != answerArray.Length)
        {
            throw new DomainException(
                "A blank cannot be answered more than once.");
        }

        _answers = Array.AsReadOnly(answerArray);
    }
}
