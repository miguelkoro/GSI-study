
using GSI.Domain.Common;
using GSI.Domain.ValueObjects;

namespace GSI.Tests.Domain;

public class QuestionBlankSnapshotTests
{
    private static QuestionBlankAcceptedAnswerSnapshot CreateAnswer(
        string answer = "Madrid",
        Guid? id = null)
    {
        return new QuestionBlankAcceptedAnswerSnapshot(
            id ?? Guid.NewGuid(),
            answer,
            false);
    }

    [Fact]
    public void Constructor_WithValidValues_ShouldCreateSnapshot()
    {
        var id = Guid.NewGuid();
        var answers = new[]
        {
            CreateAnswer("Madrid"),
            CreateAnswer("MADRID")
        };

        var snapshot = new QuestionBlankSnapshot(
            id,
            1,
            "Capital",
            answers);

        Assert.Equal(id, snapshot.Id);
        Assert.Equal(1, snapshot.Position);
        Assert.Equal("Capital", snapshot.Placeholder);
        Assert.Equal(2, snapshot.AcceptedAnswers.Count);
    }

    [Fact]
    public void Constructor_WithEmptyId_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => new QuestionBlankSnapshot(
                Guid.Empty,
                0,
                null,
                [CreateAnswer()]));
    }

    [Fact]
    public void Constructor_WithNegativePosition_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => new QuestionBlankSnapshot(
                Guid.NewGuid(),
                -1,
                null,
                [CreateAnswer()]));
    }

    [Fact]
    public void Constructor_WithNullAcceptedAnswers_ShouldThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => new QuestionBlankSnapshot(
                Guid.NewGuid(),
                0,
                null,
                null!));
    }

    [Fact]
    public void Constructor_WithEmptyAcceptedAnswers_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => new QuestionBlankSnapshot(
                Guid.NewGuid(),
                0,
                null,
                []));
    }

    [Fact]
    public void Constructor_WithNullAcceptedAnswer_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => new QuestionBlankSnapshot(
                Guid.NewGuid(),
                0,
                null,
                [null!]));
    }

    [Fact]
    public void Constructor_WithDuplicateAcceptedAnswerIds_ShouldThrowDomainException()
    {
        var id = Guid.NewGuid();

        Assert.Throws<DomainException>(
            () => new QuestionBlankSnapshot(
                Guid.NewGuid(),
                0,
                null,
                [
                    CreateAnswer("Madrid", id),
                    CreateAnswer("MADRID", id)
                ]));
    }

    [Fact]
    public void Constructor_WithNullPlaceholder_ShouldAllowSnapshot()
    {
        var snapshot = new QuestionBlankSnapshot(
            Guid.NewGuid(),
            0,
            null,
            [CreateAnswer()]);

        Assert.Null(snapshot.Placeholder);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_WithEmptyPlaceholder_ShouldNormalizeToNull(
        string placeholder)
    {
        var snapshot = new QuestionBlankSnapshot(
            Guid.NewGuid(),
            0,
            placeholder,
            [CreateAnswer()]);

        Assert.Null(snapshot.Placeholder);
    }

    [Fact]
    public void Constructor_WithPlaceholderContainingWhitespace_ShouldTrimValue()
    {
        var snapshot = new QuestionBlankSnapshot(
            Guid.NewGuid(),
            0,
            "  Capital  ",
            [CreateAnswer()]);

        Assert.Equal("Capital", snapshot.Placeholder);
    }

    [Fact]
    public void Constructor_ShouldProtectAcceptedAnswersFromExternalChanges()
    {
        var answers = new List<QuestionBlankAcceptedAnswerSnapshot>
        {
            CreateAnswer()
        };

        var snapshot = new QuestionBlankSnapshot(
            Guid.NewGuid(),
            0,
            null,
            answers);

        answers.Add(CreateAnswer("MADRID"));

        Assert.Single(snapshot.AcceptedAnswers);
    }
}
