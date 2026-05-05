using System.Drawing;

namespace _222Gravity_Bird_Inverse_Flight.Models
{
    public class GameEngine
    {
        public const float GravityForce = 0.6f;
        public const float InitialObstacleSpeed = 10.0f;
        public const float MaxObstacleSpeed = 40.0f;
        public const float SpeedIncreaseRate = 0.01f;
        public const int BirdX = 50;
        public const int BirdSize = 70;
        public const int BonusSize = 15;

        public float BirdY { get; private set; }
        public float BirdVelocityY { get; private set; }
        public bool IsGravityInverted { get; private set; }
        public bool IsGameOver { get; private set; }
        public bool IsGameStarted { get; set; }
        public bool IsPaused { get; private set; }

        public int Score { get; private set; }
        public float TimeElapsed { get; private set; }
        public float CurrentSpeed { get; private set; }

        // === Рекорд ===
        public int BestScore { get; private set; }
        public bool IsNewRecord { get; private set; }
        private const string BestScoreFile = "bestscore.txt";

        public int GameWidth { get; private set; }
        public int GameHeight { get; private set; }

        public List<RectangleF> Obstacles { get; private set; }
        public List<RectangleF> BottomObstacles { get; private set; }
        public List<PointF> Bonuses { get; private set; }
        public List<bool> BonusTypes { get; private set; }

        public float BirdSizeMultiplier { get; private set; } = 1.0f;
        private float _bonusTimer = 0f;
        private const float BonusEffectDuration = 5.0f;

        private List<float> _obstacleBaseHeight = new();
        private List<float> _obstacleAmplitude = new();
        private List<float> _obstaclePhase = new();
        private List<bool> _obstacleIsPair = new();
        private List<bool> _obstacleIsTop = new();

        private Random _random = new Random();

        public GameEngine(int width, int height)
        {
            GameWidth = width;
            GameHeight = height;
            Obstacles = new List<RectangleF>();
            BottomObstacles = new List<RectangleF>();
            Bonuses = new List<PointF>();
            BonusTypes = new List<bool>();
            LoadBestScore();
            Reset();
        }

        public void Reset()
        {
            BirdY = GameHeight / 2;
            BirdVelocityY = 0;
            IsGravityInverted = false;
            IsGameOver = false;
            IsNewRecord = false;
            IsPaused = false;
            Score = 0;
            TimeElapsed = 0f;
            CurrentSpeed = InitialObstacleSpeed;
            BirdSizeMultiplier = 1.0f;
            _bonusTimer = 0f;

            Obstacles.Clear();
            BottomObstacles.Clear();
            Bonuses.Clear();
            BonusTypes.Clear();

            _obstacleBaseHeight.Clear();
            _obstacleAmplitude.Clear();
            _obstaclePhase.Clear();
            _obstacleIsPair.Clear();
            _obstacleIsTop.Clear();

            GenerateObstacle(GameWidth);
        }

        public void Update()
        {
            if (!IsGameStarted || IsGameOver || IsPaused) return;

            TimeElapsed += 0.02f;

            CurrentSpeed = Math.Min(
                InitialObstacleSpeed + TimeElapsed * SpeedIncreaseRate * 60f,
                MaxObstacleSpeed);

            float currentGravity = IsGravityInverted ? -GravityForce : GravityForce;
            BirdVelocityY += currentGravity;
            BirdY += BirdVelocityY;

            for (int i = 0; i < Obstacles.Count; i++)
            {
                var rect = Obstacles[i];
                rect.X -= CurrentSpeed;

                if (!_obstacleIsPair[i])
                {
                    float wave = (float)Math.Sin(_obstaclePhase[i] + TimeElapsed * 5f);
                    float newHeight = _obstacleBaseHeight[i] + _obstacleAmplitude[i] * wave;
                    newHeight = Math.Max(newHeight, 30f);
                    newHeight = Math.Min(newHeight, GameHeight * 0.75f);
                    rect.Height = newHeight;

                    if (!_obstacleIsTop[i])
                        rect.Y = GameHeight - newHeight;
                }

                Obstacles[i] = rect;
            }

            for (int i = 0; i < BottomObstacles.Count; i++)
            {
                var r = BottomObstacles[i];
                if (r != RectangleF.Empty)
                {
                    r.X -= CurrentSpeed;
                    BottomObstacles[i] = r;
                }
            }

            for (int i = Bonuses.Count - 1; i >= 0; i--)
            {
                var b = Bonuses[i];
                b.X -= CurrentSpeed;
                Bonuses[i] = b;
                if (b.X + BonusSize < 0)
                {
                    Bonuses.RemoveAt(i);
                    BonusTypes.RemoveAt(i);
                }
            }

            if (BirdSizeMultiplier != 1.0f)
            {
                _bonusTimer -= 0.02f;
                if (_bonusTimer <= 0f)
                    BirdSizeMultiplier = 1.0f;
            }

            if (Obstacles.Count > 0 && Obstacles[0].Right < 0)
            {
                Obstacles.RemoveAt(0);
                BottomObstacles.RemoveAt(0);
                _obstacleBaseHeight.RemoveAt(0);
                _obstacleAmplitude.RemoveAt(0);
                _obstaclePhase.RemoveAt(0);
                _obstacleIsPair.RemoveAt(0);
                _obstacleIsTop.RemoveAt(0);
                Score++;
                GenerateObstacle(GameWidth + 100);
            }

            CheckCollisions();
        }

