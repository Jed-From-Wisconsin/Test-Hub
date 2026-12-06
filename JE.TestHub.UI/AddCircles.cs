using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.Text;
using System.Windows.Forms;

namespace JE.TestHub.UI
{
    public partial class AddCircles : Form
    {
        private List<Point> circle = new List<Point>();

        private int dotSize = 10;
        private int selectedDot = -1;
        private bool isDragging = false;
        private Point dragOffset;
        public AddCircles()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.ClientSize = new Size(500, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            this.MouseDown += AddCircles_MouseDown;
            this.MouseMove += AddCircles_MouseMove;
            this.MouseUp += AddCircles_MouseUp;
            this.Paint += AddCircles_Paint;

            this.KeyPreview = true;
            this.KeyDown += AddCircles_KeyDown;
        }

        private void AddCircles_Load(object sender, EventArgs e)
        {

        }

        private void AddCircles_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            //Draw the dots
            for (int i = 0; i < circle.Count; i++)
            {
                Point p = circle[i];

                Brush brush = (i == selectedDot) ? Brushes.Red : Brushes.Black;

                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                e.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

                e.Graphics.FillEllipse(brush, p.X - dotSize, p.Y - dotSize, dotSize * 2, dotSize * 2);
            }

        }

        private void AddCircles_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            selectedDot = FindDot(e.Location);

            if (selectedDot >= 0)
            {
                isDragging = true;

                dragOffset = new Point(e.X - circle[selectedDot].X, e.Y - circle[selectedDot].Y);
            }
            else
            {
                circle.Add(e.Location);

                selectedDot = circle.Count - 1;
            }

            this.Invalidate();

        }

        private void AddCircles_MouseMove(object? sender, MouseEventArgs e)
        {
            if (isDragging && selectedDot >= 0)
            {
                //Keep dot inside form
                int newX = e.X - dragOffset.X;
                int newY = e.Y - dragOffset.Y;

                newX = Math.Max(0, Math.Min(newX, this.ClientSize.Width - dotSize));
                newY = Math.Max(0, Math.Min(newY, this.ClientSize.Height - dotSize));

                circle[selectedDot] = new Point(newX, newY);
                this.Invalidate();
            }
        }

        private void AddCircles_MouseUp(object? sender, MouseEventArgs e)
        {
            isDragging = false;
        }

        private int FindDot(Point mouse)
        {
            for (int i = circle.Count - 1; i >= 0; i--)
            {
                double dx = mouse.X - circle[i].X;
                double dy = mouse.Y - circle[i].Y;

                double distance = Math.Sqrt(dx * dx + dy * dy);

                if (distance <= dotSize)
                    return i;
            }
            return -1;
        }
        private void AddCircles_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && selectedDot >= 0)
            {
                circle.RemoveAt(selectedDot);

                selectedDot = -1;
                isDragging = false;

                this.Invalidate();
            }
        }
    }
}
