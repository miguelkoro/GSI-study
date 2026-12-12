
using GSI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GSI.Infrastructure.Persistence.Configurations;

public class ExamConfiguration : IEntityTypeConfiguration<Exam>
{
    public void Configure(EntityTypeBuilder<Exam> builder)
    {
        builder.ToTable("exams", table =>
        {
            table.HasCheckConstraint(
                "ck_exams_time_limit_positive",
                "\"TimeLimitMinutes\" IS NULL OR \"TimeLimitMinutes\" > 0");

            table.HasCheckConstraint(
                "ck_exams_max_attempts_positive",
                "\"MaxAttempts\" IS NULL OR \"MaxAttempts\" > 0");

            table.HasCheckConstraint(
                "ck_exams_correct_points_positive",
                "\"DefaultCorrectPoints\" > 0");

            table.HasCheckConstraint(
                "ck_exams_incorrect_points_non_negative",
                "\"DefaultIncorrectPoints\" >= 0");

            table.HasCheckConstraint(
                "ck_exams_unanswered_points_non_negative",
                "\"DefaultUnansweredPoints\" >= 0");
        });

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(e => e.Description)
            .HasMaxLength(2000);

        builder.Property(e => e.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(e => e.ExamQuestionMode)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(e => e.CorrectionMode)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(e => e.DefaultCorrectPoints)
            .HasPrecision(10, 4)
            .IsRequired();

        builder.Property(e => e.DefaultIncorrectPoints)
            .HasPrecision(10, 4)
            .IsRequired();

        builder.Property(e => e.DefaultUnansweredPoints)
            .HasPrecision(10, 4)
            .IsRequired();

        builder.Property(e => e.DefaultPartialScoringEnabled)
            .IsRequired();

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        builder.Property(e => e.UpdatedAt)
            .IsRequired();

        builder.HasIndex(e => e.Status);
        builder.HasIndex(e => e.CreatedAt);

        builder.HasMany(e => e.Sections)
            .WithOne()
            .HasForeignKey(s => s.ExamId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(e => e.Questions)
            .WithOne()
            .HasForeignKey(q => q.ExamId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
