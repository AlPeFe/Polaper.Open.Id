using Microsoft.EntityFrameworkCore;
using OpenIddict.Abstractions;
using Polaper.OpenId.Shared.Domain;
using Polaper.OpenId.Shared.Security;

namespace Polaper.OpenId.Shared.Services;

public sealed class SeedDataService
{
    private readonly IOpenIddictApplicationManager _applicationManager;
    private readonly IOpenIddictScopeManager _scopeManager;
    private readonly IPasswordHasher _passwordHasher;

    public SeedDataService(
        IOpenIddictApplicationManager applicationManager,
        IOpenIddictScopeManager scopeManager,
        IPasswordHasher passwordHasher)
    {
        _applicationManager = applicationManager;
        _scopeManager = scopeManager;
        _passwordHasher = passwordHasher;
    }

    public async Task SeedAsync(Infrastructure.AuthDbContext dbContext, CancellationToken cancellationToken = default)
    {
        await dbContext.Database.MigrateAsync(cancellationToken);

        if (!await dbContext.AdminUsers.AnyAsync(cancellationToken))
        {
            dbContext.AdminUsers.Add(new AdminUser
            {
                Username = "admin",
                PasswordHash = _passwordHasher.HashPassword("Admin123!"),
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            });
        }

        if (!await dbContext.ApplicationScopes.AnyAsync(cancellationToken))
        {
            dbContext.ApplicationScopes.AddRange(
                new ApplicationScope { Name = "api", Description = "Access to sample API", IsDefault = true },
                new ApplicationScope { Name = "profile", Description = "Basic user profile", IsDefault = true });
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        if (await _scopeManager.FindByNameAsync("api", cancellationToken) is null)
        {
            await _scopeManager.CreateAsync(new OpenIddictScopeDescriptor
            {
                Name = "api",
                DisplayName = "Sample API"
            }, cancellationToken);
        }

        if (await _applicationManager.FindByClientIdAsync("admin-panel", cancellationToken) is null)
        {
            await _applicationManager.CreateAsync(new OpenIddictApplicationDescriptor
            {
                ClientId = "admin-panel",
                ClientType = OpenIddictConstants.ClientTypes.Public,
                DisplayName = "Admin Panel",
                ConsentType = OpenIddictConstants.ConsentTypes.Explicit,
                RedirectUris =
                {
                    new Uri("https://localhost:7008/signin-oidc"),
                    new Uri("http://localhost:5006/signin-oidc")
                },
                PostLogoutRedirectUris =
                {
                    new Uri("https://localhost:7008/signout-callback-oidc"),
                    new Uri("http://localhost:5006/signout-callback-oidc")
                },
                Permissions =
                {
                    OpenIddictConstants.Permissions.Endpoints.Authorization,
                    OpenIddictConstants.Permissions.Endpoints.Token,
                    OpenIddictConstants.Permissions.Endpoints.EndSession,
                    OpenIddictConstants.Permissions.GrantTypes.AuthorizationCode,
                    OpenIddictConstants.Permissions.ResponseTypes.Code,
                    OpenIddictConstants.Permissions.Prefixes.Scope + OpenIddictConstants.Scopes.OpenId,
                    OpenIddictConstants.Permissions.Prefixes.Scope + OpenIddictConstants.Scopes.Profile,
                    OpenIddictConstants.Permissions.Prefixes.Scope + "api",
                },
                Requirements =
                {
                    OpenIddictConstants.Requirements.Features.ProofKeyForCodeExchange
                }
            }, cancellationToken);
        }

        if (await _applicationManager.FindByClientIdAsync("sample-m2m", cancellationToken) is null)
        {
            await _applicationManager.CreateAsync(new OpenIddictApplicationDescriptor
            {
                ClientId = "sample-m2m",
                ClientSecret = "sample-secret-change-me",
                DisplayName = "Sample M2M Client",
                Permissions =
                {
                    OpenIddictConstants.Permissions.Endpoints.Token,
                    OpenIddictConstants.Permissions.GrantTypes.ClientCredentials,
                    OpenIddictConstants.Permissions.Prefixes.Scope + "api"
                }
            }, cancellationToken);
        }

        if (await _applicationManager.FindByClientIdAsync("sample-web-client", cancellationToken) is null)
        {
            await _applicationManager.CreateAsync(new OpenIddictApplicationDescriptor
            {
                ClientId = "sample-web-client",
                ClientSecret = "sample-web-client-secret",
                ClientType = OpenIddictConstants.ClientTypes.Confidential,
                DisplayName = "Sample Web OAuth Client",
                ConsentType = OpenIddictConstants.ConsentTypes.Explicit,
                RedirectUris =
                {
                    new Uri("https://localhost:7078/signin-oidc"),
                    new Uri("http://localhost:5039/signin-oidc")
                },
                PostLogoutRedirectUris =
                {
                    new Uri("https://localhost:7078/signout-callback-oidc"),
                    new Uri("http://localhost:5039/signout-callback-oidc")
                },
                Permissions =
                {
                    OpenIddictConstants.Permissions.Endpoints.Authorization,
                    OpenIddictConstants.Permissions.Endpoints.Token,
                    OpenIddictConstants.Permissions.Endpoints.EndSession,
                    OpenIddictConstants.Permissions.GrantTypes.AuthorizationCode,
                    OpenIddictConstants.Permissions.GrantTypes.RefreshToken,
                    OpenIddictConstants.Permissions.ResponseTypes.Code,
                    OpenIddictConstants.Permissions.Prefixes.Scope + OpenIddictConstants.Scopes.OpenId,
                    OpenIddictConstants.Permissions.Prefixes.Scope + OpenIddictConstants.Scopes.Profile,
                    OpenIddictConstants.Permissions.Prefixes.Scope + "api"
                },
                Requirements =
                {
                    OpenIddictConstants.Requirements.Features.ProofKeyForCodeExchange
                }
            }, cancellationToken);
        }
    }
}
