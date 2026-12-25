using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CircassianSong
{
    public class Instrument
    {
        public string Id { get; }
        public string Name { get; }
        public string Description { get; }
        public IReadOnlyList<InstrumentAudio> Audio { get; }
        public IReadOnlyList<string> Images { get; }

        public Instrument(string id, string name, string description, IEnumerable<InstrumentAudio> audio, IEnumerable<string> images)
        {
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(description)) throw new ArgumentException();
            if (images is null || audio is null) throw new ArgumentNullException();
            Id = id;
            Name = name;
            Description = description;
            Audio = audio.Where(a => !string.IsNullOrWhiteSpace(a.FileName)).ToList().AsReadOnly();
            Images = images.Where(img => !string.IsNullOrWhiteSpace(img)).ToList().AsReadOnly();

        }
    }
}
