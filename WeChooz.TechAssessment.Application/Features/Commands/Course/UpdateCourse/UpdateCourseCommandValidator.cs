using FluentValidation;
namespace WeChooz.TechAssessment.Application.Features.Commands.Course.UpdateCourse;
public class UpdateCourseCommandValidator : AbstractValidator<UpdateCourseCommand>
{
    public UpdateCourseCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("L'identifiant du cours est obligatoire.");
        RuleFor(x => x.Course)
            .NotNull()
            .WithMessage("Les informations du cours sont obligatoires.");
        When(x => x.Course != null, () =>
        {
            RuleFor(x => x.Course.Name)
                .NotEmpty()
                .WithMessage("Le nom du cours est obligatoire.")
                .MaximumLength(200)
                .WithMessage("Le nom du cours ne peut pas dépasser 200 caractères.");
            RuleFor(x => x.Course.ShortDescription)
                .NotEmpty()
                .WithMessage("La description courte (chapo) est obligatoire.")
                .MaximumLength(500)
                .WithMessage("La description courte ne peut pas dépasser 500 caractères.");
            RuleFor(x => x.Course.LongDescription)
                .NotEmpty()
                .WithMessage("La description longue est obligatoire.")
                .MaximumLength(10000)
                .WithMessage("La description longue ne peut pas dépasser 10000 caractères.");
            RuleFor(x => x.Course.DurationInDays)
                .GreaterThan(0)
                .WithMessage("La durée doit être supérieure à 0 jour.")
                .LessThanOrEqualTo(30)
                .WithMessage("La durée ne peut pas dépasser 30 jours.");
            RuleFor(x => x.Course.TargetAudience)
                .NotEmpty()
                .WithMessage("Le public cible est obligatoire.")
                .Must(BeValidTargetAudience)
                .WithMessage("Le public cible doit être 'élu du CSE' ou 'président du CSE'.");
            RuleFor(x => x.Course.MaxCapacity)
                .GreaterThan(0)
                .WithMessage("La capacité maximale doit être supérieure à 0.")
                .LessThanOrEqualTo(100)
                .WithMessage("La capacité maximale ne peut pas dépasser 100 participants.");
            RuleFor(x => x.Course.TrainerFirstName)
                .NotEmpty()
                .WithMessage("Le prénom du formateur est obligatoire.")
                .MaximumLength(100)
                .WithMessage("Le prénom du formateur ne peut pas dépasser 100 caractères.");
            RuleFor(x => x.Course.TrainerLastName)
                .NotEmpty()
                .WithMessage("Le nom du formateur est obligatoire.")
                .MaximumLength(100)
                .WithMessage("Le nom du formateur ne peut pas dépasser 100 caractères.");
        });
    }
    private static bool BeValidTargetAudience(string targetAudience)
    {
        var validAudiences = new[]
        {
            "élu du CSE",
            "président du CSE"
        };
        return validAudiences.Contains(targetAudience, StringComparer.OrdinalIgnoreCase);
    }
}
