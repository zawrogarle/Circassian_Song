using CircassianSong.Library___Models;

namespace CircassianSong
{
    public partial class Library
    {
        #region Properties
        private readonly List<Song> _songs = [];
        public IReadOnlyList<Song> Songs => _songs.AsReadOnly();
        #endregion

        #region Functions
        public List<Song> Search(string? query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return [];

            var trimmedQuery = query.Trim();

            return _songs.FindAll(s =>
            s is not null &&
            (PalochkaNormalizer.ContainsNormalized(s.Title, trimmedQuery) ||
            PalochkaNormalizer.ContainsNormalized(s.Artist, trimmedQuery)));
        }

        public void LoadSongs(IEnumerable<Song> songs)
        {
            ArgumentNullException.ThrowIfNull(songs);
            var loadedSongs = songs.Where(s => s is not null).DistinctBy(s => s.Id).ToList();
            _songs.Clear();
            _songs.AddRange(loadedSongs);
        }
        public List<Song> GetSongsByDialect(SongDialect dialect)
        {
            return _songs.Where(s => s.Dialect == dialect).ToList();
        }
        public List<Song> GetSongsByType(SongType type)
        {
            return _songs.Where(s => s.Type == type).ToList();
        }
        public List<Song> GetSongsByArtist(string? artist)
        {
            if(string.IsNullOrWhiteSpace(artist)) return [];
            var songArtist = _songs.Where(s => s is not null && string.Equals(s.Artist?.Trim(), artist.Trim(),StringComparison.OrdinalIgnoreCase)).ToList();
            return songArtist;

        }
        public IReadOnlyDictionary<string, IReadOnlyList<Song>> GetSongsByFolder()
        {
            var grouped = new Dictionary<string, List<Song>>(StringComparer.OrdinalIgnoreCase);
            foreach (var song in _songs)
            {
                if (song is null || string.IsNullOrWhiteSpace(song.FilePath)) continue;
                var folder = Path.GetDirectoryName(path: song.FilePath);
                if (string.IsNullOrWhiteSpace(folder)) continue;
                if (!grouped.TryGetValue(folder, out var list))
                {
                    list = [];
                    grouped[folder] = list;
                }
                list.Add(song);
            }
            return grouped.ToDictionary(
                kvp => kvp.Key,
                kvp => (IReadOnlyList<Song>)kvp.Value.AsReadOnly(),
                StringComparer.OrdinalIgnoreCase);
        }
        public List<string> GetAudioFromFolders(IEnumerable<string> folderPaths, IEnumerable<string>? extensions = null)
        {
            ArgumentNullException.ThrowIfNull(folderPaths);
            extensions ??= [".mp4", ".m4a", ".opus", ".wav", ".flac", ".mp3", ".ogg"];
            var allowedExtensions = new HashSet<string>(extensions.Select(ex => ex.StartsWith('.') ? ex : "." + ex), StringComparer.OrdinalIgnoreCase); 
            var audioFiles = new List<string>();
            var options = new EnumerationOptions { RecurseSubdirectories = true, IgnoreInaccessible = true };
            foreach (var folder in folderPaths)
            {
                if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder)) continue;
                try
                {
                    foreach (var file in Directory.EnumerateFiles(folder, "*", options))
                    {
                        if (allowedExtensions.Contains(Path.GetExtension(file)))
                            audioFiles.Add(file);
                    }
                }
                catch(IOException)
                {
                    //المجلد الفاشل لازم يتبلغ عنه لاحقاً
                }
            }
            return audioFiles.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }
        public List<Song> LoadFromFolder(IEnumerable<string> folderPaths, Func<string, Song?> songFactory, IEnumerable<string>? extensions = null)
        {
            ArgumentNullException.ThrowIfNull(folderPaths);
            ArgumentNullException.ThrowIfNull(songFactory);
            var audioFiles = GetAudioFromFolders(folderPaths, extensions);
            var loadedSongs = new List<Song>();
            foreach (var filePath in audioFiles)
            {
                var song = songFactory(filePath);
                if (song is not null)
                {
                    loadedSongs.Add(song);
                }
            }
            if (loadedSongs.Count == 0)
                return [];
            LoadSongs(loadedSongs);
            return _songs.ToList();
        }
        public static IReadOnlyList<Song> SortSongs(IEnumerable<Song> songs, SortSongsBy sort, bool descending = false)
        {
            ArgumentNullException.ThrowIfNull(songs);
            Func<Song, string> keySelector = sort switch
            {
                SortSongsBy.Artist => s => s.Artist ?? string.Empty,
                SortSongsBy.Type => s => s.Type.ToString(),
                SortSongsBy.Dialect => s => s.Dialect.ToString(),
                _ => s => s.Title ?? string.Empty,
            };
            var ordered = descending
                ? songs.OrderByDescending(keySelector,StringComparer.OrdinalIgnoreCase)
                : songs.OrderBy(keySelector, StringComparer.OrdinalIgnoreCase);
            return ordered.ThenBy(s => s.Title, StringComparer.OrdinalIgnoreCase).ToList().AsReadOnly();
        }
        #endregion
    }
}
