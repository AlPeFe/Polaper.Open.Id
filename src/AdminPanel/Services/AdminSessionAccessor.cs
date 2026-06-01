using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace AdminPanel.Services;

public sealed class AdminSessionAccessor
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AdminSessionAccessor(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;

    public string? Username => _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.Name);
}
