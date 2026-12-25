namespace CircassianSong
{
    public class FakeAudioOutput : IAudioOutput
    {
        public List<string> Calls { get; } = [];
        public TimeSpan Position { get; set; }

        public event EventHandler? PlaybackEnded;

        public void Load(string filePath)
        {
            Position = TimeSpan.Zero;
            Calls.Add($"Load {filePath}");
        }
        public void Play() => Calls.Add("Play");
        public void Pause() => Calls.Add("Pause");
        public void Stop()
        {
            Position = TimeSpan.Zero;
            Calls.Add("Stop");
        }
        public void Seek(TimeSpan position)
        {
            Position = position;
            Calls.Add($"Seek {position}");
        }
        public void SimulateEnd() => PlaybackEnded?.Invoke(this, EventArgs.Empty);
    }
}