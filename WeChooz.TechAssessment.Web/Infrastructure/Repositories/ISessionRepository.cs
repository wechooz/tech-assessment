using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WeChooz.TechAssessment.Web.Admin.Dto;
using WeChooz.TechAssessment.Web.Infrastructure.Repositories.Models;
using WeChooz.TechAssessment.Web.Infrastructure.Validation;
using WeChooz.TechAssessment.Web.Public.Dto;

namespace WeChooz.TechAssessment.Web.Infrastructure.Repositories;

internal interface ISessionRepository
{
    Task<PagedResult<SessionListItemDto>> SearchPublicSessionsAsync(
        PublicSessionFilters filters,
        int pageNumber,
        int pageSize,
        string sortBy,
        string sortDirection,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<SessionListItemDto>> ListPublicSessionsAsync(
        string? audience,
        string? mode,
        DateTime? startFrom,
        DateTime? startTo,
        CancellationToken cancellationToken);

    Task<SessionDetailDto?> GetPublicSessionDetailAsync(int id, CancellationToken cancellationToken);

    Task<IReadOnlyList<SessionAdminListItem>> ListAdminSessionsAsync(CancellationToken cancellationToken);
    Task<SessionAdminDetail?> GetAdminSessionDetailAsync(int id, CancellationToken cancellationToken);
    Task<SessionAdminDetail> CreateAdminSessionAsync(SessionWriteModel session, CancellationToken cancellationToken);
    Task<SessionAdminDetail?> UpdateAdminSessionAsync(int id, SessionWriteModel session, CancellationToken cancellationToken);
    Task<bool> DeleteAdminSessionAsync(int id, CancellationToken cancellationToken);
}
