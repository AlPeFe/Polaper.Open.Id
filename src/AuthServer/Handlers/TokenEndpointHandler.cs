using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;

namespace AuthServer.Handlers;

public sealed class TokenEndpointHandler
{
    public async Task<IResult> HandleAsync(HttpContext httpContext)
    {
        if (!httpContext.Request.HasFormContentType)
        {
            return Results.BadRequest("Invalid token request.");
        }

        var grantType = httpContext.Request.Form["grant_type"].ToString();

        if (string.Equals(grantType, OpenIddictConstants.GrantTypes.ClientCredentials, StringComparison.Ordinal))
        {
            return HandleClientCredentials(httpContext);
        }

        if (string.Equals(grantType, OpenIddictConstants.GrantTypes.AuthorizationCode, StringComparison.Ordinal)
            || string.Equals(grantType, OpenIddictConstants.GrantTypes.RefreshToken, StringComparison.Ordinal))
        {
            return await HandleCodeOrRefreshAsync(httpContext);
        }

        return Results.BadRequest("Unsupported grant type.");
    }

    private static IResult HandleClientCredentials(HttpContext httpContext)
    {
        var scopesValue = httpContext.Request.Form["scope"].ToString();
        var scopes = scopesValue.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var clientId = httpContext.Request.Form["client_id"].ToString();

        var identity = new ClaimsIdentity(
            authenticationType: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme,
            nameType: OpenIddictConstants.Claims.Name,
            roleType: OpenIddictConstants.Claims.Role);

        identity.SetClaim(OpenIddictConstants.Claims.Subject, clientId);
        identity.SetClaim(OpenIddictConstants.Claims.Name, clientId);

        var principal = new ClaimsPrincipal(identity);
        principal.SetScopes(scopes);
        principal.SetResources("sample_api");

        foreach (var claim in principal.Claims)
        {
            claim.SetDestinations(ClaimDestinations.Get(claim));
        }

        return Results.SignIn(principal, null, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
    }

    private static async Task<IResult> HandleCodeOrRefreshAsync(HttpContext httpContext)
    {
        var result = await httpContext.AuthenticateAsync(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        if (!result.Succeeded || result.Principal is null)
        {
            return Results.Forbid(authenticationSchemes: [OpenIddictServerAspNetCoreDefaults.AuthenticationScheme]);
        }

        return Results.SignIn(result.Principal, null, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
    }
}
