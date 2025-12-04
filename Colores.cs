using System.Runtime.InteropServices;

namespace AntiAnemiaRun
{
    public static class Colores
    {
        // Códigos de control ANSI
        public const string Reset = "\x1b[0m";

        // Colores básicos de 16 colores (compatibles con todas las terminales)
        public const string Black = "\x1b[30m";
        public const string Red = "\x1b[91m";
        public const string Green = "\x1b[92m";
        public const string Yellow = "\x1b[93m";
        public const string Blue = "\x1b[94m";
        public const string Magenta = "\x1b[95m";
        public const string Cyan = "\x1b[96m";
        public const string White = "\x1b[97m";

        // Colores oscuros
        public const string DarkGray = "\x1b[90m";
        public const string DarkRed = "\x1b[31m";
        public const string DarkGreen = "\x1b[32m";
        public const string DarkYellow = "\x1b[33m";

        // Colores en negrita/brillantes
        public const string BoldBlack = "\x1b[1;30m";
        public const string BoldRed = "\x1b[1;91m";
        public const string BoldGreen = "\x1b[1;92m";
        public const string BoldYellow = "\x1b[1;93m";
        public const string BoldBlue = "\x1b[1;94m";
        public const string BoldMagenta = "\x1b[1;95m";
        public const string BoldCyan = "\x1b[1;96m";
        public const string BoldWhite = "\x1b[1;97m";

        // Fondos
        public const string BgRed = "\x1b[101m";
        public const string BgGreen = "\x1b[102m";
        public const string BgYellow = "\x1b[103m";
        public const string BgBlue = "\x1b[104m";
        public const string BgMagenta = "\x1b[105m";
        public const string BgCyan = "\x1b[106m";

        // Estilos especiales
        public const string Dim = "\x1b[2m";
        public const string Italic = "\x1b[3m";
        public const string Underline = "\x1b[4m";
        public const string Blink = "\x1b[5m";
        public const string Reverse = "\x1b[7m";

        // Detectar sistema operativo
        private static readonly bool IsWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);

        public static string Rgb256(int colorCode) => $"\x1b[38;5;{colorCode}m";

        public static string RgbTrue(int r, int g, int b) => $"\x1b[38;2;{r};{g};{b}m";

        public static string BgRgbTrue(int r, int g, int b) => $"\x1b[48;2;{r};{g};{b}m";

        public static bool SupportsColor => !IsWindows || EnvironmentVariablesSupported();

        private static bool EnvironmentVariablesSupported()
        {
            // Verificar variables de entorno que indican soporte de colores
            string term = Environment.GetEnvironmentVariable("TERM") ?? "";
            string colorterm = Environment.GetEnvironmentVariable("COLORTERM") ?? "";

            return !string.IsNullOrEmpty(term) && term != "dumb" ||
                   !string.IsNullOrEmpty(colorterm);
        }
    }
}
