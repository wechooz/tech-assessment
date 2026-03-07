using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Domain.Enums;

namespace WeChooz.TechAssessment.Web.Features.Public.Sessions.Requests;

public class ListPublicSessionsRequest
{
    [FromQuery(Name = "targetAudience")]
    public TargetAudience? Audience { get; set; }

    [FromQuery]
    public DeliveryMode? DeliveryMode { get; set; }

    [FromQuery(Name = "fromDate")]
    public DateTime? FromDate { get; set; }

    [FromQuery(Name = "toDate")]
    public DateTime? ToDate { get; set; }

    [FromQuery]
    public int Page { get; set; } = 1;

    [FromQuery]
    public int PageSize { get; set; } = 12;
}
