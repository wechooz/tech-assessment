using WeChooz.TechAssessment.Web.Domain.Entities;

namespace WeChooz.TechAssessment.Web.Domain.Interfaces
{
    public interface ITrainerRepository : IRepository<Trainer>
    {
        Task<Trainer?> GetWithCoursesAsync(int trainerId);
    }
}
