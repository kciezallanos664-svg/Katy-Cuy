using System;
using System.Collections.Generic;

namespace AntiAnemiaRun
{
    public static class DesignPatterns
    {
        public static void PrintMainTitle()
        {
            Console.Clear();

            // Línea superior decorativa
            UIHelper.ImprimirColoreado(Colores.BoldMagenta,
                "\n╔═══════════════════════════════════════════════════════════════════╗\n");

            // Espaciador
            UIHelper.ImprimirColoreado(Colores.BoldMagenta,
                "║                                                                   ║\n");

            // Título principal con énfasis
            UIHelper.ImprimirColoreado(Colores.BoldGreen,
                "║              🦘  ANTI-ANEMIA RUN - Educación  🩸                  ║\n");

            // Subtítulo
            UIHelper.ImprimirColoreado(Colores.BoldCyan,
                "║          Combate la Anemia • Aprende Nutrición Saludable          ║\n");

            // Espaciador
            UIHelper.ImprimirColoreado(Colores.BoldMagenta,
                "║                                                                   ║\n");

            // Línea inferior decorativa
            UIHelper.ImprimirColoreado(Colores.BoldMagenta,
                "╚═══════════════════════════════════════════════════════════════════╝\n");
        }

        public static void PrintModernTitle()
        {
            Console.Clear();

            UIHelper.ImprimirColoreado(Colores.BoldCyan,
                "\n  ┏━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━┓\n");

            UIHelper.ImprimirColoreado(Colores.BoldGreen,
                "  ┃  🦘  ANTI-ANEMIA RUN  🩸                               ┃\n");

            UIHelper.ImprimirColoreado(Colores.White,
                "  ┃                                                        ┃\n");

            UIHelper.ImprimirColoreado(Colores.Cyan,
                "  ┃  Tu camino hacia una nutrición saludable              ┃\n");

            UIHelper.ImprimirColoreado(Colores.White,
                "  ┃  Prevén la anemia aprendiendo de forma divertida     ┃\n");

            UIHelper.ImprimirColoreado(Colores.BoldCyan,
                "  ┗━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━┛\n");
        }

        public static void PrintLuxuryTitle()
        {
            Console.Clear();

            UIHelper.ImprimirColoreado(Colores.BoldYellow,
                "\n╔═══════════════════════════════════════════════════════════════════╗\n");
            UIHelper.ImprimirColoreado(Colores.BoldYellow,
                "║                                                                   ║\n");

            UIHelper.ImprimirColoreado(Colores.BoldGreen,
                "║                    ✦  ANTI-ANEMIA RUN  ✦                        ║\n");

            UIHelper.ImprimirColoreado(Colores.BoldMagenta,
                "║                         🦘  Educación  🩸                         ║\n");

            UIHelper.ImprimirColoreado(Colores.BoldYellow,
                "║                                                                   ║\n");
            UIHelper.ImprimirColoreado(Colores.BoldYellow,
                "║                  Aprende sobre Nutrición Saludable               ║\n");
            UIHelper.ImprimirColoreado(Colores.BoldYellow,
                "║               Combate la Anemia en Cajamarca, Perú               ║\n");

            UIHelper.ImprimirColoreado(Colores.BoldYellow,
                "║                                                                   ║\n");
            UIHelper.ImprimirColoreado(Colores.BoldYellow,
                "╠═══════════════════════════════════════════════════════════════════╣\n");
            UIHelper.ImprimirColoreado(Colores.BoldYellow,
                "║              Diseñado para jóvenes de 6-18 años                  ║\n");
            UIHelper.ImprimirColoreado(Colores.BoldYellow,
                "╚═══════════════════════════════════════════════════════════════════╝\n");
        }

        // ===== ENCABEZADOS DE SECCIÓN =====

        public static void PrintSectionHeader(string title, string emoji = "")
        {
            Console.Clear();

            UIHelper.ImprimirColoreado(Colores.BoldCyan,
                "  ╭─────────────────────────────────────────────────────────────────╮\n");

            string content = $"  │  {emoji}  {title}".PadRight(68) + "│";
            UIHelper.ImprimirColoreado(Colores.BoldWhite, content + "\n");

            UIHelper.ImprimirColoreado(Colores.BoldCyan,
                "  ╰─────────────────────────────────────────────────────────────────╯\n");
        }

        public static void PrintSubsectionHeader(string title)
        {
            Console.WriteLine();
            UIHelper.ImprimirColoreado(Colores.BoldYellow,
                $"   ▶ {title}\n");
            UIHelper.ImprimirColoreado(Colores.DarkGray,
                "   " + new string('─', title.Length + 2) + "\n");
        }

        // ===== TARJETAS Y RECUADROS =====

