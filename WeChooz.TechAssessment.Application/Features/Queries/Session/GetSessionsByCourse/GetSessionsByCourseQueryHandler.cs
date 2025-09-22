using AutoMapper;
using MediatR;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Domain.IRepositories;

namespace WeChooz.TechAssessment.Application.Features.Queries.Session.GetSessionsByCourse;

public class GetSessionsByCourseQueryHandler(ISessionRepository sessionRepository, IMapper mapper)
    : IRequestHandler<GetSessionsByCourseQuery, IEnumerable<SessionDto>>
{
    public async Task<IEnumerable<SessionDto>> Handle(GetSessionsByCourseQuery request, CancellationToken cancellationToken)
    {
        var sessions = await sessionRepository.GetByCourseIdAsync(request.CourseId);
        return mapper.Map<IEnumerable<SessionDto>>(sessions);
    }
}