namespace AntiAnemiaRun
{
    public class GameRenderer
    {
        private string[,] _buffer = new string[ConstantesDeJuego.AlturaPantalla, ConstantesDeJuego.AnchoPantalla];
        private string[,] _colorBuffer = new string[ConstantesDeJuego.AlturaPantalla, ConstantesDeJuego.AnchoPantalla];

        public void DrawFrame(Jugador Jugador, List<Obstaculo> obstacles, int currentLevel, int levelScore,
                             int speedMs, int lives, int MaxVidas, bool gamePaused, LevelManager levelManager)
        {
            Console.SetCursorPosition(0, 0);
            InitializeBuffers();
            DrawGameElements(Jugador, obstacles, currentLevel, levelScore, speedMs, lives, MaxVidas, gamePaused, levelManager);
            RenderBuffers();
        }

        private void InitializeBuffers()
        {
            for (int y = 0; y < ConstantesDeJuego.AlturaPantalla; y++)
            {
                for (int x = 0; x < ConstantesDeJuego.AnchoPantalla; x++)
                {
                    _buffer[y, x] = " ";
                    _colorBuffer[y, x] = Colores.Reset;
                }
            }
        }

        private void DrawGameElements(Jugador Jugador, List<Obstaculo> obstacles, int currentLevel,
                                     int levelScore, int speedMs, int lives, int MaxVidas,
                                     bool gamePaused, LevelManager levelManager)
        {
            DrawTitle();
            DrawGround();
            DrawPlayer(Jugador);
            DrawObstacles(obstacles);
            DrawHUD(currentLevel, levelScore, speedMs, lives, MaxVidas, levelManager);

            if (gamePaused)
                DrawPauseMessage();
        }

        private void DrawTitle()
        {
            string title = ConstantesDeJuego.TituloJuego;
            int startPos = 35;

            for (int i = 0; i < title.Length && i + startPos < ConstantesDeJuego.AnchoPantalla; i++)
            {
                _buffer[0, startPos + i] = title[i].ToString();
                _colorBuffer[0, startPos + i] = Colores.BoldRed;
            }
        }

        private void DrawGround()
        {
            for (int x = 0; x < ConstantesDeJuego.AnchoPantalla; x++)
            {
                _buffer[ConstantesDeJuego.NivelSuelo + 1, x] = ConstantesDeJuego.SimboloSuelo;
                _colorBuffer[ConstantesDeJuego.NivelSuelo + 1, x] = Colores.Green;
            }
        }

        private void DrawPlayer(Jugador Jugador)
        {
            _buffer[Jugador.Y, Jugador.X] = Jugador.Symbol;
            _colorBuffer[Jugador.Y, Jugador.X] = Jugador.IsJumping ? Colores.BoldYellow : Colores.BoldGreen;
        }

        private void DrawObstacles(List<Obstaculo> obstacles)
        {
            foreach (var Obstaculo in obstacles)
            {
                if (Obstaculo.X >= 0 && Obstaculo.X < ConstantesDeJuego.AnchoPantalla)
                {
                    for (int h = 0; h < Obstaculo.Height; h++)
                    {
                        int y = ConstantesDeJuego.NivelSuelo - h;
                        if (y >= 0)
                        {
                            _buffer[y, Obstaculo.X] = Obstaculo.Symbol;
                            _colorBuffer[y, Obstaculo.X] = Colores.Red;
                        }
                    }
                }
            }
        }

        private void DrawHUD(int currentLevel, int levelScore, int speedMs, int lives, int MaxVidas, LevelManager levelManager)
        {
            string hud = $"NIVEL {currentLevel} | ⭐ PUNTOS: {levelScore}/500 | 💪 VELOCIDAD: {speedMs / 10}";
            DrawTextOnBuffer(3, 3, hud, Colores.Yellow);

            string livesHud = $"❤️  {lives}/{MaxVidas}";
            DrawTextOnBuffer(3, ConstantesDeJuego.AnchoPantalla - 15, livesHud, Colores.BoldRed);
        }

        private void DrawPauseMessage()
        {
            DrawTextOnBuffer(ConstantesDeJuego.AlturaPantalla / 2, ConstantesDeJuego.AnchoPantalla / 2 - 5,
                            "⏸️  PAUSA", Colores.BoldYellow);
        }

