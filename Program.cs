using System;
using System.Runtime.InteropServices;

namespace AntiAnemiaRun
{
    class Program
    {
        private const int STD_OUTPUT_HANDLE = -11;
        private const uint ENABLE_VIRTUAL_TERMINAL_PROCESSING = 0x0004;

        static void Main()
        {
            try
            {
                InitializeApplication();
                RunMainLoop();
                CloseApplication();
            }
            catch (Exception ex)
            {
                PrintError(ex.Message);
            }
        }

        private static void InitializeApplication()
        {
            ConfigureTerminal();
            Console.Title = ConstantesDeJuego.TituloJuego;
            Console.CursorVisible = false;
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            PantallaBienvenida.MostrarBienvenida();
        }

        private static void RunMainLoop()
        {
            bool exit = false;
            Menu menu = new Menu();

            while (!exit)
            {
                exit = menu.ShowMainMenu();
            }
        }

        private static void CloseApplication()
        {
            Console.CursorVisible = true;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();

            UIHelper.ImprimirColoreado(Colores.BoldGreen, "\n   ¡Gracias por jugar Anti-Anemia Run!\n");
            UIHelper.ImprimirColoreado(Colores.Cyan, "   Recuerda: ¡La nutrición es la mejor medicina!\n\n");
        }

        private static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: {message}");
            Console.ResetColor();
        }

        private static void ConfigureTerminal()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                EnableWindowsAnsiSupport();
            }

            Console.OutputEncoding = System.Text.Encoding.UTF8;
        }

        private static void EnableWindowsAnsiSupport()
        {
            try
            {
                var handle = GetStdHandle(STD_OUTPUT_HANDLE);
                if (handle != IntPtr.Zero && GetConsoleMode(handle, out uint mode))
                {
                    mode |= ENABLE_VIRTUAL_TERMINAL_PROCESSING;
                    SetConsoleMode(handle, mode);
                }
            }
            catch
            {
                // Ignorar errores si ANSI no se puede habilitar
            }
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GetStdHandle(int nStdHandle);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool SetConsoleMode(IntPtr hConsoleHandle, uint dwMode);
    }
}
