using FluentValidation;
namespace WeChooz.TechAssessment.Application.Features.Commands.Participant.DeleteParticipant;
public class DeleteParticipantCommandValidator : AbstractValidator<DeleteParticipantCommand>
{
    public DeleteParticipantCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("L'identifiant du participant à supprimer est obligatoire.");
    }
}
