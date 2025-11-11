using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WeChooz.TechAssessment.Web.Admin.Dto;
using WeChooz.TechAssessment.Web.Infrastructure.Repositories.Models;

namespace WeChooz.TechAssessment.Web.Infrastructure.Repositories;

internal interface ICourseRepository
{
    Task<IReadOnlyList<CourseAdminListItem>> ListAsync(CancellationToken cancellationToken);
    Task<CourseAdminDetail?> GetDetailAsync(int id, CancellationToken cancellationToken);
    Task<CourseAdminDetail> CreateAsync(CourseWriteModel course, CancellationToken cancellationToken);
    Task<CourseAdminDetail?> UpdateAsync(int id, CourseWriteModel course, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
    Task<bool> HasSessionsAsync(int id, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);
}
