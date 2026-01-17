using System.Diagnostics;

namespace WinFormsTestLoading
{
    public static class SystemTools
    {
        public static void OpenBrowser(string url)
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
    }
}
