using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WeChooz.TechAssessment.Web.Admin.Dto;
using WeChooz.TechAssessment.Web.Infrastructure.Repositories.Models;

namespace WeChooz.TechAssessment.Web.Infrastructure.Repositories;

internal interface ITrainerRepository
{
    Task<IReadOnlyList<TrainerAdminListItem>> ListAsync(CancellationToken cancellationToken);
    Task<TrainerAdminDetail?> GetDetailAsync(int id, CancellationToken cancellationToken);
    Task<TrainerAdminDetail> CreateAsync(TrainerWriteModel trainer, CancellationToken cancellationToken);
    Task<TrainerAdminDetail?> UpdateAsync(int id, TrainerWriteModel trainer, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
    Task<bool> EmailExistsAsync(string email, int? excludedId, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);
    Task<bool> IsInUseAsync(int id, CancellationToken cancellationToken);
}
