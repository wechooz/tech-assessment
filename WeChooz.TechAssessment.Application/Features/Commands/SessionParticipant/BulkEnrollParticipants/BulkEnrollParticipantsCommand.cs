using MediatR;
namespace WeChooz.TechAssessment.Application.Features.Commands.SessionParticipant.BulkEnrollParticipants;
public record BulkEnrollParticipantsCommand(Guid SessionId, IEnumerable<Guid> ParticipantIds) : IRequest<BulkEnrollResult>;
public class BulkEnrollResult
{
    public int SuccessCount { get; set; }
    public int FailureCount { get; set; }
    public List<string> Errors { get; set; } = new();
    public List<Guid> EnrolledParticipantIds { get; set; } = new();
    public List<Guid> FailedParticipantIds { get; set; } = new();
}
