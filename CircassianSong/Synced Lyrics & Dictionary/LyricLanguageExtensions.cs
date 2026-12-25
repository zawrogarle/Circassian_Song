namespace CircassianSong.Synced_Lyrics___Dictionary
{
    public static class LyricLanguageExtensions
    {
        public static void SetTextForLanguage(this LyricLine line, LyricLanguage language, string? text)
        {
            switch (language)
            {
                case LyricLanguage.Circassian:
                    line.CircassianText = text; break;
                case LyricLanguage.Arabic:
                    line.ArabicText = text; break;
                case LyricLanguage.Turkish:
                    line.TurkishText = text; break;
                case LyricLanguage.English:
                    line.EnglishText = text; break;
                case LyricLanguage.Russian:
                    line.RussianText = text; break;
            }
        }
    }
}