namespace GSI.Domain.ValueObjects;

public sealed record TrueFalseResponse : QuestionResponse
{
    public bool Answer { get; }

    public TrueFalseResponse(bool answer)
    {
        Answer = answer;
    }
}