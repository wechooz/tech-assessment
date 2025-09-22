using MediatR;
using WeChooz.TechAssessment.Application.DTOs;
namespace WeChooz.TechAssessment.Application.Features.Commands.Course.CreateCourse;
public record CreateCourseCommand(CourseDto Course) : IRequest<CourseDto>;
