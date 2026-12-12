using GSI.Domain.Common;
using GSI.Domain.Enums;

namespace GSI.Domain.ValueObjects;

public sealed record QuestionSnapshot
{
    private readonly IReadOnlyCollection<QuestionOptionSnapshot> _options;
    private readonly IReadOnlyCollection<QuestionMatchPairSnapshot> _matchPairs;
    private readonly IReadOnlyCollection<QuestionBlankSnapshot> _blanks;
    private readonly IReadOnlyCollection<QuestionOrderingItemSnapshot> _orderingItems;

    public Guid QuestionId { get; }
    public string Statement { get; }
    public QuestionType Type { get; }
    public QuestionDifficulty Difficulty { get; }
    public string? Explanation { get; }

    public IReadOnlyCollection<QuestionOptionSnapshot> Options => _options;
    public IReadOnlyCollection<QuestionMatchPairSnapshot> MatchPairs => _matchPairs;
    public IReadOnlyCollection<QuestionBlankSnapshot> Blanks => _blanks;
    public TrueFalseSnapshot? TrueFalse { get; }
    public IReadOnlyCollection<QuestionOrderingItemSnapshot> OrderingItems => _orderingItems;

    public QuestionSnapshot(
        Guid questionId,
        string statement,
        QuestionType type,
        QuestionDifficulty difficulty,
        string? explanation,
        IEnumerable<QuestionOptionSnapshot>? options,
        IEnumerable<QuestionMatchPairSnapshot>? matchPairs,
        IEnumerable<QuestionBlankSnapshot>? blanks,
        TrueFalseSnapshot? trueFalse,
        IEnumerable<QuestionOrderingItemSnapshot>? orderingItems)
    {
        QuestionId = Guard.AgainstEmptyGuid(questionId, nameof(questionId));
        Statement = Guard.AgainstNullOrWhiteSpace(statement, nameof(statement));
        Type = Guard.AgainstInvalidEnum(type, nameof(type));
        Difficulty = Guard.AgainstInvalidEnum(difficulty, nameof(difficulty));

        Explanation = string.IsNullOrWhiteSpace(explanation)
            ? null
            : explanation.Trim();

        _options = CopyCollection(options);
        _matchPairs = CopyCollection(matchPairs);
        _blanks = CopyCollection(blanks);
        TrueFalse = trueFalse;
        _orderingItems = CopyCollection(orderingItems);

        ValidateStructure();

        ValidateUniqueIds(_options, option => option.Id, "Options");
        ValidateUniquePositions(_options, option => option.Position, "Options");

        ValidateUniqueIds(_matchPairs, pair => pair.Id, "Matching pairs");
        ValidateUniquePositions(_matchPairs, pair => pair.Position, "Matching pairs");

        ValidateUniqueIds(_blanks, blank => blank.Id, "Blanks");
        ValidateUniquePositions(_blanks, blank => blank.Position, "Blanks");

        ValidateUniqueIds(
            _orderingItems,
            item => item.Id,
            "Ordering items");

        ValidateUniquePositions(
            _orderingItems,
            item => item.CorrectPosition,
            "Ordering items");
            
        var acceptedAnswerIds = _blanks
            .SelectMany(blank => blank.AcceptedAnswers)
            .Select(answer => answer.Id)
            .ToArray();

        if (acceptedAnswerIds.Distinct().Count() != acceptedAnswerIds.Length)
            throw new DomainException(
                "Accepted answers cannot contain duplicate identifiers.");
    }

    private static IReadOnlyCollection<T> CopyCollection<T>(
        IEnumerable<T>? collection)
        where T : class
    {
        var items = collection?.ToArray() ?? [];

        if (items.Any(item => item is null))
            throw new DomainException(
                "Snapshot collections cannot contain null values.");

        return Array.AsReadOnly(items);
    }


    private void ValidateUniqueIds<T>(
        IEnumerable<T> items,
        Func<T, Guid> idSelector,
        string collectionName)
    {
        var ids = items.Select(idSelector).ToArray();

        if (ids.Distinct().Count() != ids.Length)
            throw new DomainException(
                $"{collectionName} cannot contain duplicate identifiers.");
    }

    private void ValidateUniquePositions<T>(
        IEnumerable<T> items,
        Func<T, int> positionSelector,
        string collectionName)
    {
        var positions = items.Select(positionSelector).ToArray();

        if (positions.Distinct().Count() != positions.Length)
            throw new DomainException(
                $"{collectionName} cannot contain duplicate positions.");
    }

    private void ValidateStructure()
    {
        switch (Type)
        {
            case QuestionType.SingleChoice:
            case QuestionType.MultipleChoice:
                if (_options.Count == 0)
                    throw new DomainException(
                        "Choice questions must contain options.");
                break;

            case QuestionType.Matching:
                if (_matchPairs.Count == 0)
                    throw new DomainException(
                        "Matching questions must contain pairs.");
                break;

            case QuestionType.FillInTheBlanks:
                if (_blanks.Count == 0)
                    throw new DomainException(
                        "Fill-in-the-blanks questions must contain blanks.");
                break;

            case QuestionType.TrueFalse:
                if (TrueFalse is null)
                    throw new DomainException(
                        "True/False questions must contain an answer.");
                break;

            case QuestionType.Ordering:
                if (_orderingItems.Count == 0)
                    throw new DomainException(
                        "Ordering questions must contain items.");
                break;

            default:
                throw new DomainException(
                    "Unsupported question type.");
        }

        if (Type != QuestionType.SingleChoice &&
            Type != QuestionType.MultipleChoice &&
            _options.Count > 0)
            throw new DomainException(
                "This question type cannot contain options.");

        if (Type != QuestionType.Matching && _matchPairs.Count > 0)
            throw new DomainException(
                "This question type cannot contain matching pairs.");

        if (Type != QuestionType.FillInTheBlanks && _blanks.Count > 0)
            throw new DomainException(
                "This question type cannot contain blanks.");

        if (Type != QuestionType.TrueFalse && TrueFalse is not null)
            throw new DomainException(
                "This question type cannot contain a True/False answer.");

        if (Type != QuestionType.Ordering && _orderingItems.Count > 0)
            throw new DomainException(
                "This question type cannot contain ordering items.");
    }

    
}