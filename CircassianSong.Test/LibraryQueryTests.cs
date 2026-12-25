using CircassianSong;
using Xunit;
using static LibraryTestHelpers;

public class LibraryQueryTests
{

    // ---------- LoadSongs ----------
    [Fact]
    public void LoadSongs_RemovesDuplicateIds_KeepsFirst()
    {
        var library = new Library();
        library.LoadSongs([Make(1, title: "First"), Make(1, title: "Second"), Make(2)]);

        Assert.Equal(new[] { 1, 2 }, library.Songs.Select(s => s.Id));
        Assert.Equal("First", library.Songs[0].Title);
    }

    [Fact]
    public void LoadSongs_ReplacesPreviousSongs()
    {
        var library = MakeLibrary(Make(1), Make(2));
        library.LoadSongs([Make(3)]);

        Assert.Equal(new[] { 3 }, library.Songs.Select(s => s.Id));
    }

    [Fact]
    public void LoadSongs_SkipsNullEntries()
    {
        var library = new Library();
        library.LoadSongs(new Song[] { Make(1), null! });

        Assert.Equal(new[] { 1 }, library.Songs.Select(s => s.Id));
    }

    [Fact]
    public void LoadSongs_FromItsOwnSongs_DoesNotEmptyTheLibrary()
    {
        var library = MakeLibrary(Make(1), Make(2));
        library.Songs[0].IsFavorite = true;

        library.LoadSongs(library.Songs.Where(s => s.IsFavorite));

        Assert.Equal(new[] { 1 }, library.Songs.Select(s => s.Id));
    }

    [Fact]
    public void LoadSongs_Null_ThrowsAndKeepsSongs()
    {
        var library = MakeLibrary(Make(1), Make(2));

        Assert.Throws<ArgumentNullException>(() => library.LoadSongs(null!));
        Assert.Equal(2, library.Songs.Count);
    }

    [Fact]
    public void LoadSongs_WhenSourceFailsMidway_KeepsOldSongs()
    {
        var library = MakeLibrary(Make(1), Make(2));

        Assert.Throws<InvalidOperationException>(() => library.LoadSongs(FailingSource()));
        Assert.Equal(new[] { 1, 2 }, library.Songs.Select(s => s.Id));
    }

    private static IEnumerable<Song> FailingSource()
    {
        yield return Make(9);
        throw new InvalidOperationException("source failed");
    }

    [Fact]
    public void Songs_IsNotAMutableList()
    {
        var library = MakeLibrary(Make(1));

        Assert.IsNotType<List<Song>>(library.Songs);
    }

    // ---------- Search ----------
    [Fact]
    public void Search_MatchesTitleOrArtist_IgnoringCase()
    {
        var library = MakeLibrary(
            Make(1, title: "Love Song", artist: "Ali"),
            Make(2, title: "War", artist: "Love Band"),
            Make(3, title: "Sad", artist: "Omar"));

        Assert.Equal(new[] { 1, 2 }, library.Search("love").Select(s => s.Id).ToArray());

    }

    [Fact]
    public void Search_TrimsTheQuery()
    {
        var library = MakeLibrary(Make(1, title: "Love Song"));

        Assert.Equal(new[] { 1 }, library.Search("  Love  ").Select(s => s.Id));
    }

