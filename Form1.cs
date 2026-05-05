using _222Gravity_Bird_Inverse_Flight.Controllers;
using _222Gravity_Bird_Inverse_Flight.Models;
using System.Drawing.Drawing2D;

namespace _222Gravity_Bird_Inverse_Flight
{
    /// <summary>
    /// View: отвечает за ВСЮ отрисовку игры.
    /// Читает состояние из GameEngine (Model) и рендерит его.
    /// Не содержит игровой логики.
    /// </summary>
    public partial class Form1 : Form
    {
        private readonly GameEngine _engine;
        private readonly MainController _controller;

        // Угол крыла для анимации (в радианах, меняется каждый кадр)
        private float _wingAngle = 0f;

        public Form1()
        {
            InitializeComponent();

            this.ClientSize = new Size(1000, 600);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // View создаёт Model и передаёт её в Controller
            _engine = new GameEngine(this.ClientSize.Width, this.ClientSize.Height);
            _controller = new MainController(this, _engine);

            this.Paint += OnPaint;
        }

        // ─────────────────────────────────────────────
        // Главный обработчик Paint — точка входа в отрисовку
        // ─────────────────────────────────────────────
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

            DrawObstacles(g);
            DrawBonuses(g);

            // Крыло машет только когда игра идёт
            if (!_engine.IsPaused && !_engine.IsGameOver)
                _wingAngle += 0.25f;

            DrawBird(g);
            DrawInterface(g);

            if (_engine.IsPaused) DrawPause(g);
            if (_engine.IsGameOver) DrawGameOver(g);
        }

