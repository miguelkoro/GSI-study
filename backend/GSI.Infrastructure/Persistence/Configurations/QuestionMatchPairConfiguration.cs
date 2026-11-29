
using GSI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GSI.Infrastructure.Persistence.Configurations;

public class QuestionMatchPairConfiguration
    : IEntityTypeConfiguration<QuestionMatchPair>
{
    public void Configure(EntityTypeBuilder<QuestionMatchPair> builder)
    {
        builder.ToTable("question_match_pairs", table =>
        {
            table.HasCheckConstraint(
                "ck_question_match_pairs_position_non_negative",
                "\"Position\" >= 0");
        });

        builder.HasKey(m => m.Id);

        builder.Property(m => m.LeftItem)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(m => m.RightItem)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(m => m.Position)
            .IsRequired();

        builder.HasIndex(m => new
        {
            m.QuestionId,
            m.Position
        })
        .IsUnique();
    }
}
