using System.Drawing;

namespace _222Gravity_Bird_Inverse_Flight.Models
{
    public class GameEngine
    {
        public const float GravityForce = 0.6f;
        public const float ObstacleSpeed = 5.0f;
        public const int BirdX = 50;

        public const int BirdSize = 70;

        // Состояние игры
        public float BirdY { get; private set; }
        public float BirdVelocityY { get; private set; }
        public bool IsGravityInverted { get; private set; }
        public bool IsGameOver { get; private set; }
        public bool IsGameStarted { get; set; }

        // Статистика
        public int Score { get; private set; }
        public float TimeElapsed { get; private set; }

        // Параметры мира
        public int GameWidth { get; private set; }
        public int GameHeight { get; private set; }
        public List<RectangleF> Obstacles { get; private set; }

        private Random _random = new Random();

        public GameEngine(int width, int height)
        {
            GameWidth = width;
            GameHeight = height;
            Obstacles = new List<RectangleF>();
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
            Obstacles.Clear();

            GenerateObstacle(GameWidth);
        }

        public void Update()
        {
            if (!IsGameStarted || IsGameOver) return;
            TimeElapsed += 0.02f;

            float currentGravity = IsGravityInverted ? -GravityForce : GravityForce;
            BirdVelocityY += currentGravity;
            BirdY += BirdVelocityY;

            // Движение препятствий
            for (int i = 0; i < Obstacles.Count; i++)
            {
                var rect = Obstacles[i];
                rect.X -= ObstacleSpeed;
                Obstacles[i] = rect;
            }

            if (Obstacles.Count > 0 && Obstacles[0].Right < 0)
            {
                Obstacles.RemoveAt(0);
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
            float width = 150;
            float minHeight = 250;
            float maxHeight = (int)(GameHeight * 0.75);
            float height = _random.Next((int)minHeight, (int)maxHeight);

            bool isTop = _random.Next(0, 2) == 0;
            float yPos = isTop ? 0 : GameHeight - height;

            Obstacles.Add(new RectangleF(xPos, yPos, width, height));
        }

        private void CheckCollisions()
        {
            if (BirdY < 0 || BirdY > GameHeight - BirdSize)
            {
                IsGameOver = true;
                return;
            }

            RectangleF birdRect = new RectangleF(BirdX, BirdY, BirdSize, BirdSize);
            foreach (var obs in Obstacles)
            {
                if (birdRect.IntersectsWith(obs))
                {
                    IsGameOver = true;
                    break;
                }
            }
        }
    }
}