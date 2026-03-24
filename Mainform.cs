using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Judge.Models;

namespace Judge
{
    public class MainForm : Form
    {
        // State
        private List<Case> _cases;
        private int _currentCaseIndex = 0;
        private WorldState _world = new WorldState();

        // Layout panels
        private Panel _headerPanel;
        private Panel _leftPanel;
        private Panel _centerPanel;
        private Panel _rightPanel;
        private Panel _bottomPanel;

        // Header controls
        private Label _titleLabel;
        private Label _dayLabel;
        private Label _reputationTitleLabel;

        // Stats bars
        private StatBar _reputationBar;
        private StatBar _trustBar;
        private Label _moneyLabel;

        // Case area
        private Label _caseNumberLabel;
        private Label _caseTitleLabel;
        private RichTextBox _descriptionBox;
        private Panel _evidencePanel;
        private FlowLayoutPanel _participantsPanel;

        // Verdict buttons
        private Panel _verdictPanel;

        // History
        private ListBox _historyList;

        // Consequence popup
        private Panel _consequencePanel;
        private Label _consequenceLabel;
        private Button _nextCaseBtn;

        // Colors
        private readonly Color BG = Color.FromArgb(18, 18, 24);
        private readonly Color PANEL = Color.FromArgb(26, 26, 35);
        private readonly Color PANEL_COLOR = Color.FromArgb(26, 26, 35);
        private readonly Color BORDER = Color.FromArgb(50, 50, 70);
        private readonly Color ACCENT = Color.FromArgb(180, 140, 80);
        private readonly Color TEXT = Color.FromArgb(220, 215, 200);
        private readonly Color SUBTEXT = Color.FromArgb(130, 125, 110);
        private readonly Color GREEN = Color.FromArgb(80, 160, 100);
        private readonly Color RED = Color.FromArgb(180, 70, 70);
        private readonly Color GOLD = Color.FromArgb(200, 165, 80);

        public MainForm()
        {
            InitializeComponent();
            LoadGame();
            ShowCurrentCase();
        }

        private void LoadGame()
        {
            string dataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "cases.json");
            var loader = new CaseLoader(dataPath);
            _cases = loader.LoadCases();
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            // 
            // MainForm
            // 
            ClientSize = new Size(1158, 813);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(1000, 700);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Судья";
            Load += MainForm_Load;
            ResumeLayout(false);

            BuildHeader();
            BuildLayout();
            BuildConsequencePopup();
        }

        private void BuildHeader()
        {
            _headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(22, 22, 30),
                Padding = new Padding(20, 0, 20, 0)
            };
            _headerPanel.Paint += (s, e) =>
            {
                e.Graphics.DrawLine(new Pen(BORDER, 1), 0, 59, _headerPanel.Width, 59);
            };

            _titleLabel = new Label
            {
                Text = "?  С У Д Ь Я",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = GOLD,
                AutoSize = true,
                Location = new Point(20, 15)
            };

            _reputationTitleLabel = new Label
            {
                Text = "Обычный судья",
                Font = new Font("Segoe UI", 9f, FontStyle.Italic),
                ForeColor = SUBTEXT,
                AutoSize = true,
                Location = new Point(200, 22)
            };

            _dayLabel = new Label
            {
                Text = "День 1",
                Font = new Font("Segoe UI", 10f),
                ForeColor = SUBTEXT,
                AutoSize = true,
                Anchor = AnchorStyles.Right | AnchorStyles.Top
            };

            _headerPanel.Controls.AddRange(new Control[] { _titleLabel, _reputationTitleLabel, _dayLabel });
            _headerPanel.Resize += (s, e) =>
            {
                _dayLabel.Location = new Point(_headerPanel.Width - _dayLabel.Width - 20, 22);
            };

