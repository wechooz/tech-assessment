using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Application.Models;
using WeChooz.TechAssessment.Domain.Entities;

namespace WeChooz.TechAssessment.Application.Services;

public class CourseService : ICourseService
{
    private readonly ICourseRepository _courseRepository;
    private readonly ISessionRepository _sessionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CourseService(ICourseRepository courseRepository, ISessionRepository sessionRepository, IUnitOfWork unitOfWork)
    {
        _courseRepository = courseRepository;
        _sessionRepository = sessionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<Course>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _courseRepository.GetAllAsync(cancellationToken);
    }

    public async Task<PagedResult<Course>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        return await _courseRepository.GetPagedAsync(page, pageSize, cancellationToken);
    }

    public async Task<Course?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _courseRepository.GetByIdAsync(id, cancellationToken);
    }

    public async Task<Course> CreateAsync(CreateCourseInput input, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var course = new Course
        {
            Id = Guid.NewGuid(),
            Name = input.Name,
            ShortDescription = input.ShortDescription,
            LongDescription = input.LongDescription,
            DurationInDays = input.DurationInDays,
            TargetAudience = input.TargetAudience,
            MaxCapacity = input.MaxCapacity,
            TrainerFirstName = input.TrainerFirstName,
            TrainerLastName = input.TrainerLastName,
            CreatedAt = now,
            UpdatedAt = now
        };
        await _courseRepository.AddAsync(course, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return course;
    }

    public async Task<Course?> UpdateAsync(Guid id, UpdateCourseInput input, CancellationToken cancellationToken = default)
    {
        var course = await _courseRepository.GetByIdAsync(id, cancellationToken);
        if (course is null)
            return null;
        course.Name = input.Name;
        course.ShortDescription = input.ShortDescription;
        course.LongDescription = input.LongDescription;
        course.DurationInDays = input.DurationInDays;
        course.TargetAudience = input.TargetAudience;
        course.MaxCapacity = input.MaxCapacity;
        course.TrainerFirstName = input.TrainerFirstName;
        course.TrainerLastName = input.TrainerLastName;
        course.UpdatedAt = DateTime.UtcNow;
        await _courseRepository.UpdateAsync(course, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return course;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var course = await _courseRepository.GetByIdAsync(id, cancellationToken);
        if (course is null)
            return false;

        // Delete linked sessions first (participants cascade via the Session → Participants FK).
        var sessions = await _sessionRepository.GetByCourseIdAsync(id, cancellationToken);
        foreach (var session in sessions)
            await _sessionRepository.DeleteAsync(session.Id, cancellationToken);

        await _courseRepository.DeleteAsync(id, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
