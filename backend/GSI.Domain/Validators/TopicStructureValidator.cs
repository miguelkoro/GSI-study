
using GSI.Domain.Common;
using GSI.Domain.Entities;

namespace GSI.Domain.Validators;

public static class TopicStructureValidator
{
    public static void ValidateUniquePositions(IEnumerable<Topic> topics)
    {
        ArgumentNullException.ThrowIfNull(topics);

        var duplicatedPosition = topics
            .GroupBy(topic => new
            {
                topic.BlockId,
                topic.ParentTopicId,
                topic.Position
            })
            .FirstOrDefault(group => group.Count() > 1);

        if (duplicatedPosition is not null)
        {
            throw new DomainException(
                "Topics at the same level cannot have duplicated positions.");
        }
    }
}
