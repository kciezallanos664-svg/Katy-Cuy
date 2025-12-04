namespace AntiAnemiaRun
{
    public static class ConstantesDeJuego
    {
        // Dimensiones del juego
        public const int AnchoPantalla = 100;
        public const int AlturaPantalla = 28;
        public const int NivelSuelo = AlturaPantalla - 5;

        // Vidas y puntuación
        public const int MaxVidas = 3;
        public const int NivelGanarPuntuación = 500;

        // Física del jugador
        public const int SaltoVelocidad = -5;
        public const int Gravedad = 1;

        // Control de dificultad
        public const int MinVelocidadJuego = 30;
        public const int MaxVelocidadJuego = 80;
        public const int AumentoVelocidad = 2;
        public const int IntervaloAumentoVelocidad = 250;

        // Símbolos
        public const string SimboloJugador = "🦘";
        public const string SimboloSuelo = "═";
        public const string TituloJuego = "🦘 ANTI-ANEMIA RUN 🩸";

        // Mensajes
        public const string JumpKey1 = "ESPACIO";
        public const string JumpKey2 = "↑";
        public const string PauseKey = "P";
        public const string QuitKey = "ESC";
    }
}
