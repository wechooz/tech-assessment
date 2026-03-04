using FluentValidation;
using WeChooz.TechAssessment.Web.Features.Public.Sessions.Requests;

namespace WeChooz.TechAssessment.Web.Features.Public.Sessions.Validators;

public class ListPublicSessionsRequestValidator : AbstractValidator<ListPublicSessionsRequest>
{
    public ListPublicSessionsRequestValidator()
    {
        RuleFor(x => x)
            .Must(x => !x.FromDate.HasValue || !x.ToDate.HasValue || x.FromDate!.Value <= x.ToDate!.Value)
            .WithMessage("FromDate must be before or equal to ToDate.");
    }
}
