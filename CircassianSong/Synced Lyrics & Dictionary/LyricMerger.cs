using System;
using System.Collections.Generic;
using System.Linq;

namespace CircassianSong.Synced_Lyrics___Dictionary
{
    public sealed class LyricMerger
    {
        /*Uses Circassian lyric lines as the timing reference because localized SRT files
         * are cloned from the circassian track with only translated text replaced.
         * Missing or shorter language tracks are handled safely without throwing.
         */
        public IReadOnlyList<LyricLine> Merge(
            IReadOnlyList<LyricLine>? circassianLines,
            IReadOnlyList<LyricLine>? arabicLines = null,
            IReadOnlyList<LyricLine>? turkishLines = null,
            IReadOnlyList<LyricLine>? englishLines = null,
            IReadOnlyList<LyricLine>? russianLines = null
            )
        {
            if (circassianLines is null || circassianLines.Count == 0)
                return [];
            var arabicByIndex = BuildIndexLookup(arabicLines);
            var turkishByIndex = BuildIndexLookup(turkishLines);
            var englishByIndex = BuildIndexLookup(englishLines);
            var russianByIndex = BuildIndexLookup(russianLines);

            var merged = new List<LyricLine>(circassianLines.Count);
            for (int i = 0; i < circassianLines.Count; i++)
            {
                LyricLine baseLine = circassianLines[i];

                merged.Add(new LyricLine
                {
                    Index = baseLine.Index,
                    StartTime = baseLine.StartTime,
                    EndTime = baseLine.EndTime,
                    CircassianText = baseLine.CircassianText,
                    ArabicText = ResolveText(arabicByIndex, arabicLines, baseLine.Index, i, l => l.ArabicText),
                    TurkishText = ResolveText(turkishByIndex, turkishLines, baseLine.Index, i, l => l.TurkishText),
                    EnglishText = ResolveText(englishByIndex, englishLines, baseLine.Index, i, l => l.EnglishText),
                    RussianText = ResolveText(russianByIndex, russianLines, baseLine.Index, i, l => l.RussianText),
                });
            }
            return merged;
        }
        private static Dictionary<int, LyricLine> BuildIndexLookup(IReadOnlyList<LyricLine>? lines)
        {
            var map = new Dictionary<int, LyricLine>();
            if (lines is null)
                return map;
            
            foreach (LyricLine line in lines)
            {
                map.TryAdd(line.Index, line);
            }
            return map;
        }
        private static string? ResolveText(Dictionary<int, LyricLine> byIndex, IReadOnlyList<LyricLine>? fallbackList, int index, int position, Func<LyricLine, string?> selector)
        {
            if (byIndex.TryGetValue(index, out LyricLine? matched))
                return selector(matched);

            if (fallbackList is not null && position >= 0 && position < fallbackList.Count) 
                return selector(fallbackList[position]);
            return null;
        }
    }
}
