using FluentValidation;
namespace WeChooz.TechAssessment.Application.Features.Commands.Session.DeleteSession;
public class DeleteSessionCommandValidator : AbstractValidator<DeleteSessionCommand>
{
    public DeleteSessionCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("L'identifiant de la session à supprimer est obligatoire.");
    }
}
