using Microsoft.EntityFrameworkCore;
using WeChooz.TechAssessment.Web.Domain.Entities;
using WeChooz.TechAssessment.Web.Domain.Interfaces;
using WeChooz.TechAssessment.Web.Infrastructure.Data;

namespace WeChooz.TechAssessment.Web.Infrastructure.Repositories;

public class TrainerRepository : BaseRepository<Trainer>, ITrainerRepository
{
    public TrainerRepository(AppDbContext context)
        : base(context)
    {
    }

    public async Task<Trainer?> GetWithCoursesAsync(int trainerId)
    {
        return await _dbSet
            .Include(t => t.Courses.OrderBy(c => c.Name))
            .FirstOrDefaultAsync(t => t.Id == trainerId);
    }
}