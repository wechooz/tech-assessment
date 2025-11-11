using WeChooz.TechAssessment.Web.Admin.Dto;
using WeChooz.TechAssessment.Web.Infrastructure.Repositories;

namespace WeChooz.TechAssessment.Web.Admin;

public interface IParticipantAdminService
{
    Task<IReadOnlyList<ParticipantAdminListItem>> ListAsync(CancellationToken cancellationToken);
    Task<ParticipantAdminDetail?> GetDetailAsync(int id, CancellationToken cancellationToken);
    Task<bool> UpdateNoteAsync(int id, string? note, CancellationToken cancellationToken);
}

internal sealed class ParticipantAdminService(IParticipantRepository repository) : IParticipantAdminService
{
    public Task<IReadOnlyList<ParticipantAdminListItem>> ListAsync(CancellationToken cancellationToken)
        => repository.ListAsync(cancellationToken);

    public Task<ParticipantAdminDetail?> GetDetailAsync(int id, CancellationToken cancellationToken)
        => repository.GetDetailAsync(id, cancellationToken);

    public Task<bool> UpdateNoteAsync(int id, string? note, CancellationToken cancellationToken)
        => repository.UpdateNoteAsync(id, note, cancellationToken);
}
