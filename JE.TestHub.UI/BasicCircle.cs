using System; //Basic C# Functionality
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing; //Allows drawing shapes, colors, points, and sizes
using System.Text;
using System.Windows.Forms; //Creates windows, handling events, and building interfaces

namespace JE.TestHub.UI
{
    public partial class BasicCircle : Form
    {
        public BasicCircle()
        {
            InitializeComponent();

            //Form size and position
            this.ClientSize = new Size(500, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void BasicCircle_Load(object sender, EventArgs e)
        {
            
        }

        private void BasicCircle_Paint(object sender, PaintEventArgs e)
        {
            //Smooth circle
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            e.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

            //Calculate center of form
            int centerX = this.ClientSize.Width / 2;
            int centerY = this.ClientSize.Height / 2;

            int dotSize = 100;

            //Draw circle with previous varaiables
            e.Graphics.FillEllipse(Brushes.Black, centerX - dotSize / 2, centerY - dotSize / 2, dotSize, dotSize);
        }
    }
}
