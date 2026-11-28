
using GSI.Domain.Common;
using GSI.Domain.Entities;
using GSI.Domain.Enums;
using GSI.Domain.Validators;

namespace GSI.Tests.Domain;

public class QuestionCompositionTests
{
    private static Question CreateQuestion(QuestionType type)
    {
        return new Question(
            Guid.NewGuid(),
            "Pregunta de prueba",
            type,
            QuestionDifficulty.Medium,
            QuestionSourceType.Manual);
    }

    [Fact]
    public void AddOption_SingleChoice_AddsOption()
    {
        var question = CreateQuestion(QuestionType.SingleChoice);

        question.AddOption("Opción A", true, 0);
        question.AddOption("Opción B", false, 1);

        Assert.Equal(2, question.Options.Count);
    }

    [Fact]
    public void AddOption_MultipleChoice_AddsOptions()
    {
        var question = CreateQuestion(QuestionType.MultipleChoice);

        question.AddOption("Opción A", true, 0);
        question.AddOption("Opción B", true, 1);
        question.AddOption("Opción C", false, 2);

        Assert.Equal(3, question.Options.Count);
    }

    [Fact]
    public void AddOption_WrongQuestionType_ThrowsDomainException()
    {
        var question = CreateQuestion(QuestionType.Matching);

        Assert.Throws<DomainException>(() =>
            question.AddOption("Opción A", true, 0));
    }

    [Fact]
    public void AddMatchPair_Matching_AddsPair()
    {
        var question = CreateQuestion(QuestionType.Matching);

        question.AddMatchPair("HTTP", "Protocolo web", 0);
        question.AddMatchPair("DNS", "Resolución de nombres", 1);

        Assert.Equal(2, question.MatchPairs.Count);
    }

    [Fact]
    public void AddBlank_FillInTheBlanks_AddsBlank()
    {
        var question = CreateQuestion(QuestionType.FillInTheBlanks);

        var blank = question.AddBlank(0, "Protocolo");

        blank.AddAcceptedAnswer("TCP");

        Assert.Single(question.Blanks);
        Assert.Single(blank.AcceptedAnswers);
    }

    [Fact]
    public void SetTrueFalseAnswer_TrueFalse_ConfiguresAnswer()
    {
        var question = CreateQuestion(QuestionType.TrueFalse);

        question.SetTrueFalseAnswer(true);

        Assert.NotNull(question.TrueFalse);
        Assert.True(question.TrueFalse.CorrectAnswer);
    }

    [Fact]
    public void SetTrueFalseAnswer_WhenAlreadyConfigured_ThrowsDomainException()
    {
        var question = CreateQuestion(QuestionType.TrueFalse);

        question.SetTrueFalseAnswer(true);

        Assert.Throws<DomainException>(() =>
            question.SetTrueFalseAnswer(false));
    }

    [Fact]
    public void AddOrderingItem_Ordering_AddsItems()
    {
        var question = CreateQuestion(QuestionType.Ordering);

        question.AddOrderingItem("Primero", 0);
        question.AddOrderingItem("Segundo", 1);

        Assert.Equal(2, question.OrderingItems.Count);
    }

    [Fact]
    public void AddOption_WhenQuestionIsNotDraft_ThrowsDomainException()
    {
        var question = CreateQuestion(QuestionType.SingleChoice);

        question.RequestReview();

        Assert.Throws<DomainException>(() =>
            question.AddOption("Opción A", true, 0));
    }

    [Fact]
    public void Validate_ValidSingleChoice_DoesNotThrow()
    {
        var question = CreateQuestion(QuestionType.SingleChoice);

        question.AddOption("Correcta", true, 0);
        question.AddOption("Incorrecta", false, 1);

        QuestionStructureValidator.Validate(question);
    }

    [Fact]
    public void Validate_InvalidSingleChoice_ThrowsException()
    {
        var question = CreateQuestion(QuestionType.SingleChoice);

        question.AddOption("Opción A", true, 0);
        question.AddOption("Opción B", true, 1);

        Assert.Throws<InvalidOperationException>(() =>
            QuestionStructureValidator.Validate(question));
    }

