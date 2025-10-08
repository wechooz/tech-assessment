using Microsoft.EntityFrameworkCore;
using WeChooz.TechAssessment.Web.Domain.Entities;
using WeChooz.TechAssessment.Web.Domain.Enums;
using WeChooz.TechAssessment.Web.Domain.Interfaces;
using WeChooz.TechAssessment.Web.Infrastructure.Data;

namespace WeChooz.TechAssessment.Web.Infrastructure.Repositories;

public class CourseRepository : BaseRepository<Course>, ICourseRepository
{
    public CourseRepository(AppDbContext context)
        : base(context)
    {
    }

    public override async Task<IEnumerable<Course>> GetAllAsync()
    {
        return await _dbSet
            .Select(c => new Course
        {
            Id = c.Id,
            Name = c.Name,
            ShortDescription = c.ShortDescription,
            LongDescriptionMarkdown = c.LongDescriptionMarkdown,
            DurationDays = c.DurationDays,
            TargetAudience = c.TargetAudience,
            MaxCapacity = c.MaxCapacity,
            TrainerId = c.TrainerId,
            Trainer = new Trainer
            {
                Id = c.Trainer.Id,
                FirstName = c.Trainer.FirstName,
                LastName = c.Trainer.LastName
            }
        })
        .OrderBy(c => c.Name)
            .ToListAsync();
    }
    public async Task<Course?> GetWithSessionsAsync(int courseId)
    {
        return await _dbSet
            .Include(c => c.Trainer)
            .Include(c => c.Sessions
                .OrderBy(s => s.StartDate))
                .ThenInclude(s => s.Participants
                    .OrderBy(p => p.LastName)
                    .ThenBy(p => p.FirstName))
            .FirstOrDefaultAsync(c => c.Id == courseId);
    }

    public async Task<IEnumerable<Course>> GetByTargetAudienceAsync(Audience audience)
    {
        return await _dbSet
            .Include(c => c.Trainer)
            .Where(c => c.TargetAudience == audience)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }
}
