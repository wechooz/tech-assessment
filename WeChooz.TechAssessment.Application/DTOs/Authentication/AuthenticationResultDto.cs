namespace WeChooz.TechAssessment.Application.DTOs.Authentication;
public class AuthenticationResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public UserDto? User { get; set; }
}
