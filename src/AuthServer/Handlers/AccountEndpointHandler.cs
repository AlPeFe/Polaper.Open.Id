using System.Security.Claims;
using AuthServer.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Polaper.OpenId.Shared.Services;

namespace AuthServer.Handlers;

public sealed class AccountEndpointHandler
{
    private readonly AdminUserService _adminUserService;
    private readonly ILoginPageRenderer _loginPageRenderer;

    public AccountEndpointHandler(AdminUserService adminUserService, ILoginPageRenderer loginPageRenderer)
    {
        _adminUserService = adminUserService;
        _loginPageRenderer = loginPageRenderer;
    }

    public IResult GetLoginPage(string? returnUrl)
    {
        var safeReturnUrl = string.IsNullOrWhiteSpace(returnUrl) ? "/" : returnUrl;
        var html = _loginPageRenderer.Render(safeReturnUrl);
        return Results.Content(html, "text/html");
    }

    public async Task<IResult> LoginAsync(HttpContext context)
    {
        var form = await context.Request.ReadFormAsync();
        var username = form["username"].ToString();
        var password = form["password"].ToString();
        var returnUrl = form["returnUrl"].ToString();

        var user = await _adminUserService.ValidateCredentialsAsync(username, password);
        if (user is null)
        {
            return Results.Content("Invalid credentials", "text/plain", statusCode: StatusCodes.Status401Unauthorized);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username)
        };

        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
        await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        if (string.IsNullOrWhiteSpace(returnUrl) || !Uri.IsWellFormedUriString(returnUrl, UriKind.Relative))
        {
            return Results.Redirect("/");
        }

        return Results.Redirect(returnUrl);
    }

    public async Task<IResult> LogoutAsync(HttpContext context)
    {
        await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Results.Redirect("/");
    }
}
