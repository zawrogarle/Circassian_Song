using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace CircassianSong
{
    public partial class Song : IEquatable<Song>
    {
        #region Properties
        public int Id{ get; private set; }
        public string Title { get; private set; }
        public string Artist { get; private set; }
        public string FilePath { get; private set; }
        public TimeSpan Duration { get; private set; }
        public bool IsFavorite { get; set; }
        public SongDialect Dialect { get; private set; }
        public SongType Type { get; private set; }
        public int PlayCount { get; private set; }
        public DateTime? LastPlayedAt { get; private set; }
        #endregion

        #region Constructors
        public Song(int id,string title, string artist,string filePath,  TimeSpan time, bool isFavorite, SongDialect dialect, SongType type, int playCount = 0, DateTime? lastPlayedAt = null)
        {            
            ArgumentException.ThrowIfNullOrWhiteSpace(title);
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

            this.Id= id;
            this.Title= title;
            this.Artist=artist;
            this.FilePath=filePath;
            this.Duration = time; 
            this.IsFavorite=isFavorite;
            this.Dialect = dialect;
            this.Type = type;
            this.PlayCount = playCount;
            this.LastPlayedAt = lastPlayedAt;
        }
        #endregion

        #region Functions
        internal void RegisterPlay()
        {
            PlayCount++;
            LastPlayedAt = DateTime.UtcNow;
        }
        public bool Equals(Song? other)
        {
            if (other is not null && other.Id == Id)
            return true;
            return false;
        }
        public override bool Equals(object? obj)
        {
           return obj is Song other && Equals(other);
        }
        public override int GetHashCode()
        {
            int hash = 13 * Id;
            return hash;
        }
        public static bool operator ==(Song? left, Song? right)
        {
            if (left is null)
                return right is null;
            return left.Equals(right);
        }
        public static bool operator !=(Song? left, Song? right)
        {
            return !(left == right);
        }
        #endregion
    }
}