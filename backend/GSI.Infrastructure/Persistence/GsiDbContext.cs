
using GSI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GSI.Infrastructure.Persistence;

public class GsiDbContext : DbContext
{
    public GsiDbContext(DbContextOptions<GsiDbContext> options)
        : base(options)
    {
    }

    public DbSet<Block> Blocks => Set<Block>();
    public DbSet<Topic> Topics => Set<Topic>();
    public DbSet<Question> Questions => Set<Question>();

    public DbSet<QuestionOption> QuestionOptions => Set<QuestionOption>();
    public DbSet<QuestionMatchPair> QuestionMatchPairs => Set<QuestionMatchPair>();
    public DbSet<QuestionBlank> QuestionBlanks => Set<QuestionBlank>();
    public DbSet<QuestionBlankAcceptedAnswer> QuestionBlankAcceptedAnswers
        => Set<QuestionBlankAcceptedAnswer>();

    public DbSet<QuestionTrueFalse> QuestionTrueFalseAnswers
        => Set<QuestionTrueFalse>();

    public DbSet<QuestionOrderingItem> QuestionOrderingItems
        => Set<QuestionOrderingItem>();

    public DbSet<QuestionSource> QuestionSources => Set<QuestionSource>();

    //EXAM
    public DbSet<Exam> Exams => Set<Exam>();
    public DbSet<ExamSection> ExamSections => Set<ExamSection>();
    public DbSet<ExamQuestion> ExamQuestions => Set<ExamQuestion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(GsiDbContext).Assembly);
    }
}
