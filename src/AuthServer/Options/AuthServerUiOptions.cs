namespace AuthServer.Options;

public sealed class AuthServerUiOptions
{
    public const string SectionName = "AuthServerUi";

    public string TemplatePath { get; set; } = "Templates/LoginPageTemplate.html";
    public string PageTitle { get; set; } = "Polaper OAuth Login";
    public string BrandTitle { get; set; } = "Polaper Identity";
    public string Subtitle { get; set; } = "Sign in to continue with OAuth2/OpenID Connect flow.";
    public string HelpText { get; set; } = "Sample credentials: admin / Admin123!";
    public string AccentColor { get; set; } = "#0f4c81";
}
