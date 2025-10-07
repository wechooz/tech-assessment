using WeChooz.TechAssessment.Web.Domain.Entities;
using WeChooz.TechAssessment.Web.Domain.Interfaces;

namespace WeChooz.TechAssessment.Web.Application.Services;

public class CourseService : ICourseService
{
    private readonly ICourseRepository _courseRepository;

    public CourseService(ICourseRepository courseRepository)
    {
        _courseRepository = courseRepository;
    }

    public async Task<IEnumerable<Course>> GetAllCoursesAsync()
    {
        return await _courseRepository.GetAllAsync();
    }

    public async Task<Course?> GetCourseByIdAsync(int id)
    {
        return await _courseRepository.GetByIdAsync(id);
    }

    public async Task<Course> CreateCourseAsync(Course course)
    {
        if (course == null)
            throw new ArgumentNullException(nameof(course));

        ValidateCourse(course);

        var courseId = await _courseRepository.AddAsync(course);
        return await _courseRepository.GetByIdAsync(courseId)
               ?? throw new InvalidOperationException("Failed to create course");
    }

    public async Task<bool> UpdateCourseAsync(Course course)
    {
        if (course == null)
            throw new ArgumentNullException(nameof(course));

        ValidateCourse(course);

        var existingCourse = await _courseRepository.GetByIdAsync(course.Id);
        if (existingCourse == null)
            return false;

        return await _courseRepository.UpdateAsync(course);
    }

    public async Task<bool> DeleteCourseAsync(int id)
    {
        var courseWithSessions = await _courseRepository.GetWithSessionsAsync(id);
        if (courseWithSessions?.Sessions != null)
        {
            var activeSessions = courseWithSessions.Sessions.Where(s => s.StartDate > DateTime.Now);
            if (activeSessions.Any())
            {
                throw new InvalidOperationException("Cannot delete course with active sessions");
            }
        }

        return await _courseRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<Course>> SearchCoursesAsync(string searchTerm)
    {
        var allCourses = await GetAllCoursesAsync();

        if (string.IsNullOrWhiteSpace(searchTerm))
            return allCourses;

        return allCourses.Where(c =>
            c.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
            c.ShortDescription.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
    }

    //public async Task<IEnumerable<Course>> GetCoursesByTrainerAsync(int trainerId)
    //{
    //    var allCourses = await GetAllCoursesAsync();
    //    return allCourses.Where(c => c.TrainerId == trainerId);
    //}

    public async Task<bool> IsCourseAvailableForSessionAsync(int courseId, DateTime startDate)
    {
        var courseWithSessions = await _courseRepository.GetWithSessionsAsync(courseId);
        if (courseWithSessions?.Sessions == null)
            return courseWithSessions != null;

        return !courseWithSessions.Sessions.Any(s =>
            Math.Abs((s.StartDate - startDate).TotalDays) < courseWithSessions.DurationDays);
    }

    private static void ValidateCourse(Course course)
    {
        if (string.IsNullOrWhiteSpace(course.Name))
            throw new ArgumentException("Course name is required", nameof(course));

        if (course.MaxCapacity <= 0)
            throw new ArgumentException("Course capacity must be greater than 0", nameof(course));

        if (course.DurationDays <= 0)
            throw new ArgumentException("Course duration must be greater than 0", nameof(course));

        if (course.TrainerId <= 0)
            throw new ArgumentException("Valid trainer is required", nameof(course));
    }
}
