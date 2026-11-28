using GSI.Domain.Common;
namespace GSI.Domain.Entities;
//Para ejercicios en los que hay que ordenar elementos.
public class QuestionOrderingItem
{
    private QuestionOrderingItem() { }

    public QuestionOrderingItem(
        Guid questionId,
        string text,
        int correctPosition)
    {
        Id = Guid.NewGuid();
        QuestionId = Guard.AgainstEmptyGuid(questionId, nameof(questionId));
        Text = Guard.AgainstNullOrWhiteSpace(text, nameof(text));
        CorrectPosition = Guard.AgainstNegative(correctPosition, nameof(correctPosition));
    }

    public Guid Id { get; private set; }

    public Guid QuestionId { get; private set; }

    public string Text { get; private set; } = string.Empty;

    public int CorrectPosition { get; private set; }

    public Question Question { get; private set; } = null!;
}
