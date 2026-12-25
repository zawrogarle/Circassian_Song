using CircassianSong.instruments_Guide;
using System;
using System.Collections.Generic;
using System.IO.Enumeration;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CircassianSong.instruments_Guide
{
    public class InstrumentsLoader
    {
        private static readonly JsonSerializerOptions SerializerOptions = new() { PropertyNameCaseInsensitive = true};
        private sealed record RawAudioDto(string? Title, string? File);
        private sealed record RawInstrumentDto(
            string? Id,
            string? Name,
            string? Description,
            List<RawAudioDto>? Audio,
            List<string>? Images
            );
        private sealed record RawCatalogDto(
            List<string>? IntroImages,
            List<RawInstrumentDto>? Instruments
            );
        public string InstrumentsDirectory { get; }
        public string JsonFilePath { get; }
        public string MusicDirectory { get; }
        public string PictureDirectory { get; }

        public InstrumentsLoader(string? instrumentsDirectory = null)
        {
            InstrumentsDirectory = !string.IsNullOrWhiteSpace(instrumentsDirectory)
                ? instrumentsDirectory.Trim()
                : Path.Combine(AppContext.BaseDirectory, "instruments");

            JsonFilePath = Path.Combine(InstrumentsDirectory, "instruments.json");
            MusicDirectory = Path.Combine(InstrumentsDirectory, "music");
            PictureDirectory = Path.Combine(InstrumentsDirectory, "picture");
        }

        public InstrumentGuide Load()
        {
            string json = File.ReadAllText(JsonFilePath);
            RawCatalogDto raw = JsonSerializer.Deserialize<RawCatalogDto>(json, SerializerOptions)
                ?? throw new InvalidDataException("Invalid instruments.json content.");

            IEnumerable<string> introImages = (raw.IntroImages ?? [])
                .Where(img => !string.IsNullOrWhiteSpace(img))
                .Select(img => Path.Combine(PictureDirectory, img!));

            IEnumerable<Instrument> instruments = (raw.Instruments ?? [])
                .Where(item =>
                !string.IsNullOrWhiteSpace(item.Id) &&
                !string.IsNullOrWhiteSpace(item.Name) &&
                !string.IsNullOrWhiteSpace(item.Description))
                .Select(item =>
                {
                    IEnumerable<InstrumentAudio> audios = (item.Audio ?? [])
                    .Where(a=> !string.IsNullOrWhiteSpace(a.File))
                    .Select(a => new InstrumentAudio(a.Title, Path.Combine(MusicDirectory, a.File!)));

                    IEnumerable<string> images = (item.Images ?? [])
                    .Where(img=> !string.IsNullOrWhiteSpace(img))
                    .Select(img => Path.Combine(PictureDirectory, img!));
                    return new Instrument(item.Id!, item.Name!, item.Description!, audios, images);
                });
            return new InstrumentGuide(introImages, instruments);
        }
    }
}
