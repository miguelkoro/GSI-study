
using GSI.Domain.Entities;
using GSI.Domain.Enums;
using GSI.Domain.Services;
using GSI.Domain.ValueObjects;

namespace GSI.Tests.Domain;

public class QuestionSnapshotFactoryTests
{
    private static Question CreateQuestion(
        QuestionType type,
        string? explanation = null)
    {
        return new Question(
            Guid.NewGuid(),
            "Enunciado de prueba",
            type,
            QuestionDifficulty.Medium,
            QuestionSourceType.Manual,
            explanation: explanation);
    }

    [Fact]
    public void Create_NullQuestion_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => QuestionSnapshotFactory.Create(null!));
    }

    [Fact]
    public void Create_SingleChoice_CopiesAllData()
    {
        var question = CreateQuestion(
            QuestionType.SingleChoice,
            "Explicación general");

        question.AddOption(
            "Opción incorrecta",
            false,
            1,
            "Explicación incorrecta");

        question.AddOption(
            "Opción correcta",
            true,
            0,
            "Explicación correcta");

        var snapshot = QuestionSnapshotFactory.Create(question);

        Assert.Equal(question.Id, snapshot.QuestionId);
        Assert.Equal(question.Statement, snapshot.Statement);
        Assert.Equal(question.Type, snapshot.Type);
        Assert.Equal(question.Difficulty, snapshot.Difficulty);
        Assert.Equal("Explicación general", snapshot.Explanation);

        Assert.Equal(2, snapshot.Options.Count);

        var options = snapshot.Options.ToArray();

        Assert.Equal(0, options[0].Position);
        Assert.Equal("Opción correcta", options[0].Text);
        Assert.True(options[0].IsCorrect);
        Assert.Equal("Explicación correcta", options[0].Explanation);

        Assert.Equal(1, options[1].Position);
        Assert.Equal("Opción incorrecta", options[1].Text);
        Assert.False(options[1].IsCorrect);
        Assert.Equal("Explicación incorrecta", options[1].Explanation);
    }

    [Fact]
    public void Create_MultipleChoice_CopiesAllOptions()
    {
        var question = CreateQuestion(QuestionType.MultipleChoice);

        question.AddOption("Opción A", true, 0);
        question.AddOption("Opción B", false, 1);
        question.AddOption("Opción C", true, 2);

        var snapshot = QuestionSnapshotFactory.Create(question);

        Assert.Equal(3, snapshot.Options.Count);
        Assert.Equal(
            new[] { 0, 1, 2 },
            snapshot.Options.Select(option => option.Position));

        Assert.Equal(
            new[] { true, false, true },
            snapshot.Options.Select(option => option.IsCorrect));
    }

    [Fact]
    public void Create_Matching_CopiesPairsInPositionOrder()
    {
        var question = CreateQuestion(QuestionType.Matching);

        question.AddMatchPair("Izquierda B", "Derecha B", 1);
        question.AddMatchPair("Izquierda A", "Derecha A", 0);

        var snapshot = QuestionSnapshotFactory.Create(question);

        Assert.Equal(2, snapshot.MatchPairs.Count);

        var pairs = snapshot.MatchPairs.ToArray();

        Assert.Equal(0, pairs[0].Position);
        Assert.Equal("Izquierda A", pairs[0].LeftItem);
        Assert.Equal("Derecha A", pairs[0].RightItem);

        Assert.Equal(1, pairs[1].Position);
        Assert.Equal("Izquierda B", pairs[1].LeftItem);
        Assert.Equal("Derecha B", pairs[1].RightItem);
    }

    [Fact]
    public void Create_FillInTheBlanks_CopiesBlanksAndAcceptedAnswers()
    {
        var question = CreateQuestion(QuestionType.FillInTheBlanks);

        var secondBlank = question.AddBlank(1, "Segundo hueco");
        var firstBlank = question.AddBlank(0, "Primer hueco");

        question.AddAcceptedAnswer(
            firstBlank.Id,
            "Respuesta A",
            true);

        question.AddAcceptedAnswer(
            firstBlank.Id,
            "Respuesta alternativa");

        question.AddAcceptedAnswer(
            secondBlank.Id,
            "Respuesta B");

        var snapshot = QuestionSnapshotFactory.Create(question);

        Assert.Equal(2, snapshot.Blanks.Count);

        var blanks = snapshot.Blanks.ToArray();

        Assert.Equal(0, blanks[0].Position);
        Assert.Equal("Primer hueco", blanks[0].Placeholder);
        Assert.Equal(2, blanks[0].AcceptedAnswers.Count);

        var firstAnswers = blanks[0].AcceptedAnswers.ToArray();

        Assert.Equal("Respuesta A", firstAnswers[0].Answer);
        Assert.True(firstAnswers[0].IsCaseSensitive);

        Assert.Equal("Respuesta alternativa", firstAnswers[1].Answer);
        Assert.False(firstAnswers[1].IsCaseSensitive);

        Assert.Equal(1, blanks[1].Position);
        Assert.Equal("Segundo hueco", blanks[1].Placeholder);
        Assert.Single(blanks[1].AcceptedAnswers);
        Assert.Equal(
            "Respuesta B",
            blanks[1].AcceptedAnswers.Single().Answer);
    }

    [Fact]
    public void Create_TrueFalse_CopiesAnswerAndExplanation()
    {
        var question = CreateQuestion(
            QuestionType.TrueFalse,
            "Explicación general");

        question.SetTrueFalseAnswer(
            true,
            "Explicación de la respuesta");

        var snapshot = QuestionSnapshotFactory.Create(question);

        Assert.NotNull(snapshot.TrueFalse);
        Assert.Equal(question.Id, snapshot.TrueFalse.Id);
        Assert.True(snapshot.TrueFalse.CorrectAnswer);
        Assert.Equal(
            "Explicación de la respuesta",
            snapshot.TrueFalse.Explanation);

        Assert.Equal("Explicación general", snapshot.Explanation);
    }

    [Fact]
    public void Create_Ordering_CopiesItemsInCorrectPositionOrder()
    {
        var question = CreateQuestion(QuestionType.Ordering);

        question.AddOrderingItem("Tercer paso", 2);
        question.AddOrderingItem("Primer paso", 0);
        question.AddOrderingItem("Segundo paso", 1);

        var snapshot = QuestionSnapshotFactory.Create(question);

        Assert.Equal(3, snapshot.OrderingItems.Count);

        var items = snapshot.OrderingItems.ToArray();

        Assert.Equal(0, items[0].CorrectPosition);
        Assert.Equal("Primer paso", items[0].Text);

        Assert.Equal(1, items[1].CorrectPosition);
        Assert.Equal("Segundo paso", items[1].Text);

        Assert.Equal(2, items[2].CorrectPosition);
        Assert.Equal("Tercer paso", items[2].Text);
    }

    [Fact]
    public void Create_PreservesComponentIdentifiers()
    {
        var question = CreateQuestion(QuestionType.SingleChoice);

        question.AddOption("Opción A", true, 0);
        question.AddOption("Opción B", false, 1);

        var originalIds = question.Options
            .ToDictionary(option => option.Position, option => option.Id);

        var snapshot = QuestionSnapshotFactory.Create(question);

        foreach (var option in snapshot.Options)
        {
            Assert.Equal(
                originalIds[option.Position],
                option.Id);
        }
    }

    [Fact]
    public void Create_DoesNotModifyOriginalQuestion()
    {
        var question = CreateQuestion(QuestionType.SingleChoice);

        question.AddOption("Opción A", true, 0);

        var originalUpdatedAt = question.UpdatedAt;
        var originalOptionCount = question.Options.Count;

        var snapshot = QuestionSnapshotFactory.Create(question);

        Assert.Equal(originalUpdatedAt, question.UpdatedAt);
        Assert.Equal(originalOptionCount, question.Options.Count);
        Assert.Equal(question.Id, snapshot.QuestionId);
    }
}
