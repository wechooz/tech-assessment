using Microsoft.AspNetCore.Mvc;

namespace WeChooz.TechAssessment.Web.Features.Admin.Participants.Requests;

public class DeleteParticipantRequest
{
    [FromRoute]
    public Guid SessionId { get; set; }
    [FromRoute]
    public Guid Id { get; set; }
}
