using System.IO;
using System.Linq;
using CircassianSong.instruments_Guide;
using Xunit;

namespace CircassianSong.Test
{
    public class InstrumentsLoaderTests
    {
        [Fact]
        public void Load_ShouldLoadCatalogWithIntroImagesAndInstruments()
        {
            var loader = new InstrumentsLoader();

            InstrumentGuide guide = loader.Load();

            Assert.NotNull(guide);
            Assert.NotEmpty(guide.IntroImages);
            Assert.Equal(12, guide.Instruments.Count);

            foreach (string introImage in guide.IntroImages)
            {
                Assert.True(File.Exists(introImage), $"Missing intro image: {introImage}");
            }

            foreach (Instrument instrument in guide.Instruments)
            {
                Assert.False(string.IsNullOrWhiteSpace(instrument.Id));
                Assert.False(string.IsNullOrWhiteSpace(instrument.Name));
                Assert.False(string.IsNullOrWhiteSpace(instrument.Description));
                Assert.NotEmpty(instrument.Images);

                foreach (string imagePath in instrument.Images)
                {
                    Assert.True(File.Exists(imagePath), $"Missing image for {instrument.Name}: {imagePath}");
                }

                foreach (var audio in instrument.Audio)
                {
                    Assert.True(File.Exists(audio.FileName), $"Missing audio for {instrument.Name}: {audio.FileName}");
                }
            }
        }
    }
}