    [Fact]
    public void Search_WorksWithCircassianLettersIgnoringCase()
    {
        var library = MakeLibrary(Make(1, title: "Гъыбзэ"), Make(2, title: "Зауэ"));

        Assert.Equal(new[] { 1 }, library.Search("гъыбзэ").Select(s => s.Id));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Search_BlankQuery_ReturnsEmpty(string? query)
    {
        var library = MakeLibrary(Make(1));

        Assert.Empty(library.Search(query));
    }

    [Fact]
    public void Search_NoMatch_ReturnsEmpty()
    {
        var library = MakeLibrary(Make(1, title: "Love"));

        Assert.Empty(library.Search("zzz"));
    }

    // ---------- Classification ----------
    [Fact]
    public void GetSongsByDialect_ReturnsOnlyThatDialect()
    {
        var library = MakeLibrary(
            Make(1, dialect: SongDialect.Къэбэрдей),
            Make(2, dialect: SongDialect.Адыгей),
            Make(3, dialect: SongDialect.Къэбэрдей));

        Assert.Equal(new[] { 1, 3 }, library.GetSongsByDialect(SongDialect.Къэбэрдей).Select(s => s.Id));
        Assert.Equal(new[] { 2 }, library.GetSongsByDialect(SongDialect.Адыгей).Select(s => s.Id));
    }

    [Fact]
    public void GetSongsByDialect_UndefinedValue_ReturnsEmpty()
    {
        var library = MakeLibrary(Make(1));

        Assert.Empty(library.GetSongsByDialect((SongDialect)99));
    }

    [Fact]
    public void GetSongsByType_ReturnsOnlyThatType()
    {
        var library = MakeLibrary(
            Make(1, type: SongType.Лъагъуныгъэ),
            Make(2, type: SongType.Зауэ),
            Make(3, type: SongType.Лъагъуныгъэ));

        Assert.Equal(new[] { 1, 3 }, library.GetSongsByType(SongType.Лъагъуныгъэ).Select(s => s.Id));
        Assert.Equal(new[] { 2 }, library.GetSongsByType(SongType.Зауэ).Select(s => s.Id));
        Assert.Empty(library.GetSongsByType(SongType.Гъыбзэ));
    }

    [Fact]
    public void GetSongsByArtist_IsExact_IgnoresCaseAndSpaces()
    {
        var library = MakeLibrary(
            Make(1, artist: "Ali"),
            Make(2, artist: "ali "),
            Make(3, artist: "Omar"));

        Assert.Equal(new[] { 1, 2 }, library.GetSongsByArtist("  ALI ").Select(s => s.Id));
        Assert.Empty(library.GetSongsByArtist("Al"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void GetSongsByArtist_BlankName_ReturnsEmpty(string? artist)
    {
        var library = MakeLibrary(Make(1));

        Assert.Empty(library.GetSongsByArtist(artist));
    }

    [Fact]
    public void ReturnedLists_AreIndependentCopies()
    {
        var library = MakeLibrary(Make(1), Make(2));

        var result = library.GetSongsByType(SongType.Лъагъуныгъэ);
        result.Clear();

        Assert.Equal(2, library.Songs.Count);
    }

    // ---------- Folders (grouping only, no disk access) ----------
    [Fact]
    public void GetSongsByFolder_GroupsByDirectory_AndSkipsSongsWithoutFolder()
    {
        var kab = Path.Combine("music", "kab");
        var ady = Path.Combine("music", "ady");
        var library = MakeLibrary(
            Make(1, path: Path.Combine(kab, "a.mp3")),
            Make(2, path: Path.Combine(kab, "b.mp3")),
            Make(3, path: Path.Combine(ady, "c.mp3")),
            Make(4, path: "d.mp3"));

        var result = library.GetSongsByFolder();

        Assert.Equal(2, result.Count);
        Assert.Equal(new[] { 1, 2 }, result[kab].Select(s => s.Id));
        Assert.Equal(new[] { 3 }, result[ady].Select(s => s.Id));
    }

    [Fact]
    public void GetSongsByFolder_FolderNamesIgnoreCase()
    {
        var library = MakeLibrary(Make(1, path: Path.Combine("Music", "Kab", "a.mp3")));

        Assert.True(library.GetSongsByFolder().ContainsKey(Path.Combine("music", "kab")));
    }

    [Fact]
    public void GetSongsByFolder_EmptyLibrary_ReturnsEmpty()
    {
        Assert.Empty(new Library().GetSongsByFolder());
    }

    // ---------- SortSongs ----------
    [Fact]
    public void SortSongs_ByTitle_IgnoresCase()
    {
        var songs = new[] { Make(1, title: "b"), Make(2, title: "A"), Make(3, title: "c") };

        Assert.Equal(new[] { 2, 1, 3 }, Library.SortSongs(songs, SortSongsBy.Title).Select(s => s.Id));
        Assert.Equal(new[] { 3, 1, 2 }, Library.SortSongs(songs, SortSongsBy.Title, descending: true).Select(s => s.Id));
    }

    [Fact]
    public void SortSongs_ByArtist_TiesAreOrderedByTitleAscending()
    {
        var songs = new[]
        {
            Make(1, title: "b", artist: "X"),
            Make(2, title: "A", artist: "X"),
            Make(3, title: "c", artist: "Y")
        };

        Assert.Equal(new[] { 2, 1, 3 }, Library.SortSongs(songs, SortSongsBy.Artist).Select(s => s.Id));
        Assert.Equal(new[] { 3, 2, 1 }, Library.SortSongs(songs, SortSongsBy.Artist, descending: true).Select(s => s.Id));
    }

    [Fact]
    public void SortSongs_ByDialect_UsesDialectName()
    {
        var songs = new[] { Make(1, dialect: SongDialect.Къэбэрдей), Make(2, dialect: SongDialect.Адыгей) };

        Assert.Equal(new[] { 2, 1 }, Library.SortSongs(songs, SortSongsBy.Dialect).Select(s => s.Id));
        Assert.Equal(new[] { 1, 2 }, Library.SortSongs(songs, SortSongsBy.Dialect, descending: true).Select(s => s.Id));
    }

    [Fact]
    public void SortSongs_ByType_UsesTypeName()
    {
        var songs = new[] { Make(1, type: SongType.Лъагъуныгъэ), Make(2, type: SongType.Зауэ) };

        Assert.Equal(new[] { 2, 1 }, Library.SortSongs(songs, SortSongsBy.Type).Select(s => s.Id));
    }

    [Fact]
    public void SortSongs_DoesNotChangeTheInputOrder()
    {
        var songs = new[] { Make(1, title: "c"), Make(2, title: "a"), Make(3, title: "b") };

        Library.SortSongs(songs, SortSongsBy.Title);

        Assert.Equal(new[] { 1, 2, 3 }, songs.Select(s => s.Id));
    }

    [Fact]
    public void SortSongs_Null_Throws_AndEmpty_ReturnsEmpty()
    {
        Assert.Throws<ArgumentNullException>(() => Library.SortSongs(null!, SortSongsBy.Title));
        Assert.Empty(Library.SortSongs(Array.Empty<Song>(), SortSongsBy.Title));
    }
}