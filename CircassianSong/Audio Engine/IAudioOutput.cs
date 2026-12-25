namespace CircassianSong
{
    public interface IAudioOutput
    {
        void Load(string filePath);
        void Play();
        void Pause();
        void Stop();
        void Seek(TimeSpan position);
        TimeSpan Position { get; }
        event EventHandler? PlaybackEnded;
    }
}