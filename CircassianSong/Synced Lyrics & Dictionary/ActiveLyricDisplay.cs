namespace CircassianSong.Synced_Lyrics___Dictionary

{
    public sealed class ActiveLyricDisplay
    {
        public string? PrimaryText { get; init; }
        public string? SecondaryText { get; init; }
        public bool HasSecondaryLine => !string.IsNullOrWhiteSpace(SecondaryText);
    }
    public sealed class LyricWheelSlot
    {
        public int LineIndex { get; init; }
        public TimeSpan StartTime { get; init; }
        public TimeSpan EndTime { get; init; }
        public string PrimaryText { get; init; } = string.Empty;
        public string? SecondaryText { get; init; }
    }
    public sealed class LyricWheelState
    {
        public LyricWheelSlot? Previous { get; init; }
        public LyricWheelSlot? Current { get; init; }
        public LyricWheelSlot? Next { get; init; }

        public bool HasActiveLine => Current is not null;
    }
    public sealed class LyricWheelProjection
    {
        private readonly LyricSynchronizer _synchronizer;
        public LyricWheelProjection(LyricSynchronizer synchronizer)
        {
            _synchronizer = synchronizer ?? throw new ArgumentNullException(nameof(synchronizer));
        }
        public LyricWheelState Project(IReadOnlyList<LyricLine>? lines, TimeSpan currentTime, LyricLanguage selectedLanguage)
        {
            if (lines is null || lines.Count == 0)
                return new LyricWheelState();

            int activeIndex = _synchronizer.FindActiveLineIndex(lines, currentTime);
            if (activeIndex < 0)
                return new LyricWheelState();

            int previousIndex = FindPreviousIndex(lines, activeIndex);
            int nextIndex = FindNextIndex(lines, activeIndex);

            return new LyricWheelState
            {
                Previous = previousIndex >= 0 ? CreateSlot(lines[previousIndex], selectedLanguage) : null,
                Current = CreateSlot(lines[activeIndex], selectedLanguage),
                Next = nextIndex >= 0 ? CreateSlot(lines[nextIndex], selectedLanguage) : null
            };
        }
        private static int FindPreviousIndex(IReadOnlyList<LyricLine> lines, int fromIndex)
        {
            for (int i = fromIndex - 1; i >= 0; i--)
            {
                if (!string.IsNullOrWhiteSpace(lines[i].CircassianText))
                    return i;
            }
            return -1;
        }
        private static int FindNextIndex(IReadOnlyList<LyricLine> lines, int fromIndex)
        {
            for (int i = fromIndex + 1; i < lines.Count; i++)
            {
                if (!string.IsNullOrWhiteSpace(lines[i].CircassianText))
                    return i;
            }
            return -1;
        }
        private static LyricWheelSlot CreateSlot(LyricLine line, LyricLanguage selectedLanguage)
        {
            return new LyricWheelSlot
            {
                LineIndex = line.Index,
                StartTime = line.StartTime,
                EndTime = line.EndTime,
                PrimaryText = line.CircassianText ?? string.Empty,
                SecondaryText = ResolveSecondary(line, selectedLanguage)
            };
        }
        private static string? ResolveSecondary(LyricLine line, LyricLanguage selectedLanguage)
        {
            if (selectedLanguage == LyricLanguage.Circassian)
                return null;

            string? candidate = line.GetTextForLanguage(selectedLanguage);
            return string.IsNullOrWhiteSpace(candidate) ? null : candidate;
        }


    }
}