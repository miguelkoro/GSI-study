
using GSI.Domain.Common;

namespace GSI.Domain.ValueObjects;

public sealed record SingleChoiceResponse : QuestionResponse
{
    public Guid SelectedOptionId { get; }

    public SingleChoiceResponse(Guid selectedOptionId)
    {
        SelectedOptionId = Guard.AgainstEmptyGuid(
            selectedOptionId,
            nameof(selectedOptionId));
    }
}
