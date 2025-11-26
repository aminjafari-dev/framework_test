using System.ComponentModel.DataAnnotations;
using Entekhab.Services.UserAccess.Enums;

namespace Entekhab.Services.UserAccess.Requests;

/// <summary>
/// Represents editable profile fields.
/// </summary>
public class UpdateProfileRequest
{
    [MaxLength(128)]
    public string? DisplayName { get; set; }

    [EmailAddress]
    [MaxLength(256)]
    public string? Email { get; set; }

    [MaxLength(512)]
    public string? Bio { get; set; }

    public UserStatus Status { get; set; } = UserStatus.Active;
}

