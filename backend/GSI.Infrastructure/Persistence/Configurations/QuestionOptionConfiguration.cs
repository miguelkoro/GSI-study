
using GSI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GSI.Infrastructure.Persistence.Configurations;

public class QuestionOptionConfiguration : IEntityTypeConfiguration<QuestionOption>
{
    public void Configure(EntityTypeBuilder<QuestionOption> builder)
    {
        builder.ToTable("question_options", table =>
        {
            table.HasCheckConstraint(
                "ck_question_options_position_non_negative",
                "\"Position\" >= 0");
        });

        builder.HasKey(o => o.Id);

        builder.Property(o => o.Text)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(o => o.Position)
            .IsRequired();

        builder.Property(o => o.IsCorrect)
            .IsRequired();

        builder.Property(o => o.Explanation)
            .HasMaxLength(2000);

        builder.HasIndex(o => new
        {
            o.QuestionId,
            o.Position
        })
        .IsUnique();
    }
}
