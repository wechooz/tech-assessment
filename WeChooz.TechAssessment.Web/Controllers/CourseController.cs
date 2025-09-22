using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Application.Features.Commands.Course.CreateCourse;
using WeChooz.TechAssessment.Application.Features.Commands.Course.DeleteCourse;
using WeChooz.TechAssessment.Application.Features.Commands.Course.UpdateCourse;
using WeChooz.TechAssessment.Application.Features.Queries.Course.GetAllCourses;
using WeChooz.TechAssessment.Application.Features.Queries.Course.GetCourseById;

namespace WeChooz.TechAssessment.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CourseController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CourseDto>>> GetAllCourses()
    {
        var result = await mediator.Send(new GetAllCoursesQuery());
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CourseDto>> GetCourseById(Guid id)
    {
        var result = await mediator.Send(new GetCourseByIdQuery(id));
        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = "Formation")]
    public async Task<ActionResult<CourseDto>> CreateCourse([FromBody] CourseDto courseDto)
    {
        var result = await mediator.Send(new CreateCourseCommand(courseDto));
        return CreatedAtAction(nameof(GetCourseById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = "Formation")]
    public async Task<ActionResult<CourseDto>> UpdateCourse(Guid id, [FromBody] CourseDto courseDto)
    {
        if (id != courseDto.Id)
            return BadRequest("ID mismatch");

        var result = await mediator.Send(new UpdateCourseCommand(id, courseDto));
        return result == null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "Formation")]
    public async Task<ActionResult> DeleteCourse(Guid id)
    {
        var result = await mediator.Send(new DeleteCourseCommand(id));
        return result ? NoContent() : NotFound();
    }
}