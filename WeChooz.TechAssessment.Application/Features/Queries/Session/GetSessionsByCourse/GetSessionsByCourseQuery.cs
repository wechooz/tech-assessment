using MediatR;
using WeChooz.TechAssessment.Application.DTOs;
namespace WeChooz.TechAssessment.Application.Features.Queries.Session.GetSessionsByCourse;
public record GetSessionsByCourseQuery(Guid CourseId) : IRequest<IEnumerable<SessionDto>>;
