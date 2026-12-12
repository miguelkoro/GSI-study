
using GSI.Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using GSI.Domain.Entities;
using GSI.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GSI.Infrastructure.Persistence.Configurations;

public class ExamQuestionConfiguration
    : IEntityTypeConfiguration<ExamQuestion>
{
    public void Configure(EntityTypeBuilder<ExamQuestion> builder)
    {
        builder.ToTable("exam_questions", table =>
        {
            table.HasCheckConstraint(
                "ck_exam_questions_position_non_negative",
                "\"Position\" >= 0");

            table.HasCheckConstraint(
                "ck_exam_questions_correct_points_positive",
                "\"CorrectPoints\" > 0");

            table.HasCheckConstraint(
                "ck_exam_questions_incorrect_points_non_negative",
                "\"IncorrectPoints\" >= 0");

            table.HasCheckConstraint(
                "ck_exam_questions_unanswered_points_non_negative",
                "\"UnansweredPoints\" >= 0");
        });

        builder.HasKey(q => q.Id);

        builder.Property(q => q.QuestionId)
            .IsRequired();

        builder.Property(q => q.Position)
            .IsRequired();

        builder.Property(q => q.CorrectPoints)
            .HasPrecision(10, 4)
            .IsRequired();

        builder.Property(q => q.IncorrectPoints)
            .HasPrecision(10, 4)
            .IsRequired();

        builder.Property(q => q.UnansweredPoints)
            .HasPrecision(10, 4)
            .IsRequired();

        builder.Property(q => q.PartialScoringEnabled)
            .IsRequired();

        var snapshotConverter = new ValueConverter<QuestionSnapshot, string>(
            snapshot => QuestionSnapshotConverter.Serialize(snapshot),
            json => QuestionSnapshotConverter.Deserialize(json));

        builder.Property(q => q.Snapshot)
            .HasConversion(snapshotConverter)
            .HasColumnType("jsonb")
            .IsRequired();

        builder.HasIndex(q => new { q.ExamSectionId, q.Position })
            .IsUnique();

        builder.HasIndex(q => q.QuestionId);

        builder.HasOne<ExamSection>()
            .WithMany()
            .HasForeignKey(q => q.ExamSectionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
