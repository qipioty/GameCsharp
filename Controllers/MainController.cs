using _222Gravity_Bird_Inverse_Flight.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _222Gravity_Bird_Inverse_Flight.Controllers
{
    public class MainController
    {
        private readonly GameEngine _engine;
        private readonly Form1 _view;
        private readonly System.Windows.Forms.Timer _gameTimer;

        public MainController(Form1 view)
        {
            _view = view;
            _engine = new GameEngine(_view.ClientSize.Height / 2);

            _gameTimer = new System.Windows.Forms.Timer();
            _gameTimer.Interval = 20;
            _gameTimer.Tick += OnTick;

            _view.KeyDown += OnKeyDown;
            _view.Paint += OnPaint;
        }

        public void StartGame()
        {
            _engine.Reset();
            _gameTimer.Start();
        }

        private void OnTick(object? sender, EventArgs e)
        {
            _engine.Update();
            _view.Invalidate();

            if (_engine.IsGameOver)
            {
                _gameTimer.Stop();
                MessageBox.Show("Game Over! Press Space to restart.");
            }
        }

        private void OnKeyDown(object? sender, KeyEventArgs e)
        {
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
            var g = e.Graphics;
            g.Clear(Color.SkyBlue);

            g.FillEllipse(Brushes.Yellow, GameEngine.BirdX, _engine.BirdY, GameEngine.BirdSize, GameEngine.BirdSize);

            foreach (var obs in _engine.Obstacles)
            {
                g.FillRectangle(Brushes.DarkGreen, obs);
            }
        }
    }
}