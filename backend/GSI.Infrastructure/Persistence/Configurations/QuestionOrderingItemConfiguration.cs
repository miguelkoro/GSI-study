
using GSI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GSI.Infrastructure.Persistence.Configurations;

public class QuestionOrderingItemConfiguration
    : IEntityTypeConfiguration<QuestionOrderingItem>
{
    public void Configure(EntityTypeBuilder<QuestionOrderingItem> builder)
    {
        builder.ToTable("question_ordering_items", table =>
        {
            table.HasCheckConstraint(
                "ck_question_ordering_items_correct_position_non_negative",
                "\"CorrectPosition\" >= 0");
        });

        builder.HasKey(o => o.Id);

        builder.Property(o => o.Text)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(o => o.CorrectPosition)
            .IsRequired();

        builder.HasIndex(o => new
        {
            o.QuestionId,
            o.CorrectPosition
        })
        .IsUnique();
    }
}
