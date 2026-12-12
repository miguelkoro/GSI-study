
using GSI.Domain.Entities;
using GSI.Domain.Enums;
using GSI.Domain.Services;
using GSI.Infrastructure.Persistence.Converters;

namespace GSI.Tests.Persistence.Converters;

public class QuestionSnapshotConverterTests
{
    [Fact]
    public void SerializeAndDeserialize_SingleChoiceSnapshot_PreservesData()
    {
        // Arrange
        var question = new Question(
            Guid.NewGuid(),
            "¿Cuál es la respuesta correcta?",
            QuestionType.SingleChoice,
            QuestionDifficulty.Medium,
            QuestionSourceType.Manual,
            explanation: "Explicación general.");

        question.AddOption(
            "Respuesta correcta",
            true,
            0,
            "Explicación de la opción correcta.");

        question.AddOption(
            "Respuesta incorrecta",
            false,
            1);

        var snapshot = QuestionSnapshotFactory.Create(question);

        // Act
        var json = QuestionSnapshotConverter.Serialize(snapshot);
        var result = QuestionSnapshotConverter.Deserialize(json);

        // Assert
        Assert.Equal(snapshot.QuestionId, result.QuestionId);
        Assert.Equal(snapshot.Statement, result.Statement);
        Assert.Equal(snapshot.Type, result.Type);
        Assert.Equal(snapshot.Difficulty, result.Difficulty);
        Assert.Equal(snapshot.Explanation, result.Explanation);

        Assert.Equal(snapshot.Options.Count, result.Options.Count);

        var originalOptions = snapshot.Options.OrderBy(x => x.Position).ToArray();
        var resultOptions = result.Options.OrderBy(x => x.Position).ToArray();

        for (var i = 0; i < originalOptions.Length; i++)
        {
            Assert.Equal(originalOptions[i].Id, resultOptions[i].Id);
            Assert.Equal(originalOptions[i].Text, resultOptions[i].Text);
            Assert.Equal(originalOptions[i].Position, resultOptions[i].Position);
            Assert.Equal(originalOptions[i].IsCorrect, resultOptions[i].IsCorrect);
            Assert.Equal(originalOptions[i].Explanation, resultOptions[i].Explanation);
        }
    }

    [Fact]
    public void SerializeAndDeserialize_TrueFalseSnapshot_PreservesData()
    {
        // Arrange
        var question = new Question(
            Guid.NewGuid(),
            "¿La capital de Francia es París?",
            QuestionType.TrueFalse,
            QuestionDifficulty.Easy,
            QuestionSourceType.Manual,
            explanation: "París es la capital de Francia.");

        question.SetTrueFalseAnswer(
            true,
            "La afirmación es correcta.");

        var snapshot = QuestionSnapshotFactory.Create(question);

        // Act
        var json = QuestionSnapshotConverter.Serialize(snapshot);
        var result = QuestionSnapshotConverter.Deserialize(json);

        // Assert
        Assert.Equal(snapshot.QuestionId, result.QuestionId);
        Assert.Equal(snapshot.Statement, result.Statement);
        Assert.Equal(snapshot.Type, result.Type);
        Assert.Equal(snapshot.Difficulty, result.Difficulty);
        Assert.Equal(snapshot.Explanation, result.Explanation);

        Assert.NotNull(result.TrueFalse);
        Assert.Equal(
            snapshot.TrueFalse!.Id,
            result.TrueFalse.Id);
        Assert.Equal(
            snapshot.TrueFalse.CorrectAnswer,
            result.TrueFalse.CorrectAnswer);
        Assert.Equal(
            snapshot.TrueFalse.Explanation,
            result.TrueFalse.Explanation);
    }

    [Fact]
    public void SerializeAndDeserialize_MatchingSnapshot_PreservesData()
    {
        // Arrange
        var question = new Question(
            Guid.NewGuid(),
            "Relaciona cada concepto con su definición.",
            QuestionType.Matching,
            QuestionDifficulty.Medium,
            QuestionSourceType.Manual);

        question.AddMatchPair("HTTP", "Protocolo de comunicación", 0);
        question.AddMatchPair("DNS", "Resolución de nombres", 1);

        var snapshot = QuestionSnapshotFactory.Create(question);

        // Act
        var json = QuestionSnapshotConverter.Serialize(snapshot);
        var result = QuestionSnapshotConverter.Deserialize(json);

        // Assert
        Assert.Equal(snapshot.QuestionId, result.QuestionId);
        Assert.Equal(snapshot.Statement, result.Statement);
        Assert.Equal(snapshot.Type, result.Type);
        Assert.Equal(snapshot.MatchPairs.Count, result.MatchPairs.Count);

        var originalPairs = snapshot.MatchPairs.OrderBy(x => x.Position).ToArray();
        var resultPairs = result.MatchPairs.OrderBy(x => x.Position).ToArray();

        for (var i = 0; i < originalPairs.Length; i++)
        {
            Assert.Equal(originalPairs[i].Id, resultPairs[i].Id);
            Assert.Equal(originalPairs[i].LeftItem, resultPairs[i].LeftItem);
            Assert.Equal(originalPairs[i].RightItem, resultPairs[i].RightItem);
            Assert.Equal(originalPairs[i].Position, resultPairs[i].Position);
        }
    }

