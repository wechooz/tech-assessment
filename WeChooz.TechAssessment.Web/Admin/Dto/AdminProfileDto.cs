namespace WeChooz.TechAssessment.Web.Admin.Dto
{
    public sealed record AdminProfileDto(
        string Login,
        bool CanManageCatalog,
        bool CanManageSessions,
        bool CanManageTrainers,
        bool CanManageParticipants);
}
