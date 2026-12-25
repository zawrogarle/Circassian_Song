using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CircassianSong.Synced_Lyrics___Dictionary

{
    public class LyricLine
    {
        #region Properties
        public int Index { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string? CircassianText {  get; set; }
        public string? ArabicText { get; set; }
        public string? TurkishText { get; set; }
        public string? EnglishText {  get; set; }
        public string? RussianText { get; set; }
        #endregion

        #region Functions
        public string? GetTextForLanguage(LyricLanguage language) => language switch
        {
            LyricLanguage.Circassian => CircassianText,
            LyricLanguage.Arabic => ArabicText,
            LyricLanguage.Turkish => TurkishText,
            LyricLanguage.English => EnglishText,
            LyricLanguage.Russian => RussianText,
            _=> CircassianText
        };
        #endregion
    }
}
