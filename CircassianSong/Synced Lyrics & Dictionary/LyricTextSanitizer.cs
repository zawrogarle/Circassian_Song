using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CircassianSong.Synced_Lyrics___Dictionary
{
    public sealed class LyricTextSanitizer
    {
        private static readonly Regex MultipleSpaceesRegex = new(
            @"[ \t]{2,}", RegexOptions.Compiled);
        public string? Sanitize(string? rawText)
        {
            if(string.IsNullOrWhiteSpace(rawText))
                return null;

            string normalizedNewLines = rawText.Replace("\r\n", "\n").Replace('\r', '\n');

            string[] parts = normalizedNewLines.Split('\n');
            var cleanedLines = new List<string>(parts.Length);

            foreach (string part in parts)
            {
                string trimmed = part.Trim();
                if(trimmed.Length == 0) continue;

                string collapsedSpace = MultipleSpaceesRegex.Replace(trimmed, " ").Trim();
                if(collapsedSpace.Length > 0)
                    cleanedLines.Add(collapsedSpace);
            }
            if(cleanedLines.Count == 0)
                return null;

            return string.Join("\n", cleanedLines);
        }
    }
}
