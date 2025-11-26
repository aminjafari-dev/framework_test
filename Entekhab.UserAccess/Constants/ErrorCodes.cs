namespace Entekhab.Services.UserAccess.Constants;

/// <summary>
/// Central repository for user access related error codes.
/// Range reserved: 10770000 - 10770999.
/// </summary>
public class ErrorCodes
{
    public const int UnknownError = 10770000;
    public const int UsernameAlreadyExists = 10770001;
    public const int InvalidCredentials = 10770002;
    public const int ProfileImageUploadFailed = 10770003;
    public const int UserNotFound = 10770004;
}

