using System.Text.Json;
using GSI.Domain.ValueObjects;


namespace GSI.Infrastructure.Persistence.Converters;

public static class QuestionSnapshotConverter
{
    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    public static string Serialize(QuestionSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);

        var dto = new QuestionSnapshotDto
        {
            QuestionId = snapshot.QuestionId,
            Statement = snapshot.Statement,
            Type = snapshot.Type,
            Difficulty = snapshot.Difficulty,
            Explanation = snapshot.Explanation,
            Options = snapshot.Options.Select(option => new QuestionOptionSnapshotDto
            {
                Id = option.Id,
                Text = option.Text,
                Position = option.Position,
                IsCorrect = option.IsCorrect,
                Explanation = option.Explanation
            }).ToArray(),
            MatchPairs = snapshot.MatchPairs.Select(pair => new QuestionMatchPairSnapshotDto
            {
                Id = pair.Id,
                LeftItem = pair.LeftItem,
                RightItem = pair.RightItem,
                Position = pair.Position
            }).ToArray(),
            Blanks = snapshot.Blanks.Select(blank => new QuestionBlankSnapshotDto
            {
                Id = blank.Id,
                Position = blank.Position,
                Placeholder = blank.Placeholder,
                AcceptedAnswers = blank.AcceptedAnswers.Select(answer =>
                    new QuestionBlankAcceptedAnswerSnapshotDto
                    {
                        Id = answer.Id,
                        Answer = answer.Answer,
                        IsCaseSensitive = answer.IsCaseSensitive
                    }).ToArray()
            }).ToArray(),
            TrueFalse = snapshot.TrueFalse is null
                ? null
                : new TrueFalseSnapshotDto
                {
                    Id = snapshot.TrueFalse.Id,
                    CorrectAnswer = snapshot.TrueFalse.CorrectAnswer,
                    Explanation = snapshot.TrueFalse.Explanation
                },
            OrderingItems = snapshot.OrderingItems.Select(item =>
                new QuestionOrderingItemSnapshotDto
                {
                    Id = item.Id,
                    Text = item.Text,
                    CorrectPosition = item.CorrectPosition
                }).ToArray()
        };

        return JsonSerializer.Serialize(dto, JsonOptions);
    }

    public static QuestionSnapshot Deserialize(string json)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);

        var dto = JsonSerializer.Deserialize<QuestionSnapshotDto>(
            json,
            JsonOptions)
            ?? throw new JsonException(
                "The question snapshot JSON could not be deserialized.");

        return new QuestionSnapshot(
            dto.QuestionId,
            dto.Statement,
            dto.Type,
            dto.Difficulty,
            dto.Explanation,
            dto.Options.Select(option => new QuestionOptionSnapshot(
                option.Id,
                option.Text,
                option.Position,
                option.IsCorrect,
                option.Explanation)),
            dto.MatchPairs.Select(pair => new QuestionMatchPairSnapshot(
                pair.Id,
                pair.LeftItem,
                pair.RightItem,
                pair.Position)),
            dto.Blanks.Select(blank => new QuestionBlankSnapshot(
                blank.Id,
                blank.Position,
                blank.Placeholder,
                blank.AcceptedAnswers.Select(answer =>
                    new QuestionBlankAcceptedAnswerSnapshot(
                        answer.Id,
                        answer.Answer,
                        answer.IsCaseSensitive)))),
            dto.TrueFalse is null
                ? null
                : new TrueFalseSnapshot(
                    dto.TrueFalse.Id,
                    dto.TrueFalse.CorrectAnswer,
                    dto.TrueFalse.Explanation),
            dto.OrderingItems.Select(item => new QuestionOrderingItemSnapshot(
                item.Id,
                item.Text,
                item.CorrectPosition)));
    }

    private sealed class QuestionSnapshotDto
    {
        public QuestionSnapshotDto() { }
        public Guid QuestionId { get; set; }
        public string Statement { get; set; } = string.Empty;
        public GSI.Domain.Enums.QuestionType Type { get; set; }
        public GSI.Domain.Enums.QuestionDifficulty Difficulty { get; set; }
        public string? Explanation { get; set; }
        public QuestionOptionSnapshotDto[] Options { get; set; } = [];
        public QuestionMatchPairSnapshotDto[] MatchPairs { get; set; } = [];
        public QuestionBlankSnapshotDto[] Blanks { get; set; } = [];
        public TrueFalseSnapshotDto? TrueFalse { get; set; }
        public QuestionOrderingItemSnapshotDto[] OrderingItems { get; set; } = [];
    }

    private sealed class QuestionOptionSnapshotDto
    {
        public QuestionOptionSnapshotDto() { }
        public Guid Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public int Position { get; set; }
        public bool IsCorrect { get; set; }
        public string? Explanation { get; set; }
    }

    private sealed class QuestionMatchPairSnapshotDto
    {
        public QuestionMatchPairSnapshotDto() { }
        public Guid Id { get; set; }
        public string LeftItem { get; set; } = string.Empty;
        public string RightItem { get; set; } = string.Empty;
        public int Position { get; set; }
    }

    private sealed class QuestionBlankSnapshotDto
    {
        public QuestionBlankSnapshotDto() { }
        public Guid Id { get; set; }
        public int Position { get; set; }
        public string? Placeholder { get; set; }
        public QuestionBlankAcceptedAnswerSnapshotDto[] AcceptedAnswers { get; set; } = [];
    }

    private sealed class QuestionBlankAcceptedAnswerSnapshotDto
    {
        public QuestionBlankAcceptedAnswerSnapshotDto() { }
        public Guid Id { get; set; }
        public string Answer { get; set; } = string.Empty;
        public bool IsCaseSensitive { get; set; }
    }

    private sealed class TrueFalseSnapshotDto
    {
        public TrueFalseSnapshotDto() { }
        public Guid Id { get; set; }
        public bool CorrectAnswer { get; set; }
        public string? Explanation { get; set; }
    }

    private sealed class QuestionOrderingItemSnapshotDto
    {
        public QuestionOrderingItemSnapshotDto() { }
        public Guid Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public int CorrectPosition { get; set; }
    }
}
