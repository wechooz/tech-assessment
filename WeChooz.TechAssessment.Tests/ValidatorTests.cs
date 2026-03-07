using FluentValidation.TestHelper;
using WeChooz.TechAssessment.Domain.Enums;
using WeChooz.TechAssessment.Web.Features.Admin.Courses.Requests;
using WeChooz.TechAssessment.Web.Features.Admin.Courses.Validators;
using WeChooz.TechAssessment.Web.Features.Admin.Participants.Requests;
using WeChooz.TechAssessment.Web.Features.Admin.Participants.Validators;
using WeChooz.TechAssessment.Web.Features.Public.Sessions.Requests;
using WeChooz.TechAssessment.Web.Features.Public.Sessions.Validators;

namespace WeChooz.TechAssessment.Tests;

public class ValidatorTests
{
    // ── ListPublicSessionsRequestValidator ───────────────────────────────────

    private readonly ListPublicSessionsRequestValidator _publicSessionsValidator = new();

    [Fact]
    public void PublicSessions_Passes_WhenNoDates()
    {
        var result = _publicSessionsValidator.TestValidate(new ListPublicSessionsRequest());
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void PublicSessions_Passes_WhenOnlyFromDate()
    {
        var result = _publicSessionsValidator.TestValidate(
            new ListPublicSessionsRequest { FromDate = DateTime.UtcNow });
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void PublicSessions_Passes_WhenFromDateEqualsToDate()
    {
        var date = DateTime.UtcNow.Date;
        var result = _publicSessionsValidator.TestValidate(
            new ListPublicSessionsRequest { FromDate = date, ToDate = date });
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void PublicSessions_Passes_WhenFromDateBeforeToDate()
    {
        var result = _publicSessionsValidator.TestValidate(new ListPublicSessionsRequest
        {
            FromDate = DateTime.UtcNow,
            ToDate = DateTime.UtcNow.AddDays(30)
        });
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void PublicSessions_Fails_WhenFromDateAfterToDate()
    {
        var result = _publicSessionsValidator.TestValidate(new ListPublicSessionsRequest
        {
            FromDate = DateTime.UtcNow.AddDays(30),
            ToDate = DateTime.UtcNow
        });
        result.ShouldHaveValidationErrorFor(x => x.FromDate)
              .WithErrorMessage("'fromDate' must be earlier than or equal to 'toDate'.");
    }

    // ── CreateCourseRequestValidator ─────────────────────────────────────────

    private readonly CreateCourseRequestValidator _createCourseValidator = new();

    private static CreateCourseRequest ValidCourseRequest() => new(
        Name: "Droit syndical",
        ShortDescription: "Formation de base",
        LongDescription: "Description longue",
        DurationInDays: 2,
        TargetAudience: TargetAudience.Elu,
        MaxCapacity: 10,
        TrainerFirstName: "Jean-Pierre",
        TrainerLastName: "O'Brien");

    [Fact]
    public void CreateCourse_Passes_WithValidRequest()
    {
        _createCourseValidator.TestValidate(ValidCourseRequest())
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void CreateCourse_Passes_WithUnicodeAccents()
    {
        var req = ValidCourseRequest() with { Name = "Réglementation & Sécurité", TrainerFirstName = "Élodie", TrainerLastName = "Müller" };
        _createCourseValidator.TestValidate(req).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void CreateCourse_Fails_WhenNameEmpty()
    {
        var req = ValidCourseRequest() with { Name = "" };
        _createCourseValidator.TestValidate(req)
            .ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void CreateCourse_Fails_WhenNameTooLong()
    {
        var req = ValidCourseRequest() with { Name = new string('A', 257) };
        _createCourseValidator.TestValidate(req)
            .ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void CreateCourse_Fails_WhenNameContainsScript()
    {
        var req = ValidCourseRequest() with { Name = "<script>alert(1)</script>" };
        _createCourseValidator.TestValidate(req)
            .ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void CreateCourse_Fails_WhenLongDescriptionExceedsLimit()
    {
        var req = ValidCourseRequest() with { LongDescription = new string('x', 10_001) };
        _createCourseValidator.TestValidate(req)
            .ShouldHaveValidationErrorFor(x => x.LongDescription);
    }

    [Fact]
    public void CreateCourse_Fails_WhenTrainerFirstNameContainsDigits()
    {
        var req = ValidCourseRequest() with { TrainerFirstName = "Jean2" };
        _createCourseValidator.TestValidate(req)
            .ShouldHaveValidationErrorFor(x => x.TrainerFirstName);
    }

    [Fact]
    public void CreateCourse_Passes_WhenTrainerNameHasHyphenAndApostrophe()
    {
        var req = ValidCourseRequest() with { TrainerFirstName = "Jean-Pierre", TrainerLastName = "O'Brien" };
        _createCourseValidator.TestValidate(req).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void CreateCourse_Fails_WhenDurationIsZero()
    {
        var req = ValidCourseRequest() with { DurationInDays = 0 };
        _createCourseValidator.TestValidate(req)
            .ShouldHaveValidationErrorFor(x => x.DurationInDays);
    }

    [Fact]
    public void CreateCourse_Fails_WhenMaxCapacityIsZero()
    {
        var req = ValidCourseRequest() with { MaxCapacity = 0 };
        _createCourseValidator.TestValidate(req)
            .ShouldHaveValidationErrorFor(x => x.MaxCapacity);
    }

    // ── CreateParticipantRequestValidator ────────────────────────────────────

    private readonly CreateParticipantRequestValidator _participantValidator = new();

    private static CreateParticipantRequest ValidParticipantRequest() => new()
    {
        SessionId = Guid.NewGuid(),
        LastName = "Dupont",
        FirstName = "Marie-Claire",
        Email = "marie.dupont@example.com",
        CompanyName = "Acme & Co."
    };

    [Fact]
    public void CreateParticipant_Passes_WithValidRequest()
    {
        _participantValidator.TestValidate(ValidParticipantRequest())
            .ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void CreateParticipant_Passes_WhenCompanyNameEmpty()
    {
        var req = ValidParticipantRequest();
        req.CompanyName = "";
        _participantValidator.TestValidate(req).ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void CreateParticipant_Fails_WhenFirstNameContainsDigits()
    {
        var req = ValidParticipantRequest();
        req.FirstName = "Marie2";
        _participantValidator.TestValidate(req)
            .ShouldHaveValidationErrorFor(x => x.FirstName);
    }

    [Fact]
    public void CreateParticipant_Fails_WhenLastNameContainsSqlInjection()
    {
        var req = ValidParticipantRequest();
        req.LastName = "'; DROP TABLE Participants;--";
        _participantValidator.TestValidate(req)
            .ShouldHaveValidationErrorFor(x => x.LastName);
    }

    [Fact]
    public void CreateParticipant_Fails_WhenEmailInvalid()
    {
        var req = ValidParticipantRequest();
        req.Email = "not-an-email";
        _participantValidator.TestValidate(req)
            .ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void CreateParticipant_Fails_WhenCompanyNameContainsScript()
    {
        var req = ValidParticipantRequest();
        req.CompanyName = "<script>alert(1)</script>";
        _participantValidator.TestValidate(req)
            .ShouldHaveValidationErrorFor(x => x.CompanyName);
    }

    [Fact]
    public void CreateParticipant_Passes_WhenNameHasUnicodeAndHyphen()
    {
        var req = ValidParticipantRequest();
        req.FirstName = "Élodie";
        req.LastName = "Müller-García";
        _participantValidator.TestValidate(req).ShouldNotHaveAnyValidationErrors();
    }
}
