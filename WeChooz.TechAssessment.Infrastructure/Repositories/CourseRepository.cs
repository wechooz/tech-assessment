using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Domain.IRepositories;
using WeChooz.TechAssessment.Infrastructure.Persistance;

namespace WeChooz.TechAssessment.Infrastructure.Repositories;

public class CourseRepository(ApplicationDbContext context) : BaseRepository<Course>(context), ICourseRepository
{
}
