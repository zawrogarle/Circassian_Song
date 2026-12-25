using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CircassianSong.instruments_Guide
{
    public class InstrumentGuide
    {
        public IReadOnlyList<string> IntroImages { get;}
        public IReadOnlyList<Instrument> Instruments { get; }


        public InstrumentGuide(IEnumerable<string> introImages, IEnumerable<Instrument> instruments)
        {
            ArgumentNullException.ThrowIfNull(introImages);
            ArgumentNullException.ThrowIfNull(instruments);
            IntroImages = introImages.ToList().AsReadOnly();
            Instruments = instruments.ToList().AsReadOnly();
        }
    }
}
