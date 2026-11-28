
using GSI.Domain.Common;
using GSI.Domain.Entities;
using GSI.Domain.Validators;

namespace GSI.Tests.Domain;

public class BlockStructureValidatorTests
{
    [Fact]
    public void ValidateUniquePositions_DifferentPositions_DoesNotThrow()
    {
        var blocks = new[]
        {
            new Block("Bloque I", position: 0),
            new Block("Bloque II", position: 1),
            new Block("Bloque III", position: 3)
        };

        var exception = Record.Exception(
            () => BlockStructureValidator.ValidateUniquePositions(blocks));

        Assert.Null(exception);
    }

    [Fact]
    public void ValidateUniquePositions_DuplicatePositions_ThrowsException()
    {
        var blocks = new[]
        {
            new Block("Bloque I", position: 0),
            new Block("Bloque II", position: 0)
        };

        Assert.Throws<DomainException>(
            () => BlockStructureValidator.ValidateUniquePositions(blocks));
    }

    [Fact]
    public void ValidateUniquePositions_EmptyCollection_DoesNotThrow()
    {
        var exception = Record.Exception(
            () => BlockStructureValidator.ValidateUniquePositions(
                Array.Empty<Block>()));

        Assert.Null(exception);
    }

    [Fact]
    public void ValidateUniquePositions_NullCollection_ThrowsException()
    {
        Assert.Throws<ArgumentNullException>(
            () => BlockStructureValidator.ValidateUniquePositions(null!));
    }
}
