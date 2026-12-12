
using GSI.Domain.Common;
using GSI.Domain.Entities;
using GSI.Domain.Enums;
using GSI.Domain.Services;
using GSI.Domain.ValueObjects;

namespace GSI.Tests.Domain;

public class ExamQuestionTests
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
        }else if (type == QuestionType.TrueFalse)
        {
            question.SetTrueFalseAnswer(true);
        }

        return new QuestionForExam(
            QuestionSnapshotFactory.Create(question));
    }

    private static Exam CreateExam()
    {
        return new Exam("Simulacro GSI A2");
    }

    [Fact]
    public void AddQuestion_ValidData_AddsQuestionToSection()
    {
        var exam = CreateExam();
        var section = exam.AddSection("Bloque I");
        var questionForExam = CreateQuestionForExam();

        var examQuestion = exam.AddQuestion(
            section.Id,
            questionForExam);

        Assert.NotEqual(Guid.Empty, examQuestion.Id);
        Assert.Equal(exam.Id, examQuestion.ExamId);
        Assert.Equal(section.Id, examQuestion.ExamSectionId);
        Assert.Equal(
            questionForExam.Snapshot.QuestionId,
            examQuestion.QuestionId);
        Assert.Equal(0, examQuestion.Position);
        Assert.Same(questionForExam.Snapshot, examQuestion.Snapshot);
        Assert.Single(exam.Questions);
    }

    [Fact]
    public void AddQuestion_UsesExamDefaultScoring()
    {
        var exam = new Exam(
            "Simulacro",
            defaultCorrectPoints: 2m,
            defaultIncorrectPoints: 0.5m,
            defaultUnansweredPoints: 0.25m,
            defaultPartialScoringEnabled: true);

        var section = exam.AddSection("Bloque I");

        var examQuestion = exam.AddQuestion(
            section.Id,
            CreateQuestionForExam());

        Assert.Equal(2m, examQuestion.CorrectPoints);
        Assert.Equal(0.5m, examQuestion.IncorrectPoints);
        Assert.Equal(0.25m, examQuestion.UnansweredPoints);
        Assert.True(examQuestion.PartialScoringEnabled);
    }

    [Fact]
    public void AddQuestion_WithoutPosition_AddsAtEnd()
    {
        var exam = CreateExam();
        var section = exam.AddSection("Bloque I");

        var first = exam.AddQuestion(
            section.Id,
            CreateQuestionForExam());

        var second = exam.AddQuestion(
            section.Id,
            CreateQuestionForExam());

        Assert.Equal(0, first.Position);
        Assert.Equal(1, second.Position);
    }

    [Fact]
    public void AddQuestion_AtExistingPosition_ShiftsOtherQuestions()
    {
        var exam = CreateExam();
        var section = exam.AddSection("Bloque I");

        var first = exam.AddQuestion(
            section.Id,
            CreateQuestionForExam());

        var second = exam.AddQuestion(
            section.Id,
            CreateQuestionForExam());

        var inserted = exam.AddQuestion(
            section.Id,
            CreateQuestionForExam(),
            1);

        Assert.Equal(0, first.Position);
        Assert.Equal(1, inserted.Position);
        Assert.Equal(2, second.Position);
    }

    [Fact]
    public void AddQuestion_DuplicateQuestion_ThrowsDomainException()
    {
        var exam = CreateExam();
        var section = exam.AddSection("Bloque I");
        var question = CreateQuestionForExam();

        exam.AddQuestion(section.Id, question);

        Assert.Throws<DomainException>(
            () => exam.AddQuestion(section.Id, question));
    }

    [Fact]
    public void AddQuestion_DuplicateAcrossSections_ThrowsDomainException()
    {
        var exam = CreateExam();
        var firstSection = exam.AddSection("Bloque I");
        var secondSection = exam.AddSection("Bloque II");
        var question = CreateQuestionForExam();

        exam.AddQuestion(firstSection.Id, question);

        Assert.Throws<DomainException>(
            () => exam.AddQuestion(secondSection.Id, question));
    }

    [Fact]
    public void AddQuestion_IncompatibleType_ThrowsDomainException()
    {
        var exam = CreateExam();
        var section = exam.AddSection("Bloque I");

        Assert.Throws<DomainException>(
            () => exam.AddQuestion(
                section.Id,
                CreateQuestionForExam(QuestionType.TrueFalse)));
    }

    [Fact]
    public void AddQuestion_InvalidSection_ThrowsDomainException()
    {
        var exam = CreateExam();

        Assert.Throws<DomainException>(
            () => exam.AddQuestion(
                Guid.NewGuid(),
                CreateQuestionForExam()));
    }

    [Fact]
    public void AddQuestion_InvalidPosition_ThrowsDomainException()
    {
        var exam = CreateExam();
        var section = exam.AddSection("Bloque I");

        Assert.Throws<DomainException>(
            () => exam.AddQuestion(
                section.Id,
                CreateQuestionForExam(),
                -1));

        Assert.Throws<DomainException>(
            () => exam.AddQuestion(
                section.Id,
                CreateQuestionForExam(),
                1));
    }

    [Fact]
    public void UpdateQuestionScoring_ValidData_UpdatesScoring()
    {
        var exam = CreateExam();
        var section = exam.AddSection("Bloque I");

        var question = exam.AddQuestion(
            section.Id,
            CreateQuestionForExam());

        exam.UpdateQuestionScoring(
            question.Id,
            2m,
            0.5m,
            0m,
            true);

        Assert.Equal(2m, question.CorrectPoints);
        Assert.Equal(0.5m, question.IncorrectPoints);
        Assert.Equal(0m, question.UnansweredPoints);
        Assert.True(question.PartialScoringEnabled);
    }

    [Fact]
    public void UpdateQuestionScoring_InvalidCorrectPoints_ThrowsDomainException()
    {
        var exam = CreateExam();
        var section = exam.AddSection("Bloque I");

        var question = exam.AddQuestion(
            section.Id,
            CreateQuestionForExam());

        Assert.Throws<DomainException>(
            () => exam.UpdateQuestionScoring(
                question.Id,
                0m,
                0.5m,
                0m,
                false));
    }

    [Theory]
    [InlineData(-1)]
    public void UpdateQuestionScoring_NegativePoints_ThrowsDomainException(
        decimal points)
    {
        var exam = CreateExam();
        var section = exam.AddSection("Bloque I");

        var question = exam.AddQuestion(
            section.Id,
            CreateQuestionForExam());

        Assert.Throws<DomainException>(
            () => exam.UpdateQuestionScoring(
                question.Id,
                1m,
                points,
                0m,
                false));

        Assert.Throws<DomainException>(
            () => exam.UpdateQuestionScoring(
                question.Id,
                1m,
                0m,
                points,
                false));
    }

    [Fact]
    public void UpdateQuestionScoring_InvalidQuestionId_ThrowsDomainException()
    {
        var exam = CreateExam();

        Assert.Throws<DomainException>(
            () => exam.UpdateQuestionScoring(
                Guid.NewGuid(),
                1m,
                0m,
                0m,
                false));
    }

    [Fact]
    public void RemoveQuestion_RemovesQuestionAndReindexesSection()
    {
        var exam = CreateExam();
        var section = exam.AddSection("Bloque I");

        exam.AddQuestion(section.Id, CreateQuestionForExam());

        var second = exam.AddQuestion(
            section.Id,
            CreateQuestionForExam());

        exam.RemoveQuestion(second.Id);

        Assert.Single(exam.Questions);
        Assert.Equal(0, exam.Questions.Single().Position);
    }

    [Fact]
    public void RemoveQuestion_AllowsAddingSameQuestionAgain()
    {
        var exam = CreateExam();
        var section = exam.AddSection("Bloque I");
        var question = CreateQuestionForExam();

        var original = exam.AddQuestion(section.Id, question);

        exam.RemoveQuestion(original.Id);

        var replacement = exam.AddQuestion(section.Id, question);

        Assert.Equal(question.Snapshot.QuestionId, replacement.QuestionId);
        Assert.Single(exam.Questions);
    }

    [Fact]
    public void RemoveQuestion_InvalidId_ThrowsDomainException()
    {
        var exam = CreateExam();

        Assert.Throws<DomainException>(
            () => exam.RemoveQuestion(Guid.NewGuid()));
    }

    [Fact]
    public void MoveQuestion_WithinSection_ReordersQuestions()
    {
        var exam = CreateExam();
        var section = exam.AddSection("Bloque I");

        var first = exam.AddQuestion(
            section.Id,
            CreateQuestionForExam());

        var second = exam.AddQuestion(
            section.Id,
            CreateQuestionForExam());

        var third = exam.AddQuestion(
            section.Id,
            CreateQuestionForExam());

        exam.MoveQuestion(first.Id, section.Id, 2);

        Assert.Equal(0, second.Position);
        Assert.Equal(1, third.Position);
        Assert.Equal(2, first.Position);
    }

    [Fact]
    public void MoveQuestion_ToAnotherSection_PreservesIdentityAndSnapshot()
    {
        var exam = CreateExam();

        var firstSection = exam.AddSection("Bloque I");
        var secondSection = exam.AddSection("Bloque II");

        var question = exam.AddQuestion(
            firstSection.Id,
            CreateQuestionForExam());

        var originalId = question.Id;
        var originalQuestionId = question.QuestionId;
        var originalSnapshot = question.Snapshot;

        exam.MoveQuestion(question.Id, secondSection.Id, 0);

        Assert.Equal(originalId, question.Id);
        Assert.Equal(originalQuestionId, question.QuestionId);
        Assert.Same(originalSnapshot, question.Snapshot);
        Assert.Equal(secondSection.Id, question.ExamSectionId);
        Assert.Equal(0, question.Position);
    }

    [Fact]
    public void MoveQuestion_ToAnotherSection_ReindexesSourceSection()
    {
        var exam = CreateExam();

        var firstSection = exam.AddSection("Bloque I");
        var secondSection = exam.AddSection("Bloque II");

        var first = exam.AddQuestion(
            firstSection.Id,
            CreateQuestionForExam());

        var second = exam.AddQuestion(
            firstSection.Id,
            CreateQuestionForExam());

        exam.MoveQuestion(second.Id, secondSection.Id, 0);

        Assert.Equal(0, first.Position);
        Assert.Equal(secondSection.Id, second.ExamSectionId);
    }

    [Fact]
    public void MoveQuestion_ToInvalidPosition_ThrowsDomainException()
    {
        var exam = CreateExam();
        var section = exam.AddSection("Bloque I");

        var question = exam.AddQuestion(
            section.Id,
            CreateQuestionForExam());

        Assert.Throws<DomainException>(
            () => exam.MoveQuestion(question.Id, section.Id, 1));

        Assert.Throws<DomainException>(
            () => exam.MoveQuestion(question.Id, section.Id, -1));
    }

    [Fact]
    public void RemoveSection_WithQuestions_ThrowsDomainException()
    {
        var exam = CreateExam();
        var section = exam.AddSection("Bloque I");

        exam.AddQuestion(section.Id, CreateQuestionForExam());

        Assert.Throws<DomainException>(
            () => exam.RemoveSection(section.Id));
    }

    [Fact]
    public void AddQuestion_AfterPublishing_ThrowsDomainException()
    {
        var exam = CreateExam();
        var section = exam.AddSection("Bloque I");

        exam.AddQuestion(section.Id, CreateQuestionForExam());
        exam.Publish();

        Assert.Throws<DomainException>(
            () => exam.AddQuestion(
                section.Id,
                CreateQuestionForExam()));
    }

    [Fact]
    public void RemoveQuestion_AfterPublishing_ThrowsDomainException()
    {
        var exam = CreateExam();
        var section = exam.AddSection("Bloque I");

        var question = exam.AddQuestion(
            section.Id,
            CreateQuestionForExam());

        exam.Publish();

        Assert.Throws<DomainException>(
            () => exam.RemoveQuestion(question.Id));
    }

    [Fact]
    public void MoveQuestion_AfterPublishing_ThrowsDomainException()
    {
        var exam = CreateExam();
        var firstSection = exam.AddSection("Bloque I");
        var secondSection = exam.AddSection("Bloque II");

        var first = exam.AddQuestion(
            firstSection.Id,
            CreateQuestionForExam());

        exam.AddQuestion(
            secondSection.Id,
            CreateQuestionForExam());

        exam.Publish();

        Assert.Throws<DomainException>(
            () => exam.MoveQuestion(first.Id, secondSection.Id, 0));
    }

    [Fact]
    public void UpdateQuestionScoring_AfterPublishing_ThrowsDomainException()
    {
        var exam = CreateExam();
        var section = exam.AddSection("Bloque I");

        var question = exam.AddQuestion(
            section.Id,
            CreateQuestionForExam());

        exam.Publish();

        Assert.Throws<DomainException>(
            () => exam.UpdateQuestionScoring(
                question.Id,
                2m,
                0.5m,
                0m,
                true));
    }
}