            this.Controls.Add(_headerPanel);
        }

        private void BuildLayout()
        {
            var mainContainer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = BG,
                Padding = new Padding(10)
            };
            mainContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200));
            mainContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            mainContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));

            // LEFT: Stats
            _leftPanel = CreateStyledPanel();
            BuildStatsPanel();
            mainContainer.Controls.Add(_leftPanel, 0, 0);

            // CENTER: Case
            _centerPanel = CreateStyledPanel();
            BuildCasePanel();
            mainContainer.Controls.Add(_centerPanel, 1, 0);

            // RIGHT: History
            _rightPanel = CreateStyledPanel();
            BuildHistoryPanel();
            mainContainer.Controls.Add(_rightPanel, 2, 0);

            this.Controls.Add(mainContainer);
        }

        private Panel CreateStyledPanel()
        {
            var p = new Panel
            {
                BackColor = PANEL,
                Margin = new Padding(5),
                Dock = DockStyle.Fill
            };
            p.Paint += (s, e) =>
            {
                var rect = new Rectangle(0, 0, p.Width - 1, p.Height - 1);
                e.Graphics.DrawRectangle(new Pen(BORDER, 1), rect);
            };
            return p;
        }

        private void BuildStatsPanel()
        {
            var title = SectionTitle("Статистика");
            title.Location = new Point(15, 15);
            _leftPanel.Controls.Add(title);

            _reputationBar = new StatBar("Репутация", GOLD) { Location = new Point(10, 50) };
            _trustBar = new StatBar("Доверие народа", GREEN) { Location = new Point(10, 110) };

            _moneyLabel = new Label
            {
                Text = "Казна: 1 000 монет",
                Font = new Font("Segoe UI", 9f),
                ForeColor = TEXT,
                AutoSize = false,
                Width = 170,
                Height = 40,
                Location = new Point(10, 170),
                TextAlign = ContentAlignment.MiddleLeft
            };

            _leftPanel.Controls.Add(_reputationBar);
            _leftPanel.Controls.Add(_trustBar);
            _leftPanel.Controls.Add(_moneyLabel);
        }

        private void BuildCasePanel()
        {
            _caseNumberLabel = new Label
            {
                Text = "Дело № 1",
                Font = new Font("Segoe UI", 9f),
                ForeColor = SUBTEXT,
                AutoSize = true,
                Location = new Point(20, 15)
            };

            _caseTitleLabel = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = GOLD,
                AutoSize = false,
                Width = 600,
                Height = 35,
                Location = new Point(20, 35)
            };

            var descTitle = SectionTitle("Описание");
            descTitle.Location = new Point(20, 80);

            _descriptionBox = new RichTextBox
            {
                ReadOnly = true,
                BackColor = Color.FromArgb(30, 30, 40),
                ForeColor = TEXT,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 10f),
                ScrollBars = RichTextBoxScrollBars.Vertical,
                Location = new Point(20, 100),
                Size = new Size(600, 100)
            };

            var evidTitle = SectionTitle("Улики");
            evidTitle.Location = new Point(20, 210);

            _evidencePanel = new Panel
            {
                Location = new Point(20, 230),
                Size = new Size(600, 140),
                AutoScroll = true,
                BackColor = Color.Transparent
            };

            var partTitle = SectionTitle("Участники");
            partTitle.Location = new Point(20, 380);

            _participantsPanel = new FlowLayoutPanel
            {
                Location = new Point(20, 400),
                Size = new Size(600, 50),
                BackColor = Color.Transparent,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true
            };

            var verdTitle = SectionTitle("Вынести вердикт");
            verdTitle.Location = new Point(20, 460);

            _verdictPanel = new Panel
            {
                Location = new Point(20, 485),
                Size = new Size(600, 160),
                BackColor = Color.Transparent
            };

            _centerPanel.Controls.AddRange(new Control[]
            {
                _caseNumberLabel, _caseTitleLabel,
                descTitle, _descriptionBox,
                evidTitle, _evidencePanel,
                partTitle, _participantsPanel,
                verdTitle, _verdictPanel
            });

            _centerPanel.Resize += (s, e) => ResizeCenterControls();
        }

        private void ResizeCenterControls()
        {
            int w = _centerPanel.Width - 40;
            if (w < 100) return;
            _caseTitleLabel.Width = w;
            _descriptionBox.Width = w;
            _evidencePanel.Width = w;
            _participantsPanel.Width = w;
            _verdictPanel.Width = w;
        }

        private void BuildHistoryPanel()
        {
            var title = SectionTitle("История решений");
            title.Location = new Point(15, 15);
            _rightPanel.Controls.Add(title);

            _historyList = new ListBox
            {
                BackColor = Color.FromArgb(22, 22, 30),
                ForeColor = SUBTEXT,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 8.5f),
                ItemHeight = 40,
                DrawMode = DrawMode.OwnerDrawFixed,
                Location = new Point(10, 40),
                Size = new Size(195, 600),
                ScrollAlwaysVisible = false
            };
            _historyList.DrawItem += HistoryList_DrawItem;
            _rightPanel.Controls.Add(_historyList);
            _rightPanel.Resize += (s, e) =>
            {
                _historyList.Width = _rightPanel.Width - 20;
                _historyList.Height = _rightPanel.Height - 50;
            };
        }

        private void HistoryList_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            e.DrawBackground();
            var text = _historyList.Items[e.Index].ToString();
            var brush = new SolidBrush(SUBTEXT);

            e.Graphics.DrawString(text,
                new Font("Segoe UI", 8f),
                brush,
                new RectangleF(e.Bounds.X + 5, e.Bounds.Y + 5, e.Bounds.Width - 10, e.Bounds.Height - 5));

            e.Graphics.DrawLine(new Pen(BORDER, 1),
                e.Bounds.Left, e.Bounds.Bottom - 1,
                e.Bounds.Right, e.Bounds.Bottom - 1);
        }

        private void BuildConsequencePopup()
        {
            _consequencePanel = new Panel
            {
                Size = new Size(500, 260),
                BackColor = Color.FromArgb(28, 28, 38),
                Visible = false
            };
            _consequencePanel.Paint += (s, e) =>
            {
                e.Graphics.DrawRectangle(new Pen(GOLD, 2), 1, 1, _consequencePanel.Width - 3, _consequencePanel.Height - 3);
            };

            var consequenceTitle = new Label
            {
                Text = "?  Последствия вашего решения",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = GOLD,
                AutoSize = true,
                Location = new Point(20, 20)
            };

            _consequenceLabel = new Label
            {
                Font = new Font("Segoe UI", 10f),
                ForeColor = TEXT,
                AutoSize = false,
                Size = new Size(460, 120),
                Location = new Point(20, 55),
                TextAlign = ContentAlignment.TopLeft
            };

            _nextCaseBtn = new Button
            {
                Text = "Следующее дело ?",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = BG,
                BackColor = GOLD,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(200, 40),
                Location = new Point(150, 195),
                Cursor = Cursors.Hand
            };
            _nextCaseBtn.FlatAppearance.BorderSize = 0;
            _nextCaseBtn.Click += NextCase_Click;

            _consequencePanel.Controls.AddRange(new Control[]
            {
                consequenceTitle, _consequenceLabel, _nextCaseBtn
            });

            this.Controls.Add(_consequencePanel);
            _consequencePanel.BringToFront();
            this.Resize += (s, e) => CenterPopup();
        }

        private void CenterPopup()
        {
            if (_consequencePanel == null) return;
            _consequencePanel.Location = new Point(
                (this.ClientSize.Width - _consequencePanel.Width) / 2,
                (this.ClientSize.Height - _consequencePanel.Height) / 2
            );
        }

        private void ShowCurrentCase()
        {
            if (_currentCaseIndex >= _cases.Count)
            {
                ShowGameOver();
                return;
            }

            var c = _cases[_currentCaseIndex];

            _caseNumberLabel.Text = $"Дело № {c.Id}  из  {_cases.Count}";
            _caseTitleLabel.Text = c.Title;
            _descriptionBox.Text = c.Description;

            // Evidences
            _evidencePanel.Controls.Clear();
            int ey = 0;
            foreach (var ev in c.Evidences)
            {
                var evLabel = new Label
                {
                    Text = $"?  {ev.Text}",
                    Font = new Font("Segoe UI", 9.5f),
                    ForeColor = TEXT,
                    AutoSize = false,
                    Width = _evidencePanel.Width - 10,
                    Height = 36,
                    Location = new Point(0, ey),
                    TextAlign = ContentAlignment.MiddleLeft
                };
                _evidencePanel.Controls.Add(evLabel);
                ey += 38;
            }

            // Participants
            _participantsPanel.Controls.Clear();
            foreach (var p in c.Participants)
            {
                var chip = new Label
                {
                    Text = $"{p.Name}  [{p.Role}]",
                    Font = new Font("Segoe UI", 8.5f),
                    ForeColor = SUBTEXT,
                    AutoSize = true,
                    Padding = new Padding(6, 3, 6, 3),
                    Margin = new Padding(0, 0, 8, 0),
                    BackColor = Color.FromArgb(35, 35, 48)
                };
                _participantsPanel.Controls.Add(chip);
            }

            // Verdicts
            _verdictPanel.Controls.Clear();
            int vx = 0;
            foreach (var v in c.Verdicts)
            {
                var btn = CreateVerdictButton(v, vx);
                _verdictPanel.Controls.Add(btn);
                vx += btn.Width + 10;
            }

            UpdateStats();
        }

        private Button CreateVerdictButton(Verdict verdict, int x)
        {
            var btn = new Button
            {
                Text = verdict.Text,
                Font = new Font("Segoe UI", 9f),
                ForeColor = TEXT,
                BackColor = Color.FromArgb(35, 35, 48),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(185, 55),
                Location = new Point(x, 0),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand,
                Tag = verdict
            };
            btn.FlatAppearance.BorderColor = BORDER;
            btn.FlatAppearance.BorderSize = 1;
            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(50, 50, 68);
                btn.FlatAppearance.BorderColor = GOLD;
            };
            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(35, 35, 48);
                btn.FlatAppearance.BorderColor = BORDER;
            };
            btn.Click += VerdictButton_Click;
            return btn;
        }

        private void VerdictButton_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            var verdict = (Verdict)btn.Tag;
            var currentCase = _cases[_currentCaseIndex];

            _world.Apply(verdict, currentCase.Title);
            currentCase.IsCompleted = true;

            // Show consequences
            string changeText = BuildChangeText(verdict);
            _consequenceLabel.Text = $"{verdict.Consequence}\n\n{changeText}";
            CenterPopup();
            _consequencePanel.Visible = true;
            _consequencePanel.BringToFront();

            // Update history
            _historyList.Items.Insert(0, $"День {_world.Day - 1}\n{currentCase.Title}\n? {verdict.Text}");

            UpdateStats();
        }

        private string BuildChangeText(Verdict v)
        {
            var parts = new List<string>();
            if (v.ReputationChange != 0)
                parts.Add($"Репутация {FormatChange(v.ReputationChange)}");
            if (v.TrustChange != 0)
                parts.Add($"Доверие {FormatChange(v.TrustChange)}");
            if (v.MoneyChange != 0)
                parts.Add($"Казна {FormatChange(v.MoneyChange)} монет");
            return string.Join("   |   ", parts);
        }

        private string FormatChange(int val) => val > 0 ? $"+{val}" : $"{val}";

        private void NextCase_Click(object sender, EventArgs e)
        {
            _consequencePanel.Visible = false;
            _currentCaseIndex++;
            ShowCurrentCase();
        }

        private void UpdateStats()
        {
            _reputationBar.Value = _world.Reputation;
            _trustBar.Value = _world.PeoplesTrust;
            _moneyLabel.Text = $"Казна:  {_world.Money:N0} монет";
            _dayLabel.Text = $"День  {_world.Day}";
            _reputationTitleLabel.Text = _world.GetReputationTitle();
        }

        private void ShowGameOver()
        {
            _verdictPanel.Controls.Clear();
            _caseTitleLabel.Text = "Все дела рассмотрены";
            _descriptionBox.Text = $"Вы рассмотрели все {_cases.Count} дел.\n\n" +
                $"Итоговая репутация: {_world.Reputation}/100\n" +
                $"Доверие народа: {_world.PeoplesTrust}/100\n" +
                $"Казна: {_world.Money:N0} монет\n\n" +
                $"Ваш титул: {_world.GetReputationTitle()}";
            _evidencePanel.Controls.Clear();
            _participantsPanel.Controls.Clear();
        }

        private Label SectionTitle(string text) => new Label
        {
            Text = text.ToUpper(),
            Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
            ForeColor = SUBTEXT,
            AutoSize = true,
            Padding = new Padding(0, 0, 0, 4)
        };

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }

    // ??? StatBar custom control ???????????????????????????????????????????????
    public class StatBar : Control
    {
        public string Label { get; set; }
        public Color BarColor { get; set; }
        private int _value = 50;
        public int Value
        {
            get => _value;
            set { _value = Math.Max(0, Math.Min(100, value)); Invalidate(); }
        }

        private readonly Color SUBTEXT = Color.FromArgb(130, 125, 110);
        private readonly Color TEXT = Color.FromArgb(220, 215, 200);

        public StatBar(string label, Color color)
        {
            Label = label;
            BarColor = color;
            Size = new Size(175, 55);
            BackColor = Color.FromArgb(26, 26, 35);  // Используем цвет панели
            DoubleBuffered = true;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Label
            g.DrawString(Label, new Font("Segoe UI", 8f), new SolidBrush(SUBTEXT), 0, 0);

            // Value
            g.DrawString($"{_value}/100", new Font("Segoe UI", 8f, FontStyle.Bold),
                new SolidBrush(TEXT), Width - 45, 0);

            // Track
            var track = new Rectangle(0, 20, Width - 5, 8);
            g.FillRectangle(new SolidBrush(Color.FromArgb(40, 40, 55)), track);

            // Bar
            int barW = (int)((Width - 5) * (_value / 100f));
            if (barW > 2)
            {
                var bar = new Rectangle(0, 20, barW, 8);
                using var brush = new LinearGradientBrush(bar, BarColor,
                    Color.FromArgb(BarColor.R / 2, BarColor.G / 2, BarColor.B / 2),
                    LinearGradientMode.Horizontal);
                g.FillRectangle(brush, bar);
            }
        }
    }
}