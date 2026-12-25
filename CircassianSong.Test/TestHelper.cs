using CircassianSong;

public static class TestHelpers
{
    public static Song MakeSong(int id, bool isFavorite = false, int playCount = 0, DateTime? lastPlayedAt = null, string? title = null) =>
        new(id, $"Song{id}", "Artist", $"song{id}.mp3", TimeSpan.FromMinutes(3),
            isFavorite, SongDialect.Къэбэрдей, SongType.Лъагъуныгъэ, playCount, lastPlayedAt);
}