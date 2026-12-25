using CircassianSong.Library___Models;
using Xunit;

namespace CircassianSong.Test
{
    public sealed class PalochkaNormalizerTests
    {
        [Theory]
        [InlineData("гъуэ\u04c0у", "гъуэ\u04c0у")]
        [InlineData("гъуэ1у", "гъуэ\u04c0у")]
        [InlineData("гъуэIу", "гъуэ\u04c0у")]
        [InlineData("гъуэlу", "гъуэ\u04c0у")]
        [InlineData("гъуэ\u0406у", "гъуэ\u04c0у")]
        [InlineData("гъуэ\u0456у", "гъуэ\u04c0у")]
        [InlineData("гъуэ\u04cfу", "гъуэ\u04c0у")]
        public void Normalize_MapsAllPalochkaVariantsToCanonical(string input, string expected)
        {
            string actual = PalochkaNormalizer.Normalize(input);

            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData("Адыгэ 1уэху", "Адыгэ \u04c0уэху", true)]
        [InlineData("Адыгэ Iуэху", "Адыгэ 1уэху", true)]
        [InlineData("Адыгэ lуэху", "Адыгэ \u0406уэху", true)]
        [InlineData("  Адыгэ \u04c0уэху  ", "1уэху", true)]
        [InlineData("Адыгэ макъэ", "1уэху", false)]
        public void ContainsNormalized_MatchesAcrossVariants(string source, string query, bool expected)
        {
            bool actual = PalochkaNormalizer.ContainsNormalized(source, query);

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void Normalize_EmptyOrNull_ReturnsEmpty()
        {
            Assert.Equal(string.Empty, PalochkaNormalizer.Normalize(null));
            Assert.Equal(string.Empty, PalochkaNormalizer.Normalize(""));
        }
    }
}