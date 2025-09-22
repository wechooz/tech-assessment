using MediatR;
using WeChooz.TechAssessment.Application.DTOs;
namespace WeChooz.TechAssessment.Application.Features.Queries.Course.GetCourseById;
public record GetCourseByIdQuery(Guid Id) : IRequest<CourseDto?>;
