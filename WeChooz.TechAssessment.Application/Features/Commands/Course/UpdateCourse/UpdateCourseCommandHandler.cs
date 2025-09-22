using AutoMapper;
using MediatR;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Application.Services;
using WeChooz.TechAssessment.Domain.IRepositories;

namespace WeChooz.TechAssessment.Application.Features.Commands.Course.UpdateCourse;

public class UpdateCourseCommandHandler(IUnitOfWork unitOfWork, IMapper mapper, IHtmlSanitizerService htmlSanitizer)
    : IRequestHandler<UpdateCourseCommand, CourseDto?>
{
    public async Task<CourseDto?> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
    {
        var existingCourse = await unitOfWork.Courses.GetByIdAsync(request.Id);
        if (existingCourse == null) return null;

        mapper.Map(request.Course, existingCourse);
        existingCourse.Id = request.Id;

        existingCourse.LongDescriptionMarkdown = htmlSanitizer.SanitizeHtml(existingCourse.LongDescriptionMarkdown);

        var updatedCourse = await unitOfWork.Courses.UpdateAsync(existingCourse);
        await unitOfWork.SaveChangesAsync();

        return mapper.Map<CourseDto>(updatedCourse);
    }
}