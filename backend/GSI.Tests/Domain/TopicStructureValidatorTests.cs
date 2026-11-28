
using GSI.Domain.Common;
using GSI.Domain.Entities;
using GSI.Domain.Validators;

namespace GSI.Tests.Domain;

public class TopicStructureValidatorTests
{
    [Fact]
    public void ValidateUniquePositions_DifferentPositions_DoesNotThrow()
    {
        var blockId = Guid.NewGuid();

        var topics = new[]
        {
            new Topic(blockId, "Tema 1", position: 0),
            new Topic(blockId, "Tema 2", position: 1),
            new Topic(blockId, "Tema 3", position: 3)
        };

        var exception = Record.Exception(
            () => TopicStructureValidator.ValidateUniquePositions(topics));

        Assert.Null(exception);
    }

    [Fact]
    public void ValidateUniquePositions_DuplicateRootPositions_ThrowsException()
    {
        var blockId = Guid.NewGuid();

        var topics = new[]
        {
            new Topic(blockId, "Tema 1", position: 0),
            new Topic(blockId, "Tema 2", position: 0)
        };

        Assert.Throws<DomainException>(
            () => TopicStructureValidator.ValidateUniquePositions(topics));
    }

    [Fact]
    public void ValidateUniquePositions_DifferentBlocks_AllowsSamePosition()
    {
        var topics = new[]
        {
            new Topic(Guid.NewGuid(), "Tema 1", position: 0),
            new Topic(Guid.NewGuid(), "Tema 2", position: 0)
        };

        var exception = Record.Exception(
            () => TopicStructureValidator.ValidateUniquePositions(topics));

        Assert.Null(exception);
    }

    [Fact]
    public void ValidateUniquePositions_DifferentParents_AllowsSamePosition()
    {
        var blockId = Guid.NewGuid();

        // Los temas raíz tienen posiciones diferentes.
        var parent1 = new Topic(blockId, "Tema 1", position: 0);
        var parent2 = new Topic(blockId, "Tema 2", position: 1);

        // Los subtemas pueden compartir posición porque tienen padres distintos.
        var child1 = new Topic(blockId, "Subtema 1", position: 0);
        var child2 = new Topic(blockId, "Subtema 2", position: 0);

        child1.SetParent(parent1);
        child2.SetParent(parent2);

        var topics = new[] { parent1, parent2, child1, child2 };

        var exception = Record.Exception(
            () => TopicStructureValidator.ValidateUniquePositions(topics));

        Assert.Null(exception);
    }

    [Fact]
    public void ValidateUniquePositions_SameParentDuplicatePositions_ThrowsException()
    {
        var blockId = Guid.NewGuid();
        var parent = new Topic(blockId, "Tema 1");

        var child1 = new Topic(blockId, "Subtema 1", position: 0);
        var child2 = new Topic(blockId, "Subtema 2", position: 0);

        child1.SetParent(parent);
        child2.SetParent(parent);

        var topics = new[] { parent, child1, child2 };

        Assert.Throws<DomainException>(
            () => TopicStructureValidator.ValidateUniquePositions(topics));
    }

    [Fact]
    public void ValidateUniquePositions_NullCollection_ThrowsException()
    {
        Assert.Throws<ArgumentNullException>(
            () => TopicStructureValidator.ValidateUniquePositions(null!));
    }
}
