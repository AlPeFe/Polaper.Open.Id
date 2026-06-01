namespace SampleWebClient.Models;

public sealed class HomeViewModel
{
    public bool IsAuthenticated { get; set; }
    public string? Username { get; set; }
    public string? AccessTokenPreview { get; set; }
    public string? ApiPayload { get; set; }
    public string? ApiError { get; set; }
}
