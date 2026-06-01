using System.Security.Claims;
using OpenIddict.Abstractions;

namespace AuthServer.Handlers;

public static class ClaimDestinations
{
    public static IEnumerable<string> Get(Claim claim)
    {
        return claim.Type switch
        {
            OpenIddictConstants.Claims.Name or OpenIddictConstants.Claims.Subject =>
                new[] { OpenIddictConstants.Destinations.AccessToken, OpenIddictConstants.Destinations.IdentityToken },
            _ => new[] { OpenIddictConstants.Destinations.AccessToken }
        };
    }
}
