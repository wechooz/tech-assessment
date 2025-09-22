using FluentValidation;
namespace WeChooz.TechAssessment.Application.Features.Commands.Participant.UpdateParticipant;
public class UpdateParticipantCommandValidator : AbstractValidator<UpdateParticipantCommand>
{
    public UpdateParticipantCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("L'identifiant du participant est obligatoire.");
        RuleFor(x => x.Participant)
            .NotNull()
            .WithMessage("Les informations du participant sont obligatoires.");
        When(x => x.Participant != null, () =>
        {
            RuleFor(x => x.Participant.FirstName)
                .NotEmpty()
                .WithMessage("Le prénom est obligatoire.")
                .MaximumLength(100)
                .WithMessage("Le prénom ne peut pas dépasser 100 caractères.")
                .Matches(@"^[a-zA-ZÀ-ÿ\s\-']+$")
                .WithMessage("Le prénom ne peut contenir que des lettres, espaces, tirets et apostrophes.");
            RuleFor(x => x.Participant.LastName)
                .NotEmpty()
                .WithMessage("Le nom est obligatoire.")
                .MaximumLength(100)
                .WithMessage("Le nom ne peut pas dépasser 100 caractères.")
                .Matches(@"^[a-zA-ZÀ-ÿ\s\-']+$")
                .WithMessage("Le nom ne peut contenir que des lettres, espaces, tirets et apostrophes.");
            RuleFor(x => x.Participant.Email)
                .NotEmpty()
                .WithMessage("L'adresse email est obligatoire.")
                .EmailAddress()
                .WithMessage("L'adresse email n'est pas valide.")
                .MaximumLength(255)
                .WithMessage("L'adresse email ne peut pas dépasser 255 caractères.");
            RuleFor(x => x.Participant.CompanyName)
                .NotEmpty()
                .WithMessage("Le nom de l'entreprise est obligatoire.")
                .MaximumLength(200)
                .WithMessage("Le nom de l'entreprise ne peut pas dépasser 200 caractères.");
        });
    }
}
