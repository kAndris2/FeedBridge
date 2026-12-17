using System.Text.RegularExpressions;

namespace FeedBridge.Services
{
    public class RssItemPropExtractor
    {
        public string ExtractTitle(string input)
        {
            input = Regex.Replace(input, @"\[[^\]]*\]", string.Empty);

            var match = Regex.Match(
                input,
                @"^(?<title>.+?)(?=[.\s]\(?((?:19|20)\d{2}|S\d{2}(?:E\d{2})?|\d{3,4}[pi]|BD50|BDRip|BRRip|WEBRip|WEB-DL|BluRay|HDTV|DVDRip|HDRip)\b)",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            if (!match.Success)
            {
                return input
                    .Replace('.', ' ')
                    .Trim();
            }

            return match.Groups["title"].Value
                .Replace('.', ' ')
                .Trim();
        }

        public string? ExtractQuality(string input)
        {
            var match = Regex.Match(
                input,
                @"\b(?<quality>\d{3,4}[pi])\b",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            return match.Success
                ? match.Groups["quality"].Value
                : null;
        }

        public string? ExtractReleaseYear(string input)
        {
            var match = Regex.Match(
                input,
                @"(?<!\d)(?<year>(?:19|20)\d{2}(?:-(?:19|20)\d{2})?)(?!\d)",
                RegexOptions.CultureInvariant);

            return match.Success
                ? match.Groups["year"].Value
                : null;
        }

        public string? ExtractSeasonEpisode(string input)
        {
            var match = Regex.Match(
                input,
                @"\bS\d{2}(?:E\d{2})?(?:-S\d{2})?\b",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            return match.Success
                ? match.Value
                : null;
        }

        public string? GuessLanguage(string title)
        {
            if (title.Contains("(HUN"))
                return "HUN";

            if (title.Contains("(ENG"))
                return "ENG";

            return null;
        }
    }
}