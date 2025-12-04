namespace AntiAnemiaRun
{
    public class Level
    {
        public int Number { get; }
        public string Name { get; }
        public string Description { get; }
        public int InitialSpeed { get; }
        public int SpawnRate { get; }
        public string[] NewFeatures { get; }
        public string Question { get; }
        public Dictionary<string, string> Answers { get; }

        public Level(int number, string name, string description, int initialSpeed, int spawnRate,
                     string[] features, string question, Dictionary<string, string> answers)
        {
            Number = number;
            Name = name;
            Description = description;
            InitialSpeed = initialSpeed;
            SpawnRate = spawnRate;
            NewFeatures = features;
            Question = question;
            Answers = answers;
        }
    }
}
