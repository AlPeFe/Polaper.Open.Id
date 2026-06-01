using OpenIddict.Abstractions;

namespace Polaper.OpenId.Shared.Services;

public sealed class TokenRevocationService
{
    private readonly IOpenIddictApplicationManager _applicationManager;
    private readonly IOpenIddictAuthorizationManager _authorizationManager;

    public TokenRevocationService(
        IOpenIddictApplicationManager applicationManager,
        IOpenIddictAuthorizationManager authorizationManager)
    {
        _applicationManager = applicationManager;
        _authorizationManager = authorizationManager;
    }

    public async Task<int> RevokeByClientIdAsync(string clientId, CancellationToken cancellationToken = default)
    {
        var app = await _applicationManager.FindByClientIdAsync(clientId, cancellationToken);
        if (app is null)
        {
            return 0;
        }

        var applicationId = await _applicationManager.GetIdAsync(app, cancellationToken);
        if (applicationId is null)
        {
            return 0;
        }

        var count = 0;

        await foreach (var authorization in _authorizationManager.FindByApplicationIdAsync(applicationId, cancellationToken))
        {
            await _authorizationManager.TryRevokeAsync(authorization, cancellationToken);
            count++;
        }

        return count;
    }
}
