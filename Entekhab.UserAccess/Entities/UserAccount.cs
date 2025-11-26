using Entekhab.Core.Persistence.Domain;
using Entekhab.Services.UserAccess.Enums;

namespace Entekhab.Services.UserAccess.Entities;

/// <summary>
/// Represents a platform user that can authenticate with username and access code.
/// </summary>
public partial record UserAccount : EntityBase<Guid>
{
    public Guid UserAccountId { get; set; } = Guid.NewGuid();

    private string _username = string.Empty;
    private string _accessCode = string.Empty;
    private string _displayName = string.Empty;
    private string _email = string.Empty;
    private string _bio = string.Empty;
    private string _profileImagePath = string.Empty;
    private DateTime _lastLoginUtc = DateTime.UtcNow;
    private UserStatus _status = UserStatus.Active;

    public string Username
    {
        get => _username;
        set => _username = value;
    }

    public string AccessCode
    {
        get => _accessCode;
        set => _accessCode = value;
    }

    public string DisplayName
    {
        get => _displayName;
        set => _displayName = value ?? string.Empty;
    }

    public string Email
    {
        get => _email;
        set => _email = value ?? string.Empty;
    }

    public string Bio
    {
        get => _bio;
        set => _bio = value ?? string.Empty;
    }

    public string ProfileImagePath
    {
        get => _profileImagePath;
        set => _profileImagePath = value ?? string.Empty;
    }

    public DateTime LastLoginUtc
    {
        get => _lastLoginUtc;
        set => _lastLoginUtc = value;
    }

    public UserStatus Status
    {
        get => _status;
        set => _status = value;
    }
}