    [Fact]
    public void Validate_ValidMultipleChoice_DoesNotThrow()
    {
        var question = CreateQuestion(QuestionType.MultipleChoice);

        question.AddOption("Correcta A", true, 0);
        question.AddOption("Correcta B", true, 1);
        question.AddOption("Incorrecta", false, 2);

        QuestionStructureValidator.Validate(question);
    }

    [Fact]
    public void Validate_ValidMatching_DoesNotThrow()
    {
        var question = CreateQuestion(QuestionType.Matching);

        question.AddMatchPair("HTTP", "Protocolo web", 0);
        question.AddMatchPair("DNS", "Resolución de nombres", 1);

        QuestionStructureValidator.Validate(question);
    }

    [Fact]
    public void Validate_ValidFillInTheBlanks_DoesNotThrow()
    {
        var question = CreateQuestion(QuestionType.FillInTheBlanks);

        var blank = question.AddBlank(0);
        blank.AddAcceptedAnswer("TCP");

        QuestionStructureValidator.Validate(question);
    }

    [Fact]
    public void Validate_FillInTheBlanksWithoutAcceptedAnswers_ThrowsException()
    {
        var question = CreateQuestion(QuestionType.FillInTheBlanks);

        question.AddBlank(0);

        Assert.Throws<InvalidOperationException>(() =>
            QuestionStructureValidator.Validate(question));
    }

    [Fact]
    public void Validate_ValidTrueFalse_DoesNotThrow()
    {
        var question = CreateQuestion(QuestionType.TrueFalse);

        question.SetTrueFalseAnswer(true);

        QuestionStructureValidator.Validate(question);
    }

    [Fact]
    public void Validate_ValidOrdering_DoesNotThrow()
    {
        var question = CreateQuestion(QuestionType.Ordering);

        question.AddOrderingItem("Primero", 0);
        question.AddOrderingItem("Segundo", 1);
        question.AddOrderingItem("Tercero", 2);

        QuestionStructureValidator.Validate(question);
    }

    [Fact]
    public void Validate_OrderingWithRepeatedPositions_ThrowsException()
    {
        var question = CreateQuestion(QuestionType.Ordering);

        question.AddOrderingItem("Primero", 0);
        question.AddOrderingItem("Segundo", 0);

        Assert.Throws<InvalidOperationException>(() =>
            QuestionStructureValidator.Validate(question));
    }

    [Fact]
    public void Approve_ValidQuestion_ChangesStatusToApproved()
    {
        var question = CreateQuestion(QuestionType.SingleChoice);

        question.AddOption("Correcta", true, 0);
        question.AddOption("Incorrecta", false, 1);

        question.RequestReview();
        question.Approve();

        Assert.Equal(QuestionStatus.Approved, question.Status);
    }

    [Fact]
    public void Approve_InvalidQuestion_ThrowsAndKeepsPendingReviewStatus()
    {
        var question = CreateQuestion(QuestionType.SingleChoice);

        question.RequestReview();

        Assert.Throws<InvalidOperationException>(() =>
            question.Approve());

        Assert.Equal(QuestionStatus.PendingReview, question.Status);
    }
    
    [Fact]
    public void Validate_SingleChoiceWithRepeatedPositions_ThrowsException()
    {
        var question = CreateQuestion(QuestionType.SingleChoice);

        question.AddOption("Correcta", true, 0);
        question.AddOption("Incorrecta", false, 0);

        Assert.Throws<InvalidOperationException>(() =>
            QuestionStructureValidator.Validate(question));
    }

    [Fact]
    public void Validate_MatchingWithRepeatedPositions_ThrowsException()
    {
        var question = CreateQuestion(QuestionType.Matching);

        question.AddMatchPair("HTTP", "Protocolo web", 0);
        question.AddMatchPair("DNS", "Resolución de nombres", 0);

        Assert.Throws<InvalidOperationException>(() =>
            QuestionStructureValidator.Validate(question));
    }

    [Fact]
    public void Validate_BlanksWithRepeatedPositions_ThrowsException()
    {
        var question = CreateQuestion(QuestionType.FillInTheBlanks);

        var firstBlank = question.AddBlank(0);
        firstBlank.AddAcceptedAnswer("TCP");

        var secondBlank = question.AddBlank(0);
        secondBlank.AddAcceptedAnswer("UDP");

        Assert.Throws<InvalidOperationException>(() =>
            QuestionStructureValidator.Validate(question));
    }
}
