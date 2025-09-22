using MediatR;
using WeChooz.TechAssessment.Application.DTOs;
namespace WeChooz.TechAssessment.Application.Features.Commands.Course.UpdateCourse;
public record UpdateCourseCommand(Guid Id, CourseDto Course) : IRequest<CourseDto?>;
