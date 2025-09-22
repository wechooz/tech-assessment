using AutoMapper;
using MediatR;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Domain.IRepositories;

namespace WeChooz.TechAssessment.Application.Features.Queries.Session.SearchSessions;

public class SearchSessionsQueryHandler(ISessionRepository sessionRepository, IMapper mapper)
    : IRequestHandler<SearchSessionsQuery, SessionSearchResult>
{
    public async Task<SessionSearchResult> Handle(SearchSessionsQuery request, CancellationToken cancellationToken)
    {
        var (sessions, totalCount) = await sessionRepository.SearchSessionsAsync(
            request.SearchQuery,
            request.TargetAudience,
            request.DeliveryMode,
            request.DateFilter,
            request.DateValue,
            request.StartDate,
            request.EndDate,
            request.Page,
            request.PageSize);

        var sessionDtos = mapper.Map<IEnumerable<SessionDto>>(sessions);
        var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

        return new SessionSearchResult
        {
            Sessions = sessionDtos,
            TotalCount = totalCount,
            TotalPages = totalPages,
            CurrentPage = request.Page,
            HasPreviousPage = request.Page > 1,
            HasNextPage = request.Page < totalPages
        };
    }
}