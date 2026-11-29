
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
        question.AddAcceptedAnswer(blank.Id, "TCP");

        Assert.Single(question.Blanks);
        Assert.Single(blank.AcceptedAnswers);
    }

    [Fact]
    public void AddAcceptedAnswer_WrongQuestionType_ThrowsDomainException()
    {
        var question = CreateQuestion(QuestionType.SingleChoice);

        Assert.Throws<DomainException>(() =>
            question.AddAcceptedAnswer(Guid.NewGuid(), "TCP"));
    }

    [Fact]
    public void AddAcceptedAnswer_BlankDoesNotBelongToQuestion_ThrowsDomainException()
    {
        var question = CreateQuestion(QuestionType.FillInTheBlanks);

        Assert.Throws<DomainException>(() =>
            question.AddAcceptedAnswer(Guid.NewGuid(), "TCP"));
    }

    [Fact]
    public void AddAcceptedAnswer_WhenQuestionIsNotDraft_ThrowsDomainException()
    {
        var question = CreateQuestion(QuestionType.FillInTheBlanks);

        var blank = question.AddBlank(0);
        question.AddAcceptedAnswer(blank.Id, "TCP");

        question.RequestReview();
        question.Approve();

        Assert.Throws<DomainException>(() =>
            question.AddAcceptedAnswer(blank.Id, "UDP"));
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
    public void Validate_InvalidSingleChoice_ThrowsDomainException()
    {
        var question = CreateQuestion(QuestionType.SingleChoice);

        question.AddOption("Opción A", true, 0);
        question.AddOption("Opción B", true, 1);

        Assert.Throws<DomainException>(() =>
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
        question.AddAcceptedAnswer(blank.Id, "TCP");

        QuestionStructureValidator.Validate(question);
    }

    [Fact]
    public void Validate_FillInTheBlanksWithoutAcceptedAnswers_ThrowsDomainException()
    {
        var question = CreateQuestion(QuestionType.FillInTheBlanks);

        question.AddBlank(0);

        Assert.Throws<DomainException>(() =>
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
    public void Validate_OrderingWithRepeatedPositions_ThrowsDomainException()
    {
        var question = CreateQuestion(QuestionType.Ordering);

        question.AddOrderingItem("Primero", 0);
        question.AddOrderingItem("Segundo", 0);

        Assert.Throws<DomainException>(() =>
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

        Assert.Throws<DomainException>(() =>
            question.Approve());

        Assert.Equal(QuestionStatus.PendingReview, question.Status);
    }

    [Fact]
    public void Validate_SingleChoiceWithRepeatedPositions_ThrowsDomainException()
    {
        var question = CreateQuestion(QuestionType.SingleChoice);

        question.AddOption("Correcta", true, 0);
        question.AddOption("Incorrecta", false, 0);

        Assert.Throws<DomainException>(() =>
            QuestionStructureValidator.Validate(question));
    }

    [Fact]
    public void Validate_MatchingWithRepeatedPositions_ThrowsDomainException()
    {
        var question = CreateQuestion(QuestionType.Matching);

        question.AddMatchPair("HTTP", "Protocolo web", 0);
        question.AddMatchPair("DNS", "Resolución de nombres", 0);

        Assert.Throws<DomainException>(() =>
            QuestionStructureValidator.Validate(question));
    }

    [Fact]
    public void Validate_BlanksWithRepeatedPositions_ThrowsDomainException()
    {
        var question = CreateQuestion(QuestionType.FillInTheBlanks);

        var firstBlank = question.AddBlank(0);
        question.AddAcceptedAnswer(firstBlank.Id, "TCP");

        var secondBlank = question.AddBlank(0);
        question.AddAcceptedAnswer(secondBlank.Id, "UDP");

        Assert.Throws<DomainException>(() =>
            QuestionStructureValidator.Validate(question));
    }

    [Fact]
    public void Options_CannotBeModifiedExternally()
    {
        var question = CreateQuestion(QuestionType.SingleChoice);

        question.AddOption("Correcta", true, 0);

        var options = question.Options;

        Assert.IsAssignableFrom<IReadOnlyCollection<QuestionOption>>(options);
        Assert.Throws<NotSupportedException>(() =>
            ((IList<QuestionOption>)options).Add(
                new QuestionOption(question.Id, "Externa", false, 1)));
    }

    [Fact]
    public void AcceptedAnswers_CannotBeModifiedExternally()
    {
        var question = CreateQuestion(QuestionType.FillInTheBlanks);

        var blank = question.AddBlank(0);
        question.AddAcceptedAnswer(blank.Id, "TCP");

        var answers = blank.AcceptedAnswers;

        Assert.IsAssignableFrom<IReadOnlyCollection<QuestionBlankAcceptedAnswer>>(answers);
        Assert.Throws<NotSupportedException>(() =>
            ((IList<QuestionBlankAcceptedAnswer>)answers).Add(
                new QuestionBlankAcceptedAnswer(blank.Id, "UDP")));
    }

    [Fact]
    public void Sources_CannotBeModifiedExternally()
    {
        var question = CreateQuestion(QuestionType.SingleChoice);

        question.AddSource(
            QuestionReferenceType.Manual,
            "Manual de redes");

        var sources = question.Sources;

        Assert.IsAssignableFrom<IReadOnlyCollection<QuestionSource>>(sources);
        Assert.Throws<NotSupportedException>(() =>
            ((IList<QuestionSource>)sources).Add(
                new QuestionSource(
                    question.Id,
                    QuestionReferenceType.Book,
                    "Libro externo")));
    }

    [Fact]
    public void AddOption_UpdatesUpdatedAt()
    {
        var question = CreateQuestion(QuestionType.SingleChoice);
        var initialUpdatedAt = question.UpdatedAt;

        Thread.Sleep(10);

        question.AddOption("Correcta", true, 0);

        Assert.True(question.UpdatedAt > initialUpdatedAt);
    }

    [Fact]
    public void AddSource_UpdatesUpdatedAt()
    {
        var question = CreateQuestion(QuestionType.SingleChoice);
        var initialUpdatedAt = question.UpdatedAt;

        Thread.Sleep(10);

        question.AddSource(
            QuestionReferenceType.Manual,
            "Manual de redes");

        Assert.True(question.UpdatedAt > initialUpdatedAt);
    }
}
