using Ganss.Xss;
using Markdig;

namespace WeChooz.TechAssessment.Web.Admin;

internal static class CourseContentFormatter
{
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder()
        .UseAdvancedExtensions()
        .Build();

    public static (string? Markdown, string? Html) Normalize(string? markdown, string? html)
    {
        var normalizedMarkdown = NormalizeInput(markdown);
        var normalizedHtml = NormalizeInput(html);

        if (normalizedMarkdown is not null)
        {
            var rendered = Markdown.ToHtml(normalizedMarkdown, Pipeline);
            return (normalizedMarkdown, Sanitize(rendered));
        }

        return (null, Sanitize(normalizedHtml));
    }

    private static string? NormalizeInput(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();
        return trimmed.Length == 0 ? null : trimmed;
    }

    private static string? Sanitize(string? html)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return null;
        }

        var sanitizer = CreateSanitizer();
        var cleaned = sanitizer.Sanitize(html);
        return string.IsNullOrWhiteSpace(cleaned) ? null : cleaned.Trim();
    }

    private static HtmlSanitizer CreateSanitizer()
    {
        var sanitizer = new HtmlSanitizer();
        sanitizer.AllowedAttributes.Add("target");
        sanitizer.AllowedAttributes.Add("rel");
        sanitizer.AllowedAttributes.Add("style");
        sanitizer.AllowedCssProperties.Add("color");
        sanitizer.AllowedSchemes.Add("mailto");
        sanitizer.AllowedTags.Add("u");
        sanitizer.AllowedTags.Add("span");
        return sanitizer;
    }
}
