using CircassianSong;
using Xunit;

namespace CircassianSong.Test
{
    public class PlayTests
    {
        public static Song MakeSong(int id, bool isFavorite = false, int playCount = 0, DateTime? lastPlayedAt = null) =>
    new(id, $"Song{id}", "Artist", $"song{id}.mp3", TimeSpan.FromMinutes(3),
        isFavorite, SongDialect.Къэбэрдей, SongType.Лъагъуныгъэ, playCount, lastPlayedAt);
        private static PlaylistManager CreateManager(params Song[] songs)
        {
            var library = new Library();
            library.LoadSongs(songs);
            return new PlaylistManager(library);
        }

        [Fact]
        public void Start_SendsLoadAndPlay()
        {
            var fake = new FakeAudioOutput();
            using var play = new Play(fake);
            play.SetPlaylist([MakeSong(1), MakeSong(2)]);

            play.Start();

            Assert.Equal(new[] { "Load song1.mp3", "Play" }, fake.Calls);
        }

        [Fact]
        public void Dispose_StopsReactingToPlaybackEnded()
        {
            var fake = new FakeAudioOutput();
            var play1 = new Play(fake);
            using var play2 = new Play(fake);
            var songs = new[] { MakeSong(1), MakeSong(2), MakeSong(3) };
            play1.SetPlaylist(songs);
            play2.SetPlaylist(songs);
            play1.Start();
            play2.Start();

            play1.Dispose();
            fake.Calls.Clear();
            fake.SimulateEnd();

            Assert.Equal(new[] { "Load song2.mp3", "Play" }, fake.Calls);
        }

        [Fact]
        public void Dispose_CanBeCalledTwice()
        {
            var play = new Play(new FakeAudioOutput());
            play.Dispose();

            var ex = Record.Exception(() => play.Dispose());

            Assert.Null(ex);
        }

        [Fact]
        public void Rename_ToNewName_MovesSongs()
        {
            var manager = CreateManager(TestHelpers.MakeSong(1));
            manager.CreatePlaylist("Mix");
            manager.Add(1, PlaylistType.Playlists, "Mix");

            var result = manager.RenamePlaylist("Mix", "Relax");

            Assert.Equal(PlaylistResult.Success, result);
            Assert.Equal(new[] { "Relax" }, manager.GetPlaylistNames());
            manager.GetSongs(PlaylistType.Playlists, out var songs, "Relax");
            Assert.Single(songs);
            Assert.Equal(PlaylistResult.PlaylistNotFound,
                manager.GetSongs(PlaylistType.Playlists, out _, "Mix"));
        }

        [Fact]
        public void GetSongs_MostPlayed_OrdersByCountThenRecent()
        {
            var t1 = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var manager = CreateManager(
                TestHelpers.MakeSong(1),
                TestHelpers.MakeSong(2, playCount: 5, lastPlayedAt: t1.AddDays(1)),
                TestHelpers.MakeSong(3, playCount: 2, lastPlayedAt: t1.AddDays(2)),
                TestHelpers.MakeSong(4, playCount: 5, lastPlayedAt: t1));

            var result = manager.GetSongs(PlaylistType.MostPlayed, out var songs);

            Assert.Equal(PlaylistResult.Success, result);
            Assert.Equal(new[] { 2, 4, 3 }, songs.Select(s => s.Id));
        }
    }
}