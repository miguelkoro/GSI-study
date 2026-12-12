using GSI.Domain.Common;

namespace GSI.Domain.ValueObjects;

public sealed record QuestionForExam
{
    public QuestionSnapshot Snapshot { get; }

    public QuestionForExam(QuestionSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);

        Snapshot = snapshot;
    }
}