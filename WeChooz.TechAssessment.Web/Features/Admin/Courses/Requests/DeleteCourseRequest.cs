using Microsoft.AspNetCore.Mvc;

namespace WeChooz.TechAssessment.Web.Features.Admin.Courses.Requests;

public class DeleteCourseRequest
{
    [FromRoute]
    public Guid Id { get; set; }
}
