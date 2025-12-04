namespace AntiAnemiaRun
{
    public class LogicaJuego
    {
        private readonly Jugador _player;
        private readonly List<Obstaculo> _obstacles;
        private readonly LevelManager _levelManager;
        private readonly QuizManager _quizManager;
        private readonly GameRenderer _renderer;
        private readonly InputHandler _inputHandler;
        private readonly Random _rnd;

        private int _lives;
        private int _score;
        private int _currentLevel;
        private int _levelScore;
        private int _speedMs;
        private int _spawnCounter;
        private bool _gamePaused;

        private readonly string[] _motivationalMessages = new[]
        {
            "🚫 Evita comida chatarra",
            "🥬 Come HIERRO: lentejas, hígado",
            "💪 HIERRO previene anemia",
            "🍊 HIERRO + VITAMINA C = absorción",
            "⚕️ Cansancio, palidez = consulta doctor",
        };

        public LogicaJuego()
        {
            _player = new Jugador(8, ConstantesDeJuego.NivelSuelo);
            _obstacles = new List<Obstaculo>();
            _levelManager = new LevelManager();
            _quizManager = new QuizManager();
            _renderer = new GameRenderer();
            _inputHandler = new InputHandler();
            _rnd = new Random();

            _lives = ConstantesDeJuego.MaxVidas;
            _score = 0;
            _currentLevel = 1;
            _levelScore = 0;

            var initialLevel = _levelManager.GetLevel(1);
            _speedMs = initialLevel?.InitialSpeed ?? 80;
            _gamePaused = false;
        }

        public void Run()
        {
            _renderer.ShowGameIntro();

            while (_currentLevel <= _levelManager.Levels.Count && _lives > 0)
            {
                PlayLevel();

                if (_lives > 0 && _currentLevel < _levelManager.Levels.Count)
                {
                    var quizLevel = _levelManager.GetLevel(_currentLevel);
                    if (quizLevel != null)
                    {
                        _quizManager.ShowLevelQuiz(quizLevel);
                    }
                    ProgressToNextLevel();
                }
            }

            _renderer.ShowGameOver(_currentLevel, _score, _levelManager.Levels.Count, _levelManager);
        }

        private void PlayLevel()
        {
            var level = _levelManager.GetLevel(_currentLevel);
            if (level == null)
            {
                _lives = 0;
                return;
            }

            _renderer.ShowLevelIntro(level);

            while (_lives > 0 && _levelScore < ConstantesDeJuego.NivelGanarPuntuación)
            {
                HandleInput();

                if (!_gamePaused)
                {
                    UpdateGame();
                    _renderer.DrawFrame(_player, _obstacles, _currentLevel, _levelScore,
                                      _speedMs, _lives, ConstantesDeJuego.MaxVidas, _gamePaused, _levelManager);
                    _score++;
                    _levelScore++;
                    AdjustDifficulty();
                }

                Thread.Sleep(_speedMs);
            }
        }
        private void HandleInput()
        {
            if (_inputHandler.TryGetJumpInput())
                _player.Jump();

            if (_inputHandler.TryGetPauseInput(ref _gamePaused))
            { }

            if (_inputHandler.TryGetQuitInput())
                _lives = 0;
        }

        private void UpdateGame()
        {
            _player.UpdatePhysics();
            SpawnObstacles();
            MoveObstacles();
            CheckCollisions();
        }

        private void SpawnObstacles()
        {
            var currentLevelData = _levelManager.GetLevel(_currentLevel);
            if (currentLevelData == null) return;

            int spawnRate = currentLevelData.SpawnRate;
            _spawnCounter++;

            if (_spawnCounter >= spawnRate)
            {
                _spawnCounter = 0;
                _obstacles.Add(Obstaculo.Create(ConstantesDeJuego.AnchoPantalla - 2, ConstantesDeJuego.NivelSuelo, _rnd));
            }
        }

        private void MoveObstacles()
        {
            for (int i = _obstacles.Count - 1; i >= 0; i--)
            {
                _obstacles[i].Move();
                if (_obstacles[i].IsOffscreen(ConstantesDeJuego.AnchoPantalla))
                    _obstacles.RemoveAt(i);
            }
        }

        private void CheckCollisions()
        {
            foreach (var Obstaculo in _obstacles)
            {
                if (Obstaculo.X == _player.X && _player.Y == ConstantesDeJuego.NivelSuelo)
                {
                    HandleCollision(Obstaculo);
                }
            }

            _obstacles.RemoveAll(o => o.X < 0);
        }

        private void HandleCollision(Obstaculo Obstaculo)
        {
            _lives--;
            Sonidos.Play(200, 300);
            _renderer.ShowCollisionMessage(_motivationalMessages, _lives, ConstantesDeJuego.MaxVidas, _rnd);
            Obstaculo.X = -1;
        }

        private void AdjustDifficulty()
        {
            if (_levelScore % ConstantesDeJuego.IntervaloAumentoVelocidad == 0 &&
                _speedMs > ConstantesDeJuego.MinVelocidadJuego)
            {
                _speedMs -= ConstantesDeJuego.AumentoVelocidad;
            }
        }

        private void ProgressToNextLevel()
        {
            _currentLevel++;
            var nextLevel = _levelManager.GetLevel(_currentLevel);
            _speedMs = nextLevel?.InitialSpeed ?? 80;
            _levelScore = 0;
            _spawnCounter = 0;
            _obstacles.Clear();
        }
    }
}
