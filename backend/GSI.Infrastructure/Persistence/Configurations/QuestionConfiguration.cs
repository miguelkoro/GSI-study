
using GSI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GSI.Infrastructure.Persistence.Configurations;

public class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.ToTable("questions", table =>
        {
            table.HasCheckConstraint(
                "ck_questions_default_points_positive",
                "\"DefaultPoints\" > 0");
        });

        builder.HasKey(q => q.Id);

        builder.Property(q => q.Statement)
            .IsRequired();

        builder.Property(q => q.Type)
            .IsRequired();

        builder.Property(q => q.Difficulty)
            .IsRequired();

        builder.Property(q => q.SourceType)
            .IsRequired();

        builder.Property(q => q.Status)
            .IsRequired();

        builder.Property(q => q.DefaultPoints)
            .HasPrecision(10, 2)
            .IsRequired();

        builder.Property(q => q.CreatedAt)
            .IsRequired();

        builder.Property(q => q.UpdatedAt)
            .IsRequired();

        builder.HasOne(q => q.Topic)
            .WithMany(t => t.Questions)
            .HasForeignKey(q => q.TopicId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(q => q.Options)
            .WithOne(o => o.Question)
            .HasForeignKey(o => o.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(q => q.Options)
            .HasField("_options")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(q => q.MatchPairs)
            .WithOne(m => m.Question)
            .HasForeignKey(m => m.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(q => q.MatchPairs)
            .HasField("_matchPairs")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(q => q.Blanks)
            .WithOne(b => b.Question)
            .HasForeignKey(b => b.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(q => q.Blanks)
            .HasField("_blanks")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasOne(q => q.TrueFalse)
            .WithOne(tf => tf.Question)
            .HasForeignKey<QuestionTrueFalse>(tf => tf.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(q => q.OrderingItems)
            .WithOne(o => o.Question)
            .HasForeignKey(o => o.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(q => q.OrderingItems)
            .HasField("_orderingItems")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(q => q.Sources)
            .WithOne(s => s.Question)
            .HasForeignKey(s => s.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(q => q.Sources)
            .HasField("_sources")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
