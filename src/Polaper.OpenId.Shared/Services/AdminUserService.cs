using Microsoft.EntityFrameworkCore;
using Polaper.OpenId.Shared.Domain;
using Polaper.OpenId.Shared.Infrastructure;
using Polaper.OpenId.Shared.Security;

namespace Polaper.OpenId.Shared.Services;

public sealed class AdminUserService
{
    private readonly AuthDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;

    public AdminUserService(AuthDbContext dbContext, IPasswordHasher passwordHasher)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
    }

    public async Task<AdminUser?> ValidateCredentialsAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.AdminUsers
            .AsTracking()
            .SingleOrDefaultAsync(x => x.Username == username, cancellationToken);

        if (user is null || !user.IsActive)
        {
            return null;
        }

        var valid = _passwordHasher.VerifyPassword(password, user.PasswordHash, out var needsRehash);
        if (!valid)
        {
            return null;
        }

        if (needsRehash)
        {
            user.PasswordHash = _passwordHasher.HashPassword(password);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        return user;
    }

    public Task<List<AdminUser>> ListAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.AdminUsers
            .OrderBy(x => x.Username)
            .ToListAsync(cancellationToken);
    }

    public async Task<AdminUser> CreateAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        var normalizedUsername = username.Trim();
        if (string.IsNullOrWhiteSpace(normalizedUsername))
        {
            throw new InvalidOperationException("Username is required.");
        }

        if (await _dbContext.AdminUsers.AnyAsync(x => x.Username == normalizedUsername, cancellationToken))
        {
            throw new InvalidOperationException("Username already exists.");
        }

        var user = new AdminUser
        {
            Username = normalizedUsername,
            PasswordHash = _passwordHasher.HashPassword(password),
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.AdminUsers.Add(user);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return user;
    }

    public async Task ToggleStatusAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.AdminUsers.SingleAsync(x => x.Id == id, cancellationToken);
        user.IsActive = !user.IsActive;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
