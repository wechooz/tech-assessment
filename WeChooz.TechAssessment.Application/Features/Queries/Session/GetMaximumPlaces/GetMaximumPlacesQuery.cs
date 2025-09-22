using MediatR;
namespace WeChooz.TechAssessment.Application.Features.Queries.Session.GetMaximumPlaces;
public record GetMaximumPlacesQuery(Guid SessionId) : IRequest<int>;