        public static void PrintCard(string color, string title, string content)
        {
            UIHelper.ImprimirColoreado(color,
                "\n  ┌──────────────────────────────────────────────────────────────┐\n");

            UIHelper.ImprimirColoreado(color,
                $"  │  {title.PadRight(60)}│\n");

            UIHelper.ImprimirColoreado(color,
                "  ├──────────────────────────────────────────────────────────────┤\n");

            // Dividir contenido en líneas
            string[] lines = content.Split('\n');
            foreach (string line in lines)
            {
                if (!string.IsNullOrEmpty(line))
                {
                    string paddedLine = ("  " + line).PadRight(63) + "│";
                    UIHelper.ImprimirColoreado(Colores.White, paddedLine + "\n");
                }
            }

            UIHelper.ImprimirColoreado(color,
                "  └──────────────────────────────────────────────────────────────┘\n");
        }

        public static void PrintInfoCard(string content)
        {
            UIHelper.ImprimirColoreado(Colores.BoldBlue,
                "\n  ╔════════════════════════════════════════════════════════════╗\n");

            string[] lines = content.Split('\n');
            foreach (string line in lines)
            {
                if (!string.IsNullOrEmpty(line))
                {
                    string paddedLine = ("  ║  " + line).PadRight(66) + "║";
                    UIHelper.ImprimirColoreado(Colores.Cyan, paddedLine + "\n");
                }
            }

            UIHelper.ImprimirColoreado(Colores.BoldBlue,
                "  ╚════════════════════════════════════════════════════════════╝\n");
        }

        public static void PrintWarningCard(string content)
        {
            UIHelper.ImprimirColoreado(Colores.BoldRed,
                "\n  ⚠️  ╔══════════════════════════════════════════════════════════╗\n");

            string[] lines = content.Split('\n');
            foreach (string line in lines)
            {
                if (!string.IsNullOrEmpty(line))
                {
                    string paddedLine = ("  ║  " + line).PadRight(66) + "║";
                    UIHelper.ImprimirColoreado(Colores.Red, paddedLine + "\n");
                }
            }

            UIHelper.ImprimirColoreado(Colores.BoldRed,
                "  ║  " + new string('═', 60) + "║\n");
            UIHelper.ImprimirColoreado(Colores.BoldRed,
                "  ╚══════════════════════════════════════════════════════════╝\n");
        }

        public static void PrintSuccessCard(string content)
        {
            UIHelper.ImprimirColoreado(Colores.BoldGreen,
                "\n  ✓ ╔══════════════════════════════════════════════════════════╗\n");

            string[] lines = content.Split('\n');
            foreach (string line in lines)
            {
                if (!string.IsNullOrEmpty(line))
                {
                    string paddedLine = ("  ║  " + line).PadRight(66) + "║";
                    UIHelper.ImprimirColoreado(Colores.Green, paddedLine + "\n");
                }
            }

            UIHelper.ImprimirColoreado(Colores.BoldGreen,
                "  ║  " + new string('═', 60) + "║\n");
            UIHelper.ImprimirColoreado(Colores.BoldGreen,
                "  ╚══════════════════════════════════════════════════════════╝\n");
        }

        // ===== MENÚS ELEGANTES =====

        public static void PrintElegantMenu(string title, Dictionary<int, (string icon, string text)> options)
        {
            Console.Clear();

            // Encabezado con línea superior
            UIHelper.ImprimirColoreado(Colores.BoldMagenta, "\n");
            UIHelper.ImprimirColoreado(Colores.BoldMagenta, "  ═══════════════════════════════════════════════════════════════\n");

            UIHelper.ImprimirColoreado(Colores.BoldGreen, $"     {title}\n");

            UIHelper.ImprimirColoreado(Colores.BoldMagenta, "  ═══════════════════════════════════════════════════════════════\n");

            // Opciones
            foreach (var kvp in options)
            {
                int num = kvp.Key;
                string icon = kvp.Value.icon;
                string text = kvp.Value.text;

                UIHelper.ImprimirColoreado(Colores.Cyan, $"     {icon}  {num}. {text}\n");
            }

            UIHelper.ImprimirColoreado(Colores.BoldMagenta, "\n  ═══════════════════════════════════════════════════════════════\n");
        }

