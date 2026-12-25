using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CircassianSong
{
    public partial class AppSettings
    {
        public bool ShowOnLockScreen { get; set; } = true;
        public TimeSpan? DefaultTimerDuration { get; set; }
        public AppLanguage? SelectedLanguage { get; set; }
        public Theme SelectedTheme { get; set; } = Theme.System;
    }
}
