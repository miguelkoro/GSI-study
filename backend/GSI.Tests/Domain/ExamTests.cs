
using GSI.Domain.Common;
using GSI.Domain.Entities;
using GSI.Domain.Enums;

namespace GSI.Tests.Domain;

public class ExamTests
{
    [Fact]
    public void Constructor_ValidData_CreatesDraftExam()
    {
        var exam = new Exam("Simulacro GSI A2");

        Assert.NotEqual(Guid.Empty, exam.Id);
        Assert.Equal("Simulacro GSI A2", exam.Title);
        Assert.Null(exam.Description);
        Assert.Equal(ExamStatus.Draft, exam.Status);
        Assert.Equal(
            ExamQuestionMode.SingleChoiceOnly,
            exam.ExamQuestionMode);
        Assert.Equal(
            CorrectionMode.OnSubmission,
            exam.CorrectionMode);
        Assert.Null(exam.TimeLimitMinutes);
        Assert.Null(exam.MaxAttempts);
        Assert.Equal(1.0m, exam.DefaultCorrectPoints);
        Assert.Equal(0.333333m, exam.DefaultIncorrectPoints);
        Assert.Equal(0m, exam.DefaultUnansweredPoints);
        Assert.False(exam.DefaultPartialScoringEnabled);
        Assert.Null(exam.PublishedAt);
        Assert.Null(exam.ArchivedAt);
        Assert.Equal(exam.CreatedAt, exam.UpdatedAt);
    }

    [Fact]
    public void Constructor_ValidData_NormalizesText()
    {
        var exam = new Exam(
            "  Simulacro GSI A2  ",
            "  Descripción del examen  ");

        Assert.Equal("Simulacro GSI A2", exam.Title);
        Assert.Equal("Descripción del examen", exam.Description);
    }

    [Fact]
    public void Constructor_EmptyDescription_NormalizesToNull()
    {
        var exam = new Exam(
            "Simulacro GSI A2",
            "   ");

        Assert.Null(exam.Description);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidTitle_ThrowsDomainException(
        string? title)
    {
        Assert.Throws<DomainException>(
            () => new Exam(title!));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_InvalidTimeLimit_ThrowsDomainException(
        int timeLimit)
    {
        Assert.Throws<DomainException>(
            () => new Exam(
                "Simulacro",
                timeLimitMinutes: timeLimit));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_InvalidMaxAttempts_ThrowsDomainException(
        int maxAttempts)
    {
        Assert.Throws<DomainException>(
            () => new Exam(
                "Simulacro",
                maxAttempts: maxAttempts));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_InvalidCorrectPoints_ThrowsDomainException(
        decimal points)
    {
        Assert.Throws<DomainException>(
            () => new Exam(
                "Simulacro",
                defaultCorrectPoints: points));
    }

    [Theory]
    [InlineData(-1)]
    public void Constructor_NegativeIncorrectPoints_ThrowsDomainException(
        decimal points)
    {
        Assert.Throws<DomainException>(
            () => new Exam(
                "Simulacro",
                defaultIncorrectPoints: points));
    }

    [Theory]
    [InlineData(-1)]
    public void Constructor_NegativeUnansweredPoints_ThrowsDomainException(
        decimal points)
    {
        Assert.Throws<DomainException>(
            () => new Exam(
                "Simulacro",
                defaultUnansweredPoints: points));
    }

    [Fact]
    public void Constructor_MixedWithImmediateCorrection_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(
            () => new Exam(
                "Simulacro",
                examQuestionMode: ExamQuestionMode.Mixed,
                correctionMode: CorrectionMode.Immediate));
    }

    [Fact]
    public void Constructor_MixedWithOnSubmissionCorrection_CreatesExam()
    {
        var exam = new Exam(
            "Simulacro mixto",
            examQuestionMode: ExamQuestionMode.Mixed,
            correctionMode: CorrectionMode.OnSubmission);

        Assert.Equal(ExamQuestionMode.Mixed, exam.ExamQuestionMode);
        Assert.Equal(
            CorrectionMode.OnSubmission,
            exam.CorrectionMode);
    }

    [Fact]
    public void Constructor_SingleChoiceWithImmediateCorrection_CreatesExam()
    {
        var exam = new Exam(
            "Simulacro de selección única",
            examQuestionMode: ExamQuestionMode.SingleChoiceOnly,
            correctionMode: CorrectionMode.Immediate);

        Assert.Equal(
            ExamQuestionMode.SingleChoiceOnly,
            exam.ExamQuestionMode);
        Assert.Equal(CorrectionMode.Immediate, exam.CorrectionMode);
    }

    [Fact]
    public void Constructor_InvalidQuestionMode_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(
            () => new Exam(
                "Simulacro",
                examQuestionMode: (ExamQuestionMode)999));
    }

    [Fact]
    public void Constructor_InvalidCorrectionMode_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(
            () => new Exam(
                "Simulacro",
                correctionMode: (CorrectionMode)999));
    }

    [Fact]
    public void Constructor_ZeroIncorrectAndUnansweredPoints_CreatesExam()
    {
        var exam = new Exam(
            "Simulacro",
            defaultIncorrectPoints: 0m,
            defaultUnansweredPoints: 0m);

        Assert.Equal(0m, exam.DefaultIncorrectPoints);
        Assert.Equal(0m, exam.DefaultUnansweredPoints);
    }
}
