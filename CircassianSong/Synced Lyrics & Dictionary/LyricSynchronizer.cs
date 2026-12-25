using System;
using System.Collections.Generic;

namespace CircassianSong.Synced_Lyrics___Dictionary
{
    public sealed class LyricSynchronizer
    {
        #region Functions
        public LyricLine? FindActiveLine(IReadOnlyList<LyricLine>? lines, TimeSpan currentTime)
        {
            int index = FindActiveLineIndex(lines, currentTime);
            return index >= 0 && lines is not null ? lines[index] : null;
        }
        internal int FindActiveLineIndex(IReadOnlyList<LyricLine>? lines, TimeSpan currentTime)
        {
            if (lines is null || lines.Count == 0)
                return -1;

            for (int i = 0; i < lines.Count; i++)
            {
                LyricLine line = lines[i];
                if (string.IsNullOrWhiteSpace(line.CircassianText))
                    continue;

                if (currentTime >= line.StartTime && currentTime <= line.EndTime)
                    return i;
            }
            return -1;
        }
        #endregion
    }
}