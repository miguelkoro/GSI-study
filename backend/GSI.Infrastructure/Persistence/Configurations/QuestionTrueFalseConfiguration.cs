
using GSI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GSI.Infrastructure.Persistence.Configurations;

public class QuestionTrueFalseConfiguration
    : IEntityTypeConfiguration<QuestionTrueFalse>
{
    public void Configure(EntityTypeBuilder<QuestionTrueFalse> builder)
    {
        builder.ToTable("question_true_false");

        builder.HasKey(tf => tf.QuestionId);

        builder.Property(tf => tf.CorrectAnswer)
            .IsRequired();
    }
}
