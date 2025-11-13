namespace WeChooz.TechAssessment.Web.Infrastructure.Errors;

public static class DomainErrors
{
    public static DomainException CapacityExceeded(string detail) =>
        new ConflictDomainException("Capacité atteinte", detail);

    public static DomainException DuplicateEmailInSession(string detail) =>
        new ConflictDomainException("Inscription dupliquée", detail);

    public static DomainException Conflict(string detail) =>
        new ConflictDomainException("Conflit", detail);

    public static DomainException NotFound(string detail) =>
        new NotFoundDomainException(detail);

    public static DomainException Validation(string detail) =>
        new ValidationFailedException(detail);

    public static DomainException Validation(string detail, IReadOnlyDictionary<string, string[]> errors) =>
        new ValidationFailedException(detail, errors);
}

public abstract class DomainException : Exception
{
    protected DomainException(string title, string detail, int statusCode, string? type = null)
        : base(detail)
    {
        Title = title;
        StatusCode = statusCode;
        Type = type ?? $"https://errors.wechooz/{GetType().Name}";
    }

    public string Title { get; }
    public int StatusCode { get; }
    public string Type { get; }
    public virtual IDictionary<string, object?> Extensions => new Dictionary<string, object?>();
}

public sealed class ConflictDomainException(string title, string detail) : DomainException(title, detail, StatusCodes.Status409Conflict) { }

public sealed class NotFoundDomainException(string detail) : DomainException("Ressource introuvable", detail, StatusCodes.Status404NotFound) { }

public sealed class ValidationFailedException(string detail, IReadOnlyDictionary<string, string[]>? errors = null) : DomainException("Validation échouée", detail, StatusCodes.Status422UnprocessableEntity)
{
    private readonly IReadOnlyDictionary<string, string[]> _errors = errors ?? new Dictionary<string, string[]>();

    public override IDictionary<string, object?> Extensions
    {
        get
        {
            if (_errors.Count == 0)
                return base.Extensions;

            return new Dictionary<string, object?> { { "errors", _errors } };
        }
    }
}
