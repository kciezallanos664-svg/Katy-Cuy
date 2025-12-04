namespace AntiAnemiaRun
{
    public class QuizManager
    {
        private readonly InputHandler _inputHandler;
        private const string ValidAnswers = "abc";

        public QuizManager()
        {
            _inputHandler = new InputHandler();
        }

        public void ShowLevelQuiz(Level level)
        {
            bool validAnswer = false;

            while (!validAnswer)
            {
                Console.Clear();
                UIHelper.PrintHeader("📚 PREGUNTA EDUCATIVA");
                DisplayQuestion(level);

                string answer = _inputHandler.GetQuizAnswer();

                if (IsValidAnswer(answer, level))
                {
                    validAnswer = true;
                    ShowAnswerFeedback(level, answer);
                }
                else
                {
                    ShowInvalidAnswerMessage();
                }
            }
        }

        private void DisplayQuestion(Level level)
        {
            UIHelper.ImprimirColoreado(Colores.Cyan, $"\n   {level.Question}\n\n");

            foreach (var option in new[] { "a", "b", "c" })
            {
                if (level.Answers.ContainsKey(option))
                {
                    string firstLine = level.Answers[option].Split('\n')[0];
                    Console.WriteLine($"   {option.ToUpper()}) {firstLine}");
                }
            }

            UIHelper.ImprimirColoreado(Colores.BoldYellow, "\n   Responde (A, B o C): ");
        }

        private bool IsValidAnswer(string answer, Level level)
        {
            return ValidAnswers.Contains(answer) && level.Answers.ContainsKey(answer);
        }

        private void ShowAnswerFeedback(Level level, string answer)
        {
            Console.Clear();
            UIHelper.PrintHeader("✨ RESULTADO");
            UIHelper.ImprimirColoreado(Colores.BoldGreen, $"\n   {level.Answers[answer]}\n");
            UIHelper.WaitForKey("Presiona una tecla para continuar...");
        }

        private void ShowInvalidAnswerMessage()
        {
            Console.Clear();
            UIHelper.PrintHeader("❌ RESPUESTA INVÁLIDA");
            UIHelper.ImprimirColoreado(Colores.BoldRed, "\n   Por favor, responde con A, B o C.\n");
            UIHelper.WaitForKey("Presiona una tecla para intentar de nuevo...");
        }
    }
}
