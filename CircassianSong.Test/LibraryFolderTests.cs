using CircassianSong;
using Xunit;
using static LibraryTestHelpers;

public class LibraryFolderTests : IDisposable
{
    private readonly string _root =
        Path.Combine(Path.GetTempPath(), "CircassianSongTests_" + Guid.NewGuid().ToString("N"));

    public LibraryFolderTests() => Directory.CreateDirectory(_root);

    public void Dispose()
    {
        if (Directory.Exists(_root))
            Directory.Delete(_root, recursive: true);
    }

    private string CreateFile(string relativePath)
    {
        var fullPath = Path.Combine(_root, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        File.WriteAllText(fullPath, "x");
        return fullPath;
    }

    private static IEnumerable<string> Sorted(IEnumerable<string> paths) =>
        paths.OrderBy(p => p, StringComparer.OrdinalIgnoreCase);

    // ---------- GetAudioFromFolders ----------
    [Fact]
    public void GetAudioFromFolders_FindsAudioRecursively_IgnoresOtherFiles()
    {
        var expected = new[]
        {
            CreateFile("a.mp3"),
            CreateFile(Path.Combine("sub", "c.ogg")),
            CreateFile(Path.Combine("sub", "deep", "d.FLAC")),
            CreateFile("e.m4a"),
            CreateFile("f.opus")
        };
        CreateFile("b.txt");

        var actual = new Library().GetAudioFromFolders([_root]);

        Assert.Equal(Sorted(expected), Sorted(actual));
    }

    [Theory]
    [InlineData("flac")]
    [InlineData(".flac")]
    public void GetAudioFromFolders_CustomExtensions_WithOrWithoutDot(string extension)
    {
        CreateFile("a.mp3");
        var flac = CreateFile("b.flac");

        var actual = new Library().GetAudioFromFolders([_root], [extension]);

        Assert.Equal(new[] { flac }, actual);
    }

    [Fact]
    public void GetAudioFromFolders_OverlappingFolders_NoDuplicates()
    {
        CreateFile(Path.Combine("sub", "a.mp3"));

        var actual = new Library().GetAudioFromFolders([_root, Path.Combine(_root, "sub")]);

        Assert.Single(actual);
    }

    [Fact]
    public void GetAudioFromFolders_MissingOrBlankFolders_AreSkipped()
    {
        var file = CreateFile("a.mp3");

        var actual = new Library().GetAudioFromFolders(
            new string[] { Path.Combine(_root, "nope"), "", "   ", _root });

        Assert.Equal(new[] { file }, actual);
    }

    [Fact]
    public void GetAudioFromFolders_NullFolders_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new Library().GetAudioFromFolders(null!));
    }

    // ---------- LoadFromFolder ----------
    [Fact]
    public void LoadFromFolder_LoadsSongsCreatedByTheFactory()
    {
        CreateFile("a.mp3");
        CreateFile("b.mp3");
        var library = new Library();
        var next = 0;
        Song? Factory(string path) =>
            Make(++next, title: Path.GetFileNameWithoutExtension(path), path: path);

        var returned = library.LoadFromFolder([_root], Factory);

        Assert.Equal(2, returned.Count);
        Assert.Equal(new[] { "a", "b" }, library.Songs.Select(s => s.Title).OrderBy(t => t));
    }

    [Fact]
    public void LoadFromFolder_FactoryReturningNull_SkipsThatFile()
    {
        CreateFile("a.mp3");
        CreateFile("b.flac");
        var library = new Library();
        var next = 0;

        library.LoadFromFolder([_root],
            path => Path.GetExtension(path) == ".flac" ? null : Make(++next, path: path));

        Assert.Single(library.Songs);
    }

    [Fact]
    public void LoadFromFolder_NoAudioFiles_ReturnsEmpty_AndKeepsExistingSongs()
    {
        CreateFile("notes.txt");
        var library = MakeLibrary(Make(1), Make(2));

        var returned = library.LoadFromFolder([_root], path => Make(99, path: path));

        Assert.Empty(returned);
        Assert.Equal(new[] { 1, 2 }, library.Songs.Select(s => s.Id));
    }

    [Fact]
    public void LoadFromFolder_DuplicateIdsFromFactory_ReturnsWhatWasSaved()
    {
        CreateFile("a.mp3");
        CreateFile("b.mp3");
        var library = new Library();

        var returned = library.LoadFromFolder([_root], path => Make(1, path: path));

        Assert.Single(returned);
        Assert.Single(library.Songs);
    }

    [Fact]
    public void LoadFromFolder_NullArguments_Throw()
    {
        var library = new Library();

        Assert.Throws<ArgumentNullException>(() => library.LoadFromFolder(null!, path => null));
        Assert.Throws<ArgumentNullException>(() => library.LoadFromFolder([_root], null!));
    }
}