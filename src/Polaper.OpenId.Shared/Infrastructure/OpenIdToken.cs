using OpenIddict.EntityFrameworkCore.Models;

namespace Polaper.OpenId.Shared.Infrastructure;

public sealed class OpenIdToken : OpenIddictEntityFrameworkCoreToken<int, OpenIdApplication, OpenIdAuthorization>
{
}
