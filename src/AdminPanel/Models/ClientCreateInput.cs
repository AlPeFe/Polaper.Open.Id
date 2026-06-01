using System.ComponentModel.DataAnnotations;

namespace AdminPanel.Models;

public sealed class ClientCreateInput
{
    [Required]
    [StringLength(64, MinimumLength = 3)]
    public string ClientId { get; set; } = string.Empty;

    [Required]
    [StringLength(128)]
    public string DisplayName { get; set; } = string.Empty;

    [Required]
    [StringLength(64)]
    public string Scope { get; set; } = "api";
}
