
using GSI.Domain.Common;
using GSI.Domain.Entities;

namespace GSI.Domain.Validators;

public static class BlockStructureValidator
{
    public static void ValidateUniquePositions(IEnumerable<Block> blocks)
    {
        ArgumentNullException.ThrowIfNull(blocks);

        var positions = blocks.Select(block => block.Position).ToList();

        if (positions.Distinct().Count() != positions.Count)
        {
            throw new DomainException(
                "Blocks cannot have duplicated positions.");
        }
    }
}
