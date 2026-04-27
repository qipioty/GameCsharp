using _222Gravity_Bird_Inverse_Flight.Models;
using NUnit.Framework;

namespace GameEngine.Tests
{
    [TestFixture]
    public class GameEngineTests
    {
        private _222Gravity_Bird_Inverse_Flight.Models.GameEngine _engine;
        private const int Width = 1000;
        private const int Height = 600;

        [SetUp]
        public void Setup()
        {
            _engine = new _222Gravity_Bird_Inverse_Flight.Models.GameEngine(Width, Height);
            _engine.IsGameStarted = true;
        }

        // ── Reset / инициализация ────────────────────────────────────────

        [Test]
        public void Reset_BirdStartsInMiddle()
        {
            Assert.That(_engine.BirdY, Is.EqualTo(Height / 2).Within(1f));
        }

        [Test]
        public void Reset_ScoreIsZero()
        {
            Assert.That(_engine.Score, Is.EqualTo(0));
        }

        [Test]
        public void Reset_SpeedEqualsInitial()
        {
            Assert.That(_engine.CurrentSpeed,
                Is.EqualTo(_222Gravity_Bird_Inverse_Flight.Models.GameEngine.InitialObstacleSpeed));
        }

        [Test]
        public void Reset_BirdSizeMultiplierIsOne()
        {
            Assert.That(_engine.BirdSizeMultiplier, Is.EqualTo(1.0f));
        }

        [Test]
        public void Reset_GravityIsNotInverted()
        {
            Assert.That(_engine.IsGravityInverted, Is.False);
        }

        // ── FlipGravity ──────────────────────────────────────────────────

        [Test]
        public void FlipGravity_TogglesIsGravityInverted()
        {
            _engine.FlipGravity();
            Assert.That(_engine.IsGravityInverted, Is.True);
        }

        [Test]
        public void FlipGravity_CalledTwice_ReturnsFalse()
        {
            _engine.FlipGravity();
            _engine.FlipGravity();
            Assert.That(_engine.IsGravityInverted, Is.False);
        }

        // ── Update — физика ──────────────────────────────────────────────

        [Test]
        public void Update_NormalGravity_BirdFallsDown()
        {
            float startY = _engine.BirdY;
            for (int i = 0; i < 5; i++) _engine.Update();
            Assert.That(_engine.BirdY, Is.GreaterThan(startY));
        }

        [Test]
        public void Update_InvertedGravity_BirdMovesUp()
        {
            _engine.FlipGravity();
            float startY = _engine.BirdY;
            for (int i = 0; i < 5; i++) _engine.Update();
            Assert.That(_engine.BirdY, Is.LessThan(startY));
        }

        [Test]
        public void Update_TimeElapsedIncreases()
        {
            _engine.Update();
            Assert.That(_engine.TimeElapsed, Is.GreaterThan(0f));
        }

        [Test]
        public void Update_SpeedIncreasesOverTime()
        {
            float startSpeed = _engine.CurrentSpeed;
            for (int i = 0; i < 200; i++) _engine.Update();
            Assert.That(_engine.CurrentSpeed, Is.GreaterThan(startSpeed));
        }

        [Test]
        public void Update_SpeedDoesNotExceedMax()
        {
            for (int i = 0; i < 10000; i++) _engine.Update();
            Assert.That(_engine.CurrentSpeed,
                Is.LessThanOrEqualTo(
                    _222Gravity_Bird_Inverse_Flight.Models.GameEngine.MaxObstacleSpeed));
        }

        // ── Столкновения / GameOver ──────────────────────────────────────

        [Test]
        public void Update_BirdHitsFloor_GameOver()
        {
            // Без инверсии гравитация тянет вниз — рано или поздно удар о пол
            for (int i = 0; i < 300; i++)
            {
                _engine.Update();
                if (_engine.IsGameOver) break;
            }
            Assert.That(_engine.IsGameOver, Is.True);
        }

        [Test]
        public void Update_BirdHitsCeiling_GameOver()
        {
            _engine.FlipGravity();
            for (int i = 0; i < 300; i++)
            {
                _engine.Update();
                if (_engine.IsGameOver) break;
            }
            Assert.That(_engine.IsGameOver, Is.True);
        }

        [Test]
        public void Update_WhenGameOver_DoesNotContinue()
        {
            // Дождёмся Game Over
            for (int i = 0; i < 300; i++) _engine.Update();
            float timeAfterDeath = _engine.TimeElapsed;

            // Ещё несколько тиков — время не должно идти
            _engine.Update();
            _engine.Update();
            Assert.That(_engine.TimeElapsed, Is.EqualTo(timeAfterDeath));
        }

        // ── Препятствия ──────────────────────────────────────────────────

        [Test]
        public void Obstacles_NotEmptyAfterReset()
        {
            Assert.That(_engine.Obstacles, Is.Not.Empty);
        }

        [Test]
        public void Obstacles_MoveLeftAfterUpdate()
        {
            float startX = _engine.Obstacles[0].X;
            _engine.Update();
            Assert.That(_engine.Obstacles[0].X, Is.LessThan(startX));
        }

        // ── IsGameStarted ────────────────────────────────────────────────

        [Test]
        public void Update_WhenNotStarted_TimeDoesNotIncrease()
        {
            var eng = new _222Gravity_Bird_Inverse_Flight.Models.GameEngine(Width, Height);
            // IsGameStarted по умолчанию false
            eng.Update();
            Assert.That(eng.TimeElapsed, Is.EqualTo(0f));
        }
    }
}