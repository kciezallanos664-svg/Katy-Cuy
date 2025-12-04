using System;
using System.Threading;
using System.Threading.Tasks;

namespace AntiAnemiaRun
{
    public static class UIHelper
    {
        private const int DefaultAnimationSpeed = 30;

        private static readonly char[] LoadingChars = new[] { '|', '/', '─', '\\' };
        private static readonly char[] ProgressChars = new[] { '░', '▒', '▓' };

        public static void PrintHeader(string title)
        {
            ImprimirColoreado(Colores.BoldRed, "\n╔════════════════════════════════════════════╗\n");
            ImprimirColoreado(Colores.BoldRed, $"║  {title.PadRight(42)}║\n");
            ImprimirColoreado(Colores.BoldRed, "╚════════════════════════════════════════════╝");
        }

        public static void PrintModernHeader(string title)
        {
            ImprimirColoreado(Colores.BoldCyan, "\n┌──────────────────────────────────────────────────┐\n");
            ImprimirColoreado(Colores.BoldCyan, $"│  {title.PadRight(48)}│\n");
            ImprimirColoreado(Colores.BoldCyan, "└──────────────────────────────────────────────────┘");
        }

        public static void ImprimirColoreado(string color, string text)
        {
            Console.Write(color + text + Colores.Reset);
        }

        public static void PrintAnimated(string color, string text, int speed = DefaultAnimationSpeed)
        {
            foreach (char c in text)
            {
                ImprimirColoreado(color, c.ToString());
                Thread.Sleep(speed);
            }
        }

        public static void PrintAnimatedLines(string color, string[] lines, int speedMs = DefaultAnimationSpeed)
        {
            foreach (string line in lines)
            {
                PrintAnimated(color, line + "\n", speedMs);
            }
        }

        public static void PrintFadeIn(string color, string text, int blinkCount = 3)
        {
            for (int i = 0; i < blinkCount; i++)
            {
                ImprimirColoreado(color, text);
                Thread.Sleep(150);
                // Limpiar
                Console.Write("\r" + new string(' ', text.Length) + "\r");
                Thread.Sleep(150);
            }
            ImprimirColoreado(color, text);
        }

        public static void PrintProgressBar(int current, int total, string label = "")
        {
            int barLength = 30;
            int filled = (int)((current / (float)total) * barLength);

            string bar = "";
            for (int i = 0; i < filled; i++) bar += "█";
            for (int i = filled; i < barLength; i++) bar += "░";

            int percentage = (int)((current / (float)total) * 100);

            ImprimirColoreado(Colores.BoldGreen, $"\n   {label}");
            ImprimirColoreado(Colores.BoldCyan, $" [{bar}] {percentage}%");
        }

        public static void MostrarCargaSpinner(string message = "Cargando", int duration = 3)
        {
            DateTime start = DateTime.Now;
            int frame = 0;

            while ((DateTime.Now - start).TotalSeconds < duration)
            {
                Console.Write($"\r{message} {LoadingChars[frame % LoadingChars.Length]}   ");
                frame++;
                Thread.Sleep(100);
            }

            Console.Write("\r" + new string(' ', message.Length + 5) + "\r");
        }

        public static void PrintMenu(string title, string[] options)
        {
            Console.Clear();
            PrintModernHeader(title);

            Console.WriteLine();
            for (int i = 0; i < options.Length; i++)
            {
                ImprimirColoreado(Colores.Yellow, $"   {i + 1}. ");
                ImprimirColoreado(Colores.White, options[i] + "\n");
            }
        }

        public static void ClearAndHeader(string title)
        {
            Console.Clear();
            PrintHeader(title);
        }

        public static void ClearAndModernHeader(string title)
        {
            Console.Clear();
            PrintModernHeader(title);
        }

        public static void WaitForKey(string message = "Presiona una tecla para continuar...")
        {
            ImprimirColoreado(Colores.BoldYellow, $"\n   {message}");
            Console.ReadKey(true);
        }

        public static void WaitForSpecificKey(ConsoleKey key, string message = "")
        {
            if (!string.IsNullOrEmpty(message))
                ImprimirColoreado(Colores.BoldYellow, $"\n   {message}");

            while (Console.ReadKey(true).Key != key) { }
        }

        public static void PrintDialog(string color, string title, string message)
        {
            Console.Clear();
            PrintModernHeader(title);
            ImprimirColoreado(color, $"\n   {message}\n");
            WaitForKey();
        }

        public static void PrintDivider(string color = "", int width = 50)
        {
            string divider = new string('─', width);
            if (string.IsNullOrEmpty(color))
                Console.WriteLine(divider);
            else
                ImprimirColoreado(color, divider + "\n");
        }

        public static void PrintCentered(string color, string text)
        {
            int spaces = Math.Max(0, (Console.WindowWidth - text.Length) / 2);
            ImprimirColoreado(color, new string(' ', spaces) + text + "\n");
        }

        public static void PrintMatrixEffect(string text, int rows = 5)
        {
            for (int i = 0; i < rows; i++)
            {
                Console.WriteLine();
                for (int j = 0; j < text.Length; j++)
                {
                    ImprimirColoreado(Colores.BoldGreen, text[j].ToString());
                    Thread.Sleep(20);
                }
            }
        }

        public static void ClearLine()
        {
            Console.Write("\r" + new string(' ', Console.WindowWidth) + "\r");
        }

        public static void PrintBox(string color, string text, int width = 50)
        {
            ImprimirColoreado(color, "╔" + new string('═', width - 2) + "╗\n");
            ImprimirColoreado(color, "║ " + text.PadRight(width - 4) + " ║\n");
            ImprimirColoreado(color, "╚" + new string('═', width - 2) + "╝\n");
        }
    }
}
