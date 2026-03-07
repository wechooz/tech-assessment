using FluentValidation;
using WeChooz.TechAssessment.Web.Features.Public.Sessions.Requests;

namespace WeChooz.TechAssessment.Web.Features.Public.Sessions.Validators;

public class ListPublicSessionsRequestValidator : AbstractValidator<ListPublicSessionsRequest>
{
    public ListPublicSessionsRequestValidator()
    {
        RuleFor(x => x.FromDate)
            .LessThanOrEqualTo(x => x.ToDate!.Value)
            .When(x => x.FromDate.HasValue && x.ToDate.HasValue)
            .WithMessage("'fromDate' must be earlier than or equal to 'toDate'.");

        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("'page' must be 1 or greater.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("'pageSize' must be between 1 and 100.");
    }
}
