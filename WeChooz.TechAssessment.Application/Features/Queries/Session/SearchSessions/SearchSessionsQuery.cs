using MediatR;
using WeChooz.TechAssessment.Application.DTOs;

namespace WeChooz.TechAssessment.Application.Features.Queries.Session.SearchSessions;

public record SearchSessionsQuery(
    string? SearchQuery,
    string? TargetAudience,
    string? DeliveryMode,
    string? DateFilter,
    DateTime? DateValue,
    DateTime? StartDate,
    DateTime? EndDate,
    int Page = 1,
    int PageSize = 10) : IRequest<SessionSearchResult>;
