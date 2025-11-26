namespace Entekhab.Services.UserAccess.Constants;

/// <summary>
/// Defines Redis and RabbitMQ keys used throughout the service.
/// </summary>
public class PublicKeys
{
    #region Redis Keys
    public const string UserProfileCacheKey = "UserAccess:Profile:{0}";
    #endregion

    #region RabbitMQ Keys
    public const string UserExchange = "useraccess.exchange.topic";
    public const string UserRegisteredQueue = "useraccess.queue.user-registered";
    #endregion
}

