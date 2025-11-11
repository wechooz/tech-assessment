using System.Threading;
using System.Threading.Tasks;
using WeChooz.TechAssessment.Web.Infrastructure.Repositories.Models;

namespace WeChooz.TechAssessment.Web.Infrastructure.Repositories;

internal interface IEnrollmentRepository
{
    Task<EnrollmentOperationResult> EnrollAsync(int sessionId, EnrollmentRequestData request, CancellationToken cancellationToken);
}