    [Fact]
    public void SerializeAndDeserialize_FillInTheBlanksSnapshot_PreservesData()
    {
        // Arrange
        var question = new Question(
            Guid.NewGuid(),
            "Completa las frases.",
            QuestionType.FillInTheBlanks,
            QuestionDifficulty.Medium,
            QuestionSourceType.Manual);

        var firstBlank = question.AddBlank(0, "Protocolo");
        question.AddAcceptedAnswer(firstBlank.Id, "HTTP", true);
        question.AddAcceptedAnswer(firstBlank.Id, "http", false);

        var secondBlank = question.AddBlank(1, "Puerto");
        question.AddAcceptedAnswer(secondBlank.Id, "443", true);

        var snapshot = QuestionSnapshotFactory.Create(question);

        // Act
        var json = QuestionSnapshotConverter.Serialize(snapshot);
        var result = QuestionSnapshotConverter.Deserialize(json);

        // Assert
        Assert.Equal(snapshot.QuestionId, result.QuestionId);
        Assert.Equal(snapshot.Statement, result.Statement);
        Assert.Equal(snapshot.Type, result.Type);
        Assert.Equal(snapshot.Blanks.Count, result.Blanks.Count);

        var originalBlanks = snapshot.Blanks.OrderBy(x => x.Position).ToArray();
        var resultBlanks = result.Blanks.OrderBy(x => x.Position).ToArray();

        for (var i = 0; i < originalBlanks.Length; i++)
        {
            Assert.Equal(originalBlanks[i].Id, resultBlanks[i].Id);
            Assert.Equal(originalBlanks[i].Position, resultBlanks[i].Position);
            Assert.Equal(originalBlanks[i].Placeholder, resultBlanks[i].Placeholder);

            var originalAnswers = originalBlanks[i].AcceptedAnswers
                .OrderBy(x => x.Answer)
                .ToArray();

            var resultAnswers = resultBlanks[i].AcceptedAnswers
                .OrderBy(x => x.Answer)
                .ToArray();

            Assert.Equal(originalAnswers.Length, resultAnswers.Length);

            for (var j = 0; j < originalAnswers.Length; j++)
            {
                Assert.Equal(originalAnswers[j].Id, resultAnswers[j].Id);
                Assert.Equal(originalAnswers[j].Answer, resultAnswers[j].Answer);
                Assert.Equal(
                    originalAnswers[j].IsCaseSensitive,
                    resultAnswers[j].IsCaseSensitive);
            }
        }
    }

    [Fact]
    public void SerializeAndDeserialize_MultipleChoiceSnapshot_PreservesData()
    {
        // Arrange
        var question = new Question(
            Guid.NewGuid(),
            "¿Qué protocolos pertenecen a la capa de transporte?",
            QuestionType.MultipleChoice,
            QuestionDifficulty.Medium,
            QuestionSourceType.Manual,
            explanation: "TCP y UDP pertenecen a la capa de transporte.");

        question.AddOption("TCP", true, 0, "Protocolo orientado a conexión.");
        question.AddOption("UDP", true, 1, "Protocolo no orientado a conexión.");
        question.AddOption("HTTP", false, 2, "Pertenece a la capa de aplicación.");

        var snapshot = QuestionSnapshotFactory.Create(question);

        // Act
        var json = QuestionSnapshotConverter.Serialize(snapshot);
        var result = QuestionSnapshotConverter.Deserialize(json);

        // Assert
        Assert.Equal(snapshot.QuestionId, result.QuestionId);
        Assert.Equal(snapshot.Statement, result.Statement);
        Assert.Equal(snapshot.Type, result.Type);
        Assert.Equal(snapshot.Difficulty, result.Difficulty);
        Assert.Equal(snapshot.Explanation, result.Explanation);

        var originalOptions = snapshot.Options.OrderBy(x => x.Position).ToArray();
        var resultOptions = result.Options.OrderBy(x => x.Position).ToArray();

        Assert.Equal(originalOptions.Length, resultOptions.Length);

        for (var i = 0; i < originalOptions.Length; i++)
        {
            Assert.Equal(originalOptions[i].Id, resultOptions[i].Id);
            Assert.Equal(originalOptions[i].Text, resultOptions[i].Text);
            Assert.Equal(originalOptions[i].Position, resultOptions[i].Position);
            Assert.Equal(originalOptions[i].IsCorrect, resultOptions[i].IsCorrect);
            Assert.Equal(originalOptions[i].Explanation, resultOptions[i].Explanation);
        }
    }

    [Fact]
    public void SerializeAndDeserialize_OrderingSnapshot_PreservesData()
    {
        // Arrange
        var question = new Question(
            Guid.NewGuid(),
            "Ordena las fases del establecimiento de una conexión TCP.",
            QuestionType.Ordering,
            QuestionDifficulty.Hard,
            QuestionSourceType.Manual);

        question.AddOrderingItem("SYN", 0);
        question.AddOrderingItem("SYN-ACK", 1);
        question.AddOrderingItem("ACK", 2);

        var snapshot = QuestionSnapshotFactory.Create(question);

        // Act
        var json = QuestionSnapshotConverter.Serialize(snapshot);
        var result = QuestionSnapshotConverter.Deserialize(json);

        // Assert
        Assert.Equal(snapshot.QuestionId, result.QuestionId);
        Assert.Equal(snapshot.Statement, result.Statement);
        Assert.Equal(snapshot.Type, result.Type);
        Assert.Equal(snapshot.Difficulty, result.Difficulty);

        var originalItems = snapshot.OrderingItems
            .OrderBy(x => x.CorrectPosition)
            .ToArray();

        var resultItems = result.OrderingItems
            .OrderBy(x => x.CorrectPosition)
            .ToArray();

        Assert.Equal(originalItems.Length, resultItems.Length);

        for (var i = 0; i < originalItems.Length; i++)
        {
            Assert.Equal(originalItems[i].Id, resultItems[i].Id);
            Assert.Equal(originalItems[i].Text, resultItems[i].Text);
            Assert.Equal(
                originalItems[i].CorrectPosition,
                resultItems[i].CorrectPosition);
        }
    }
}

