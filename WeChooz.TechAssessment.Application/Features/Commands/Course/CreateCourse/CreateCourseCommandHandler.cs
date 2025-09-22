using AutoMapper;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Application.Services;
using WeChooz.TechAssessment.Domain.IRepositories;

namespace WeChooz.TechAssessment.Application.Features.Commands.Course.CreateCourse;

public class CreateCourseCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, IDistributedCache cache, IHtmlSanitizerService htmlSanitizer)
    : IRequestHandler<CreateCourseCommand, CourseDto>
{
    private const string COURSES_CACHE_KEY = "courses:all";

    public async Task<CourseDto> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
    {
        var course = mapper.Map<Domain.Entities.Course>(request.Course);
        course.Id = Guid.NewGuid();

        course.LongDescriptionMarkdown = htmlSanitizer.SanitizeHtml(course.LongDescriptionMarkdown);

        var createdCourse = await unitOfWork.Courses.AddAsync(course);
        await unitOfWork.SaveChangesAsync();
        await cache.RemoveAsync(COURSES_CACHE_KEY, cancellationToken);

        return mapper.Map<CourseDto>(createdCourse);
    }
}