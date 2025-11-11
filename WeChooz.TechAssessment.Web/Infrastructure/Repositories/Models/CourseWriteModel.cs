namespace WeChooz.TechAssessment.Web.Infrastructure.Repositories.Models;

internal sealed record CourseWriteModel(
    string Title,
    string? ShortDescription,
    string? LongDescriptionMarkdown,
    string? LongDescriptionHtml,
    string Audience,
    string DeliveryMode,
    int? DurationDays,
    int? MaxCapacity,
    int? DefaultTrainerId);
