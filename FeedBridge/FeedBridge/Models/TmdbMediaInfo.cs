using System.Text.Json.Serialization;

namespace FeedBridge.Models
{
    public class TmdbMediaInfo(string? posterUrl, string? backdropUrl, double rate, IList<int>? genreIds, TmdbMediaTitleInfo titleInfo)
    {
        public string? PosterUrl { get; private set; } = posterUrl;
        public string? BackdropUrl { get; private set; } = backdropUrl;
        public double Rate { get; private set; } = rate;
        public TmdbMediaTitleInfo TitleInfo { get; private set; } = titleInfo;
        public IList<int> GenreIds { get; private set; } = genreIds ?? [];

        public TmdbMediaInfo(string posterUrl, TmdbMediaTitleInfo titleInfo)
            : this(posterUrl, null, 0, null, titleInfo) { }

        public TmdbMediaInfo(string posterUrl, double rate, IList<int>? genreIds, TmdbMediaTitleInfo titleInfo)
            : this(posterUrl, null, rate, genreIds, titleInfo) { }
    }

    public class TmdbMediaTitleInfo
    {
        public string? PrimaryTitle { get; set; }
        public string? SecondaryTitle { get; set; }

        public TmdbMediaTitleInfo(string originalTitle, string? primaryTitle, string? secondaryTitle)
        {
            PrimaryTitle = primaryTitle;
            SecondaryTitle = string.IsNullOrEmpty(secondaryTitle) ? null : secondaryTitle;

            if (string.IsNullOrEmpty(PrimaryTitle))
            {
                PrimaryTitle = originalTitle;
            }

            if (string.Equals(PrimaryTitle, SecondaryTitle, StringComparison.OrdinalIgnoreCase))
            {
                SecondaryTitle = null;
            }
        }

        public TmdbMediaTitleInfo(string originalTitle)
            : this (null, originalTitle, null) { }

        [JsonConstructor]
        public TmdbMediaTitleInfo()
        {
        }
    }
}