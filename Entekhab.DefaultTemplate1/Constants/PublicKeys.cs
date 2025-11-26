namespace Entekhab.DefaultTemplate1.Constants
{
    /// <summary>
    /// Shared Redis and RabbitMQ keys for the service.
    /// </summary>
    public class PublicKeys
    {
        #region Redis Keys
        public const string SampleCacheKey = "Sample:Cache:Key";
        #endregion

        #region RabbitMQ Keys
        public const string SampleExchange = "Sample_Exchange_Topic";
        public const string SampleQueue = "Sample_Queue";
        #endregion
    }
}
