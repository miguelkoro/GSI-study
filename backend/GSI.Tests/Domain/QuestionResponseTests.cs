using GSI.Domain.Common;
using GSI.Domain.ValueObjects;

namespace GSI.Tests.Domain;

public class QuestionResponseTests
{
    [Fact]
    public void SingleChoiceResponse_WithValidOptionId_ShouldBeCreated()
    {
        // Arrange
        var optionId = Guid.NewGuid();

        // Act
        var response = new SingleChoiceResponse(optionId);

        // Assert
        Assert.Equal(optionId, response.SelectedOptionId);
    }

    [Fact]
    public void SingleChoiceResponse_WithEmptyOptionId_ShouldThrowDomainException()
    {
        // Act & Assert
        Assert.Throws<DomainException>(
            () => new SingleChoiceResponse(Guid.Empty));
    }

    [Fact]
    public void MultipleChoiceResponse_WithValidOptionIds_ShouldBeCreated()
    {
        // Arrange
        var optionIds = new[]
        {
            Guid.NewGuid(),
            Guid.NewGuid()
        };

        // Act
        var response = new MultipleChoiceResponse(optionIds);

        // Assert
        Assert.Equal(optionIds, response.SelectedOptionIds);
    }

    [Fact]
    public void MultipleChoiceResponse_WithEmptyCollection_ShouldThrowDomainException()
    {
        // Act & Assert
        Assert.Throws<DomainException>(
            () => new MultipleChoiceResponse([]));
    }

    [Fact]
    public void MultipleChoiceResponse_WithDuplicateIds_ShouldThrowDomainException()
    {
        // Arrange
        var optionId = Guid.NewGuid();

        // Act & Assert
        Assert.Throws<DomainException>(
            () => new MultipleChoiceResponse(
                [optionId, optionId]));
    }

    [Fact]
    public void MultipleChoiceResponse_WithEmptyGuid_ShouldThrowDomainException()
    {
        // Act & Assert
        Assert.Throws<DomainException>(
            () => new MultipleChoiceResponse(
                [Guid.NewGuid(), Guid.Empty]));
    }

    [Fact]
    public void MultipleChoiceResponse_ShouldProtectCollectionFromExternalChanges()
    {
        // Arrange
        var optionIds = new List<Guid>
        {
            Guid.NewGuid(),
            Guid.NewGuid()
        };

        var response = new MultipleChoiceResponse(optionIds);

        // Act
        optionIds.Add(Guid.NewGuid());

        // Assert
        Assert.Equal(2, response.SelectedOptionIds.Count);
    }

    [Fact]
    public void MatchingResponse_WithValidPairs_ShouldBeCreated()
    {
        // Arrange
        var pairs = new[]
        {
            new MatchingAnswer(Guid.NewGuid(), Guid.NewGuid()),
            new MatchingAnswer(Guid.NewGuid(), Guid.NewGuid())
        };

        // Act
        var response = new MatchingResponse(pairs);

        // Assert
        Assert.Equal(pairs, response.Pairs);
    }

    [Fact]
    public void MatchingResponse_WithEmptyCollection_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => new MatchingResponse([]));
    }

    [Fact]
    public void MatchingResponse_WithDuplicateLeftItem_ShouldThrowDomainException()
    {
        var leftId = Guid.NewGuid();

        Assert.Throws<DomainException>(
            () => new MatchingResponse(
            [
                new MatchingAnswer(leftId, Guid.NewGuid()),
                new MatchingAnswer(leftId, Guid.NewGuid())
            ]));
    }

    [Fact]
    public void MatchingResponse_WithDuplicateRightItem_ShouldThrowDomainException()
    {
        var rightId = Guid.NewGuid();

        Assert.Throws<DomainException>(
            () => new MatchingResponse(
            [
                new MatchingAnswer(Guid.NewGuid(), rightId),
                new MatchingAnswer(Guid.NewGuid(), rightId)
            ]));
    }

    [Fact]
    public void MatchingResponse_ShouldAllowPartialPairs()
    {
        // Arrange
        var pairs = new[]
        {
            new MatchingAnswer(Guid.NewGuid(), Guid.NewGuid())
        };

        // Act
        var response = new MatchingResponse(pairs);

        // Assert
        Assert.Single(response.Pairs);
    }

    [Fact]
    public void FillInTheBlanksResponse_WithValidAnswers_ShouldBeCreated()
    {
        // Arrange
        var answers = new[]
        {
            new BlankAnswer(Guid.NewGuid(), "Respuesta uno"),
            new BlankAnswer(Guid.NewGuid(), "Respuesta dos")
        };

        // Act
        var response = new FillInTheBlanksResponse(answers);

        // Assert
        Assert.Equal(answers, response.Answers);
    }

    [Fact]
    public void FillInTheBlanksResponse_WithEmptyCollection_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => new FillInTheBlanksResponse([]));
    }

    [Fact]
    public void FillInTheBlanksResponse_WithDuplicateBlankId_ShouldThrowDomainException()
    {
        var blankId = Guid.NewGuid();

        Assert.Throws<DomainException>(
            () => new FillInTheBlanksResponse(
            [
                new BlankAnswer(blankId, "Primera respuesta"),
                new BlankAnswer(blankId, "Segunda respuesta")
            ]));
    }

    [Fact]
    public void FillInTheBlanksResponse_ShouldProtectCollectionFromExternalChanges()
    {
        var answers = new List<BlankAnswer>
        {
            new(Guid.NewGuid(), "Respuesta")
        };

        var response = new FillInTheBlanksResponse(answers);

        answers.Add(new BlankAnswer(Guid.NewGuid(), "Otra respuesta"));

        Assert.Single(response.Answers);
    }

    [Fact]
    public void TrueFalseResponse_WithTrue_ShouldBeCreated()
    {
        var response = new TrueFalseResponse(true);

        Assert.True(response.Answer);
    }

    [Fact]
    public void TrueFalseResponse_WithFalse_ShouldBeCreated()
    {
        var response = new TrueFalseResponse(false);

        Assert.False(response.Answer);
    }

    [Fact]
    public void OrderingResponse_WithValidIds_ShouldBeCreated()
    {
        // Arrange
        var itemIds = new[]
        {
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid()
        };

        // Act
        var response = new OrderingResponse(itemIds);

        // Assert
        Assert.Equal(itemIds, response.OrderedItemIds);
    }

    [Fact]
    public void OrderingResponse_WithEmptyCollection_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => new OrderingResponse([]));
    }

    [Fact]
    public void OrderingResponse_WithDuplicateIds_ShouldThrowDomainException()
    {
        var itemId = Guid.NewGuid();

        Assert.Throws<DomainException>(
            () => new OrderingResponse(
                [itemId, itemId]));
    }

    [Fact]
    public void OrderingResponse_WithEmptyGuid_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => new OrderingResponse(
                [Guid.NewGuid(), Guid.Empty]));
    }

    [Fact]
    public void OrderingResponse_ShouldProtectCollectionFromExternalChanges()
    {
        var itemIds = new List<Guid>
        {
            Guid.NewGuid(),
            Guid.NewGuid()
        };

        var response = new OrderingResponse(itemIds);

        itemIds.Add(Guid.NewGuid());

        Assert.Equal(2, response.OrderedItemIds.Count);
    }

}