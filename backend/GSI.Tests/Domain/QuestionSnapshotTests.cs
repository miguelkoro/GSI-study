using GSI.Domain.Common;
using GSI.Domain.Enums;
using GSI.Domain.ValueObjects;

namespace GSI.Tests.Domain;

public class QuestionSnapshotTests
{
    private static QuestionSnapshot CreateSnapshot(
        QuestionType type,
        IEnumerable<QuestionOptionSnapshot>? options = null,
        IEnumerable<QuestionMatchPairSnapshot>? matchPairs = null,
        IEnumerable<QuestionBlankSnapshot>? blanks = null,
        TrueFalseSnapshot? trueFalse = null,
        IEnumerable<QuestionOrderingItemSnapshot>? orderingItems = null)
    {
        return new QuestionSnapshot(
            Guid.NewGuid(),
            "Enunciado de prueba",
            type,
            QuestionDifficulty.Medium,
            "Explicación general",
            options,
            matchPairs,
            blanks,
            trueFalse,
            orderingItems);
    }

    [Fact]
    public void Constructor_WithValidSingleChoice_ShouldCreateSnapshot()
    {
        var options = new[]
        {
            new QuestionOptionSnapshot(Guid.NewGuid(), "A", 0, true, null),
            new QuestionOptionSnapshot(Guid.NewGuid(), "B", 1, false, null)
        };

        var snapshot = CreateSnapshot(
            QuestionType.SingleChoice,
            options: options);

        Assert.Equal(QuestionType.SingleChoice, snapshot.Type);
        Assert.Equal(2, snapshot.Options.Count);
    }

    [Fact]
    public void Constructor_WithValidMultipleChoice_ShouldCreateSnapshot()
    {
        var options = new[]
        {
            new QuestionOptionSnapshot(Guid.NewGuid(), "A", 0, true, null),
            new QuestionOptionSnapshot(Guid.NewGuid(), "B", 1, true, null)
        };

        var snapshot = CreateSnapshot(
            QuestionType.MultipleChoice,
            options: options);

        Assert.Equal(2, snapshot.Options.Count);
    }

    [Fact]
    public void Constructor_WithValidMatching_ShouldCreateSnapshot()
    {
        var pairs = new[]
        {
            new QuestionMatchPairSnapshot(
                Guid.NewGuid(), "Madrid", "España", 0)
        };

        var snapshot = CreateSnapshot(
            QuestionType.Matching,
            matchPairs: pairs);

        Assert.Single(snapshot.MatchPairs);
    }

    [Fact]
    public void Constructor_WithValidFillInTheBlanks_ShouldCreateSnapshot()
    {
        var acceptedAnswers = new[]
        {
            new QuestionBlankAcceptedAnswerSnapshot(
                Guid.NewGuid(), "Madrid", false)
        };

        var blanks = new[]
        {
            new QuestionBlankSnapshot(
                Guid.NewGuid(), 0, "Capital", acceptedAnswers)
        };

        var snapshot = CreateSnapshot(
            QuestionType.FillInTheBlanks,
            blanks: blanks);

        Assert.Single(snapshot.Blanks);
    }

    [Fact]
    public void Constructor_WithValidTrueFalse_ShouldCreateSnapshot()
    {
        var trueFalse = new TrueFalseSnapshot(
            Guid.NewGuid(),
            true,
            "Explicación");

        var snapshot = CreateSnapshot(
            QuestionType.TrueFalse,
            trueFalse: trueFalse);

        Assert.NotNull(snapshot.TrueFalse);
        Assert.True(snapshot.TrueFalse.CorrectAnswer);
    }

    [Fact]
    public void Constructor_WithValidOrdering_ShouldCreateSnapshot()
    {
        var items = new[]
        {
            new QuestionOrderingItemSnapshot(
                Guid.NewGuid(), "Primero", 0),
            new QuestionOrderingItemSnapshot(
                Guid.NewGuid(), "Segundo", 1)
        };

        var snapshot = CreateSnapshot(
            QuestionType.Ordering,
            orderingItems: items);

        Assert.Equal(2, snapshot.OrderingItems.Count);
    }

