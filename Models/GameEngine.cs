using System.Drawing;

namespace _222Gravity_Bird_Inverse_Flight.Models
{
    public class GameEngine
    {
        public const float GravityForce = 0.6f;
        public const float ObstacleSpeed = 5.0f;
        public const int BirdX = 50;
        public const int BirdSize = 70;
        public const int BonusSize = 15;

        public float BirdY { get; private set; }
        public float BirdVelocityY { get; private set; }
        public bool IsGravityInverted { get; private set; }
        public bool IsGameOver { get; private set; }
        public bool IsGameStarted { get; set; }

        public int Score { get; private set; }
        public float TimeElapsed { get; private set; }

        public int GameWidth { get; private set; }
        public int GameHeight { get; private set; }
        public List<RectangleF> Obstacles { get; private set; }
        public List<RectangleF> BottomObstacles { get; private set; }
        public List<PointF> Bonuses { get; private set; }
        public List<bool> BonusTypes { get; private set; }

        public float BirdSizeMultiplier { get; private set; } = 1.0f;
        private float _bonusTimer = 0f;
        private const float BonusEffectDuration = 5.0f;

        private Random _random = new Random();

        public GameEngine(int width, int height)
        {
            GameWidth = width;
            GameHeight = height;
            Obstacles = new List<RectangleF>();
            BottomObstacles = new List<RectangleF>();
            Bonuses = new List<PointF>();
            BonusTypes = new List<bool>();
            Reset();
        }

        public void Reset()
        {
            BirdY = GameHeight / 2;
            BirdVelocityY = 0;
            IsGravityInverted = false;
            IsGameOver = false;
            Score = 0;
            TimeElapsed = 0f;
            BirdSizeMultiplier = 1.0f;
            _bonusTimer = 0f;
            Obstacles.Clear();
            BottomObstacles.Clear();
            Bonuses.Clear();
            BonusTypes.Clear();

            GenerateObstacle(GameWidth);
        }

        public void Update()
        {
            if (!IsGameStarted || IsGameOver) return;
            TimeElapsed += 0.02f;

            float currentGravity = IsGravityInverted ? -GravityForce : GravityForce;
            BirdVelocityY += currentGravity;
            BirdY += BirdVelocityY;

            for (int i = 0; i < Obstacles.Count; i++)
            {
                var rect = Obstacles[i];
                rect.X -= ObstacleSpeed;
                Obstacles[i] = rect;
            }

            for (int i = 0; i < BottomObstacles.Count; i++)
            {
                var r = BottomObstacles[i];
                if (r != RectangleF.Empty)
                {
                    r.X -= ObstacleSpeed;
                    BottomObstacles[i] = r;
                }
            }

            for (int i = Bonuses.Count - 1; i >= 0; i--)
            {
                var b = Bonuses[i];
                b.X -= ObstacleSpeed;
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
                Score++;
                GenerateObstacle(GameWidth + 100);
            }

            CheckCollisions();
        }

        public void FlipGravity()
        {
            IsGravityInverted = !IsGravityInverted;
        }

        private void GenerateObstacle(float xPos)
        {
            float width = 60;
            bool isPair = _random.Next(0, 3) == 0;

            if (isPair)
            {
                float topHeight = 80 + _random.Next(0, (int)(GameHeight * 0.25));
                float botHeight = 80 + _random.Next(0, (int)(GameHeight * 0.25));
                Obstacles.Add(new RectangleF(xPos, 0, width, topHeight));
                BottomObstacles.Add(new RectangleF(xPos, GameHeight - botHeight, width, botHeight));
            }
            else
            {
                float minHeight = 100;
                float maxHeight = (int)(GameHeight * 0.55);
                float height = _random.Next((int)minHeight, (int)maxHeight);
                bool isTop = _random.Next(0, 2) == 0;
                float yPos = isTop ? 0 : GameHeight - height;
                Obstacles.Add(new RectangleF(xPos, yPos, width, height));
                BottomObstacles.Add(RectangleF.Empty);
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
            {
                if (birdRect.IntersectsWith(obs))
                {
                    IsGameOver = true;
                    return;
                }
            }

            foreach (var obs in BottomObstacles)
            {
                if (obs != RectangleF.Empty && birdRect.IntersectsWith(obs))
                {
                    IsGameOver = true;
                    return;
                }
            }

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