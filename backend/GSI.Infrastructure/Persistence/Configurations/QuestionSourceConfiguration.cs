
using GSI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GSI.Infrastructure.Persistence.Configurations;

public class QuestionSourceConfiguration
    : IEntityTypeConfiguration<QuestionSource>
{
    public void Configure(EntityTypeBuilder<QuestionSource> builder)
    {
        builder.ToTable("question_sources", table =>
        {
            table.HasCheckConstraint(
                "ck_question_sources_year_positive",
                "\"Year\" IS NULL OR \"Year\" > 0");

            table.HasCheckConstraint(
                "ck_question_sources_page_number_positive",
                "\"PageNumber\" IS NULL OR \"PageNumber\" > 0");

            table.HasCheckConstraint(
                "ck_question_sources_question_number_positive",
                "\"QuestionNumber\" IS NULL OR \"QuestionNumber\" > 0");
        });

        builder.HasKey(s => s.Id);

        builder.Property(s => s.ReferenceType)
            .IsRequired();

        builder.Property(s => s.Title)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(s => s.Organization)
            .HasMaxLength(300);

        builder.Property(s => s.Year);

        builder.Property(s => s.ExamName)
            .HasMaxLength(300);

        builder.Property(s => s.Exercise)
            .HasMaxLength(200);

        builder.Property(s => s.QuestionNumber);

        builder.Property(s => s.DocumentReference)
            .HasMaxLength(500);

        builder.Property(s => s.PageNumber);

        builder.Property(s => s.Url)
            .HasMaxLength(2048);

        builder.Property(s => s.Notes)
            .HasMaxLength(2000);

        builder.HasIndex(s => s.QuestionId);
    }
}
