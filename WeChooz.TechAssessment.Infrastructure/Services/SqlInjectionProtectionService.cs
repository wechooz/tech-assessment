using Microsoft.Extensions.Logging;
using System.Text.RegularExpressions;
using WeChooz.TechAssessment.Application.Services;

namespace WeChooz.TechAssessment.Infrastructure.Services;

public class SqlInjectionProtectionService(ILogger<SqlInjectionProtectionService> logger) : ISqlInjectionProtectionService
{
    private static readonly string[] SqlInjectionPatterns = [
        @"(\b(ALTER|CREATE|DELETE|DROP|EXEC(UTE){0,1}|INSERT( +INTO){0,1}|MERGE|SELECT|UPDATE|UNION( +ALL){0,1})\b)",
        @"(\b(AND|OR)\b.{1,6}?(=|>|<|\!=|<>|<=|>=))",
        @"(\b(GRANT|REVOKE)\b)",
        @"(\b(GROUP\s+BY|ORDER\s+BY|HAVING)\b)",
        @"(\bCAST\s*\()",
        @"(\bCONVERT\s*\()",
        @"(\bSUBSTRING\s*\()",
        @"(\b(OPENROWSET|OPENQUERY|OPENDATASOURCE)\b)",
        @"(\b(SP_EXECUTESQL|XP_CMDSHELL|SP_MAKEWEBTASK)\b)",
        @"(\b(WAITFOR\s+DELAY|WAITFOR\s+TIME)\b)",
        @"(\b(BENCHMARK|SLEEP)\s*\()",
        @"(UNION\s+(ALL\s+)?SELECT)",
        @"(SELECT\s+.*\s+FROM\s+INFORMATION_SCHEMA)",
        @"(SELECT\s+.*\s+FROM\s+SYS\.)",
        @"(SELECT\s+.*\s+FROM\s+DUAL)",
        @"(\|\||&&)",
        @"(--|\#|\/\*|\*\/)",
        @"(;|\x00)",
        @"(\b(CHAR|NCHAR|VARCHAR|NVARCHAR)\s*\(\s*\d+\s*\))",
        @"(\b0x[0-9A-Fa-f]+)",
        @"(\b(TRUE|FALSE)\b.*?(=|>|<|\!=|<>|<=|>=))",
        @"(\b\d+\s*(=|>|<|\!=|<>|<=|>=)\s*\d+)",
        @"(\'\s*(=|>|<|\!=|<>|<=|>=))",
        @"(\bLIKE\s+[\'\""].*[\%_].*[\'\""])",
        @"(\bIS\s+(NOT\s+)?NULL\b)",
        @"(\bEXISTS\s*\()",
        @"(\bBETWEEN\s+.*\s+AND\s+)",
        @"(\bIN\s*\([^)]*\))",
        @"(\bCASE\s+WHEN\b)"
    ];

    private static readonly Regex SqlInjectionRegex = new(
        string.Join("|", SqlInjectionPatterns),
        RegexOptions.IgnoreCase | RegexOptions.Compiled
    );

    private static readonly char[] SuspiciousCharacters = ['\'', '"', ';', '-', '/', '*', '=', '<', '>', '!', '|', '&', '(', ')', '{', '}', '[', ']'];
    public bool ValidateParameter(string parameter, string parameterName)
    {
        if (string.IsNullOrEmpty(parameter))
            return true;

        if (SqlInjectionRegex.IsMatch(parameter))
        {
            LogSuspiciousActivity(parameter, parameterName, "SQL injection pattern detected");
            return false;
        }

        var suspiciousCharCount = parameter.Count(c => SuspiciousCharacters.Contains(c));
        var suspiciousRatio = (double)suspiciousCharCount / parameter.Length;
        if (suspiciousRatio > 0.3)
        {
            LogSuspiciousActivity(parameter, parameterName, $"High suspicious character ratio: {suspiciousRatio:P}");
            return false;
        }

        if (ContainsEncodedSqlPatterns(parameter))
        {
            LogSuspiciousActivity(parameter, parameterName, "Encoded SQL injection pattern detected");
            return false;
        }
        return true;
    }

    public bool ValidateParameters(Dictionary<string, string> parameters) =>
        parameters.All(kvp => ValidateParameter(kvp.Value, kvp.Key));

    public void LogSuspiciousActivity(string suspiciousInput, string parameterName, string userContext)
    {
        logger.LogWarning(
            "Potential SQL injection attempt detected. Parameter: {ParameterName}, Input: {Input}, Context: {Context}",
            parameterName,
            suspiciousInput.Length > 100 ? suspiciousInput[..100] + "..." : suspiciousInput,
            userContext
        );
    }
    private static bool ContainsEncodedSqlPatterns(string input)
    {
        var urlDecoded = System.Net.WebUtility.UrlDecode(input);
        if (!string.Equals(input, urlDecoded, StringComparison.Ordinal))
            return SqlInjectionRegex.IsMatch(urlDecoded);

        var htmlDecoded = System.Net.WebUtility.HtmlDecode(input);
        if (!string.Equals(input, htmlDecoded, StringComparison.Ordinal))
            return SqlInjectionRegex.IsMatch(htmlDecoded);

        if (IsBase64String(input))
        {
            try
            {
                var base64Decoded = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(input));
                return SqlInjectionRegex.IsMatch(base64Decoded);
            }
            catch
            {

            }
        }
        return false;
    }

    private static bool IsBase64String(string input) =>
        !string.IsNullOrEmpty(input) &&
        input.Length % 4 == 0 &&
        input.All(c => char.IsLetterOrDigit(c) || c == '+' || c == '/' || c == '=');
}