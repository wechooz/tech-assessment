using FluentValidation;
using WeChooz.TechAssessment.Web.Features.Admin.Participants.Requests;

namespace WeChooz.TechAssessment.Web.Features.Admin.Participants.Validators;

public class CreateParticipantRequestValidator : AbstractValidator<CreateParticipantRequest>
{
    private const string NamePattern = @"^[\p{L} '\-\.]+$";
    private const string CompanyPattern = @"^[\p{L}\p{N} '\-\.\(\)\,\:\&\/\+]+$";

    public CreateParticipantRequestValidator()
    {
        RuleFor(x => x.SessionId)
            .NotEmpty().WithMessage("Session is required.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(128)
            .Matches(NamePattern).WithMessage("Last name contains invalid characters.");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(128)
            .Matches(NamePattern).WithMessage("First name contains invalid characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.")
            .MaximumLength(256);

        RuleFor(x => x.CompanyName)
            .MaximumLength(256)
            .Matches(CompanyPattern).When(x => !string.IsNullOrEmpty(x.CompanyName))
            .WithMessage("Company name contains invalid characters.");
    }
}
