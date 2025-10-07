using WeChooz.TechAssessment.Web.Domain.Entities;

namespace WeChooz.TechAssessment.Web.Domain.Interfaces;

public interface ICourseService
{
    Task<IEnumerable<Course>> GetAllCoursesAsync();
    Task<Course?> GetCourseByIdAsync(int id);
    Task<Course> CreateCourseAsync(Course course);
    Task<bool> UpdateCourseAsync(Course course);
    Task<bool> DeleteCourseAsync(int id);
    Task<IEnumerable<Course>> SearchCoursesAsync(string searchTerm);
    //Task<IEnumerable<Course>> GetCoursesByTrainerAsync(int trainerId);
    Task<bool> IsCourseAvailableForSessionAsync(int courseId, DateTime startDate);
}
