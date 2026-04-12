using _222Gravity_Bird_Inverse_Flight.Controllers;

namespace _222Gravity_Bird_Inverse_Flight
{
    public partial class Form1 : Form
    {
        private MainController _controller;

        public Form1()
        {
            InitializeComponent();

            this.ClientSize = new Size(1000, 600);

            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            _controller = new MainController(this);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}