using MediatR;
using WeChooz.TechAssessment.Application.DTOs;
namespace WeChooz.TechAssessment.Application.Features.Queries.Participant.GetAllParticipants;
public record GetAllParticipantsQuery() : IRequest<IEnumerable<ParticipantDto>>;
public record GetPaginatedParticipantsQuery(
    int Page = 1,
    int PageSize = 10,
    string? Search = null,
    string? SortBy = null,
    string? SortDirection = "asc",
    string? CompanyFilter = null
) : IRequest<PaginatedResult<ParticipantDto>>;
