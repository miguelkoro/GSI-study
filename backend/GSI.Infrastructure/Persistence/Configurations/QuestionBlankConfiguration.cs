
using GSI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GSI.Infrastructure.Persistence.Configurations;

public class QuestionBlankConfiguration
    : IEntityTypeConfiguration<QuestionBlank>
{
    public void Configure(EntityTypeBuilder<QuestionBlank> builder)
    {
        builder.ToTable("question_blanks", table =>
        {
            table.HasCheckConstraint(
                "ck_question_blanks_position_non_negative",
                "\"Position\" >= 0");
        });

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Position)
            .IsRequired();

        builder.Property(b => b.Placeholder)
            .HasMaxLength(200);

        builder.HasMany(b => b.AcceptedAnswers)
            .WithOne(a => a.Blank)
            .HasForeignKey(a => a.BlankId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(b => b.AcceptedAnswers)
            .HasField("_acceptedAnswers")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(b => new
        {
            b.QuestionId,
            b.Position
        })
        .IsUnique();
    }
}
