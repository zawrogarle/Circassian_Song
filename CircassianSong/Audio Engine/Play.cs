using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CircassianSong
{
    public partial class Play : IDisposable
    {
        #region Properties
        public Song? CurrentSong { get; private set; }
        public PlayState State { get; private set; } = PlayState.Stopped;
        public RepeatMode RepeatState { get; private set; }
        public IReadOnlyList<Song> CurrentPlaylist { get; private set; } = [];
        public TimeSpan Position { get; private set; }
        public bool IsShuffleEnabled { get; private set; }
        public DateTime? SleepTimerEndAt { get; private set; }

        #endregion

        #region Fields
        private Song? _lastRecordedSong;
        private List<Song> _playOrder = [];
        private readonly IAudioOutput _output;
        #endregion

        #region Constructors
        public Play(IAudioOutput output)
        {
            ArgumentNullException.ThrowIfNull(output);
            _output = output;
            _output.PlaybackEnded += OnPlaybackEnded;
        }


        #endregion

        #region Functions
        private void OnPlaybackEnded(object? sender, EventArgs e)
        {
            if (CurrentSong is null || State != PlayState.Playing)
                return;
            switch (RepeatState)
            {
                case RepeatMode.All:
                    Next(); break;
                case RepeatMode.None:
                    Next(); break;
                case RepeatMode.One:
                    Start(isRepeat: true); break;
            }
        }
        public void SetPlaylist(IEnumerable<Song> songs, Song? firstSong = null)
        {
            if (songs is null)
                throw new ArgumentNullException(nameof(songs));
            var newPlaylist = songs.Distinct().ToList().AsReadOnly();
            if (firstSong is not null && !newPlaylist.Contains(firstSong))
                throw new ArgumentException("First song must be in the playlist", nameof(firstSong));
            CurrentPlaylist = newPlaylist;
            CurrentSong = firstSong ?? newPlaylist.FirstOrDefault();
            BuildOrder();
            Stop();
        }
        private void ShuffleFrom(int start)
        {
            for (int i = _playOrder.Count - 1; i > start; i--)
            {
                int j = Random.Shared.Next(start, i + 1);
                (_playOrder[i], _playOrder[j]) = (_playOrder[j], _playOrder[i]);
            }
        }
        private void NewRound(Song lastSong)
        {
            ShuffleFrom(0);
            if (_playOrder.Count > 1 && _playOrder[0] == lastSong)
            {
                int newNo = Random.Shared.Next(1, _playOrder.Count);
                (_playOrder[0], _playOrder[newNo]) = (_playOrder[newNo], _playOrder[0]);
            }
        }
        private void BuildOrder()
        {
            _playOrder = CurrentPlaylist.ToList();
            if(IsShuffleEnabled)
            {
                if (CurrentSong is not null)
                {
                    _playOrder.Remove(CurrentSong);
                    _playOrder.Insert(0, CurrentSong);
                }
                ShuffleFrom(1);
            }
        }
        public void ToggleShuffle()
        {
            IsShuffleEnabled = !IsShuffleEnabled;
            BuildOrder();
        }
        private void StateCheck(bool isRepeat = false)
        {
            switch (State) {
                case PlayState.Playing:
                    if (CurrentSong is not null)
                    {
                        bool isNewSession = CurrentSong != _lastRecordedSong;
                        if (isNewSession)
                        {
                            _lastRecordedSong = CurrentSong;
                        }
                        if (isNewSession || isRepeat)
                        {
                            CurrentSong.RegisterPlay();
                        }
                    }
                    break;
            case PlayState.Stopped:
                    _lastRecordedSong = null;
                    break;
                    case PlayState.Paused:
                    break;
                    default:
                    return;
            }
        }
        private TimeSpan ClampPosition (TimeSpan position, TimeSpan duration)
        {
            return new TimeSpan( Math.Clamp(position.Ticks, 0, duration.Ticks));
        }
        public void UpdatePosition(TimeSpan current)
        {
            if (CurrentSong is null || State != PlayState.Playing || CurrentSong.Duration.Ticks <= 0)
                return;
            Position = ClampPosition(current, CurrentSong.Duration);
        }
        public void SetSleepTimer(TimeSpan duration, DateTime utcNow)
        {
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(duration, TimeSpan.Zero);
            SleepTimerEndAt = utcNow + duration;
        }
        public void CancelSleepTimer()
        {
            SleepTimerEndAt = null;
        }
        public void CheckSleepTimer(DateTime utcNow)
        {
            if (SleepTimerEndAt is null || utcNow < SleepTimerEndAt)
                return;
            SleepTimerEndAt = null;
            Stop();
        }
        public void Seek (TimeSpan target)
        {
            if (CurrentSong is null || State == PlayState.Stopped || CurrentSong.Duration.Ticks <= 0)
                return;
            Position = ClampPosition(target, CurrentSong.Duration);
            _output.Seek(Position);
        }
        private void LoadAndPlay(Song song)
        {
            _output.Load(song.FilePath);
            _output.Play();
        }
        public void Start(bool isRepeat = false)
        {
            if (CurrentSong is not null)
            {
                bool songChanged = CurrentSong != _lastRecordedSong;
                if (State == PlayState.Paused && !songChanged && !isRepeat)
                {
                    State = PlayState.Playing;
                    _output.Play();
                }
                else if (State == PlayState.Stopped || isRepeat || songChanged)
                {
                    State = PlayState.Playing;
                    Position = TimeSpan.Zero;
                    StateCheck(isRepeat);
                    LoadAndPlay(CurrentSong);
                }
                else
                {
                    Position = TimeSpan.Zero;
                    StateCheck(isRepeat: true);
                    LoadAndPlay(CurrentSong);
                }
            }
        }
        public void Pause()
        {
            if (State == PlayState.Playing)
            {
                State = PlayState.Paused;
                _output.Pause();
            }
        }
        public void Stop()
        {
            if (State != PlayState.Stopped)
            {
                State = PlayState.Stopped;
                _output.Stop();
            }
            Position = TimeSpan.Zero;
            StateCheck();
        }
        public void Repeat()
        {
            switch (RepeatState)
            {
                case RepeatMode.None:
                    RepeatState = RepeatMode.All;
                    break;
                case RepeatMode.All:
                    RepeatState = RepeatMode.One;

                    break;
                case RepeatMode.One:
                    RepeatState = RepeatMode.None;
                    break;
            };
        }
        public void Next()
        {
            if (CurrentSong is null) return;
            Song? prevSong = CurrentSong;
            int currindex = _playOrder.IndexOf(CurrentSong);
            if ((_playOrder.Count == 0) || (currindex == -1))
                return;
            if (currindex == _playOrder.Count - 1)
            {
                switch (RepeatState)
                {
                    case RepeatMode.None:
                        Stop();
                        return;
                    case RepeatMode.All:
                        if (IsShuffleEnabled)
                            NewRound(CurrentSong);
                        currindex = 0;
                        CurrentSong = _playOrder[currindex];
                        break;
                    case RepeatMode.One:
                        CurrentSong = _playOrder[currindex];
                        break;
                };
            }
            else
            {
                currindex++;
                CurrentSong = _playOrder[currindex];
            }
            Start(isRepeat: CurrentSong == prevSong);
        }
        public void Previous()
        {
            if (CurrentSong is null) return;
            Song? prevSong = CurrentSong;
            int currindex = _playOrder.IndexOf(CurrentSong);
            if ((_playOrder.Count == 0) || (currindex == -1))
                return;
            if (currindex == 0)
            {
                switch (RepeatState)
                {
                    case RepeatMode.None:
                        break;
                    case RepeatMode.All:
                        currindex = _playOrder.Count - 1;
                        CurrentSong = _playOrder[currindex];
                        break;
                    case RepeatMode.One:
                        CurrentSong = _playOrder[currindex];
                        break;
                };
            }
            else
            {
                currindex--;
                CurrentSong = _playOrder[currindex];
            }
            Start(isRepeat: CurrentSong == prevSong);
        }
        #endregion

        #region Dispose
        public void Dispose()
        {
            _output.PlaybackEnded -= OnPlaybackEnded;
        }
        #endregion
    }
}