    [Fact]
    public void Constructor_WithEmptyQuestionId_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => new QuestionSnapshot(
                Guid.Empty,
                "Enunciado",
                QuestionType.SingleChoice,
                QuestionDifficulty.Easy,
                null,
                [
                    new QuestionOptionSnapshot(
                        Guid.NewGuid(), "A", 0, true, null)
                ],
                null,
                null,
                null,
                null));
    }
    [Fact]
    public void Constructor_WithEmptyStatement_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => new QuestionSnapshot(
                Guid.NewGuid(),
                " ",
                QuestionType.SingleChoice,
                QuestionDifficulty.Medium,
                null,
                [
                    new QuestionOptionSnapshot(
                        Guid.NewGuid(), "A", 0, true, null)
                ],
                null,
                null,
                null,
                null));
    }

    [Fact]
    public void Constructor_WithInvalidQuestionType_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => CreateSnapshot(
                (QuestionType)999,
                options:
                [
                    new QuestionOptionSnapshot(
                        Guid.NewGuid(), "A", 0, true, null)
                ]));
    }

    [Fact]
    public void Constructor_WithInvalidDifficulty_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => new QuestionSnapshot(
                Guid.NewGuid(),
                "Enunciado",
                QuestionType.SingleChoice,
                (QuestionDifficulty)999,
                null,
                [
                    new QuestionOptionSnapshot(
                        Guid.NewGuid(), "A", 0, true, null)
                ],
                null,
                null,
                null,
                null));
    }

    [Fact]
    public void Constructor_WithDuplicateOptionIds_ShouldThrowDomainException()
    {
        var id = Guid.NewGuid();

        Assert.Throws<DomainException>(
            () => CreateSnapshot(
                QuestionType.SingleChoice,
                options:
                [
                    new QuestionOptionSnapshot(id, "A", 0, true, null),
                    new QuestionOptionSnapshot(id, "B", 1, false, null)
                ]));
    }

    [Fact]
    public void Constructor_WithDuplicateOptionPositions_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => CreateSnapshot(
                QuestionType.SingleChoice,
                options:
                [
                    new QuestionOptionSnapshot(Guid.NewGuid(), "A", 0, true, null),
                    new QuestionOptionSnapshot(Guid.NewGuid(), "B", 0, false, null)
                ]));
    }

    [Fact]
    public void Constructor_WithNonConsecutivePositions_ShouldAllowSnapshot()
    {
        var snapshot = CreateSnapshot(
            QuestionType.SingleChoice,
            options:
            [
                new QuestionOptionSnapshot(Guid.NewGuid(), "A", 0, true, null),
                new QuestionOptionSnapshot(Guid.NewGuid(), "B", 3, false, null)
            ]);

        Assert.Equal(2, snapshot.Options.Count);
    }

    [Fact]
    public void Constructor_WithOptionsForMatchingQuestion_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => CreateSnapshot(
                QuestionType.Matching,
                options:
                [
                    new QuestionOptionSnapshot(
                        Guid.NewGuid(), "A", 0, true, null)
                ],
                matchPairs:
                [
                    new QuestionMatchPairSnapshot(
                        Guid.NewGuid(), "Izquierda", "Derecha", 0)
                ]));
    }

    [Fact]
    public void Constructor_WithMissingRequiredComponents_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => CreateSnapshot(QuestionType.SingleChoice));
    }

    [Fact]
    public void Constructor_ShouldProtectOptionsFromExternalChanges()
    {
        var options = new List<QuestionOptionSnapshot>
        {
            new(Guid.NewGuid(), "A", 0, true, null)
        };

        var snapshot = CreateSnapshot(
            QuestionType.SingleChoice,
            options: options);

        options.Add(
            new QuestionOptionSnapshot(
                Guid.NewGuid(), "B", 1, false, null));

        Assert.Single(snapshot.Options);
    }
    //MATCHING

    [Fact]
    public void Constructor_WithDuplicateMatchPairIds_ShouldThrowDomainException()
    {
        var id = Guid.NewGuid();

        Assert.Throws<DomainException>(
            () => CreateSnapshot(
                QuestionType.Matching,
                matchPairs:
                [
                    new QuestionMatchPairSnapshot(id, "A", "1", 0),
                    new QuestionMatchPairSnapshot(id, "B", "2", 1)
                ]));
    }

    [Fact]
    public void Constructor_WithDuplicateMatchPairPositions_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => CreateSnapshot(
                QuestionType.Matching,
                matchPairs:
                [
                    new QuestionMatchPairSnapshot(Guid.NewGuid(), "A", "1", 0),
                    new QuestionMatchPairSnapshot(Guid.NewGuid(), "B", "2", 0)
                ]));
    }

    //FILL IN BLANKS
    [Fact]
    public void Constructor_WithDuplicateBlankIds_ShouldThrowDomainException()
    {
        var id = Guid.NewGuid();

        var answers = new[]
        {
            new QuestionBlankAcceptedAnswerSnapshot(
                Guid.NewGuid(), "Respuesta", false)
        };

        Assert.Throws<DomainException>(
            () => CreateSnapshot(
                QuestionType.FillInTheBlanks,
                blanks:
                [
                    new QuestionBlankSnapshot(id, 0, null, answers),
                    new QuestionBlankSnapshot(id, 1, null, answers)
                ]));
    }

    [Fact]
    public void Constructor_WithDuplicateBlankPositions_ShouldThrowDomainException()
    {
        var answers = new[]
        {
            new QuestionBlankAcceptedAnswerSnapshot(
                Guid.NewGuid(), "Respuesta", false)
        };

        Assert.Throws<DomainException>(
            () => CreateSnapshot(
                QuestionType.FillInTheBlanks,
                blanks:
                [
                    new QuestionBlankSnapshot(Guid.NewGuid(), 0, null, answers),
                    new QuestionBlankSnapshot(Guid.NewGuid(), 0, null, answers)
                ]));
    }

    [Fact]
    public void Constructor_WithDuplicateAcceptedAnswerIdsAcrossBlanks_ShouldThrowDomainException()
    {
        var answerId = Guid.NewGuid();

        Assert.Throws<DomainException>(
            () => CreateSnapshot(
                QuestionType.FillInTheBlanks,
                blanks:
                [
                    new QuestionBlankSnapshot(
                        Guid.NewGuid(),
                        0,
                        null,
                        [
                            new QuestionBlankAcceptedAnswerSnapshot(
                                answerId, "Madrid", false)
                        ]),
                    new QuestionBlankSnapshot(
                        Guid.NewGuid(),
                        1,
                        null,
                        [
                            new QuestionBlankAcceptedAnswerSnapshot(
                                answerId, "Capital", false)
                        ])
                ]));
    }
    //ORDERING
    [Fact]
    public void Constructor_WithDuplicateOrderingItemIds_ShouldThrowDomainException()
    {
        var id = Guid.NewGuid();

        Assert.Throws<DomainException>(
            () => CreateSnapshot(
                QuestionType.Ordering,
                orderingItems:
                [
                    new QuestionOrderingItemSnapshot(id, "Primero", 0),
                    new QuestionOrderingItemSnapshot(id, "Segundo", 1)
                ]));
    }

    [Fact]
    public void Constructor_WithDuplicateOrderingPositions_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => CreateSnapshot(
                QuestionType.Ordering,
                orderingItems:
                [
                    new QuestionOrderingItemSnapshot(Guid.NewGuid(), "Primero", 0),
                    new QuestionOrderingItemSnapshot(Guid.NewGuid(), "Segundo", 0)
                ]));
    }

    //OTROS
    [Fact]
    public void Constructor_WithMatchPairsForSingleChoice_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => CreateSnapshot(
                QuestionType.SingleChoice,
                options:
                [
                    new QuestionOptionSnapshot(Guid.NewGuid(), "A", 0, true, null)
                ],
                matchPairs:
                [
                    new QuestionMatchPairSnapshot(
                        Guid.NewGuid(), "Izquierda", "Derecha", 0)
                ]));
    }

    [Fact]
    public void Constructor_WithTrueFalseForSingleChoice_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => CreateSnapshot(
                QuestionType.SingleChoice,
                options:
                [
                    new QuestionOptionSnapshot(Guid.NewGuid(), "A", 0, true, null)
                ],
                trueFalse: new TrueFalseSnapshot(Guid.NewGuid(), true, null)));
    }

    [Fact]
    public void Constructor_WithOrderingItemsForSingleChoice_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => CreateSnapshot(
                QuestionType.SingleChoice,
                options:
                [
                    new QuestionOptionSnapshot(Guid.NewGuid(), "A", 0, true, null)
                ],
                orderingItems:
                [
                    new QuestionOrderingItemSnapshot(Guid.NewGuid(), "Primero", 0)
                ]));
    }
}