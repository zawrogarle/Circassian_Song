# Circassian Songs (Къуэмыщl уэрэдхэр)

The backend of an offline Circassian songs app, written in C# / .NET 9.

> **Status:** the application logic is in place and covered by tests. There is no user interface yet, and no real audio output is connected (playback works through the `IAudioOutput` interface, with a fake implementation for testing).

## Features

**Audio engine**
- Play, pause, stop, seek, next and previous
- Repeat modes (none, one, all) and shuffle
- Sleep timer

**Library**
- Load songs from folders
- Search by title or artist, with normalization of the Circassian palochka letter
- Filter by dialect, type, artist or folder, and sort songs

**Playlists and preferences**
- Create, rename and delete playlists
- Favorites, most played and recently played
- Settings for language, theme, lock screen and default sleep timer

**Synced lyrics**
- SRT parsing and merging of several languages
- Finds the active line for the current playback time, with previous and next lines

**Instruments guide**
- Traditional instruments with descriptions, images and audio samples, loaded from JSON

## Project structure

```
CircassianSong/
├── Audio Engine/
├── Library & Models/
├── Playlist/
├── Synced Lyrics & Dictionary/
├── instruments Guide/
└── instruments/          # JSON data, images and audio
CircassianSong.Test/      # xUnit tests
```

## Running the tests

Requirements: [.NET 9 SDK](https://dotnet.microsoft.com/download)

```
dotnet test
```

## Note about the tests

The test files were written with AI assistance, solely to verify the code.

## Planned

- User interface (mobile / desktop)
- Real audio playback
- Database storage
- Word dictionary for lyrics
