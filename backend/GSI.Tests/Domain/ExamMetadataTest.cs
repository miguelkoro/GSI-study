
using GSI.Domain.Entities;
using GSI.Domain.Enums;
using GSI.Domain.Services;
using GSI.Domain.ValueObjects;
using GSI.Domain.Common;

namespace GSI.Tests;

public class ExamMetadataTests
{
    [Fact]
    public void UpdateMetadata_ShouldUpdateTitleAndDescription()
    {
        var exam = new Exam("Título original", "Descripción original");

        exam.UpdateMetadata("Nuevo título", "Nueva descripción");

        Assert.Equal("Nuevo título", exam.Title);
        Assert.Equal("Nueva descripción", exam.Description);
    }

    [Fact]
    public void UpdateMetadata_ShouldNormalizeEmptyDescriptionToNull()
    {
        var exam = new Exam("Examen", "Descripción original");

        exam.UpdateMetadata("Nuevo título", "   ");

        Assert.Equal("Nuevo título", exam.Title);
        Assert.Null(exam.Description);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void UpdateMetadata_ShouldRejectEmptyTitle(string? title)
    {
        var exam = new Exam("Examen");

        Assert.Throws<DomainException>(
            () => exam.UpdateMetadata(title!));
    }

    [Fact]
    public void UpdateMetadata_ShouldWorkWhenExamIsPublished()
    {
        var exam = CreatePublishedExam();

        exam.UpdateMetadata("Título actualizado", "Descripción actualizada");

        Assert.Equal("Título actualizado", exam.Title);
        Assert.Equal("Descripción actualizada", exam.Description);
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
