namespace AntiAnemiaRun
{
    public class Obstaculo
    {
        private static readonly string[] Symbols = { "🍔", "🍕", "🍟", "🌭", "🍩", "🍪" };
        private static readonly Random _sharedRandom = new Random();

        public int X { get; set; }
        public int Height { get; private set; }
        public string Symbol { get; private set; }

        public Obstaculo(int startX, int height, string symbol)
        {
            X = startX;
            Height = height;
            Symbol = symbol;
        }

        public static Obstaculo Create(int startX, int groundY, Random rnd)
        {
            return new Obstaculo(
                startX,
                rnd.Next(1, 3),
                Symbols[rnd.Next(Symbols.Length)]
            );
        }

        public void Move() => X--;

        public bool IsOffscreen(int width) => X < 0 || X >= width;
    }
}
