using System;
using System.Threading;

namespace AntiAnemiaRun
{
    public static class PantallaBienvenida
    {
        public static void MostrarBienvenida()
        {
            Console.Clear();

            MostrarLogoASCII();

            Console.WriteLine();
            UIHelper.MostrarCargaSpinner("   Cargando juego", 3);

            Thread.Sleep(500);
            Console.Clear();
        }

        private static void MostrarLogoASCII()
        {
            UIHelper.ImprimirColoreado(Colores.BoldGreen, @"
");
            UIHelper.ImprimirColoreado(Colores.BoldYellow, @"
▞▀▖▙ ▌▀▛▘▜▘▞▀▖▙ ▌▛▀▘▙▗▌▜▘▞▀▖ ▛▀▖▌ ▌▙ ▌
▙▄▌▌▌▌ ▌ ▐ ▙▄▌▌▌▌▙▄ ▌▘▌▐ ▙▄▌ ▙▄▘▌ ▌▌▌▌
▌ ▌▌▝▌ ▌ ▐ ▌ ▌▌▝▌▌  ▌ ▌▐ ▌ ▌ ▌▚ ▌ ▌▌▝▌
▘ ▘▘ ▘ ▘ ▀▘▘ ▘▘ ▘▀▀▘▘ ▘▀▘▘ ▘ ▘ ▘▝▀ ▘ ▘
");

            UIHelper.ImprimirColoreado(Colores.BoldGreen, @"
");
            UIHelper.ImprimirColoreado(Colores.BoldCyan, @"                   Combate la Anemia • Aprende Nutrición Saludable
");
            UIHelper.ImprimirColoreado(Colores.BoldGreen, @"
");
        }

        public static void ShowIntroduction()
        {
            Console.Clear();

            DesignPatterns.PrintMainTitle();

            System.Threading.Thread.Sleep(300);

            UIHelper.ImprimirColoreado(Colores.BoldCyan, "\n   ");
            UIHelper.PrintAnimated(Colores.Cyan,
                "Hola, soy tu guía en esta aventura contra la anemia...", 20);
            Console.WriteLine("\n");

            System.Threading.Thread.Sleep(500);

            DesignPatterns.PrintCard(
                Colores.BoldCyan,
                "❓ ¿SABES QUÉ ES LA ANEMIA?",
                "La anemia es una condición donde tu cuerpo no tiene\n" +
                "suficientes glóbulos rojos para transportar oxígeno.\n\n" +
                "Causa: cansancio, palidez, bajo rendimiento escolar.\n" +
                "Solución: Nutrición correcta + educación + apoyo médico.");

            System.Threading.Thread.Sleep(300);

            DesignPatterns.PrintWarningCard(
                "En Cajamarca, 47% de los niños sufren anemia\n" +
                "En zonas rurales, la prevalencia llega al 53%\n" +
                "¡Pero se puede prevenir y curar con tu ayuda!");

            System.Threading.Thread.Sleep(300);

            DesignPatterns.PrintSuccessCard(
                "TU MISIÓN:\n" +
                "✓ Juega y aprende sobre nutrición\n" +
                "✓ Responde preguntas educativas\n" +
                "✓ Recorre 4 niveles de dificultad\n" +
                "✓ Conviértete en experto en salud nutricional");

            System.Threading.Thread.Sleep(300);

            UIHelper.WaitForKey("\n   Presiona cualquier tecla para continuar...");
        }

        public static void ShowLevelComplete(int levelNumber, int score, int maxScore)
        {
            Console.Clear();

            UIHelper.ImprimirColoreado(Colores.BoldGreen, @"
     ██████╗ ██████╗ ███╗   ███╗██████╗ ██╗  ██╗███████╗████████╗ ██████╗ 
    ██╔════╝██╔════╝ ████╗ ████║██╔══██╗██║  ██║██╔════╝╚══██╔══╝██╔═══██╗
    ██║     ██║      ██╔████╔██║██████╔╝███████║█████╗     ██║   ██║   ██║
    ██║     ██║      ██║╚██╔╝██║██╔═══╝ ██╔══██║██╔══╝     ██║   ██║   ██║
    ╚██████╗╚██████╗██║ ╚═╝ ██║██║     ██║  ██║███████╗   ██║   ╚██████╔╝
     ╚═════╝ ╚═════╝╚═╝     ╚═╝╚═╝     ╚═╝  ╚═╝╚══════╝   ╚═╝    ╚═════╝ 
                                                                          
");

            System.Threading.Thread.Sleep(300);

            DesignPatterns.PrintGlowBox(Colores.BoldGreen,
                $"NIVEL {levelNumber} COMPLETADO\n\n" +
                $"Puntuación: {score} / {maxScore}\n" +
                $"Porcentaje: {(int)((score / (float)maxScore) * 100)}%");

            System.Threading.Thread.Sleep(300);

            UIHelper.WaitForKey();
        }

        public static void ShowGameOver(int levelReached, int totalScore)
        {
            Console.Clear();

            UIHelper.ImprimirColoreado(Colores.BoldRed, @"
    ██████╗  █████╗ ███╗   ███╗███████╗    ██████╗ ██╗   ██╗███████╗██████╗ 
    ██╔════╝ ██╔══██╗████╗ ████║██╔════╝    ██╔══██╗██║   ██║██╔════╝██╔══██╗
    ██║  ███╗███████║██╔████╔██║█████╗      ██║  ██║██║   ██║█████╗  ██████╔╝
    ██║   ██║██╔══██║██║╚██╔╝██║██╔══╝      ██║  ██║╚██╗ ██╔╝██╔══╝  ██╔══██╗
    ╚██████╔╝██║  ██║██║ ╚═╝ ██║███████╗    ██████╔╝ ╚████╔╝ ███████╗██║  ██║
     ╚═════╝ ╚═╝  ╚═╝╚═╝     ╚═╝╚══════╝    ╚═════╝   ╚═══╝  ╚══════╝╚═╝  ╚═╝
                                                                            
");

            System.Threading.Thread.Sleep(300);

            DesignPatterns.PrintCard(Colores.BoldRed,
                "RESUMEN DEL JUEGO",
                $"Nivel alcanzado: {levelReached}\n" +
                $"Puntuación total: {totalScore}\n\n" +
                "Recuerda:\n" +
                "✓ Come alimentos ricos en hierro\n" +
                "✓ Combina hierro con vitamina C\n" +
                "✓ Consulta a un doctor si tienes síntomas");

            System.Threading.Thread.Sleep(300);

            UIHelper.WaitForKey();
        }

        public static void ShowTip(string title, string content)
        {
            Console.Clear();

            DesignPatterns.PrintSectionHeader(title, "💡");

            DesignPatterns.PrintCard(Colores.BoldYellow, "CONSEJO IMPORTANTE", content);

            System.Threading.Thread.Sleep(500);

            UIHelper.WaitForKey();
        }

        public static void ShowCorrectAnswer(string feedback)
        {
            Console.Clear();

            UIHelper.ImprimirColoreado(Colores.BoldGreen, @"
    ██████╗ ██████╗ ██████╗ ██████╗ ███████╗ ██████╗████████╗ ██████╗ 
    ██╔════╝██╔═══██╗██╔══██╗██╔══██╗██╔════╝██╔════╝╚══██╔══╝██╔═══██╗
    ██║     ██║   ██║██████╔╝██████╔╝█████╗  ██║        ██║   ██║   ██║
    ██║     ██║   ██║██╔══██╗██╔══██╗██╔══╝  ██║        ██║   ██║   ██║
    ╚██████╗╚██████╔╝██║  ██║██║  ██║███████╗╚██████╗   ██║   ╚██████╔╝
     ╚═════╝ ╚═════╝ ╚═╝  ╚═╝╚═╝  ╚═╝╚══════╝ ╚═════╝   ╚═╝    ╚═════╝ 
                                                                       
");

            System.Threading.Thread.Sleep(300);

            DesignPatterns.PrintSuccessCard(feedback);

            System.Threading.Thread.Sleep(500);

            UIHelper.WaitForKey();
        }

        public static void ShowWrongAnswer(string feedback)
        {
            Console.Clear();

            UIHelper.ImprimirColoreado(Colores.BoldRed, @"
    ██╗███╗   ██╗ ██████╗ ██████╗ ██████╗ ██████╗ ███████╗ ██████╗████████╗ 
    ██║████╗  ██║██╔════╝██╔═══██╗██╔══██╗██╔══██╗██╔════╝██╔════╝╚══██╔══╝ 
    ██║██╔██╗ ██║██║     ██║   ██║██████╔╝██████╔╝█████╗  ██║        ██║    
    ██║██║╚██╗██║██║     ██║   ██║██╔══██╗██╔══██╗██╔══╝  ██║        ██║    
    ██║██║ ╚████║╚██████╗╚██████╔╝██║  ██║██║  ██║███████╗╚██████╗   ██║    
    ╚═╝╚═╝  ╚═══╝ ╚═════╝ ╚═════╝ ╚═╝  ╚═╝╚═╝  ╚═╝╚══════╝ ╚═════╝   ╚═╝    
                                                                           
");

            System.Threading.Thread.Sleep(300);

            DesignPatterns.PrintWarningCard(feedback);

            System.Threading.Thread.Sleep(500);

            UIHelper.WaitForKey();
        }
    }
}
