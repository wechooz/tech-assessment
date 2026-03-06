using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Application.Interfaces;
using WeChooz.TechAssessment.Application.Models;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Web.Common;
using WeChooz.TechAssessment.Web.Features.Admin.Courses.Dtos;
using WeChooz.TechAssessment.Web.Features.Admin.Courses.Mappings;

namespace WeChooz.TechAssessment.Web.Features.Admin.Courses.Endpoints;

[Route("_api/admin/courses")]
[Authorize(Policy = "Formation")]
public class ListCoursesEndpoint : EndpointBaseAsync
    .WithRequest<PagedRequest>
    .WithActionResult<PagedResult<CourseListItemDto>>
{
    private readonly ICourseService _courseService;

    public ListCoursesEndpoint(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet]
    public override async Task<ActionResult<PagedResult<CourseListItemDto>>> HandleAsync(
        [FromQuery] PagedRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _courseService.GetPagedAsync(request.Page, request.PageSize, cancellationToken);
        var dto = new PagedResult<CourseListItemDto>(
            result.Items.Select(c => c.ToListItemDto()).ToList(),
            result.Total,
            result.Page,
            result.PageSize);
        return Ok(dto);
    }
}
