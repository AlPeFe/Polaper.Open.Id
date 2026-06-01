using Microsoft.EntityFrameworkCore;
using OpenIddict.EntityFrameworkCore.Models;
using Polaper.OpenId.Shared.Domain;

namespace Polaper.OpenId.Shared.Infrastructure;

public sealed class AuthDbContext : DbContext
{
    public AuthDbContext(DbContextOptions<AuthDbContext> options)
        : base(options)
    {
    }

    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
    public DbSet<ApplicationScope> ApplicationScopes => Set<ApplicationScope>();
    public DbSet<OpenIdApplication> OpenIdApplications => Set<OpenIdApplication>();
    public DbSet<OpenIdAuthorization> OpenIdAuthorizations => Set<OpenIdAuthorization>();
    public DbSet<OpenIdScope> OpenIdScopes => Set<OpenIdScope>();
    public DbSet<OpenIdToken> OpenIdTokens => Set<OpenIdToken>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.UseOpenIddict<OpenIdApplication, OpenIdAuthorization, OpenIdScope, OpenIdToken, int>();

        builder.Entity<AdminUser>(entity =>
        {
            entity.ToTable("AdminUsers");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Username).IsUnique();
            entity.Property(x => x.Username).HasMaxLength(128).IsRequired();
            entity.Property(x => x.PasswordHash).HasMaxLength(512).IsRequired();
        });

        builder.Entity<ApplicationScope>(entity =>
        {
            entity.ToTable("ApplicationScopes");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Name).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(128).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(512);
        });
    }
}