        // ─────────────────────────────────────────────
        // Фон
        // ─────────────────────────────────────────────
        private void DrawBackground(Graphics g)
        {
            using var bgBrush = new LinearGradientBrush(
                new Rectangle(0, 0, ClientSize.Width, ClientSize.Height),
                Color.FromArgb(135, 206, 250),
                Color.FromArgb(180, 230, 255),
                LinearGradientMode.Vertical);
            g.FillRectangle(bgBrush, 0, 0, ClientSize.Width, ClientSize.Height);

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

        // ─────────────────────────────────────────────
        // Препятствия
        // ─────────────────────────────────────────────
        private void DrawObstacles(Graphics g)
        {
            foreach (var obs in _engine.Obstacles)
                DrawObstacle(g, obs);

            foreach (var obs in _engine.BottomObstacles)
                if (obs != RectangleF.Empty)
                    DrawObstacle(g, obs);
        }

        private void DrawObstacle(Graphics g, RectangleF rect)
        {
            using var bodyBrush = new LinearGradientBrush(
                new RectangleF(rect.X, rect.Y, rect.Width, Math.Max(rect.Height, 1)),
                Color.FromArgb(60, 120, 40),
                Color.FromArgb(34, 80, 20),
                LinearGradientMode.Horizontal);
            g.FillRectangle(bodyBrush, rect);

            using var highlightBrush = new SolidBrush(Color.FromArgb(40, 255, 255, 255));
            g.FillRectangle(highlightBrush, rect.X, rect.Y, rect.Width * 0.3f, rect.Height);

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

        // ─────────────────────────────────────────────
        // Бонусы
        // ─────────────────────────────────────────────
        private void DrawBonuses(Graphics g)
        {
            for (int i = 0; i < _engine.Bonuses.Count; i++)
            {
                var b = _engine.Bonuses[i];
                bool isGrow = _engine.BonusTypes[i];
                int s = GameEngine.BonusSize;

                Color fill = isGrow ? Color.Gold : Color.DeepSkyBlue;
                Color border = isGrow ? Color.DarkOrange : Color.DarkBlue;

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

        // ─────────────────────────────────────────────
        // Птица: овал + клюв + одно машущее крыло
        // ─────────────────────────────────────────────
        private void DrawBird(Graphics g)
        {
            float s = GameEngine.BirdSize * _engine.BirdSizeMultiplier;
            float bx = GameEngine.BirdX;
            float by = _engine.BirdY;

            float cx = bx + s * 0.5f;
            float cy = by + s * 0.42f;

            // ── Тело — жёлтый овал (рисуем ПЕРВЫМ) ──
            g.FillEllipse(Brushes.Gold, bx, by, s, s * 0.75f);
            g.DrawEllipse(Pens.DarkOrange, bx, by, s, s * 0.75f);

            // ── Крыло — по центру тела по вертикали ──
            float wingW = s * 0.65f;
            float wingHMax = s * 0.30f;
            float wingH = wingHMax * (0.35f + 0.65f * Math.Abs((float)Math.Sin(_wingAngle)));

            float wingX = bx + s * 0.5f - wingW / 2;        // по центру горизонтально
            float wingY = by + s * 0.375f - wingH / 2;       // по центру тела вертикально

            g.FillEllipse(new SolidBrush(Color.Peru), wingX, wingY, wingW, wingH);
            g.DrawEllipse(new Pen(Color.SaddleBrown, 1.2f), wingX, wingY, wingW, wingH);

            // ── Глаз ──
            float er = s * 0.07f;
            float ex = cx + s * 0.18f;
            float ey = by + s * 0.20f;
            g.FillEllipse(Brushes.Black, ex - er, ey - er, er * 2, er * 2);
            g.FillEllipse(Brushes.White, ex - er * 0.3f, ey - er * 0.7f, er * 0.6f, er * 0.6f);

            // ── Клюв ──
            float beakX = bx + s;
            float beakY = by + s * 0.30f;
            PointF[] beak =
            {
                new PointF(beakX,             beakY),
                new PointF(beakX + s * 0.22f, beakY + s * 0.07f),
                new PointF(beakX,             beakY + s * 0.14f),
            };
            g.FillPolygon(new SolidBrush(Color.Orange), beak);
            g.DrawPolygon(new Pen(Color.DarkOrange, 1f), beak);
        }

        // ─────────────────────────────────────────────
        // HUD / интерфейс во время игры
        // ─────────────────────────────────────────────
        private void DrawInterface(Graphics g)
        {
            using Font uiFont = new Font("Consolas", 14, FontStyle.Bold);

            int rightX = ClientSize.Width - 230;

            g.DrawString($"ПРЕПЯТСТВИЯ: {_engine.Score}", uiFont, Brushes.Black, rightX, 20);
            g.DrawString($"ВРЕМЯ: {_engine.TimeElapsed:F1}с", uiFont, Brushes.Black, rightX, 45);

            if (_engine.BestScore > 0)
                g.DrawString($"РЕКОРД: {_engine.BestScore}", uiFont, Brushes.Gold, rightX, 70);

            // Подсказка паузы
            using Font hintFont = new Font("Consolas", 10, FontStyle.Regular);
            g.DrawString("ESC — пауза", hintFont, Brushes.Black, rightX, 98);

            if (_engine.BirdSizeMultiplier != 1.0f)
            {
                string effectText = _engine.BirdSizeMultiplier > 1f ? "БОЛЬШОЙ!" : "МАЛЕНЬКИЙ!";
                Color effectColor = _engine.BirdSizeMultiplier > 1f ? Color.OrangeRed : Color.DeepSkyBlue;
                using Font effectFont = new Font("Segoe UI", 16, FontStyle.Bold);
                g.DrawString(effectText, effectFont, new SolidBrush(effectColor), 20, 20);
            }
        }

        // ─────────────────────────────────────────────
        // Экран паузы
        // ─────────────────────────────────────────────
        private void DrawPause(Graphics g)
        {
            // Полупрозрачное затемнение
            g.FillRectangle(new SolidBrush(Color.FromArgb(140, Color.Black)),
                0, 0, ClientSize.Width, ClientSize.Height);

            using Font pauseFont = new Font("Segoe UI", 40, FontStyle.Bold);
            using Font subFont = new Font("Segoe UI", 16, FontStyle.Regular);

            string title = "ПАУЗА";
            string hint = "Нажмите ESC чтобы продолжить";

            SizeF titleSize = g.MeasureString(title, pauseFont);
            SizeF hintSize = g.MeasureString(hint, subFont);

            float cx = ClientSize.Width / 2f;
            float cy = ClientSize.Height / 2f;

            g.DrawString(title, pauseFont, Brushes.White, cx - titleSize.Width / 2, cy - 50);
            g.DrawString(hint, subFont, Brushes.LightGray, cx - hintSize.Width / 2, cy + 30);
        }

        // ─────────────────────────────────────────────
        // Главное меню
        // ─────────────────────────────────────────────
        private void DrawMenu(Graphics g)
        {
            using Font titleFont = new Font("Segoe UI", 36, FontStyle.Bold);
            using Font subFont = new Font("Segoe UI", 16, FontStyle.Regular);

            string title = "GRAVITY EAGLE";
            string hint = "Нажмите ENTER чтобы начать";

            SizeF titleSize = g.MeasureString(title, titleFont);
            SizeF hintSize = g.MeasureString(hint, subFont);

            g.DrawString(title, titleFont, Brushes.White,
                (ClientSize.Width - titleSize.Width) / 2,
                ClientSize.Height / 2 - 60);

            g.DrawString(hint, subFont, Brushes.White,
                (ClientSize.Width - hintSize.Width) / 2,
                ClientSize.Height / 2 + 20);

            if (_engine.BestScore > 0)
            {
                using Font recFont = new Font("Segoe UI", 14, FontStyle.Bold);
                string recText = $"Лучший результат: {_engine.BestScore}";
                SizeF recSize = g.MeasureString(recText, recFont);
                g.DrawString(recText, recFont, Brushes.Gold,
                    (ClientSize.Width - recSize.Width) / 2,
                    ClientSize.Height / 2 + 60);
            }
        }

        // ─────────────────────────────────────────────
        // Экран "Игра окончена"
        // ─────────────────────────────────────────────
        private void DrawGameOver(Graphics g)
        {
            g.FillRectangle(new SolidBrush(Color.FromArgb(150, Color.Black)),
                0, 0, ClientSize.Width, ClientSize.Height);

            using Font goFont = new Font("Segoe UI", 28, FontStyle.Bold);
            using Font retryFont = new Font("Segoe UI", 14);
            using Font recFont = new Font("Segoe UI", 16, FontStyle.Bold);

            string msg = "ИГРА ОКОНЧЕНА";
            string retry = "Нажмите ПРОБЕЛ для рестарта";

            SizeF msgSize = g.MeasureString(msg, goFont);
            SizeF retrySize = g.MeasureString(retry, retryFont);

            float msgX = (ClientSize.Width - msgSize.Width) / 2;
            float msgY = ClientSize.Height / 2 - 60;
            float retryX = (ClientSize.Width - retrySize.Width) / 2;
            float retryY = msgY + msgSize.Height + 10;

            g.DrawString(msg, goFont, Brushes.OrangeRed, msgX, msgY);
            g.DrawString(retry, retryFont, Brushes.White, retryX, retryY);

            if (_engine.IsNewRecord)
            {
                string newRec = $"🏆 НОВЫЙ РЕКОРД: {_engine.BestScore}!";
                SizeF nrSize = g.MeasureString(newRec, recFont);
                g.DrawString(newRec, recFont, Brushes.Gold,
                    (ClientSize.Width - nrSize.Width) / 2,
                    retryY + retrySize.Height + 16);
            }
            else if (_engine.BestScore > 0)
            {
                string bestText = $"Рекорд: {_engine.BestScore}";
                SizeF bsSize = g.MeasureString(bestText, retryFont);
                g.DrawString(bestText, retryFont, Brushes.LightYellow,
                    (ClientSize.Width - bsSize.Width) / 2,
                    retryY + retrySize.Height + 16);
            }
        }

        private void Form1_Load(object sender, EventArgs e) { }
    }
}