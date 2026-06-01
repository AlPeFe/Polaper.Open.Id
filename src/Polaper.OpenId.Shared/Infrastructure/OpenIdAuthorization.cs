using OpenIddict.EntityFrameworkCore.Models;

namespace Polaper.OpenId.Shared.Infrastructure;

public sealed class OpenIdAuthorization : OpenIddictEntityFrameworkCoreAuthorization<int, OpenIdApplication, OpenIdToken>
{
}
