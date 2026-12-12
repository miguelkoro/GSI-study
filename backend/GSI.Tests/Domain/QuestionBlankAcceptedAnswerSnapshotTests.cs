
using GSI.Domain.Common;
using GSI.Domain.ValueObjects;

namespace GSI.Tests.Domain;

public class QuestionBlankAcceptedAnswerSnapshotTests
{
    [Fact]
    public void Constructor_WithValidValues_ShouldCreateSnapshot()
    {
        var id = Guid.NewGuid();

        var snapshot = new QuestionBlankAcceptedAnswerSnapshot(
            id,
            "Madrid",
            true);

        Assert.Equal(id, snapshot.Id);
        Assert.Equal("Madrid", snapshot.Answer);
        Assert.True(snapshot.IsCaseSensitive);
    }

    [Fact]
    public void Constructor_WithEmptyId_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => new QuestionBlankAcceptedAnswerSnapshot(
                Guid.Empty,
                "Madrid",
                false));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_WithInvalidAnswer_ShouldThrowDomainException(
        string? answer)
    {
        Assert.Throws<DomainException>(
            () => new QuestionBlankAcceptedAnswerSnapshot(
                Guid.NewGuid(),
                answer!,
                false));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Constructor_WithCaseSensitivityValue_ShouldPreserveValue(
        bool isCaseSensitive)
    {
        var snapshot = new QuestionBlankAcceptedAnswerSnapshot(
            Guid.NewGuid(),
            "Madrid",
            isCaseSensitive);

        Assert.Equal(isCaseSensitive, snapshot.IsCaseSensitive);
    }
}
