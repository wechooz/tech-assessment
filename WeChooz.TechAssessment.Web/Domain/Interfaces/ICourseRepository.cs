using WeChooz.TechAssessment.Web.Domain.Entities;
using WeChooz.TechAssessment.Web.Domain.Enums;

namespace WeChooz.TechAssessment.Web.Domain.Interfaces
{
    public interface ICourseRepository : IRepository<Course>
    {
        Task<Course?> GetWithSessionsAsync(int courseId);
        Task<IEnumerable<Course>> GetByTargetAudienceAsync(Audience audience);
    }
}
