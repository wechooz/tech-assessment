using AutoMapper;
using MediatR;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Domain.IRepositories;
namespace WeChooz.TechAssessment.Application.Features.Queries.SessionParticipant.GetSessionEnrollments;
public class GetSessionEnrollmentsQueryHandler : IRequestHandler<GetSessionEnrollmentsQuery, IEnumerable<SessionParticipantDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetSessionEnrollmentsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }
    public async Task<IEnumerable<SessionParticipantDto>> Handle(GetSessionEnrollmentsQuery request, CancellationToken cancellationToken)
    {
        var enrollments = await _unitOfWork.SessionParticipants.GetBySessionIdAsync(request.SessionId);
        return enrollments.Select(sp => new SessionParticipantDto
        {
            Id = sp.Id,
            SessionId = sp.SessionId,
            ParticipantId = sp.ParticipantId,
            Status = sp.Status,
            SessionName = sp.Session?.Course?.Name ?? "",
            SessionStartDate = sp.Session?.StartDate ?? DateTime.MinValue,
            ParticipantFirstName = sp.Participant?.FirstName ?? "",
            ParticipantLastName = sp.Participant?.LastName ?? "",
            ParticipantEmail = sp.Participant?.Email ?? "",
            ParticipantCompany = sp.Participant?.CompanyName ?? ""
        });
    }
}
