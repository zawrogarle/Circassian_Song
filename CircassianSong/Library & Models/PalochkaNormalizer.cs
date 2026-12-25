using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CircassianSong.Library___Models
{
    public static class PalochkaNormalizer
    {
        public const char CanonicalPalochka = '\u04c0';
        public static string Normalize(string? text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            StringBuilder? builder = null;

            for (int i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                if(ShouldReplace(text, i) && ch != CanonicalPalochka)
                {
                    builder ??= new StringBuilder(text.Length).Append(text, 0, i);
                    builder.Append(CanonicalPalochka);
                }
                else if(builder is not null)
                {
                    builder.Append(ch);
                }
            }
            return builder?.ToString() ?? text;
        }
        public static bool ContainsNormalized(string? source, string? query, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            if (string.IsNullOrEmpty(query))
                return true;
            if (string.IsNullOrEmpty(source))
                return false;

            string normalizedSource = Normalize(source.Trim());
            string normalizedQuery = Normalize(query.Trim());

            return normalizedSource.Contains(normalizedQuery, comparison);
        }
        private static bool IsPalochkaVariant(char ch) => ch is
            '\u04c0' or '\u04cf' or '\u0406' or '\u0456' or '\u0031' or '\u0049' or '\u006c';
        private static bool IsCyrillic(char c) => c >= '\u0400' && c <= '\u04ff';
        private static bool ShouldReplace (string text, int i)
        {
            char ch = text[i];

            if (!IsPalochkaVariant(ch))
                return false;
            bool isAmbiguous = ch is '1' or 'I' or 'l';
            if (!isAmbiguous)
                return true;
            bool cyrillcBefore = i > 0 && IsCyrillic(text[i - 1]);
            bool cyrillcAfter = i < text.Length - 1 && IsCyrillic(text[i+1]);
                return cyrillcAfter || cyrillcAfter;
        }
    }
}
