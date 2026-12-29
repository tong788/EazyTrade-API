namespace EazyTrade.ConfigurationModels
{
    public class SupabaseS3Configuration
    {
        public const string Section = "SupabaseS3Settings";
        public string BucketName { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string AccessKey { get; set; } = string.Empty;
        public string SecretKey { get; set; } = string.Empty;
        public string Endpoint { get; set; } = string.Empty;
        public string BasePublicUrl { get; set; } = string.Empty;
    }
}