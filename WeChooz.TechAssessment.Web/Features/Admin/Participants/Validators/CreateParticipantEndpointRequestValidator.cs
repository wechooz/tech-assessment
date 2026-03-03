using FluentValidation;
using WeChooz.TechAssessment.Web.Features.Admin.Participants.Requests;

namespace WeChooz.TechAssessment.Web.Features.Admin.Participants.Validators;

public class CreateParticipantEndpointRequestValidator : AbstractValidator<CreateParticipantEndpointRequest>
{
    public CreateParticipantEndpointRequestValidator()
    {
        RuleFor(x => x.SessionId)
            .NotEmpty().WithMessage("Session is required.");
        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(128);
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(128);
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.")
            .MaximumLength(256);
        RuleFor(x => x.CompanyName)
            .MaximumLength(256);
    }
}
