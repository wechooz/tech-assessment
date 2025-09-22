using MediatR;
namespace WeChooz.TechAssessment.Application.Features.Commands.Course.DeleteCourse;
public record DeleteCourseCommand(Guid Id) : IRequest<bool>;
