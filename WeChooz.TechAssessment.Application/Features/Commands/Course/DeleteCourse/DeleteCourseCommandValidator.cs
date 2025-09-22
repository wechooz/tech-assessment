using FluentValidation;
namespace WeChooz.TechAssessment.Application.Features.Commands.Course.DeleteCourse;
public class DeleteCourseCommandValidator : AbstractValidator<DeleteCourseCommand>
{
    public DeleteCourseCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("L'identifiant du cours à supprimer est obligatoire.");
    }
}
