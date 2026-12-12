
using GSI.Domain.Common;
using GSI.Domain.ValueObjects;

namespace GSI.Tests.Domain;

public class TrueFalseSnapshotTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Constructor_WithValidValues_ShouldCreateSnapshot(
        bool correctAnswer)
    {
        var id = Guid.NewGuid();

        var snapshot = new TrueFalseSnapshot(
            id,
            correctAnswer,
            "Explicación de prueba");

        Assert.Equal(id, snapshot.Id);
        Assert.Equal(correctAnswer, snapshot.CorrectAnswer);
        Assert.Equal("Explicación de prueba", snapshot.Explanation);
    }

    [Fact]
    public void Constructor_WithEmptyId_ShouldThrowDomainException()
    {
        Assert.Throws<DomainException>(
            () => new TrueFalseSnapshot(
                Guid.Empty,
                true,
                null));
    }

    [Fact]
    public void Constructor_WithNullExplanation_ShouldAllowSnapshot()
    {
        var snapshot = new TrueFalseSnapshot(
            Guid.NewGuid(),
            true,
            null);

        Assert.Null(snapshot.Explanation);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_WithEmptyExplanation_ShouldNormalizeToNull(
        string explanation)
    {
        var snapshot = new TrueFalseSnapshot(
            Guid.NewGuid(),
            true,
            explanation);

        Assert.Null(snapshot.Explanation);
    }

    [Fact]
    public void Constructor_WithExplanationContainingWhitespace_ShouldTrimValue()
    {
        var snapshot = new TrueFalseSnapshot(
            Guid.NewGuid(),
            true,
            "  Explicación  ");

        Assert.Equal("Explicación", snapshot.Explanation);
    }
}
