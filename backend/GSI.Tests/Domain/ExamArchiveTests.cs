
using GSI.Domain.Common;
using GSI.Domain.Entities;
using GSI.Domain.Enums;
using GSI.Domain.Services;
using GSI.Domain.ValueObjects;

namespace GSI.Tests;

public class ExamArchiveTests
{
    [Fact]
    public void Archive_ShouldChangeStatusToArchived()
    {
        var exam = CreatePublishedExam();

        exam.Archive();

        Assert.Equal(ExamStatus.Archived, exam.Status);
    }

    [Fact]
    public void Archive_ShouldSetArchivedAt()
    {
        var exam = CreatePublishedExam();

        exam.Archive();

        Assert.NotNull(exam.ArchivedAt);
        Assert.True(exam.ArchivedAt <= DateTimeOffset.UtcNow);
    }

    [Fact]
    public void Archive_ShouldUpdateUpdatedAt()
    {
        var exam = CreatePublishedExam();
        var previousUpdatedAt = exam.UpdatedAt;

        exam.Archive();

        Assert.True(exam.UpdatedAt >= previousUpdatedAt);
    }

    [Fact]
    public void Archive_ShouldRejectDraftExam()
    {
        var exam = new Exam("Examen");

        Assert.Throws<DomainException>(() => exam.Archive());
    }

    [Fact]
    public void Archive_ShouldRejectAlreadyArchivedExam()
    {
        var exam = CreatePublishedExam();

        exam.Archive();

        Assert.Throws<DomainException>(() => exam.Archive());
    }

    [Fact]
    public void Archive_ShouldPreserveSectionsAndQuestions()
    {
        var exam = CreatePublishedExam();

        var sectionCount = exam.Sections.Count;
        var questionCount = exam.Questions.Count;

        exam.Archive();

        Assert.Equal(sectionCount, exam.Sections.Count);
        Assert.Equal(questionCount, exam.Questions.Count);
    }

    private static Exam CreatePublishedExam()
    {
        var exam = new Exam("Examen");
        var section = exam.AddSection("Sección 1");

        var question = new Question(
            Guid.NewGuid(),
            "¿Cuál es la respuesta correcta?",
            QuestionType.SingleChoice,
            QuestionDifficulty.Medium,
            QuestionSourceType.Manual);

        question.AddOption("Respuesta A", true, 0);
        question.AddOption("Respuesta B", false, 1);

        var questionForExam = new QuestionForExam(
            QuestionSnapshotFactory.Create(question));

        exam.AddQuestion(section.Id, questionForExam);
        exam.Publish();

        return exam;
    }
}
