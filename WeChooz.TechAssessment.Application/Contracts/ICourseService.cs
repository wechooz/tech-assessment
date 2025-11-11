using WeChooz.TechAssessment.Application.DTOs;

namespace WeChooz.TechAssessment.Application.Contracts
{
    /// <summary>
    /// Defines service-level operations on courses
    /// </summary>
    public interface ICourseService
    {
        public Task<IEnumerable<CourseDto>> GetAllAsync();

        public Task<CourseDto?> GetByIdAsync(int id);

        public Task<CourseDto> CreateAsync(CourseDto dto);

        public Task UpdateAsync(CourseDto dto);

        public Task DeleteAsync(int id);
    }
}
