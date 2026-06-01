using AuthServer.Handlers;
using Microsoft.AspNetCore.Authentication.Cookies;
using Polaper.OpenId.Shared.Infrastructure;
using Polaper.OpenId.Shared.Services;

namespace AuthServer.Extensions;

public static class WebApplicationExtensions
{
    public static async Task InitializeAuthServerAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
        var seeder = scope.ServiceProvider.GetRequiredService<SeedDataService>();
        await seeder.SeedAsync(dbContext);
    }

    public static void UseAuthServerPipeline(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
    }

    public static void MapAuthServerEndpoints(this WebApplication app)
    {
        app.MapGet("/", () => Results.Redirect("/.well-known/openid-configuration"));
        app.MapGet("/error", () => Results.Problem("Unexpected error"));
        app.MapHealthChecks("/health");

        app.MapMethods("/connect/authorize", new[] { "GET", "POST" },
            (AuthorizationEndpointHandler handler, HttpContext context) => handler.HandleAsync(context));

        app.MapPost("/connect/token",
            (TokenEndpointHandler handler, HttpContext context) => handler.HandleAsync(context));

        app.MapGet("/account/login",
            (AccountEndpointHandler handler, string? returnUrl) => handler.GetLoginPage(returnUrl));

        app.MapPost("/account/login",
            (AccountEndpointHandler handler, HttpContext context) => handler.LoginAsync(context));

        app.MapPost("/account/logout",
            (AccountEndpointHandler handler, HttpContext context) => handler.LogoutAsync(context));
    }
}
