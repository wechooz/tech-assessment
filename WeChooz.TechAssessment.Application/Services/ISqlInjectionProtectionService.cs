namespace WeChooz.TechAssessment.Application.Services;
public interface ISqlInjectionProtectionService
{
    bool ValidateParameter(string parameter, string parameterName);
    bool ValidateParameters(Dictionary<string, string> parameters);
    void LogSuspiciousActivity(string suspiciousInput, string parameterName, string userContext);
}
