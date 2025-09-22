using MediatR;
using WeChooz.TechAssessment.Application.DTOs;
namespace WeChooz.TechAssessment.Application.Features.Queries.Course.GetAllCourses;
public record GetAllCoursesQuery : IRequest<IEnumerable<CourseDto>>;
