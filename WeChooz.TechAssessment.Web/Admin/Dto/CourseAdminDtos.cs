namespace WeChooz.TechAssessment.Web.Admin.Dto
{
    public sealed record CourseAdminListItem(int Id, string Title, string Audience, string DeliveryMode);
    public sealed record CourseAdminDetail(
        int Id,
        string Title,
        string? ShortDescription,
        string? LongDescriptionMarkdown,
        string? LongDescriptionHtml,
        string Audience,
        string DeliveryMode,
        int? DurationDays,
        int? MaxCapacity,
        int? DefaultTrainerId);
    public sealed record CourseCreateDto(
        string Title,
        string? ShortDescription,
        string? LongDescriptionMarkdown,
        string? LongDescriptionHtml,
        string Audience,
        string DeliveryMode,
        int? DurationDays,
        int? MaxCapacity,
        int? DefaultTrainerId);
    public sealed record CourseUpdateDto(
        string Title,
        string? ShortDescription,
        string? LongDescriptionMarkdown,
        string? LongDescriptionHtml,
        string Audience,
        string DeliveryMode,
        int? DurationDays,
        int? MaxCapacity,
        int? DefaultTrainerId);
}
