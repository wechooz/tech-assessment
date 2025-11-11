using System;
using WeChooz.TechAssessment.Web.Admin;

namespace WeChooz.TechAssessment.Tests.Admin;

public class CourseContentFormatterTests
{
    [Fact]
    public void Normalize_RendersMarkdownAndSanitizesHtml()
    {
        // Arrange
        const string markdown = "Bonjour **monde** <script>alert('xss')</script>";

        // Act
        var (normalizedMarkdown, html) = CourseContentFormatter.Normalize(markdown, null);

        // Assert
        Assert.Equal("Bonjour **monde** <script>alert('xss')</script>", normalizedMarkdown);
        Assert.NotNull(html);
        Assert.Contains("<strong>monde</strong>", html!, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("<script>", html!, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Normalize_ReturnsSanitizedHtml_WhenMarkdownMissing()
    {
        const string htmlInput = "<p>Hello</p><img src=x onerror=\"alert(1)\" />";

        var (markdown, html) = CourseContentFormatter.Normalize(null, htmlInput);

        Assert.Null(markdown);
        Assert.NotNull(html);
        Assert.Contains("<p>Hello</p>", html!, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("onerror", html!, StringComparison.OrdinalIgnoreCase);
    }
}
