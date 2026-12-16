using FeedBridge.Services;

namespace FeedBridge.Tests
{
    public class RssItemPropExtractorTests
    {
        private readonly RssItemPropExtractor _propExtractor = new();

        [Theory]
        [InlineData("This is the title [Movie (HUN SD)]", "This is the title")]
        [InlineData("This is the title BDRip", "This is the title")]
        [InlineData("This.is.the.title.2024.BDRip.x264.Asd-Full", "This is the title")]
        [InlineData("This, is the title! 1080i", "This, is the title!")]
        [InlineData("District.9.2009.BDRip.XviD.Asd-Full", "District 9")]
        [InlineData("Jack.Reacher.BD50", "Jack Reacher")]
        public void ExtractTitle_ReturnsTitleWithoutReleaseInformation(string input, string expected)
        {
            var result = _propExtractor.ExtractTitle(input);

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("This is the title", null)]
        [InlineData("This.is.the.title.2024.BDRip.x264.Asd-Full", null)]
        [InlineData("This.is.the.title.2024.1080p.BDRip.x264.Asd-Full", "1080p")]
        [InlineData("This.is.the.title.2024.720p.AMZN.WEB-DL.DDP2.0.H.264.Asd-Full", "720p")]
        [InlineData("This, is the title! 1080i", "1080i")]
        public void ExtractQuality_ReturnsOnlyQualityInformation(string input, string? expected)
        {
            var result = _propExtractor.ExtractQuality(input);

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("This is the title", null)]
        [InlineData("This is the title 1997-2010", "1997-2010")]
        [InlineData("This_is_the_title_(1997-2010)-Asd", "1997-2010")]
        [InlineData("This is the title 1997-2010-s912", "1997-2010")]
        [InlineData("This.is.the.title.2024.BDRip.x264.Asd-Full", "2024")]
        [InlineData("Title.2024.BDRip.x264.Asd-Full", "2024")]
        [InlineData("District.9.2009.BDRip.XviD.Asd-Full", "2009")]
        public void ExtractReleaseYear_ReturnOnlyReleaseYear(string input, string? expected)
        {
            var result = _propExtractor.ExtractReleaseYear(input);

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("This.is.the.title.2024.BDRip.x264.Asd-Full [Movie (HUN SD)]", "HUN")]
        [InlineData("This.is.the.title.2024.BDRip.x264.Asd-Full [Movie (ENG SD)]", "ENG")]
        [InlineData("Artist - Title [Mp3 (ENG)]", "ENG")]
        [InlineData("EVERSPACE.2.v1.5.56893.REPACK-KaOs [Game (RIP)]", null)]
        public void GuessLanguage_ReturnsLanguageMarkerFromTitle(string input, string? expected)
        {
            var result = _propExtractor.GuessLanguage(input);

            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("This is the title S02", "S02")]
        [InlineData("This: is the title S02", "S02")]
        [InlineData("This: is the title S02 VHS Edition", "S02")]
        [InlineData("This.is.the.title.S14E01.HUN.WEB-DL.H264-LEGION", "S14E01")]
        [InlineData("This.is.the.title S02E03", "S02E03")]
        [InlineData("Title.S01-S04.COMPLETE.BDRip.x264.Hun.Eng-Asd", "S01-S04")]
        public void ExtractSeasonEpisode_ReturnsSeasonAndEpisode(string input, string expected)
        {
            var result = _propExtractor.ExtractSeasonEpisode(input);

            Assert.Equal(expected, result);
        }
    }
}