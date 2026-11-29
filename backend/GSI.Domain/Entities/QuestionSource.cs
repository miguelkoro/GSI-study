
using GSI.Domain.Common;
using GSI.Domain.Enums;

namespace GSI.Domain.Entities;

public class QuestionSource
{
    private QuestionSource() { }

    public QuestionSource(
        Guid questionId,
        QuestionReferenceType referenceType,
        string title,
        string? organization = null,
        int? year = null,
        string? examName = null,
        string? exercise = null,
        int? questionNumber = null,
        string? documentReference = null,
        int? pageNumber = null,
        string? url = null,
        string? notes = null)
    {
        Id = Guid.NewGuid();

        QuestionId = Guard.AgainstEmptyGuid(
            questionId, nameof(questionId));

        ReferenceType = Guard.AgainstInvalidEnum(
            referenceType, nameof(referenceType));

        Title = Guard.AgainstNullOrWhiteSpace(
            title, nameof(title));

        Organization = organization?.Trim();
        Year = year;
        ExamName = examName?.Trim();
        Exercise = exercise?.Trim();
        QuestionNumber = questionNumber;
        DocumentReference = documentReference?.Trim();
        PageNumber = pageNumber;
        Url = url?.Trim();
        Notes = notes?.Trim();

        ValidateMetadata();
    }

    public Guid Id { get; private set; }
    public Guid QuestionId { get; private set; }
    public QuestionReferenceType ReferenceType { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Organization { get; private set; }
    public int? Year { get; private set; }
    public string? ExamName { get; private set; }
    public string? Exercise { get; private set; }
    public int? QuestionNumber { get; private set; }
    public string? DocumentReference { get; private set; }
    public int? PageNumber { get; private set; }
    public string? Url { get; private set; }
    public string? Notes { get; private set; }

    public Question Question { get; private set; } = null!;

    private void ValidateMetadata()
    {
        if (Year.HasValue && Year.Value <= 0)
            throw new DomainException("Year must be greater than zero.");

        if (QuestionNumber.HasValue && QuestionNumber.Value <= 0)
            throw new DomainException("Question number must be greater than zero.");

        if (PageNumber.HasValue && PageNumber.Value <= 0)
            throw new DomainException("Page number must be greater than zero.");

        ValidateUrl();
    }

    private void ValidateUrl()
    {
        if (string.IsNullOrWhiteSpace(Url))
            return;

        if (!Uri.TryCreate(Url, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp
                && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new DomainException(
                "URL must be an absolute HTTP or HTTPS address.");
        }
    }
}
