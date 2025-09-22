using AutoMapper;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Domain.IRepositories;
namespace WeChooz.TechAssessment.Application.Features.Queries.Participant.GetAllParticipants;
public class GetPaginatedParticipantsQueryHandler : IRequestHandler<GetPaginatedParticipantsQuery, PaginatedResult<ParticipantDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IDistributedCache _cache;
    private static readonly TimeSpan CacheExpiration = TimeSpan.FromMinutes(1);

    public GetPaginatedParticipantsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper, IDistributedCache cache)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _cache = cache;
    }
    public async Task<PaginatedResult<ParticipantDto>> Handle(GetPaginatedParticipantsQuery request, CancellationToken cancellationToken)
    {

        var cacheKey = $"participants:paginated:{request.Page}:{request.PageSize}:{request.Search ?? ""}:{request.SortBy ?? ""}:{request.SortDirection ?? ""}:{request.CompanyFilter ?? ""}";

        var cachedData = await _cache.GetStringAsync(cacheKey, cancellationToken);
        if (!string.IsNullOrEmpty(cachedData))
        {
            var cachedResult = JsonSerializer.Deserialize<PaginatedResult<ParticipantDto>>(cachedData);
            if (cachedResult != null)
            {
                return cachedResult;
            }
        }

        var (participants, totalCount) = await _unitOfWork.Participants.GetPaginatedAsync(
            request.Page,
            request.PageSize,
            request.Search,
            request.SortBy,
            request.SortDirection,
            request.CompanyFilter);

        var participantDtos = _mapper.Map<IEnumerable<ParticipantDto>>(participants);
        var result = new PaginatedResult<ParticipantDto>
        {
            Items = participantDtos,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };

        var serializedData = JsonSerializer.Serialize(result);
        var cacheOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = CacheExpiration
        };
        await _cache.SetStringAsync(cacheKey, serializedData, cacheOptions, cancellationToken);
        return result;
    }
}