        public void FlipGravity()
        {
            IsGravityInverted = !IsGravityInverted;
        }

        /// <summary>
        /// Переключает паузу. Пауза доступна только во время активной игры.
        /// </summary>
        public void TogglePause()
        {
            if (!IsGameStarted || IsGameOver) return;
            IsPaused = !IsPaused;
        }

        /// <summary>
        /// Вызывается из контроллера ровно один раз при смерти птицы.
        /// </summary>
        public void TrySaveBestScore()
        {
            if (Score > BestScore)
            {
                BestScore = Score;
                IsNewRecord = true;
                try { File.WriteAllText(BestScoreFile, BestScore.ToString()); }
                catch { }
            }
        }

        private void LoadBestScore()
        {
            try
            {
                if (File.Exists(BestScoreFile))
                    BestScore = int.Parse(File.ReadAllText(BestScoreFile).Trim());
            }
            catch { BestScore = 0; }
        }

        private void GenerateObstacle(float xPos)
        {
            float width = 60;
            bool isPair = _random.Next(0, 3) == 0;
            float phase = (float)(_random.NextDouble() * Math.PI * 2);

            if (isPair)
            {
                float topHeight = 80 + _random.Next(0, (int)(GameHeight * 0.25));
                float botHeight = 80 + _random.Next(0, (int)(GameHeight * 0.25));

                Obstacles.Add(new RectangleF(xPos, 0, width, topHeight));
                BottomObstacles.Add(new RectangleF(xPos, GameHeight - botHeight, width, botHeight));

                _obstacleBaseHeight.Add(topHeight);
                _obstacleAmplitude.Add(0f);
                _obstaclePhase.Add(0f);
                _obstacleIsPair.Add(true);
                _obstacleIsTop.Add(true);
            }
            else
            {
                float minHeight = 100;
                float maxHeight = (int)(GameHeight * 0.55);
                float baseHeight = _random.Next((int)minHeight, (int)maxHeight);
                bool isTop = _random.Next(0, 2) == 0;
                float yPos = isTop ? 0 : GameHeight - baseHeight;
                float amplitude = 30f + _random.Next(0, (int)(baseHeight * 0.25f));

                Obstacles.Add(new RectangleF(xPos, yPos, width, baseHeight));
                BottomObstacles.Add(RectangleF.Empty);

                _obstacleBaseHeight.Add(baseHeight);
                _obstacleAmplitude.Add(amplitude);
                _obstaclePhase.Add(phase);
                _obstacleIsPair.Add(false);
                _obstacleIsTop.Add(isTop);
            }

            if (_random.Next(0, 10) < 4)
            {
                float by = 50 + _random.Next(0, GameHeight - 100);
                Bonuses.Add(new PointF(xPos + width + 80, by));
                BonusTypes.Add(_random.Next(0, 2) == 0);
            }
        }

        private void CheckCollisions()
        {
            float currentSize = BirdSize * BirdSizeMultiplier;

            if (BirdY < 0 || BirdY + currentSize > GameHeight)
            {
                IsGameOver = true;
                return;
            }

            RectangleF birdRect = new RectangleF(BirdX, BirdY, currentSize, currentSize);

            foreach (var obs in Obstacles)
                if (birdRect.IntersectsWith(obs)) { IsGameOver = true; return; }

            foreach (var obs in BottomObstacles)
                if (obs != RectangleF.Empty && birdRect.IntersectsWith(obs)) { IsGameOver = true; return; }

            for (int i = Bonuses.Count - 1; i >= 0; i--)
            {
                var b = Bonuses[i];
                RectangleF bonusRect = new RectangleF(b.X, b.Y, BonusSize, BonusSize);
                if (birdRect.IntersectsWith(bonusRect))
                {
                    bool grow = BonusTypes[i];
                    BirdSizeMultiplier = grow ? 1.5f : 0.6f;
                    _bonusTimer = BonusEffectDuration;
                    Bonuses.RemoveAt(i);
                    BonusTypes.RemoveAt(i);
                }
            }
        }
    }
}