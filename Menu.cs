using System;
using System.Collections.Generic;

namespace AntiAnemiaRun
{
    /// <summary>
    /// Gestiona el menú principal y submenús del juego
    /// Refactorizado para reducir duplicación y mejorar mantenibilidad
    /// </summary>
    public class Menu
    {
        private readonly InputHandler _inputHandler;

        public Menu()
        {
            _inputHandler = new InputHandler();
        }

        public bool ShowMainMenu()
        {
            var options = new Dictionary<int, (string icon, string text)>
            {
                { 1, ("🎮", "JUGAR") },
                { 2, ("📚", "APRENDE SOBRE ANEMIA") },
                { 3, ("🏔️ ", "CAJAMARCA Y LA ANEMIA") },
                { 4, ("🍽️ ", "ALIMENTOS Y NUTRICIÓN") },
                { 5, ("💪", "CONSEJOS DE SALUD") },
                { 6, ("❓", "PREGUNTAS FRECUENTES") },
                { 7, ("🚪", "SALIR") }
            };

            DesignPatterns.PrintLuxuryTitle();
            DesignPatterns.PrintElegantMenu("MENÚ PRINCIPAL", options);
            UIHelper.ImprimirColoreado(Colores.BoldYellow, "   Elige una opción: ");

            string choice = _inputHandler.GetMenuChoice();

            return ExecuteMainMenuOption(choice);
        }

        private bool ExecuteMainMenuOption(string choice)
        {
            return choice switch
            {
                "1" => PlayGame(),
                "2" => ShowAnemiaInfo(),
                "3" => ShowCajamarcaContext(),
                "4" => ShowFoodsAndNutrition(),
                "5" => ShowHealthTips(),
                "6" => ShowFAQ(),
                "7" => true,
                _ => ShowMainMenu()
            };
        }

        private bool PlayGame()
        {
            LogicaJuego game = new LogicaJuego();
            game.Run();
            return false;
        }

        private bool ShowAnemiaInfo()
        {
            return ShowSubMenu(
                "INFORMACIÓN SOBRE ANEMIA",
                new Dictionary<string, (string title, string content)>
                {
                    { "1", ("¿Qué es la anemia?", AnemiaEducation.AnemiaBasics.Definition) },
                    { "2", ("Tipos de anemia", AnemiaEducation.AnemiaBasics.Types) },
                    { "3", ("Síntomas a reconocer", AnemiaEducation.AnemiaBasics.Symptoms) }
                }
            );
        }

        private bool ShowCajamarcaContext()
        {
            Console.Clear();
            UIHelper.PrintAnimated(Colores.BoldGreen, AnemiaEducation.CajamarcaStadisticas.GetStatisticsText(), 5);
            Console.WriteLine();

            UIHelper.ImprimirColoreado(Colores.BoldCyan, "\n   🏔️  REALIDADES DE CAJAMARCA:\n\n");

            var realities = new[]
            {
                "   • La anemia es MÁS común en Cajamarca que en Lima",
                "   • Afecta principalmente a niños de zonas rurales",
                "   • La parasitosis es una causa frecuente aquí",
                "   • La altitud reduce la absorción de oxígeno",
                "   • Familias con alimentos limitados necesitan educación",
                "   • Tu participación en este juego AYUDA a tu comunidad",
                "   • Cada respuesta correcta = 1 paso hacia la salud"
            };

            foreach (var reality in realities)
            {
                UIHelper.PrintAnimated(Colores.White, reality + "\n", 20);
            }

            UIHelper.WaitForKey();
            return false;
        }

        private bool ShowFoodsAndNutrition()
        {
            return ShowSubMenu(
                "ALIMENTOS Y NUTRICIÓN",
                new Dictionary<string, (string title, string content)>
                {
                    { "1", ("Alimentos ricos en hierro", AnemiaEducation.IronFoods.GetFoodsList()) },
                    { "2", ("Plan de comidas semanal", AnemiaEducation.HealthTips.WeeklyMealPlan) }
                }
            );
        }

        private bool ShowHealthTips()
        {
            return ShowSubMenu(
                "CONSEJOS DE SALUD",
                new Dictionary<string, (string title, string content)>
                {
                    { "1", ("Consejos diarios para prevenir anemia", AnemiaEducation.HealthTips.DailyTips) }
                }
            );
        }

        private bool ShowFAQ()
        {
            Console.Clear();
            UIHelper.PrintModernHeader("❓ PREGUNTAS FRECUENTES");

            string faq = @"

   P: ¿A qué edad se puede tener anemia?
   R: A cualquier edad, pero es más común en niños de 6-18 años.
      Es especialmente grave en menores de 5 años.

   P: ¿La anemia es contagiosa?
   R: ¡No! La anemia NO es contagiosa. Se desarrolla por falta de 
      hierro, no por virus o bacterias.

   P: ¿Se puede curar la anemia?
   R: ¡SÍ! 80% de los casos se curan con nutrición adecuada.
      El resto necesita tratamiento médico.

   P: ¿Cuánto tiempo toma curarse?
   R: Con nutrición correcta: 3-4 meses para mejoras visibles.
      Recuperación completa: 6-12 meses.

   P: ¿Las hijas menstrúan más anemia que los hijos?
   R: Sí. Las adolescentes pierden más hierro por la menstruación.
      Necesitan consumir 18 mg diarios (vs. 8 mg en hombres).

   P: ¿Qué pasa si no se trata?
   R: Bajo rendimiento escolar, infecciones frecuentes, 
      problemas cardíacos a largo plazo.

   P: ¿Los pobres tienen más anemia?
   R: Lamentablemente sí. Pero se puede PREVENIR con educación
      sobre alimentos locales y baratos.

   P: ¿Jugar este juego me cura la anemia?
   R: No, pero te EDUCA sobre cómo curarte y prevenir.
      El juego + nutrición adecuada = salud completa.

   P: ¿Debo ir al doctor?
   R: ¡SÍ! Un análisis de sangre confirma anemia.
      Tu doctor recetará las dosis exactas si es necesario.

   P: ¿Este juego es solo para enfermos?
   R: ¡No! Es para TODOS. Prevenir es mejor que curar.
";

            UIHelper.PrintAnimated(Colores.Cyan, faq, 5);
            UIHelper.WaitForKey();
            return false;
        }

        private bool ShowSubMenu(string title, Dictionary<string, (string title, string content)> options)
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                UIHelper.PrintModernHeader($"📚 {title}");

                Console.WriteLine();
                int index = 1;
                foreach (var kvp in options)
                {
                    UIHelper.ImprimirColoreado(Colores.Yellow, $"   {index}. ");
                    UIHelper.ImprimirColoreado(Colores.White, kvp.Value.title + "\n");
                    index++;
                }

                UIHelper.ImprimirColoreado(Colores.Yellow, $"   {index}. ");
                UIHelper.ImprimirColoreado(Colores.White, "⬅️  Volver\n");
                UIHelper.ImprimirColoreado(Colores.BoldYellow, "\n   Elige una opción: ");

                string choice = _inputHandler.GetMenuChoice();

                if (options.ContainsKey(choice))
                {
                    ShowScreenContent(options[choice].title, options[choice].content);
                }
                else if (choice == index.ToString())
                {
                    back = true;
                }
            }

            return false;
        }

        private void ShowScreenContent(string title, string content)
        {
            Console.Clear();
            UIHelper.PrintAnimated(Colores.Cyan, content, 3);
            Console.WriteLine();
            UIHelper.WaitForKey();
        }
    }
}
