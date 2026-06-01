using AuthServer.Options;
using Microsoft.Extensions.Options;

namespace AuthServer.Services;

public sealed class FileTemplateLoginPageRenderer : ILoginPageRenderer
{
    private readonly IWebHostEnvironment _environment;
    private readonly AuthServerUiOptions _options;

    public FileTemplateLoginPageRenderer(IWebHostEnvironment environment, IOptions<AuthServerUiOptions> options)
    {
        _environment = environment;
        _options = options.Value;
    }

    public string Render(string returnUrl)
    {
        var templatePath = ResolveTemplatePath();
        var html = File.ReadAllText(templatePath);

        return html
            .Replace("{{RETURN_URL}}", returnUrl, StringComparison.Ordinal)
            .Replace("{{PAGE_TITLE}}", _options.PageTitle, StringComparison.Ordinal)
            .Replace("{{BRAND_TITLE}}", _options.BrandTitle, StringComparison.Ordinal)
            .Replace("{{SUBTITLE}}", _options.Subtitle, StringComparison.Ordinal)
            .Replace("{{HELP_TEXT}}", _options.HelpText, StringComparison.Ordinal)
            .Replace("{{ACCENT_COLOR}}", _options.AccentColor, StringComparison.Ordinal);
    }

    private string ResolveTemplatePath()
    {
        var configuredPath = _options.TemplatePath;
        if (Path.IsPathRooted(configuredPath))
        {
            return configuredPath;
        }

        return Path.Combine(_environment.ContentRootPath, configuredPath);
    }
}
