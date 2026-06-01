using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SampleWebClient.Models;

namespace SampleWebClient.Controllers;

public class HomeController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public HomeController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public IActionResult Index()
    {
        var model = new HomeViewModel
        {
            IsAuthenticated = User.Identity?.IsAuthenticated ?? false,
            Username = User.Identity?.Name
        };

        return View(model);
    }

    [Authorize]
    public async Task<IActionResult> Portal()
    {
        var model = new HomeViewModel
        {
            IsAuthenticated = User.Identity?.IsAuthenticated ?? false,
            Username = User.Identity?.Name
        };

        var accessToken = await HttpContext.GetTokenAsync("access_token");
        if (!string.IsNullOrWhiteSpace(accessToken))
        {
            model.AccessTokenPreview = accessToken.Length > 80
                ? accessToken[..80] + "..."
                : accessToken;

            try
            {
                var client = _httpClientFactory.CreateClient("SampleApi");
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
                var response = await client.GetAsync("/api/protected");

                if (response.IsSuccessStatusCode)
                {
                    var payload = await response.Content.ReadAsStringAsync();
                    model.ApiPayload = JsonSerializer.Serialize(
                        JsonSerializer.Deserialize<JsonElement>(payload),
                        new JsonSerializerOptions { WriteIndented = true });
                }
                else
                {
                    model.ApiError = $"API response {(int)response.StatusCode} - {response.ReasonPhrase}";
                }
            }
            catch (Exception ex)
            {
                model.ApiError = ex.Message;
            }
        }
        else
        {
            model.ApiError = "No access token available in session.";
        }

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
