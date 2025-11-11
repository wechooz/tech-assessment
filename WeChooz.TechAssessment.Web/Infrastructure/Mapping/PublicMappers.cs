using WeChooz.TechAssessment.Web.Infrastructure.Repositories.Models;
using WeChooz.TechAssessment.Web.Public.Dto;

namespace WeChooz.TechAssessment.Web.Infrastructure.Mapping;

internal static class PublicMappers
{
    public static SessionListItemDto ToDto(this PublicSessionRow row) =>
        new(row.Id, row.Title, row.ShortDescription, row.Audience, row.StartDate, row.DurationHours, row.DeliveryMode, row.SeatsLeft, row.TrainerName);

    public static SessionListItemDto ToDto(this PublicSessionPagedRow row) =>
        new(row.Id, row.Title, row.ShortDescription, row.Audience, row.StartDate, row.DurationHours, row.DeliveryMode, row.SeatsLeft, row.TrainerName);
}
