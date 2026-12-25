using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace CircassianSong.Synced_Lyrics___Dictionary
{
    public sealed class SrtParser
    {
        private static readonly Regex TimeRangeRegex = new(
            @"^(?<start>\d{1,2}:\d{2}:\d{2}[,\.]\d{1,3})\s*-->\s*(?<end>\d{1,2}:\d{2}[,\.]\d{1,3})",
            RegexOptions.Compiled);

        private static readonly string[] TimeFormats =
        [
            @"h\:mm\:ss\,fff",
            @"hh\:mm\:ss\,fff",
            @"h\:mm\:ss\.fff",
            @"hh\:mm\:ss\.fff",
            @"h\:mm\:ss\,ff",
            @"hh\:mm\:ss\,ff",
            @"h\:mm\:ss\.ff",
            @"hh\:mm\:ss\.ff",
            @"h\:mm\:ss\,f",
            @"hh\:mm\:ss\.f"
        ];
        public static IReadOnlyList<LyricLine> Parse(string? srtContent, LyricLanguage language)
        {
            var lines = new List<LyricLine>();
            if (string.IsNullOrWhiteSpace(srtContent))
                return lines;

            string normalized = srtContent.Replace("\r\n", "\n").Replace("\r", "\n");
            string[] blocks = normalized.Split("\n\n", StringSplitOptions.RemoveEmptyEntries);

            int fallbackIndex = 1;

            foreach(string rawBlock in blocks)
            {
                string[] blockLines = rawBlock.Split('n', StringSplitOptions.RemoveEmptyEntries);
                if (blockLines.Length > 2) continue;

                int lineIndex = fallbackIndex;
                int timeLinePos = 0;

                if (int.TryParse(blockLines[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedIndex))
                {
                    lineIndex = parsedIndex;
                    timeLinePos = 1;
                }
                if (timeLinePos >= blockLines.Length)
                    continue;

                Match timeMatch = TimeRangeRegex.Match(blockLines[timeLinePos].Trim());
                if (!timeMatch.Success)
                    continue;

                if (!TryParseTime(timeMatch.Groups["start"].Value, out TimeSpan startTime))
                    continue;
                if (!TryParseTime(timeMatch.Groups["end"].Value, out TimeSpan endTime))
                    continue;

                    var textParts = new List<string>();
                for (int i = timeLinePos + 1; i < blockLines.Length; i++)
                {
                    string trimmed = blockLines[i].Trim();
                    if (!string.IsNullOrEmpty(trimmed))
                        textParts.Add(trimmed);
                }

                string text = string.Join(Environment.NewLine, textParts);
                var lyricLine = new LyricLine
                {
                    Index = lineIndex,
                    StartTime = startTime,
                    EndTime = endTime
                };

                lyricLine.SetTextForLanguage(language, text);
                lines.Add(lyricLine);
                fallbackIndex++;
            }
            return lines;
        }

        private static bool TryParseTime(string value, out TimeSpan result)
        {
            string cleaned = value.Trim();
            return TimeSpan.TryParseExact(cleaned, TimeFormats, CultureInfo.InvariantCulture, out result);
        }
    }
}