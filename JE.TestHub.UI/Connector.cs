using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;

namespace JE.TestHub.UI
{
    public partial class Connector : Form
    {
        private Rectangle? squareLocation = null;
        private Point? firstCircle = null;
        private Point? secondCircle = null;

        private const int DotSize = 20;
        private const int SquareSize = 100;
        public Connector()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            this.ClientSize = new Size(500, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            this.MouseClick += Connector_MouseClick;
            this.MouseDoubleClick += Connector_MouseDoubleClick;
            this.Paint += Connector_Paint;
        }

        private void Connector_MouseClick(object? sender, MouseEventArgs e)
        {
            squareLocation = new Rectangle(
                e.X - SquareSize / 2,
                e.Y - SquareSize / 2,
                SquareSize,
                SquareSize);

            this.Invalidate();
        }

        private void Connector_MouseDoubleClick(object? sender, MouseEventArgs e)
        {
            if (firstCircle == null)
                firstCircle = e.Location;
            else if (secondCircle == null)
                secondCircle = e.Location;

            squareLocation = null;

            this.Invalidate();
        }

        private void Connector_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode =
    System.Drawing.Drawing2D.SmoothingMode.HighQuality;

            e.Graphics.PixelOffsetMode =
                System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

            if (firstCircle.HasValue)
            {
                e.Graphics.FillEllipse(
                    Brushes.Black,
                    firstCircle.Value.X - DotSize / 2,
                    firstCircle.Value.Y - DotSize / 2,
                    DotSize,
                    DotSize);
            }

            if (secondCircle.HasValue)
            {
                e.Graphics.FillEllipse(
                    Brushes.Black,
                    secondCircle.Value.X - DotSize / 2,
                    secondCircle.Value.Y - DotSize / 2,
                    DotSize,
                    DotSize);
            }

            if (firstCircle.HasValue && secondCircle.HasValue)
            {
                e.Graphics.DrawLine(
                    Pens.Red,
                    firstCircle.Value,
                    secondCircle.Value);
            }

            if (squareLocation.HasValue)
            {
                e.Graphics.DrawRectangle(
                    Pens.Black,
                    squareLocation.Value);
            }
        }
    }
}
