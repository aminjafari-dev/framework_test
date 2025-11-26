using System.ComponentModel;

namespace Entekhab.Services.UserAccess.Enums;

/// <summary>
/// Represents the lifecycle state of a user account.
/// </summary>
public enum UserStatus
{
    [Description("Inactive user")]
    Inactive = 0,

    [Description("Active user")]
    Active = 1,

    [Description("Suspended user")]
    Suspended = 2
}

