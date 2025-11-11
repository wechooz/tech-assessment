using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WeChooz.TechAssessment.Web.Admin.Dto;

namespace WeChooz.TechAssessment.Web.Infrastructure.Repositories;

internal interface IParticipantRepository
{
    Task<IReadOnlyList<ParticipantAdminListItem>> ListAsync(CancellationToken cancellationToken);
    Task<ParticipantAdminDetail?> GetDetailAsync(int id, CancellationToken cancellationToken);
    Task<bool> UpdateNoteAsync(int id, string? note, CancellationToken cancellationToken);
}
