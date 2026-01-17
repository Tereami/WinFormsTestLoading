using System;

namespace WinFormsTestLoading
{
    public class BackgroundServiceResult
    {
        public string Message { get; set; } = string.Empty;
        public DateTime CurrentTime { get; set; }
        public int SpeedKb { get; set; }
        public int KbytesTotal { get; set; }
        public int KbytesLoaded { get; set; }
        public string RefreshStatus { get; set; }

        public int Progress
        {
            get
            {
                if (KbytesLoaded == 0 || KbytesTotal == 0)
                    return 0;
                else
                    return 100 * KbytesLoaded / KbytesTotal;
            }
        }
    }
}
