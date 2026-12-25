using System;
using System.Collections.Generic;
using CircassianSong.Synced_Lyrics___Dictionary;
using Xunit;

namespace CircassianSong.Test
{
    public sealed class LyricEngineTests
    {
        private static List<LyricLine> CreateSampleLines()
        {
            return new List<LyricLine>
            {
                new()
                {
                    Index = 1,
                    StartTime = TimeSpan.FromSeconds(1),
                    EndTime = TimeSpan.FromSeconds(5),
                    CircassianText = "Адыгэ макъэм едэӏу",
                    ArabicText = "استمع إلى صوت الشركس",
                    EnglishText = "Listen to the Circassian voice"
                },
                new()
                {
                    Index = 2,
                    StartTime = TimeSpan.FromSeconds(5),
                    EndTime = TimeSpan.FromSeconds(9),
                    CircassianText = "   ",
                    ArabicText = "سطر فارغ"
                },
                new()
                {
                    Index = 3,
                    StartTime = TimeSpan.FromSeconds(5),
                    EndTime = TimeSpan.FromSeconds(10),
                    CircassianText = "Гугъэр щыӏэщ",
                    ArabicText = "الأمل موجود",
                    EnglishText = ""
                },
                new()
                {
                    Index = 4,
                    StartTime = TimeSpan.FromSeconds(12),
                    EndTime = TimeSpan.FromSeconds(16),
                    CircassianText = "Мамырныгъэ къэхъунущ",
                    ArabicText = "السلام سيحل"
                }
            };
        }

        [Fact]
        public void FindActiveLine_ExactStartAndEndBoundaries_ReturnsExpectedLine()
        {
            var synchronizer = new LyricSynchronizer();
            var lines = CreateSampleLines();

            var atStart = synchronizer.FindActiveLine(lines, TimeSpan.FromSeconds(1));
            Assert.NotNull(atStart);
            Assert.Equal(1, atStart!.Index);

            var atBoundary = synchronizer.FindActiveLine(lines, TimeSpan.FromSeconds(5));
            Assert.NotNull(atBoundary);
            Assert.Equal(1, atBoundary!.Index);

            var atEnd = synchronizer.FindActiveLine(lines, TimeSpan.FromSeconds(10));
            Assert.NotNull(atEnd);
            Assert.Equal(3, atEnd!.Index);
        }

        [Fact]
        public void FindActiveLine_GapBetweenLines_ReturnsNull()
        {
            var synchronizer = new LyricSynchronizer();
            var lines = CreateSampleLines();

            var active = synchronizer.FindActiveLine(lines, TimeSpan.FromSeconds(11));

            Assert.Null(active);
        }

        [Fact]
        public void Project_SkipsEmptyCircassianLines_AndBuildsWheelSlots()
        {
            var synchronizer = new LyricSynchronizer();
            var projection = new LyricWheelProjection(synchronizer);
            var lines = CreateSampleLines();

            LyricWheelState state = projection.Project(
                lines,
                TimeSpan.FromSeconds(7),
                LyricLanguage.Arabic);

            Assert.True(state.HasActiveLine);
            Assert.NotNull(state.Previous);
            Assert.Equal(1, state.Previous!.LineIndex);
            Assert.Equal("استمع إلى صوت الشركس", state.Previous.SecondaryText);

            Assert.NotNull(state.Current);
            Assert.Equal(3, state.Current!.LineIndex);
            Assert.Equal("Гугъэр щыӏэщ", state.Current.PrimaryText);
            Assert.Equal("الأمل موجود", state.Current.SecondaryText);

            Assert.NotNull(state.Next);
            Assert.Equal(4, state.Next!.LineIndex);
            Assert.Equal("السلام سيحل", state.Next.SecondaryText);
        }

        [Fact]
        public void Project_WhenSelectedLanguageIsCircassian_OmitsSecondaryText()
        {
            var synchronizer = new LyricSynchronizer();
            var projection = new LyricWheelProjection(synchronizer);
            var lines = CreateSampleLines();

            LyricWheelState state = projection.Project(
                lines,
                TimeSpan.FromSeconds(2),
                LyricLanguage.Circassian);

            Assert.NotNull(state.Current);
            Assert.Null(state.Current!.SecondaryText);
            Assert.Null(state.Previous);
        }

        [Fact]
        public void Project_WhenMissingSecondaryLanguageTrack_SetsSecondaryToNull()
        {
            var synchronizer = new LyricSynchronizer();
            var projection = new LyricWheelProjection(synchronizer);
            var lines = CreateSampleLines();

            LyricWheelState state = projection.Project(
                lines,
                TimeSpan.FromSeconds(7),
                LyricLanguage.English);

            Assert.NotNull(state.Current);
            Assert.Null(state.Current!.SecondaryText);
        }

        [Theory]
        [InlineData("   \r\n  \t  ", null)]
        [InlineData("  Адыгэ   макъэ  \r\n\r\n  Сигугъэ  ", "Адыгэ макъэ\nСигугъэ")]
        public void Sanitize_NormalizesWhitespaceAndNewLines(string input, string? expected)
        {
            var sanitizer = new LyricTextSanitizer();

            string? result = sanitizer.Sanitize(input);

            Assert.Equal(expected, result);
        }
    }
}