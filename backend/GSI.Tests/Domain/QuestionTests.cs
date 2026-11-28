using GSI.Domain.Common;
using GSI.Domain.Entities;
using GSI.Domain.Enums;

namespace GSI.Tests.Domain;

public class QuestionTests
{
    [Fact]
    public void Constructor_WithValidData_CreatesQuestion()
    {
        // Arrange
        var topicId = Guid.NewGuid();

        // Act
        var question = new Question(
            topicId,
            "  ¿Qué protocolo utiliza TCP?  ",
            QuestionType.SingleChoice,
            QuestionDifficulty.Medium,
            QuestionSourceType.Manual);

        // Assert
        Assert.NotEqual(Guid.Empty, question.Id);
        Assert.Equal(topicId, question.TopicId);
        Assert.Equal("¿Qué protocolo utiliza TCP?", question.Statement);
        Assert.Equal(QuestionType.SingleChoice, question.Type);
        Assert.Equal(QuestionDifficulty.Medium, question.Difficulty);
        Assert.Equal(QuestionSourceType.Manual, question.SourceType);
        Assert.Equal(QuestionStatus.Draft, question.Status);
        Assert.Equal(1.0m, question.DefaultPoints);
        Assert.Equal(question.CreatedAt, question.UpdatedAt);
    }

    [Fact]
    public void Constructor_WithEmptyTopicId_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            new Question(
                Guid.Empty,
                "Enunciado de prueba",
                QuestionType.SingleChoice,
                QuestionDifficulty.Easy,
                QuestionSourceType.Manual));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithEmptyStatement_ThrowsDomainException(
        string statement)
    {
        Assert.Throws<DomainException>(() =>
            new Question(
                Guid.NewGuid(),
                statement,
                QuestionType.SingleChoice,
                QuestionDifficulty.Easy,
                QuestionSourceType.Manual));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_WithInvalidPoints_ThrowsDomainException(
        decimal points)
    {
        Assert.Throws<DomainException>(() =>
            new Question(
                Guid.NewGuid(),
                "Enunciado de prueba",
                QuestionType.SingleChoice,
                QuestionDifficulty.Easy,
                QuestionSourceType.Manual,
                points));
    }

    [Fact]
    public void Constructor_WithInvalidQuestionType_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            new Question(
                Guid.NewGuid(),
                "Enunciado de prueba",
                (QuestionType)999,
                QuestionDifficulty.Easy,
                QuestionSourceType.Manual));
    }

    [Fact]
    public void RequestReview_WhenDraft_ChangesStatusToPendingReview()
    {
        var question = CreateQuestion();

        question.RequestReview();

        Assert.Equal(QuestionStatus.PendingReview, question.Status);
    }

    [Fact]
    public void Approve_WhenPendingReview_ChangesStatusToApproved()
    {
        var question = CreateQuestion();
        question.AddOption("Opción correcta", true, 0);
        question.AddOption("Opción incorrecta", false, 1);

        question.RequestReview();
        question.Approve();

        Assert.Equal(QuestionStatus.Approved, question.Status);
    }

    [Fact]
    public void Approve_WhenDraft_ThrowsDomainException()
    {
        var question = CreateQuestion();

        Assert.Throws<DomainException>(() => question.Approve());
    }

    [Fact]
    public void ReturnToDraft_WhenApproved_ChangesStatusToDraft()
    {
        var question = CreateQuestion();
        question.AddOption("Opción correcta", true, 0);
        question.AddOption("Opción incorrecta", false, 1);

        question.RequestReview();
        question.Approve();
        question.ReturnToDraft();

        Assert.Equal(QuestionStatus.Draft, question.Status);
    }

    [Fact]
    public void Archive_WhenApproved_ChangesStatusToArchived()
    {
        var question = CreateQuestion();
        question.AddOption("Opción correcta", true, 0);
        question.AddOption("Opción incorrecta", false, 1);

        question.RequestReview();
        question.Approve();
        question.Archive();

        Assert.Equal(QuestionStatus.Archived, question.Status);
    }

    [Fact]
    public void RestoreFromArchive_WhenArchived_ChangesStatusToDraft()
    {
        var question = CreateQuestion();
        question.AddOption("Opción correcta", true, 0);
        question.AddOption("Opción incorrecta", false, 1);

        question.RequestReview();
        question.Approve();
        question.Archive();
        question.RestoreFromArchive();

        Assert.Equal(QuestionStatus.Draft, question.Status);
    }

    [Fact]
    public void Archive_WhenDraft_ThrowsDomainException()
    {
        var question = CreateQuestion();

        Assert.Throws<DomainException>(() => question.Archive());
    }

    private static Question CreateQuestion()
    {
        return new Question(
            Guid.NewGuid(),
            "Pregunta de prueba",
            QuestionType.SingleChoice,
            QuestionDifficulty.Medium,
            QuestionSourceType.Manual);
    }
}