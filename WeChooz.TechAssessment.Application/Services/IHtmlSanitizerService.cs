namespace WeChooz.TechAssessment.Application.Services;
public interface IHtmlSanitizerService
{
    string SanitizeHtml(string html);
    string MarkdownToSafeHtml(string markdown);
}
