
using GSI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GSI.Infrastructure.Persistence.Configurations;

public class QuestionBlankAcceptedAnswerConfiguration
    : IEntityTypeConfiguration<QuestionBlankAcceptedAnswer>
{
    public void Configure(EntityTypeBuilder<QuestionBlankAcceptedAnswer> builder)
    {
        builder.ToTable("question_blank_accepted_answers");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Answer)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(a => a.IsCaseSensitive)
            .IsRequired();

        builder.HasIndex(a => a.BlankId);
    }
}
