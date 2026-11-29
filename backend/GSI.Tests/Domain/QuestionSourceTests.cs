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
        Assert.Equal(QuestionReferenceType.OfficialExam, source.ReferenceType);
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

    [Fact]
    public void AddSource_WithValidData_AddsSourceToQuestion()
    {
        var question = new Question(
            Guid.NewGuid(),
            "¿Qué protocolo utiliza HTTPS?",
            QuestionType.SingleChoice,
            QuestionDifficulty.Medium,
            QuestionSourceType.Manual);

        var source = question.AddSource(
            QuestionReferenceType.TechnicalDocumentation,
            "RFC 9110",
            organization: "IETF",
            year: 2022,
            documentReference: "RFC 9110");

        Assert.NotNull(source);
        Assert.Equal(question.Id, source.QuestionId);
        Assert.Equal(QuestionReferenceType.TechnicalDocumentation, source.ReferenceType);
        Assert.Equal("RFC 9110", source.Title);
        Assert.Single(question.Sources);
        Assert.Same(source, question.Sources.Single());
    }

    [Theory]
    [InlineData("https://example.com")]
    [InlineData("http://example.com/document.pdf")]
    public void Constructor_WithValidUrl_CreatesSource(string url)
    {
        var source = new QuestionSource(
            Guid.NewGuid(),
            QuestionReferenceType.TechnicalDocumentation,
            "Documentación técnica",
            url: url);

        Assert.Equal(url, source.Url);
    }

    [Theory]
    [InlineData("example.com")]
    [InlineData("/documents/reference.pdf")]
    [InlineData("javascript:alert(1)")]
    [InlineData("ftp://example.com/file.pdf")]
    public void Constructor_WithInvalidUrl_ThrowsDomainException(string url)
    {
        Assert.Throws<DomainException>(() =>
            new QuestionSource(
                Guid.NewGuid(),
                QuestionReferenceType.TechnicalDocumentation,
                "Documentación técnica",
                url: url));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithEmptyUrl_CreatesSource(string? url)
    {
        var source = new QuestionSource(
            Guid.NewGuid(),
            QuestionReferenceType.Manual,
            "Manual de referencia",
            url: url);

        Assert.True(string.IsNullOrWhiteSpace(source.Url));
    }
}