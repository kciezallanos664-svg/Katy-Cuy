namespace AntiAnemiaRun
{
    public class LevelManager
    {
        private readonly Dictionary<int, Level> _levelCache;
        public List<Level> Levels { get; }

        public LevelManager()
        {
            Levels = InitializeLevels();
            _levelCache = Levels.ToDictionary(l => l.Number);
        }

        public Level? GetLevel(int levelNumber)
        {
            return _levelCache.TryGetValue(levelNumber, out var level) ? level : null;
        }

        private List<Level> InitializeLevels()
        {
            return new List<Level>
            {
                CreateLevel1(),
                CreateLevel2(),
                CreateLevel3(),
                CreateLevel4()
            };
        }

        private Level CreateLevel1()
        {
            return new Level(1, "🌱 NIVEL INICIANTE", "Aprende los básicos sobre anemia",
                80, 22,
                new[] { "Baja velocidad", "Pocos obstáculos", "1 tipo de comida chatarra" },
                "¿Cuál es la función principal de los glóbulos rojos?",
                new Dictionary<string, string>
                {
                    { "a", "Transportar oxígeno en la sangre. ✓\n\n💡 RECOMENDACIÓN: ¡Correcto! Los glóbulos rojos son esenciales. Come alimentos ricos en hierro como lentejas y carnes rojas." },
                    { "b", "Defender contra virus. ✗\n\n💡 RECOMENDACIÓN: Esa es función de los glóbulos blancos. Come más hierro para aumentar tus glóbulos rojos." },
                    { "c", "Producir energía. ✗\n\n💡 RECOMENDACIÓN: Esa es función de las mitocondrias. Consume alimentos con hierro y vitamina C." }
                });
        }

        private Level CreateLevel2()
        {
            return new Level(2, "🥗 NIVEL NUTRICIÓN", "Aprende sobre alimentos saludables",
                70, 20,
                new[] { "Velocidad aumentada", "Más obstáculos", "Alimentos saludables aparecen como bonus" },
                "¿Cuál es el mejor acompañamiento para absorber hierro?",
                new Dictionary<string, string>
                {
                    { "a", "Vitamina C (naranja, limón). ✓\n\n💡 RECOMENDACIÓN: ¡Exacto! La vitamina C potencia la absorción de hierro. Combina lentejas con jugo de naranja." },
                    { "b", "Café o té. ✗\n\n💡 RECOMENDACIÓN: Estos reducen la absorción. Elige bebidas con vitamina C en su lugar." },
                    { "c", "Leche de vaca. ✗\n\n💡 RECOMENDACIÓN: La leche puede bloquear el hierro. Mejor toma un jugo de naranja después de comer." }
                });
        }

        private Level CreateLevel3()
        {
            return new Level(3, "💪 NIVEL DESAFÍO", "Enfréntate a múltiples obstáculos",
                60, 18,
                new[] { "Velocidad alta", "Muchos obstáculos diversos", "Menciones de síntomas de anemia" },
                "¿Cuáles son los síntomas comunes de la anemia?",
                new Dictionary<string, string>
                {
                    { "a", "Cansancio, palidez y mareos. ✓\n\n💡 RECOMENDACIÓN: ¡Correcto! Si sientes estos síntomas, consulta a un médico. Aumenta ingesta de hierro y vitamina C." },
                    { "b", "Dolor de estómago. ✗\n\n💡 RECOMENDACIÓN: Ese no es síntoma típico de anemia. Los síntomas son cansancio y palidez." },
                    { "c", "Fiebre alta. ✗\n\n💡 RECOMENDACIÓN: Eso sugiere infección. La anemia causa cansancio y debilidad." }
                });
        }

        private Level CreateLevel4()
        {
            return new Level(4, "🏥 NIVEL EXPERTO", "Sé un experto en nutrición",
                50, 16,
                new[] { "Velocidad muy alta", "Obstáculos constantes", "Bonus de alimentos saludables frecuentes" },
                "¿Cuál es la mejor fuente natural de hierro?",
                new Dictionary<string, string>
                {
                    { "a", "Hígado de res (7-8 mg/100g). ✓\n\n💡 RECOMENDACIÓN: ¡Excelente! El hígado es la mejor fuente. Combínalo con brócoli para máxima absorción." },
                    { "b", "Espinaca (2.7 mg/100g). ✗\n\n💡 RECOMENDACIÓN: La espinaca tiene hierro pero menos que otros alimentos. Come hígado, carnes rojas o lentejas." },
                    { "c", "Manzana. ✗\n\n💡 RECOMENDACIÓN: Las manzanas tienen poco hierro. Necesitas alimentos concentrados como lentejas o carnes rojas." }
                });
        }
    }
}
