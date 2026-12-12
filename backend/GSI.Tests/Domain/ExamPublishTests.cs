
using GSI.Domain.Common;
using GSI.Domain.Entities;
using GSI.Domain.Enums;
using GSI.Domain.Services;
using GSI.Domain.ValueObjects;

namespace GSI.Tests.Domain;

public class ExamPublishTests
{
    private static QuestionForExam CreateQuestionForExam(
        QuestionType type = QuestionType.SingleChoice)
    {
        var question = new Question(
            Guid.NewGuid(),
            "¿Cuál es la respuesta correcta?",
            type,
            QuestionDifficulty.Medium,
            QuestionSourceType.Manual);

        if (type == QuestionType.SingleChoice)
        {
            question.AddOption("Respuesta A", true, 0);
            question.AddOption("Respuesta B", false, 1);
        }
        else if (type == QuestionType.TrueFalse)
        {
            question.SetTrueFalseAnswer(true);
        }

        return new QuestionForExam(
            QuestionSnapshotFactory.Create(question));
    }

    private static Exam CreateExam(
        ExamQuestionMode mode = ExamQuestionMode.SingleChoiceOnly)
    {
        return new Exam(
            "Simulacro GSI A2",
            examQuestionMode: mode);
    }

    [Fact]
    public void Publish_WithValidStructure_ChangesStatusAndSetsDates()
    {
        var exam = CreateExam();
        var section = exam.AddSection("Bloque I");

        exam.AddQuestion(section.Id, CreateQuestionForExam());

        exam.Publish();

        Assert.Equal(ExamStatus.Published, exam.Status);
        Assert.NotNull(exam.PublishedAt);
        Assert.True(exam.PublishedAt <= DateTimeOffset.UtcNow);
        Assert.True(exam.UpdatedAt >= exam.PublishedAt);
    }

    [Fact]
    public void Publish_WithoutSections_ThrowsAndKeepsDraftStatus()
    {
        var exam = CreateExam();

        Assert.Throws<DomainException>(() => exam.Publish());

        Assert.Equal(ExamStatus.Draft, exam.Status);
        Assert.Null(exam.PublishedAt);
    }

    [Fact]
    public void Publish_WithEmptySection_ThrowsAndKeepsDraftStatus()
    {
        var exam = CreateExam();

        exam.AddSection("Bloque I");

        Assert.Throws<DomainException>(() => exam.Publish());

        Assert.Equal(ExamStatus.Draft, exam.Status);
        Assert.Null(exam.PublishedAt);
    }

    [Fact]
    public void Publish_WithOneEmptySectionAmongPopulatedSections_Throws()
    {
        var exam = CreateExam();

        var firstSection = exam.AddSection("Bloque I");

        exam.AddQuestion(
            firstSection.Id,
            CreateQuestionForExam());

        exam.AddSection("Bloque II");

        Assert.Throws<DomainException>(() => exam.Publish());

        Assert.Equal(ExamStatus.Draft, exam.Status);
        Assert.Null(exam.PublishedAt);
    }

    [Fact]
    public void Publish_WithMultiplePopulatedSections_Succeeds()
    {
        var exam = CreateExam();

        var firstSection = exam.AddSection("Bloque I");
        var secondSection = exam.AddSection("Bloque II");

        exam.AddQuestion(
            firstSection.Id,
            CreateQuestionForExam());

        exam.AddQuestion(
            secondSection.Id,
            CreateQuestionForExam());

        exam.Publish();

        Assert.Equal(ExamStatus.Published, exam.Status);
        Assert.NotNull(exam.PublishedAt);
    }

    [Fact]
    public void Publish_WhenCalledTwice_Throws()
    {
        var exam = CreateExam();
        var section = exam.AddSection("Bloque I");

        exam.AddQuestion(section.Id, CreateQuestionForExam());

        exam.Publish();

        Assert.Throws<DomainException>(() => exam.Publish());
    }

    [Fact]
    public void Publish_WithMixedModeAndTrueFalseQuestion_Succeeds()
    {
        var exam = CreateExam(ExamQuestionMode.Mixed);
        var section = exam.AddSection("Bloque I");

        exam.AddQuestion(
            section.Id,
            CreateQuestionForExam(QuestionType.TrueFalse));

        exam.Publish();

        Assert.Equal(ExamStatus.Published, exam.Status);
    }

    [Fact]
    public void Publish_WithIncompatibleQuestionType_ThrowsAndKeepsDraftStatus()
    {
        var exam = CreateExam(ExamQuestionMode.SingleChoiceOnly);
        var section = exam.AddSection("Bloque I");

        exam.AddQuestion(
            section.Id,
            CreateQuestionForExam());

        // El examen ya tiene una pregunta compatible.
        // La pregunta TrueFalse no podrá añadirse mediante AddQuestion.
        Assert.Throws<DomainException>(
            () => exam.AddQuestion(
                section.Id,
                CreateQuestionForExam(QuestionType.TrueFalse)));

        Assert.Equal(ExamStatus.Draft, exam.Status);
        Assert.Null(exam.PublishedAt);
    }

    [Fact]
    public void Publish_ShouldPreserveExamComposition()
    {
        var exam = CreateExam();
        var section = exam.AddSection("Bloque I");

        exam.AddQuestion(section.Id, CreateQuestionForExam());

        var sectionId = section.Id;
        var questionId = exam.Questions.Single().Id;
        var snapshotQuestionId = exam.Questions.Single().Snapshot.QuestionId;

        exam.Publish();

        Assert.Single(exam.Sections);
        Assert.Single(exam.Questions);
        Assert.Equal(sectionId, exam.Questions.Single().ExamSectionId);
        Assert.Equal(questionId, exam.Questions.Single().Id);
        Assert.Equal(snapshotQuestionId, exam.Questions.Single().Snapshot.QuestionId);
    }
}
