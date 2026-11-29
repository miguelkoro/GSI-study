
using GSI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GSI.Infrastructure.Persistence.Configurations;

public class BlockConfiguration : IEntityTypeConfiguration<Block>
{
    public void Configure(EntityTypeBuilder<Block> builder)
    {
        builder.ToTable("blocks", table =>
        {
            table.HasCheckConstraint(
                "ck_blocks_position_non_negative",
                "\"Position\" >= 0");
        });

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(b => b.Description)
            .HasMaxLength(1000);

        builder.Property(b => b.Position)
            .IsRequired();

        builder.HasIndex(b => b.Position)
            .IsUnique();

        builder.HasMany(b => b.Topics)
            .WithOne(t => t.Block)
            .HasForeignKey(t => t.BlockId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
