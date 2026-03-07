using FluentValidation;
using WeChooz.TechAssessment.Web.Features.Admin.Courses.Requests;

namespace WeChooz.TechAssessment.Web.Features.Admin.Courses.Validators;

public class CreateCourseRequestValidator : AbstractValidator<CreateCourseRequest>
{
    // Allows letters (Unicode), digits, spaces and common title punctuation.
    private const string TitlePattern = @"^[\p{L}\p{N} '\-\.\(\)\,\:\&\/\+]+$";

    // Allows letters (Unicode), spaces, hyphens, apostrophes and dots (e.g. "Jean-Pierre", "O'Brien").
    private const string NamePattern = @"^[\p{L} '\-\.]+$";

    public CreateCourseRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(256)
            .Matches(TitlePattern).WithMessage("Name contains invalid characters.");

        RuleFor(x => x.ShortDescription)
            .MaximumLength(1024);

        RuleFor(x => x.LongDescription)
            .MaximumLength(10_000);

        RuleFor(x => x.DurationInDays)
            .GreaterThan(0).WithMessage("Duration must be at least 1 day.");

        RuleFor(x => x.MaxCapacity)
            .GreaterThan(0).WithMessage("Max capacity must be at least 1.");

        RuleFor(x => x.TrainerFirstName)
            .NotEmpty().WithMessage("Trainer first name is required.")
            .MaximumLength(128)
            .Matches(NamePattern).WithMessage("Trainer first name contains invalid characters.");

        RuleFor(x => x.TrainerLastName)
            .NotEmpty().WithMessage("Trainer last name is required.")
            .MaximumLength(128)
            .Matches(NamePattern).WithMessage("Trainer last name contains invalid characters.");
    }
}
