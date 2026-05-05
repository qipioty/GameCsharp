using _222Gravity_Bird_Inverse_Flight.Models;

namespace _222Gravity_Bird_Inverse_Flight.Controllers
{
    /// <summary>
    /// Controller: обрабатывает ввод и тик таймера.
    /// НЕ содержит никакой логики отрисовки — только вызывает Model и View.
    /// </summary>
    public class MainController
    {
        private readonly GameEngine _engine;
        private readonly Form1 _view;
        private readonly System.Windows.Forms.Timer _gameTimer;

        private bool _recordSaved = false;

        public MainController(Form1 view, GameEngine engine)
        {
            _view = view;
            _engine = engine;

            _gameTimer = new System.Windows.Forms.Timer();
            _gameTimer.Interval = 20;
            _gameTimer.Tick += OnTick;
            _gameTimer.Start();

            _view.KeyDown += OnKeyDown;
        }

        private void StartGame()
        {
            _engine.Reset();
            _engine.IsGameStarted = true;
            _recordSaved = false;
        }

        private void OnTick(object? sender, EventArgs e)
        {
            _engine.Update();

            // Сохраняем рекорд ровно один раз при смерти
            if (_engine.IsGameOver && !_recordSaved)
            {
                _engine.TrySaveBestScore();
                _recordSaved = true;
            }

            // Просим View перерисоваться
            _view.Invalidate();
        }

        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            if (!_engine.IsGameStarted)
            {
                if (e.KeyCode == Keys.Enter) StartGame();
                return;
            }

            if (e.KeyCode == Keys.Escape)
            {
                _engine.TogglePause();
                return;
            }

            if (_engine.IsPaused) return;

            if (e.KeyCode == Keys.Space)
            {
                if (_engine.IsGameOver) StartGame();
                else _engine.FlipGravity();
            }
        }
    }
}