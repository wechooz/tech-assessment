using Ganss.Xss;
using Markdig;
using WeChooz.TechAssessment.Application.Services;

namespace WeChooz.TechAssessment.Infrastructure.Services;

public class HtmlSanitizerService : IHtmlSanitizerService
{
    private readonly HtmlSanitizer _sanitizer;
    private readonly MarkdownPipeline _markdownPipeline;

    private static readonly string[] AllowedTags = [
        "p", "br", "strong", "b", "em", "i", "u", "h1", "h2", "h3", "h4", "h5", "h6",
        "ul", "ol", "li", "blockquote", "code", "pre", "a", "img", "table", "thead",
        "tbody", "tr", "th", "td", "hr", "div", "span"
    ];

    private static readonly string[] AllowedAttributes = ["href", "title", "alt", "src", "class", "id"];
    private static readonly string[] AllowedSchemes = ["http", "https", "mailto"];

    public HtmlSanitizerService()
    {
        _sanitizer = new HtmlSanitizer();
        _sanitizer.AllowedTags.Clear();
        _sanitizer.AllowedTags.UnionWith(AllowedTags);
        _sanitizer.AllowedAttributes.Clear();
        _sanitizer.AllowedAttributes.UnionWith(AllowedAttributes);
        _sanitizer.AllowedSchemes.Clear();
        _sanitizer.AllowedSchemes.UnionWith(AllowedSchemes);

        _sanitizer.RemovingAttribute += (sender, args) =>
            Console.WriteLine($"Removed dangerous attribute: {args.Attribute.Name}={args.Attribute.Value}");

        _markdownPipeline = new MarkdownPipelineBuilder()
            .UseAdvancedExtensions()
            .DisableHtml()
            .Build();
    }

    public string SanitizeHtml(string html) =>
        string.IsNullOrWhiteSpace(html) ? string.Empty : _sanitizer.Sanitize(html);

    public string MarkdownToSafeHtml(string markdown)
    {
        if (string.IsNullOrWhiteSpace(markdown))
            return string.Empty;

        var html = Markdown.ToHtml(markdown, _markdownPipeline);
        return SanitizeHtml(html);
    }
}