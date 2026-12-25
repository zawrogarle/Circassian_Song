using CircassianSong;

public static class LibraryTestHelpers
{
    public static Song Make(int id, string title = "Title", string artist = "Artist",
        SongDialect dialect = SongDialect.Къэбэрдей, SongType type = SongType.Лъагъуныгъэ,
        string? path = null) =>
        new(id, title, artist, path ?? $"song{id}.mp3", TimeSpan.FromMinutes(3),
            false, dialect, type);

    public static Library MakeLibrary(params Song[] songs)
    {
        var library = new Library();
        library.LoadSongs(songs);
        return library;
    }
}