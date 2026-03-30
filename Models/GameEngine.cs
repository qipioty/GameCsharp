using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _222Gravity_Bird_Inverse_Flight.Models
{
    public class GameEngine
    {
        public const float GravityForce = 0.6f;
        public const float ObstacleSpeed = 5.0f;
        public const int BirdX = 50;
        public const int BirdSize = 30;

        public float BirdY { get; private set; }
        public float BirdVelocityY { get; private set; }
        public bool IsGravityInverted { get; private set; }
        public bool IsGameOver { get; private set; }
        public List<RectangleF> Obstacles { get; private set; }

        private Random _random = new Random();

        public GameEngine(float startY)
        {
            BirdY = startY;
            Obstacles = new List<RectangleF>();
            Reset();
        }

        public void Reset()
        {
            BirdY = 200;
            BirdVelocityY = 0;
            IsGravityInverted = false;
            IsGameOver = false;
            Obstacles.Clear();
            GenerateObstacle(800);
        }

        public void Update()
        {
            if (IsGameOver) return;

            float currentGravity = IsGravityInverted ? -GravityForce : GravityForce;
            BirdVelocityY += currentGravity;
            BirdY += BirdVelocityY;

            for (int i = 0; i < Obstacles.Count; i++)
            {
                var rect = Obstacles[i];
                rect.X -= ObstacleSpeed;
                Obstacles[i] = rect;
            }

            if (Obstacles.Count > 0 && Obstacles[0].Right < 0)
            {
                Obstacles.RemoveAt(0);
                GenerateObstacle(800);
            }

            CheckCollisions();
        }

        public void FlipGravity()
        {
            IsGravityInverted = !IsGravityInverted;
        }

        private void GenerateObstacle(float xPos)
        {
            float height = _random.Next(100, 300);
            bool isTop = _random.Next(0, 2) == 0;
            float yPos = isTop ? 0 : 450 - height;

            Obstacles.Add(new RectangleF(xPos, yPos, 50, height));
        }

        private void CheckCollisions()
        {
            if (BirdY < 0 || BirdY > 450 - BirdSize)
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
