using System.ComponentModel.DataAnnotations;

namespace AdminPanel.Models;

public sealed class AdminUserCreateInput
{
    [Required]
    [StringLength(128)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [StringLength(128, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;
}
