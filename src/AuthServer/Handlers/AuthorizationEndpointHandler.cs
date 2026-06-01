using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;

namespace AuthServer.Handlers;

public sealed class AuthorizationEndpointHandler
{
    public Task<IResult> HandleAsync(HttpContext httpContext)
    {
        if (httpContext.User.Identity?.IsAuthenticated is not true)
        {
            return Task.FromResult(ChallengeForLogin(httpContext));
        }

        var principal = BuildPrincipal(httpContext);
        return Task.FromResult<IResult>(Results.SignIn(
            principal,
            properties: null,
            authenticationScheme: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme));
    }

    private static IResult ChallengeForLogin(HttpContext context)
    {
        var parameters = context.Request.HasFormContentType
            ? context.Request.Form.ToList()
            : context.Request.Query.ToList();

        var returnUrl = context.Request.PathBase + context.Request.Path + QueryString.Create(parameters);
        var properties = new AuthenticationProperties { RedirectUri = returnUrl.ToString() };
        return Results.Challenge(properties);
    }

    private static ClaimsPrincipal BuildPrincipal(HttpContext context)
    {
        var identity = new ClaimsIdentity(
            authenticationType: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
            nameType: OpenIddictConstants.Claims.Name,
            roleType: OpenIddictConstants.Claims.Role);

        identity.SetClaim(OpenIddictConstants.Claims.Subject, context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty)
            .SetClaim(OpenIddictConstants.Claims.Name, context.User.Identity?.Name ?? string.Empty);

        var scopesValue = context.Request.HasFormContentType
            ? context.Request.Form["scope"].ToString()
            : context.Request.Query["scope"].ToString();

        var scopes = scopesValue.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var principal = new ClaimsPrincipal(identity);
        principal.SetScopes(scopes);
        principal.SetResources("sample_api");

        foreach (var claim in principal.Claims)
        {
            claim.SetDestinations(ClaimDestinations.Get(claim));
        }

        return principal;
    }
}
