namespace WeChooz.TechAssessment.Web.Admin.Dto
{
    public sealed record ParticipantAdminListItem(
        int Id,
        string FirstName,
        string LastName,
        string Email,
        string? CompanyName,
        string? AdminNote,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        int EnrollmentCount,
        DateTime? LastSessionStartDate,
        string? LastSessionTitle);

    public sealed record ParticipantAdminDetail(
        int Id,
        string FirstName,
        string LastName,
        string Email,
        string? CompanyName,
        string? AdminNote,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        int EnrollmentCount,
        DateTime? LastSessionStartDate,
        string? LastSessionTitle,
        IReadOnlyList<ParticipantEnrollmentHistoryItem> Enrollments);

    public sealed record ParticipantEnrollmentHistoryItem(
        int SessionId,
        string CourseTitle,
        DateTime StartDate,
        string DeliveryMode);

    public sealed record ParticipantNoteUpdateDto(string? Note);
}
