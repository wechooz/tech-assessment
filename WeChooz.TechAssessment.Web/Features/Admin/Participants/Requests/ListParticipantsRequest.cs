using Microsoft.AspNetCore.Mvc;

namespace WeChooz.TechAssessment.Web.Features.Admin.Participants.Requests;

public class ListParticipantsRequest
{
    [FromRoute]
    public Guid SessionId { get; set; }
}
