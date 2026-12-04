using System.Text.Json.Serialization;
using FeedBridge.Enums;
using FeedBridge.Interfaces;

namespace FeedBridge.Models
{
    public class CatalogItem(string originalTitle, Category? category, DateTime publishedDate) : ICatalogItem
    {
        [JsonIgnore]
        public string OriginalTitle { get; set; } = originalTitle;

        [JsonIgnore]
        public Category? Category { get; set; } = category;

        [JsonIgnore]
        public DateTime PublishedDate { get; set; } = publishedDate;
    }
}