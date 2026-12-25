using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CircassianSong
{
    public class InstrumentAudio
    {
        public string? Title { get; }
        public string FileName { get; }

        public InstrumentAudio(string? title, string fileName)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
            FileName = fileName.Trim();
            Title = string.IsNullOrWhiteSpace(title) ? null : title.Trim();
        }
    }
}