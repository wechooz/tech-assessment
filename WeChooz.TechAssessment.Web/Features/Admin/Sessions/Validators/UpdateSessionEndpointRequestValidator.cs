using FluentValidation;
using WeChooz.TechAssessment.Web.Features.Admin.Sessions.Requests;

namespace WeChooz.TechAssessment.Web.Features.Admin.Sessions.Validators;

public class UpdateSessionEndpointRequestValidator : AbstractValidator<UpdateSessionEndpointRequest>
{
    public UpdateSessionEndpointRequestValidator()
    {
        RuleFor(x => x.CourseId)
            .NotEmpty().WithMessage("Course is required.");
        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Start date is required.");
        RuleFor(x => x.DeliveryMode)
            .IsInEnum().WithMessage("Invalid delivery mode.");
    }
}
