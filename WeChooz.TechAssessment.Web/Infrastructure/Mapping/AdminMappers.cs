using System.Collections.Generic;
using System.Linq;
using WeChooz.TechAssessment.Web.Admin.Dto;
using WeChooz.TechAssessment.Web.Infrastructure.Repositories.Models;

namespace WeChooz.TechAssessment.Web.Infrastructure.Mapping;

internal static class AdminMappers
{
    public static ParticipantAdminDetail ToDto(this ParticipantAdminDetailRow row, IEnumerable<ParticipantEnrollmentHistoryItem> enrollments) =>
        new(
            row.Id,
            row.FirstName,
            row.LastName,
            row.Email,
            row.CompanyName,
            row.AdminNote,
            row.CreatedAt,
            row.UpdatedAt,
            row.EnrollmentCount,
            row.LastSessionStartDate,
            row.LastSessionTitle,
            enrollments.ToList());
}
