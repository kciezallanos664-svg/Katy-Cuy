using System.Runtime.InteropServices;

namespace AntiAnemiaRun
{
    public static class Sonidos
    {
        private static readonly bool IsWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);

        public static void Play(int frequency, int duration)
        {
            if (IsWindows)
                try { Console.Beep(frequency, duration); } catch { }
        }
    }
}
