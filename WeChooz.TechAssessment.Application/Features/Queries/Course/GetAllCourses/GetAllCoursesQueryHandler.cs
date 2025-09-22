using AutoMapper;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Application.Services;
using WeChooz.TechAssessment.Domain.IRepositories;

namespace WeChooz.TechAssessment.Application.Features.Queries.Course.GetAllCourses;

public class GetAllCoursesQueryHandler(
    ICourseRepository courseRepository,
    IMapper mapper,
    IHtmlSanitizerService htmlSanitizer,
    IDistributedCache cache) : IRequestHandler<GetAllCoursesQuery, IEnumerable<CourseDto>>
{
    private const string CACHE_KEY = "courses:all";
    private static readonly TimeSpan CacheExpiration = TimeSpan.FromMinutes(15);

    public async Task<IEnumerable<CourseDto>> Handle(GetAllCoursesQuery request, CancellationToken cancellationToken)
    {
        var cachedData = await cache.GetStringAsync(CACHE_KEY, cancellationToken);
        if (!string.IsNullOrEmpty(cachedData))
        {
            var cachedCourses = JsonSerializer.Deserialize<IEnumerable<CourseDto>>(cachedData);
            if (cachedCourses != null)
                return cachedCourses;
        }

        var courses = await courseRepository.GetAllAsync();
        var courseDtos = mapper.Map<IEnumerable<CourseDto>>(courses);

        foreach (var courseDto in courseDtos.Where(c => !string.IsNullOrEmpty(c.LongDescription)))
        {
            courseDto.LongDescription = htmlSanitizer.MarkdownToSafeHtml(courseDto.LongDescription);
        }

        var serializedData = JsonSerializer.Serialize(courseDtos);
        var cacheOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = CacheExpiration
        };
        await cache.SetStringAsync(CACHE_KEY, serializedData, cacheOptions, cancellationToken);

        return courseDtos;
    }
}