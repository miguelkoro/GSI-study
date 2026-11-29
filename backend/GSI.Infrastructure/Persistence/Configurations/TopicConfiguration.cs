
using GSI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GSI.Infrastructure.Persistence.Configurations;

public class TopicConfiguration : IEntityTypeConfiguration<Topic>
{
    public void Configure(EntityTypeBuilder<Topic> builder)
    {
        builder.ToTable("topics", table =>
        {
            table.HasCheckConstraint(
                "ck_topics_position_non_negative",
                "\"Position\" >= 0");
        });

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(t => t.Description)
            .HasMaxLength(1000);

        builder.Property(t => t.Position)
            .IsRequired();

        builder.HasOne(t => t.Block)
            .WithMany(b => b.Topics)
            .HasForeignKey(t => t.BlockId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(t => t.ParentTopic)
            .WithMany(t => t.Children)
            .HasForeignKey(t => t.ParentTopicId)
            .OnDelete(DeleteBehavior.Restrict);

        
        builder.HasIndex(t => new
        {
            t.BlockId,
            t.Position
        })
        .IsUnique()
        .HasFilter("\"ParentTopicId\" IS NULL");

        builder.HasIndex(t => new
        {
            t.BlockId,
            t.ParentTopicId,
            t.Position
        })
        .IsUnique()
        .HasFilter("\"ParentTopicId\" IS NOT NULL");

    }
}