        public static void PrintMinimalMenu(string title, Dictionary<int, (string icon, string text)> options)
        {
            Console.Clear();

            UIHelper.ImprimirColoreado(Colores.BoldCyan, "\n");
            UIHelper.ImprimirColoreado(Colores.BoldCyan, "  ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

            UIHelper.ImprimirColoreado(Colores.BoldWhite, $"     {title}\n");

            UIHelper.ImprimirColoreado(Colores.BoldCyan, "  ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");

            foreach (var kvp in options)
            {
                int num = kvp.Key;
                string icon = kvp.Value.icon;
                string text = kvp.Value.text;

                UIHelper.ImprimirColoreado(Colores.White, $"     {icon}  {num}. {text}\n");
            }

            UIHelper.ImprimirColoreado(Colores.BoldCyan, "\n  ━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n");
        }

        // ===== SEPARADORES Y DECORACIONES =====

        public static void PrintStarLine()
        {
            UIHelper.ImprimirColoreado(Colores.BoldYellow,
                "\n  ✦ ✦ ✦ ✦ ✦ ✦ ✦ ✦ ✦ ✦ ✦ ✦ ✦ ✦ ✦ ✦ ✦ ✦ ✦ ✦ ✦ ✦ ✦ ✦ ✦\n");
        }

        public static void PrintDashedLine(string color = "")
        {
            string col = string.IsNullOrEmpty(color) ? Colores.DarkGray : color;
            UIHelper.ImprimirColoreado(col,
                "  " + new string('─', 64) + "\n");
        }

        public static void PrintDottedLine()
        {
            UIHelper.ImprimirColoreado(Colores.DarkGray,
                "  " + new string('·', 64) + "\n");
        }

        // ===== BLOQUES DE INFORMACIÓN =====

        public static void PrintStatisticBlock(string label1, string value1, string label2, string value2)
        {
            UIHelper.ImprimirColoreado(Colores.BoldCyan,
                "\n  ┌──────────────────────────────┬──────────────────────────────┐\n");

            string line1 = $"  │  {label1}".PadRight(33) + "│" + $"  {label2}".PadRight(33) + "│";
            UIHelper.ImprimirColoreado(Colores.White, line1 + "\n");

            string line2 = $"  │  {value1}".PadRight(33) + "│" + $"  {value2}".PadRight(33) + "│";
            UIHelper.ImprimirColoreado(Colores.BoldGreen, line2 + "\n");

            UIHelper.ImprimirColoreado(Colores.BoldCyan,
                "  └──────────────────────────────┴──────────────────────────────┘\n");
        }

        public static void PrintInfoBlock(string title, string[] items, string color = "")
        {
            string col = string.IsNullOrEmpty(color) ? Colores.Cyan : color;

            UIHelper.ImprimirColoreado(col,
                "\n  ┌────────────────────────────────────────────────────────────┐\n");

            string titleLine = $"  │  {title}".PadRight(66) + "│";
            UIHelper.ImprimirColoreado(Colores.BoldWhite, titleLine + "\n");

            UIHelper.ImprimirColoreado(col,
                "  ├────────────────────────────────────────────────────────────┤\n");

            foreach (string item in items)
            {
                string itemLine = $"  │  ✓ {item}".PadRight(66) + "│";
                UIHelper.ImprimirColoreado(Colores.White, itemLine + "\n");
            }

            UIHelper.ImprimirColoreado(col,
                "  └────────────────────────────────────────────────────────────┘\n");
        }

        // ===== EFECTOS ESPECIALES =====

        public static void PrintGlowBox(string color, string text)
        {
            UIHelper.ImprimirColoreado(color,
                "\n  ╔═══════════════════════════════════════════════════════════╗\n");
            UIHelper.ImprimirColoreado(color,
                "  ║                                                           ║\n");

            string[] lines = text.Split('\n');
            foreach (string line in lines)
            {
                if (!string.IsNullOrEmpty(line))
                {
                    string paddedLine = ("  ║  " + line).PadRight(65) + "║";
                    UIHelper.ImprimirColoreado(Colores.BoldWhite, paddedLine + "\n");
                }
            }

            UIHelper.ImprimirColoreado(color,
                "  ║                                                           ║\n");
            UIHelper.ImprimirColoreado(color,
                "  ╚═══════════════════════════════════════════════════════════╝\n");
        }

        public static void PrintBanner(string text, string color = "")
        {
            string col = string.IsNullOrEmpty(color) ? Colores.BoldGreen : color;

            int width = 70;
            int padding = (width - text.Length) / 2;

            UIHelper.ImprimirColoreado(Colores.BoldYellow,
                new string('═', width) + "\n");

            string banner = new string(' ', padding) + text;
            UIHelper.ImprimirColoreado(col, banner + "\n");

            UIHelper.ImprimirColoreado(Colores.BoldYellow,
                new string('═', width) + "\n");
        }

        public static void PrintQuoteBox(string text, string author = "")
        {
            UIHelper.ImprimirColoreado(Colores.BoldMagenta,
                "\n  ╭─────────────────────────────────────────────────────────────╮\n");

            UIHelper.ImprimirColoreado(Colores.BoldMagenta,
                "  │                                                             │\n");

            string[] lines = text.Split('\n');
            foreach (string line in lines)
            {
                if (!string.IsNullOrEmpty(line))
                {
                    string paddedLine = ("  │  \"" + line).PadRight(65) + "│";
                    UIHelper.ImprimirColoreado(Colores.Cyan, paddedLine + "\n");
                }
            }

            if (!string.IsNullOrEmpty(author))
            {
                string authorLine = ("  │  - " + author).PadRight(65) + "│";
                UIHelper.ImprimirColoreado(Colores.Yellow, authorLine + "\n");
            }

            UIHelper.ImprimirColoreado(Colores.BoldMagenta,
                "  │                                                             │\n");
            UIHelper.ImprimirColoreado(Colores.BoldMagenta,
                "  ╰─────────────────────────────────────────────────────────────╯\n");
        }
    }
}