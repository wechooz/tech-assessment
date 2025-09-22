using MediatR;
using WeChooz.TechAssessment.Domain.IRepositories;

namespace WeChooz.TechAssessment.Application.Features.Commands.Course.DeleteCourse;

public class DeleteCourseCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<DeleteCourseCommand, bool>
{
    public async Task<bool> Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
    {
        var course = await unitOfWork.Courses.GetByIdAsync(request.Id);
        if (course == null) return false;

        await unitOfWork.Courses.DeleteAsync(request.Id);
        await unitOfWork.SaveChangesAsync();
        return true;
    }
}