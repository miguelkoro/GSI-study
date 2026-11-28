using GSI.Domain.Common;
namespace GSI.Domain.Entities;
//Una respuesta admitida puede tener varias alternativas válidas
public class QuestionBlankAcceptedAnswer
{
    private QuestionBlankAcceptedAnswer() { }

    public QuestionBlankAcceptedAnswer(
        Guid blankId,
        string answer,
        bool isCaseSensitive = false)
    {
        Id = Guid.NewGuid();
        BlankId = Guard.AgainstEmptyGuid(blankId, nameof(blankId));
        Answer = Guard.AgainstNullOrWhiteSpace(answer, nameof(answer));
        IsCaseSensitive = isCaseSensitive;
    }

    public Guid Id { get; private set; }

    public Guid BlankId { get; private set; }

    public string Answer { get; private set; } = string.Empty;

    public bool IsCaseSensitive { get; private set; }

    public QuestionBlank Blank { get; private set; } = null!;
}
