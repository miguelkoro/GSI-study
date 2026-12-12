
using GSI.Domain.Common;
using GSI.Domain.ValueObjects;

namespace GSI.Tests.Domain;

public class QuestionOrderingItemSnapshotTests
{
    [Fact]
    public void Constructor_WithValidValues_ShouldCreateSnapshot()
    {
        var id = Guid.NewGuid();

        var snapshot = new QuestionOrderingItemSnapshot(
            id,
            "Primero",
            2);

        Assert.Equal(id, snapshot.Id);
        Assert.Equal("Primero", snapshot.Text);
        Assert.Equal(2, snapshot.CorrectPosition);
    }

    [Fact]
    public void Constructor_WithEmptyId_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => new QuestionOrderingItemSnapshot(
                Guid.Empty,
                "Primero",
                0));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_WithInvalidText_ShouldThrowDomainException(
        string? text)
    {
        Assert.Throws<DomainException>(
            () => new QuestionOrderingItemSnapshot(
                Guid.NewGuid(),
                text!,
                0));
    }

    [Fact]
    public void Constructor_WithNegativeCorrectPosition_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => new QuestionOrderingItemSnapshot(
                Guid.NewGuid(),
                "Primero",
                -1));
    }

    [Fact]
    public void Constructor_WithZeroCorrectPosition_ShouldCreateSnapshot()
    {
        var snapshot = new QuestionOrderingItemSnapshot(
            Guid.NewGuid(),
            "Primero",
            0);

        Assert.Equal(0, snapshot.CorrectPosition);
    }
}
