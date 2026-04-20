using _222Gravity_Bird_Inverse_Flight.Models;
using System.Drawing;
using System.Drawing.Drawing2D;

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

            try { _birdImage = Image.FromFile("eagle.png"); }
            catch { _birdImage = null; }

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
                if (e.KeyCode == Keys.Enter) StartGame();
                return;
            }

            if (e.KeyCode == Keys.Space)
            {
                if (_engine.IsGameOver) StartGame();
                else _engine.FlipGravity();
            }
        }

        private void OnPaint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            DrawBackground(g);

            if (!_engine.IsGameStarted)
            {
                DrawMenu(g);
                return;
            }

            DrawGameObjects(g);
            DrawBonuses(g);
            DrawInterface(g);

            if (_engine.IsGameOver) DrawGameOver(g);
        }

        private void DrawBackground(Graphics g) 
        {
            using var bgBrush = new LinearGradientBrush(
                new Rectangle(0, 0, _view.ClientSize.Width, _view.ClientSize.Height),
                Color.FromArgb(135, 206, 250),
                Color.FromArgb(180, 230, 255),
                LinearGradientMode.Vertical);
            g.FillRectangle(bgBrush, 0, 0, _view.ClientSize.Width, _view.ClientSize.Height);

            // облака
            DrawCloud(g, 80, 60, 90);
            DrawCloud(g, 300, 40, 70);
            DrawCloud(g, 600, 80, 110);
            DrawCloud(g, 850, 50, 80);
        }

        private void DrawCloud(Graphics g, int x, int y, int size)
        {
            using var brush = new SolidBrush(Color.FromArgb(200, 255, 255, 255));
            g.FillEllipse(brush, x, y, size, size * 0.6f);
            g.FillEllipse(brush, x + size * 0.3f, y - size * 0.15f, size * 0.7f, size * 0.55f);
            g.FillEllipse(brush, x + size * 0.6f, y, size * 0.5f, size * 0.5f);
        }

        private void DrawGameObjects(Graphics g)
        {
            foreach (var obs in _engine.Obstacles)
                DrawObstacle(g, obs);

            foreach (var obs in _engine.BottomObstacles)
                if (obs != RectangleF.Empty)
                    DrawObstacle(g, obs);

            float currentSize = GameEngine.BirdSize * _engine.BirdSizeMultiplier;

            if (_birdImage != null)
                g.DrawImage(_birdImage, GameEngine.BirdX, _engine.BirdY, currentSize, currentSize);
            else
            {
                g.FillEllipse(Brushes.Gold, GameEngine.BirdX, _engine.BirdY, currentSize, currentSize);
                g.DrawEllipse(Pens.Black, GameEngine.BirdX, _engine.BirdY, currentSize, currentSize);
            }
        }

        private void DrawObstacle(Graphics g, RectangleF rect)
        {
            // тело
            using var bodyBrush = new LinearGradientBrush(
                new RectangleF(rect.X, rect.Y, rect.Width, Math.Max(rect.Height, 1)),
                Color.FromArgb(60, 120, 40),
                Color.FromArgb(34, 80, 20),
                LinearGradientMode.Horizontal);
            g.FillRectangle(bodyBrush, rect);

            // блик
            using var highlightBrush = new SolidBrush(Color.FromArgb(40, 255, 255, 255));
            g.FillRectangle(highlightBrush, rect.X, rect.Y, rect.Width * 0.3f, rect.Height);

            // шапка
            bool isTop = rect.Y == 0;
            float capY = isTop ? rect.Bottom - 14 : rect.Y;
            RectangleF cap = new RectangleF(rect.X - 5, capY, rect.Width + 10, 14);
            using var capBrush = new LinearGradientBrush(cap,
                Color.FromArgb(80, 160, 50),
                Color.FromArgb(50, 110, 30),
                LinearGradientMode.Vertical);
            g.FillRectangle(capBrush, cap);

            g.DrawRectangle(new Pen(Color.FromArgb(30, 80, 10), 1), Rectangle.Round(rect));
        }

        private void DrawBonuses(Graphics g)
        {
            for (int i = 0; i < _engine.Bonuses.Count; i++)
            {
                var b = _engine.Bonuses[i];
                bool isGrow = _engine.BonusTypes[i];

                Color fill = isGrow ? Color.Gold : Color.DeepSkyBlue;
                Color border = isGrow ? Color.DarkOrange : Color.DarkBlue;
                int s = GameEngine.BonusSize;

                g.FillEllipse(new SolidBrush(fill), b.X, b.Y, s, s);
                g.DrawEllipse(new Pen(border, 1.5f), b.X, b.Y, s, s);

                using var font = new Font("Segoe UI", 9, FontStyle.Bold);
                string label = isGrow ? "+" : "–";
                var sz = g.MeasureString(label, font);
                g.DrawString(label, font, Brushes.White,
                    b.X + s / 2f - sz.Width / 2f,
                    b.Y + s / 2f - sz.Height / 2f);
            }
        }

        private void DrawInterface(Graphics g)
        {
            using Font uiFont = new Font("Consolas", 14, FontStyle.Bold);

            string scoreText = $"ПРЕПЯТСТВИЯ: {_engine.Score}";
            string timeText = $"ВРЕМЯ: {_engine.TimeElapsed:F1}с";

            g.DrawString(scoreText, uiFont, Brushes.Black, _view.ClientSize.Width - 230, 20);
            g.DrawString(timeText, uiFont, Brushes.Black, _view.ClientSize.Width - 230, 45);

            if (_engine.BirdSizeMultiplier != 1.0f)
            {
                string effectText = _engine.BirdSizeMultiplier > 1f ? "БОЛЬШОЙ!" : "МАЛЕНЬКИЙ!";
                Color effectColor = _engine.BirdSizeMultiplier > 1f ? Color.OrangeRed : Color.DeepSkyBlue;
                using Font effectFont = new Font("Segoe UI", 16, FontStyle.Bold);
                g.DrawString(effectText, effectFont, new SolidBrush(effectColor), 20, 20);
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

            g.DrawString(title, titleFont, Brushes.White,
                (_view.ClientSize.Width - titleSize.Width) / 2, _view.ClientSize.Height / 2 - 60);
            g.DrawString(hint, subFont, Brushes.White,
                (_view.ClientSize.Width - hintSize.Width) / 2, _view.ClientSize.Height / 2 + 20);
        }

        private void DrawGameOver(Graphics g)
        {
            g.FillRectangle(new SolidBrush(Color.FromArgb(150, Color.Black)),
                0, 0, _view.ClientSize.Width, _view.ClientSize.Height);

            using Font goFont = new Font("Segoe UI", 28, FontStyle.Bold);
            using Font retryFont = new Font("Segoe UI", 14);

            string msg = "ИГРА ОКОНЧЕНА";
            string retry = "Нажмите ПРОБЕЛ для рестарта";

            SizeF msgSize = g.MeasureString(msg, goFont);
            SizeF retrySize = g.MeasureString(retry, retryFont);

            float msgX = (_view.ClientSize.Width - msgSize.Width) / 2;
            float msgY = _view.ClientSize.Height / 2 - 40;

            float retryX = (_view.ClientSize.Width - retrySize.Width) / 2;
            float retryY = msgY + msgSize.Height + 10;

            g.DrawString(msg, goFont, Brushes.OrangeRed, msgX, msgY);
            g.DrawString(retry, retryFont, Brushes.White, retryX, retryY);
        }
    }
}