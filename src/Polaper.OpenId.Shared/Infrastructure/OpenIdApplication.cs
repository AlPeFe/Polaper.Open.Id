using OpenIddict.EntityFrameworkCore.Models;

namespace Polaper.OpenId.Shared.Infrastructure;

public sealed class OpenIdApplication : OpenIddictEntityFrameworkCoreApplication<int, OpenIdAuthorization, OpenIdToken>
{
}
