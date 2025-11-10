namespace WeChooz.TechAssessment.Web.Admin.Dto;

public sealed record TrainerAdminListItem(int Id, string FirstName, string LastName, string Email);
public sealed record TrainerAdminDetail(int Id, string FirstName, string LastName, string Email);
public sealed record TrainerCreateDto(string FirstName, string LastName, string Email);
public sealed record TrainerUpdateDto(string FirstName, string LastName, string Email);
