using GSI.Domain.Common;
using GSI.Domain.Entities;
using GSI.Domain.Enums;

namespace GSI.Tests.Domain;

public class QuestionSourceTests
{
    [Fact]
    public void Constructor_WithValidData_CreatesSource()
    {
        var questionId = Guid.NewGuid();

        var source = new QuestionSource(
            questionId,
            QuestionReferenceType.OfficialExam,
            "Examen oficial GSI 2024",
            "INAP",
            2024,
            "Cuerpo de Gestión de Sistemas e Informática",
            "Primer ejercicio",
            18,
            "Cuestionario oficial",
            6);

        Assert.NotEqual(Guid.Empty, source.Id);
        Assert.Equal(questionId, source.QuestionId);
        Assert.Equal(QuestionReferenceType.OfficialExam, source.SourceType);
        Assert.Equal("Examen oficial GSI 2024", source.Title);
        Assert.Equal(2024, source.Year);
        Assert.Equal(18, source.QuestionNumber);
        Assert.Equal(6, source.PageNumber);
    }

    [Fact]
    public void Constructor_WithEmptyTitle_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            new QuestionSource(
                Guid.NewGuid(),
                QuestionReferenceType.Manual,
                "   "));
    }

    [Fact]
    public void Constructor_WithInvalidYear_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            new QuestionSource(
                Guid.NewGuid(),
                QuestionReferenceType.OfficialExam,
                "Examen",
                year: 0));
    }

    [Fact]
    public void Constructor_WithInvalidPageNumber_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            new QuestionSource(
                Guid.NewGuid(),
                QuestionReferenceType.Legislation,
                "Ley",
                pageNumber: -1));
    }

    [Fact]
    public void Constructor_WithInvalidQuestionNumber_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            new QuestionSource(
                Guid.NewGuid(),
                QuestionReferenceType.OfficialExam,
                "Examen",
                questionNumber: 0));
    }
}