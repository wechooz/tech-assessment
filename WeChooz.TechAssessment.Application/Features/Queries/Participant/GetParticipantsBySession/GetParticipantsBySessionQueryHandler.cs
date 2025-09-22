using AutoMapper;
using MediatR;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Domain.IRepositories;
namespace WeChooz.TechAssessment.Application.Features.Queries.Participant.GetParticipantsBySession;
public class GetParticipantsBySessionQueryHandler : IRequestHandler<GetParticipantsBySessionQuery, IEnumerable<ParticipantDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetParticipantsBySessionQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<IEnumerable<ParticipantDto>> Handle(GetParticipantsBySessionQuery request, CancellationToken cancellationToken)
    {
        var participants = await _unitOfWork.Participants.GetBySessionIdAsync(request.SessionId);
        return _mapper.Map<IEnumerable<ParticipantDto>>(participants);
    }
}
