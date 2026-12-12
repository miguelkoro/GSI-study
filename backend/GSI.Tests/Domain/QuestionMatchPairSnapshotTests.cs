
using GSI.Domain.Common;
using GSI.Domain.ValueObjects;

namespace GSI.Tests.Domain;

public class QuestionMatchPairSnapshotTests
{
    [Fact]
    public void Constructor_WithValidValues_ShouldCreateSnapshot()
    {
        var id = Guid.NewGuid();

        var snapshot = new QuestionMatchPairSnapshot(
            id,
            "Madrid",
            "España",
            2);

        Assert.Equal(id, snapshot.Id);
        Assert.Equal("Madrid", snapshot.LeftItem);
        Assert.Equal("España", snapshot.RightItem);
        Assert.Equal(2, snapshot.Position);
    }

    [Fact]
    public void Constructor_WithEmptyId_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => new QuestionMatchPairSnapshot(
                Guid.Empty,
                "Madrid",
                "España",
                0));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_WithInvalidLeftItem_ShouldThrowDomainException(
        string? leftItem)
    {
        Assert.Throws<DomainException>(
            () => new QuestionMatchPairSnapshot(
                Guid.NewGuid(),
                leftItem!,
                "España",
                0));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_WithInvalidRightItem_ShouldThrowDomainException(
        string? rightItem)
    {
        Assert.Throws<DomainException>(
            () => new QuestionMatchPairSnapshot(
                Guid.NewGuid(),
                "Madrid",
                rightItem!,
                0));
    }

    [Fact]
    public void Constructor_WithNegativePosition_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => new QuestionMatchPairSnapshot(
                Guid.NewGuid(),
                "Madrid",
                "España",
                -1));
    }

    [Fact]
    public void Constructor_WithZeroPosition_ShouldCreateSnapshot()
    {
        var snapshot = new QuestionMatchPairSnapshot(
            Guid.NewGuid(),
            "Madrid",
            "España",
            0);

        Assert.Equal(0, snapshot.Position);
    }
}
