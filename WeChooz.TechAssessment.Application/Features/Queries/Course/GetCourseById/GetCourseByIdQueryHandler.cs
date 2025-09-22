using AutoMapper;
using MediatR;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Application.Services;
using WeChooz.TechAssessment.Domain.IRepositories;

namespace WeChooz.TechAssessment.Application.Features.Queries.Course.GetCourseById;

public class GetCourseByIdQueryHandler(ICourseRepository courseRepository, IMapper mapper, IHtmlSanitizerService htmlSanitizer)
    : IRequestHandler<GetCourseByIdQuery, CourseDto?>
{
    public async Task<CourseDto?> Handle(GetCourseByIdQuery request, CancellationToken cancellationToken)
    {
        var course = await courseRepository.GetByIdAsync(request.Id);
        if (course == null) return null;

        var courseDto = mapper.Map<CourseDto>(course);

        if (!string.IsNullOrEmpty(courseDto.LongDescription))
            courseDto.LongDescription = htmlSanitizer.MarkdownToSafeHtml(courseDto.LongDescription);

        return courseDto;
    }
}