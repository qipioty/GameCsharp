using _222Gravity_Bird_Inverse_Flight.Models;
using System.Drawing;

namespace _222Gravity_Bird_Inverse_Flight.Controllers
{
    public class MainController
    {
        private readonly GameEngine _engine;
        private readonly Form1 _view;
        private readonly System.Windows.Forms.Timer _gameTimer;

        private readonly Image? _birdImage;

        public MainController(Form1 view)
        {
            _view = view;
            _engine = new GameEngine(_view.ClientSize.Width, _view.ClientSize.Height);
            try
            {
                _birdImage = Image.FromFile("eagle.png");
            }
            catch
            {
                _birdImage = null;
            }
            _gameTimer = new System.Windows.Forms.Timer();
            _gameTimer.Interval = 20; 
            _gameTimer.Tick += OnTick;

            _gameTimer.Start();

            _view.KeyDown += OnKeyDown;
            _view.Paint += OnPaint;
        }

        private void StartGame()
        {
            _engine.Reset();
            _engine.IsGameStarted = true;
        }

        private void OnTick(object? sender, EventArgs e)
        {
            _engine.Update();
            _view.Invalidate();
        }

        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
            if (!_engine.IsGameStarted)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    StartGame();
                }
                return;
            }

            if (e.KeyCode == Keys.Space)
            {
                if (_engine.IsGameOver)
                {
                    StartGame();
                }
                else
                {
                    _engine.FlipGravity();
                }
            }
        }

        private void OnPaint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.SkyBlue);

            if (!_engine.IsGameStarted)
            {
                DrawMenu(g);
                return;
            }

            DrawGameObjects(g);
            DrawInterface(g);

            if (_engine.IsGameOver)
            {
                DrawGameOver(g);
            }
        }

        private void DrawMenu(Graphics g)
        {
            using Font titleFont = new Font("Segoe UI", 36, FontStyle.Bold);
            using Font subFont = new Font("Segoe UI", 16, FontStyle.Regular);

            string title = "GRAVITY EAGLE";
            string hint = "Нажмите ENTER чтобы начать";

            SizeF titleSize = g.MeasureString(title, titleFont);
            SizeF hintSize = g.MeasureString(hint, subFont);

            g.DrawString(title, titleFont, Brushes.White, (_view.ClientSize.Width - titleSize.Width) / 2, _view.ClientSize.Height / 2 - 60);
            g.DrawString(hint, subFont, Brushes.White, (_view.ClientSize.Width - hintSize.Width) / 2, _view.ClientSize.Height / 2 + 20);
        }

        private void DrawGameObjects(Graphics g)
        {
            if (_birdImage != null)
            {
                g.DrawImage(_birdImage, GameEngine.BirdX, _engine.BirdY, GameEngine.BirdSize, GameEngine.BirdSize);
            }
            else
            {
                g.FillEllipse(Brushes.Gold, GameEngine.BirdX, _engine.BirdY, GameEngine.BirdSize, GameEngine.BirdSize);
                g.DrawEllipse(Pens.Black, GameEngine.BirdX, _engine.BirdY, GameEngine.BirdSize, GameEngine.BirdSize);
            }

            foreach (var obs in _engine.Obstacles)
            {
                g.FillRectangle(Brushes.DarkOliveGreen, obs);
                g.DrawRectangle(Pens.Black, Rectangle.Round(obs));
            }
        }

        private void DrawInterface(Graphics g)
        {
            using Font uiFont = new Font("Consolas", 14, FontStyle.Bold);

            string scoreText = $"ПРЕПЯТСТВИЯ: {_engine.Score}";
            string timeText = $"ВРЕМЯ: {_engine.TimeElapsed:F1}с";

            g.DrawString(scoreText, uiFont, Brushes.Black, _view.ClientSize.Width - 220, 20);
            g.DrawString(timeText, uiFont, Brushes.Black, _view.ClientSize.Width - 220, 45);
        }

        private void DrawGameOver(Graphics g)
        {
            g.FillRectangle(new SolidBrush(Color.FromArgb(150, Color.Black)), 0, 0, _view.ClientSize.Width, _view.ClientSize.Height);

            using Font goFont = new Font("Segoe UI", 28, FontStyle.Bold);
            string msg = "ИГРА ОКОНЧЕНА";
            string retry = "Нажмите ПРОБЕЛ для рестарта";

            SizeF msgSize = g.MeasureString(msg, goFont);
            g.DrawString(msg, goFont, Brushes.OrangeRed, (_view.ClientSize.Width - msgSize.Width) / 2, _view.ClientSize.Height / 2 - 40);
            g.DrawString(retry, new Font("Segoe UI", 14), Brushes.White, (_view.ClientSize.Width - 250) / 2, _view.ClientSize.Height / 2 + 30);
        }
    }
}