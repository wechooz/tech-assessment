using MediatR;
using WeChooz.TechAssessment.Application.DTOs.Authentication;
namespace WeChooz.TechAssessment.Application.Features.Queries.Authentication.GetCurrentUser;
public record GetCurrentUserQuery : IRequest<UserDto?>;
