
using GSI.Domain.Common;

namespace GSI.Domain.ValueObjects;

public sealed record MultipleChoiceResponse : QuestionResponse //Sealed prohibe que otra clase herede de esta
{
    private readonly IReadOnlyCollection<Guid> _selectedOptionIds;

    public IReadOnlyCollection<Guid> SelectedOptionIds =>
        _selectedOptionIds;

    public MultipleChoiceResponse(
        IEnumerable<Guid> selectedOptionIds)
    {
        ArgumentNullException.ThrowIfNull(selectedOptionIds);

        var optionIds = selectedOptionIds.ToArray();

        if (optionIds.Length == 0)
            throw new DomainException(
                "At least one option must be selected.");

        if (optionIds.Any(id => id == Guid.Empty))
            throw new DomainException(
                "Selected option identifiers cannot be empty.");

        if (optionIds.Distinct().Count() != optionIds.Length)
            throw new DomainException(
                "An option cannot be selected more than once.");

        _selectedOptionIds = Array.AsReadOnly(optionIds);
    }
}
