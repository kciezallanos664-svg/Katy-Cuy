namespace AntiAnemiaRun
{
    public class InputHandler
    {
        private ConsoleKey? GetKeyInput()
        {
            if (!Console.KeyAvailable)
                return null;

            return Console.ReadKey(true).Key;
        }

        public bool TryGetJumpInput()
        {
            var key = GetKeyInput();
            return key == ConsoleKey.Spacebar || key == ConsoleKey.UpArrow;
        }

        public bool TryGetPauseInput(ref bool gamePaused)
        {
            var key = GetKeyInput();

            if (key == ConsoleKey.P)
            {
                gamePaused = !gamePaused;
                return true;
            }

            return false;
        }

        public bool TryGetQuitInput()
        {
            var key = GetKeyInput();
            return key == ConsoleKey.Escape;
        }

        public string GetMenuChoice()
        {
            return Console.ReadLine() ?? string.Empty;
        }

        public string GetQuizAnswer()
        {
            return Console.ReadLine()?.ToLower() ?? string.Empty;
        }
    }
}