        private void DrawTextOnBuffer(int y, int x, string text, string color)
        {
            for (int i = 0; i < text.Length && x + i < ConstantesDeJuego.AnchoPantalla; i++)
            {
                _buffer[y, x + i] = text[i].ToString();
                _colorBuffer[y, x + i] = color;
            }
        }

        private void RenderBuffers()
        {
            for (int y = 0; y < ConstantesDeJuego.AlturaPantalla; y++)
            {
                for (int x = 0; x < ConstantesDeJuego.AnchoPantalla; x++)
                {
                    Console.Write(_colorBuffer[y, x]);
                    Console.Write(_buffer[y, x]);
                }
                Console.WriteLine(Colores.Reset);
            }
        }

        public void ShowLevelIntro(Level level)
        {
            UIHelper.ClearAndHeader(level.Name);

            UIHelper.ImprimirColoreado(Colores.Cyan, $"\n   {level.Description}\n\n");
            UIHelper.ImprimirColoreado(Colores.Yellow, "   🆕 NUEVAS CARACTERÍSTICAS:\n");
            foreach (var feature in level.NewFeatures)
            {
                Console.WriteLine($"   • {feature}");
            }

            UIHelper.WaitForKey("Presiona cualquier tecla para comenzar...\n");
            Console.Clear();
        }

        public void ShowGameIntro()
        {
            Console.Clear();
            UIHelper.PrintHeader(ConstantesDeJuego.TituloJuego);

            Console.WriteLine("\n   📖 OBJETIVO:");
            Console.WriteLine("   Evita la comida chatarra y aprende sobre nutrición\n");

            Console.WriteLine("   ⌨️  CONTROLES:");
            Console.WriteLine($"   • SALTAR = {ConstantesDeJuego.JumpKey1} o {ConstantesDeJuego.JumpKey2}");
            Console.WriteLine($"   • PAUSA = {ConstantesDeJuego.PauseKey}");
            Console.WriteLine($"   • SALIR = {ConstantesDeJuego.QuitKey}\n");

            UIHelper.WaitForKey("Presiona cualquier tecla para comenzar...\n");
            Console.Clear();
        }

        public void ShowCollisionMessage(string[] motivationalMessages, int lives, int MaxVidas, Random rnd)
        {
            Console.Clear();
            UIHelper.PrintHeader("⚠️  ¡COLISIÓN!");

            string msg = motivationalMessages[rnd.Next(motivationalMessages.Length)];
            UIHelper.ImprimirColoreado(Colores.Yellow, $"\n   {msg}\n\n");
            UIHelper.ImprimirColoreado(Colores.BoldYellow, $"   ❤️  Vidas: {lives}/{MaxVidas}\n");
            UIHelper.WaitForKey();
            Console.Clear();
        }

        public void ShowGameOver(int currentLevel, int score, int totalLevels, LevelManager levelManager)
        {
            Console.Clear();
            UIHelper.PrintHeader("🎮 GAME OVER 🎮");

            var level = levelManager.GetLevel(currentLevel);
            string levelName = level?.Name ?? "COMPLETADO";

            UIHelper.ImprimirColoreado(Colores.Yellow, $"\n   ⭐ PUNTUACIÓN TOTAL: {score}\n");
            UIHelper.ImprimirColoreado(Colores.Yellow, $"   🎯 NIVEL ALCANZADO: {currentLevel}/{totalLevels} - {levelName}\n");

            if (currentLevel > totalLevels)
            {
                UIHelper.ImprimirColoreado(Colores.BoldGreen, "\n   🏆 ¡FELICIDADES! ¡COMPLETASTE TODOS LOS NIVELES!\n");
            }

            UIHelper.ImprimirColoreado(Colores.Cyan, "\n   📚 RECUERDA:");
            Console.WriteLine("   ✓ Come alimentos ricos en HIERRO");
            Console.WriteLine("   ✓ Combina con VITAMINA C para absorción");
            Console.WriteLine("   ✓ Evita comida chatarra");
            Console.WriteLine("   ✓ Consulta a un médico si tienes síntomas\n");

            UIHelper.ImprimirColoreado(Colores.BoldGreen, "   💪 ¡Sigue cuidando tu salud!\n");
            UIHelper.WaitForKey("Presiona una tecla para salir...");
        }
    }
}
