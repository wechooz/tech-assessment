using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.Domain.Interfaces;
using WeChooz.TechAssessment.Web.DTOs;

namespace WeChooz.TechAssessment.Web.Endpoints;

public static class CourseEndpoints
{
    public static void MapCourseEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/courses")
            .WithTags("Courses")
            .WithOpenApi();

        group.MapGet("/", async (ICourseService courseService) =>
        {
            var courses = await courseService.GetAllCoursesAsync();
            return Results.Ok(courses.Select(c => c.ToDto()));
        })
        .WithName("GetAllCourses")
        .WithSummary("Get all courses")
        .Produces<IEnumerable<CourseResponseDto>>(StatusCodes.Status200OK);

        group.MapGet("/{id:int}", async (int id, ICourseService courseService) =>
        {
            var course = await courseService.GetCourseByIdAsync(id);
            return course is not null ? Results.Ok(course.ToDto()) : Results.NotFound();
        })
        .WithName("GetCourseById")
        .WithSummary("Get course by ID")
        .Produces<CourseResponseDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/", async ([FromBody] CourseCreateRequestDto request, ICourseService courseService) =>
        {
            try
            {
                var course = await courseService.CreateCourseAsync(request.ToEntity());
                return Results.Created($"/api/courses/{course.Id}", course.ToDto());
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        })
        .WithName("CreateCourse")
        .WithSummary("Create a new course")
        .Accepts<CourseCreateRequestDto>("application/json")
        .Produces<CourseResponseDto>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapPut("/{id:int}", async (int id, [FromBody] CourseUpdateRequestDto request, ICourseService courseService) =>
        {
            if (id != request.Id)
                return Results.BadRequest(new { error = "ID mismatch" });

            try
            {
                var updated = await courseService.UpdateCourseAsync(request.ToEntity());
                return updated ? Results.NoContent() : Results.NotFound();
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        })
        .WithName("UpdateCourse")
        .WithSummary("Update an existing course")
        .Accepts<CourseUpdateRequestDto>("application/json")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound);

        group.MapDelete("/{id:int}", async (int id, ICourseService courseService) =>
        {
            try
            {
                var deleted = await courseService.DeleteCourseAsync(id);
                return deleted ? Results.NoContent() : Results.NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        })
        .WithName("DeleteCourse")
        .WithSummary("Delete a course")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound);

        group.MapGet("/search", async ([FromQuery] string? q, ICourseService courseService) =>
        {
            var courses = await courseService.SearchCoursesAsync(q ?? "");
            return Results.Ok(courses.Select(c => c.ToDto()));
        })
        .WithName("SearchCourses")
        .WithSummary("Search courses by name or description")
        .Produces<IEnumerable<CourseResponseDto>>(StatusCodes.Status200OK);

        group.MapGet("/{id:int}/availability", async (int id, [FromQuery] DateTime startDate, ICourseService courseService) =>
        {
            var isAvailable = await courseService.IsCourseAvailableForSessionAsync(id, startDate);
            return Results.Ok(new { courseId = id, startDate, isAvailable });
        })
        .WithName("CheckCourseAvailability")
        .WithSummary("Check if course is available for a specific start date")
        .Produces<object>(StatusCodes.Status200OK);
    }
}
