using OpenIddict.Abstractions;

namespace Polaper.OpenId.Shared.Services;

public sealed class ClientManagementService
{
    private readonly IOpenIddictApplicationManager _applicationManager;

    public ClientManagementService(IOpenIddictApplicationManager applicationManager)
    {
        _applicationManager = applicationManager;
    }

    public async Task<List<ClientView>> ListAsync(CancellationToken cancellationToken = default)
    {
        var clients = new List<ClientView>();

        await foreach (var app in _applicationManager.ListAsync(count: null, offset: null, cancellationToken))
        {
            var clientId = await _applicationManager.GetClientIdAsync(app, cancellationToken) ?? string.Empty;
            var displayName = await _applicationManager.GetDisplayNameAsync(app, cancellationToken) ?? clientId;
            var permissions = await _applicationManager.GetPermissionsAsync(app, cancellationToken);
            clients.Add(new ClientView(clientId, displayName, permissions.Contains(OpenIddictConstants.Permissions.Endpoints.Token)));
        }

        return clients.OrderBy(x => x.ClientId).ToList();
    }

    public async Task<string?> CreateClientCredentialsAsync(string clientId, string displayName, string scope, CancellationToken cancellationToken = default)
    {
        var existing = await _applicationManager.FindByClientIdAsync(clientId, cancellationToken);
        if (existing is not null)
        {
            throw new InvalidOperationException("Client already exists.");
        }

        var clientSecret = Convert.ToBase64String(Guid.NewGuid().ToByteArray()) + Guid.NewGuid().ToString("N")[..8];

        var descriptor = new OpenIddictApplicationDescriptor
        {
            ClientId = clientId,
            ClientSecret = clientSecret,
            DisplayName = displayName,
            Permissions =
            {
                OpenIddictConstants.Permissions.Endpoints.Token,
                OpenIddictConstants.Permissions.GrantTypes.ClientCredentials,
                OpenIddictConstants.Permissions.Prefixes.Scope + scope
            }
        };

        await _applicationManager.CreateAsync(descriptor, cancellationToken);
        return clientSecret;
    }

    public async Task DeleteAsync(string clientId, CancellationToken cancellationToken = default)
    {
        var app = await _applicationManager.FindByClientIdAsync(clientId, cancellationToken)
            ?? throw new InvalidOperationException("Client not found.");

        await _applicationManager.DeleteAsync(app, cancellationToken);
    }
}

public sealed record ClientView(string ClientId, string DisplayName, bool HasTokenEndpointPermission);
