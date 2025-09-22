using FluentValidation;
namespace WeChooz.TechAssessment.Application.Features.Commands.Session.UpdateSession;
public class UpdateSessionCommandValidator : AbstractValidator<UpdateSessionCommand>
{
    public UpdateSessionCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("L'identifiant de la session est obligatoire.");
        RuleFor(x => x.Session)
            .NotNull()
            .WithMessage("Les informations de la session sont obligatoires.");
        When(x => x.Session != null, () =>
        {
            RuleFor(x => x.Session.CourseId)
                .NotEmpty()
                .WithMessage("L'identifiant du cours est obligatoire.");
            RuleFor(x => x.Session.StartDate)
                .NotEmpty()
                .WithMessage("La date de début est obligatoire.")
                .Must(BeValidFutureDate)
                .WithMessage("La date de début doit être dans le futur.");
            RuleFor(x => x.Session.DeliveryMode)
                .NotEmpty()
                .WithMessage("Le mode de délivrance est obligatoire.")
                .Must(BeValidDeliveryMode)
                .WithMessage("Le mode de délivrance doit être 'présentiel' ou 'à distance'.");
        });
    }
    private static bool BeValidFutureDate(DateTime startDate)
    {
        return startDate.Date >= DateTime.Today;
    }
    private static bool BeValidDeliveryMode(string deliveryMode)
    {
        var validModes = new[] { "présentiel", "à distance", "presentiel", "distance" };
        return validModes.Contains(deliveryMode, StringComparer.OrdinalIgnoreCase);
    }
}
