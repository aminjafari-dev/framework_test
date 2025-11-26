using System.ComponentModel.DataAnnotations;

namespace Entekhab.Services.UserAccess.Requests;

/// <summary>
/// Payload for username-code authentication.
/// </summary>
public class LoginRequest
{
    [Required]
    [MaxLength(64)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    public string AccessCode { get; set; } = string.Empty;
}

