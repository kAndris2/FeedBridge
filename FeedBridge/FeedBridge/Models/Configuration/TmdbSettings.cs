namespace FeedBridge.Models.Configuration
{
    public class TmdbSettings
    {
        public string ApiKey { get; set; }
        public string PrimaryLanguage {  get; set; }
        public string SecondaryLanguage { get; set; }
        public string DefaultNoPosterUrl { get; set; }
    }
}