using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace CircassianSong
{
    public partial class PlaylistManager
    {
        #region Properties
        private Dictionary<string, List<Song>> _playlists { get; set; } = new Dictionary<string, List<Song>>(StringComparer.OrdinalIgnoreCase);
        #endregion

        #region Fields
        private const int MaxLastPlayedCount = 100;
        private readonly Library _library;
        #endregion

        #region Constructor
        public PlaylistManager(Library library)
        {
            ArgumentNullException.ThrowIfNull(library);
            _library = library;
        }
        #endregion

        #region Functions
        public PlaylistResult Add(int songId, PlaylistType playlistType, string? playlistname = null)
        {
            var song = _library.Songs.FirstOrDefault(s => s.Id == songId);
            if (song is null)
                return PlaylistResult.SongNotFound;
            switch (playlistType)
            {
                case PlaylistType.Favorite:
                    song.IsFavorite = true;
                    return PlaylistResult.Success;
                case PlaylistType.Playlists:
                    if (String.IsNullOrWhiteSpace(playlistname))
                        return PlaylistResult.InvalidPlaylistName;
                    var name = playlistname.Trim();
                    if (!_playlists.TryGetValue(name, out var targetList))
                        return PlaylistResult.PlaylistNotFound;
                    if (targetList.Contains(song))
                        return PlaylistResult.AlreadyExists;
                    targetList.Add(song);
                    return PlaylistResult.Success;
                default:
                    return PlaylistResult.UnsupportedType;
            }
        }
        public PlaylistResult Remove(int songId, PlaylistType playlistType, string? playlistname = null)
        {
            var song = _library.Songs.FirstOrDefault(s => s.Id == songId);
            if (song is null)
                return PlaylistResult.SongNotFound;
            switch (playlistType)
            {
                case PlaylistType.Favorite:
                    if (!song.IsFavorite)
                        return PlaylistResult.SongNotInPlaylist;
                    song.IsFavorite = false;
                    return PlaylistResult.Success;
                case PlaylistType.Playlists:
                    if (String.IsNullOrWhiteSpace(playlistname))
                        return PlaylistResult.InvalidPlaylistName;
                    var name = playlistname.Trim();
                    if (!_playlists.TryGetValue(name, out var targetList))
                        return PlaylistResult.PlaylistNotFound;
                    else if (targetList.Remove(song))
                        return PlaylistResult.Success;
                    return PlaylistResult.SongNotInPlaylist;
                default:
                    return PlaylistResult.UnsupportedType;
            }
        }
        public PlaylistResult CreatePlaylist(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return PlaylistResult.InvalidPlaylistName;
            string newName = name.Trim();
            if (_playlists.ContainsKey(newName))
                return PlaylistResult.AlreadyExists;
            _playlists[newName] = [];
            return PlaylistResult.Success;
        }
        public PlaylistResult DeletePlaylist(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return PlaylistResult.InvalidPlaylistName;
            string newName = name.Trim();
            if (_playlists.Remove(newName))
                return PlaylistResult.Success;
            return PlaylistResult.PlaylistNotFound;
        }
        public PlaylistResult RenamePlaylist(string? oldName, string? newName)
        {
            if (string.IsNullOrWhiteSpace(oldName) || string.IsNullOrWhiteSpace(newName))
                return PlaylistResult.InvalidPlaylistName;
            string oldNameTrim = oldName.Trim();
            string newNameTrim = newName.Trim();
            if (!_playlists.TryGetValue(oldNameTrim, out var songs))
                return PlaylistResult.PlaylistNotFound;
            if (!string.Equals(oldNameTrim, newNameTrim, StringComparison.OrdinalIgnoreCase) && _playlists.ContainsKey(newNameTrim))
                return PlaylistResult.AlreadyExists;
            _playlists.Remove(oldNameTrim);
            _playlists[newNameTrim] = songs;
            return PlaylistResult.Success;
        }
        public PlaylistResult GetSongs(PlaylistType type, out List<Song> songs, string? playlistName = null)
        {
            songs = [];
            switch (type)
            {
                case PlaylistType.Favorite:
                    songs = _library.Songs.Where(s => s.IsFavorite).ToList();
                    return PlaylistResult.Success;
                case PlaylistType.MostPlayed:
                    songs = _library.Songs.Where(s => s.PlayCount > 0).OrderByDescending(s => s.PlayCount).ThenByDescending(s => s.LastPlayedAt).ToList();
                    return PlaylistResult.Success;
                case PlaylistType.Playlists:
                    if (string.IsNullOrWhiteSpace(playlistName))
                        return PlaylistResult.InvalidPlaylistName;
                    string playlistNameTrim = playlistName.Trim();
                    if (!_playlists.TryGetValue(playlistNameTrim, out var targetList))
                        return PlaylistResult.PlaylistNotFound;
                    songs = targetList.ToList();
                    return PlaylistResult.Success;
                case PlaylistType.LastPlayed:
                    songs = _library.Songs.Where(s => s.LastPlayedAt is not null).OrderByDescending(s => s.LastPlayedAt).Take(MaxLastPlayedCount).ToList();
                    return PlaylistResult.Success;
                default:
                    return PlaylistResult.UnsupportedType;
            }
        }
        public List<string> GetPlaylistNames()
        {
            return _playlists.Keys.OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToList();
        }
        #endregion
    }
}