using System.ComponentModel.DataAnnotations;

namespace Entekhab.Services.UserAccess.Requests;

/// <summary>
/// Payload required to register a new user account.
/// </summary>
public class RegisterUserRequest
{
    [Required]
    [MaxLength(64)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    public string AccessCode { get; set; } = string.Empty;

    [MaxLength(128)]
    public string? DisplayName { get; set; }

    [EmailAddress]
    [MaxLength(256)]
    public string? Email { get; set; }

    [MaxLength(512)]
    public string? Bio { get; set; }
}

