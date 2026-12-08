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
        private List<Point> circleCoords = new List<Point>();

        private int dotSize = 10;

        private int? dotLimit = null;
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

            txtDotLimit.KeyDown += txtDotLimit_KeyDown;
            txtDotLimit.Leave += txtDotLimit_Leave;
            txtDotLimit.KeyDown -= txtDotLimit_KeyDown;
            txtDotLimit.KeyDown += txtDotLimit_KeyDown;

            UpdateDotLabels();
        }

        private void AddCircles_Load(object sender, EventArgs e)
        {

        }

        private void AddCircles_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            e.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

            //Draw the dots
            for (int i = 0; i < circleCoords.Count; i++)
            {
                Point p = circleCoords[i];

                Brush brush = (i == selectedDot) ? Brushes.Red : Brushes.Black;

                e.Graphics.FillEllipse(brush, p.X - dotSize, p.Y - dotSize, dotSize * 2, dotSize * 2);
            }

        }

        private void AddCircles_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            //Remove focus from textbox
            this.ActiveControl = null;

            selectedDot = FindDot(e.Location);

            if (selectedDot >= 0)
            {
                isDragging = true;

                //Remember where inside the dot was clicked
                dragOffset = new Point(e.X - circleCoords[selectedDot].X, e.Y - circleCoords[selectedDot].Y);
            }
            else
            {
                //Enforce dot limit
                if (dotLimit.HasValue && circleCoords.Count >= dotLimit.Value)
                {
                    return;
                }

                circleCoords.Add(e.Location);

                selectedDot = circleCoords.Count - 1;
            }

            UpdateDotLabels();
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

                circleCoords[selectedDot] = new Point(newX, newY);
                this.Invalidate();
            }
        }

        private void AddCircles_MouseUp(object? sender, MouseEventArgs e)
        {
            isDragging = false;
        }

        private int FindDot(Point mouse)
        {
            //Check for dot by matching mousr position with dot coordinates in the list
            for (int i = circleCoords.Count - 1; i >= 0; i--)
            {
                double dx = mouse.X - circleCoords[i].X;
                double dy = mouse.Y - circleCoords[i].Y;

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
                //Find dot under mouse cursor and remove it
                circleCoords.RemoveAt(selectedDot);

                selectedDot = -1;
                isDragging = false;

                UpdateDotLabels();
                this.Invalidate();
            }
        }

        private void UpdateDotLabels()
        {
            lblDotCount.Text = $"Dot Count: {circleCoords.Count}";

            lblDotLimit.Text = dotLimit.HasValue ? $"Dot Limit: {dotLimit}" : "Dot Limit = Unlimited";
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            UpdateDotLimit();
        }

        private void txtDotLimit_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                UpdateDotLimit();

                e.Handled = true;
                e.SuppressKeyPress = true;

                this.ActiveControl = null;
            }
        }

        private void txtDotLimit_Leave(object? sender, EventArgs e)
        {
            // Deselect highlighted text
            txtDotLimit.SelectionLength = 0;
        }

        private void UpdateDotLimit()
        {
            if (int.TryParse(txtDotLimit.Text, out int limit) && limit >= 0)
            {
                dotLimit = limit;

                //Remove excess dots if new limit is less than current count
                while (circleCoords.Count > dotLimit.Value)
                {
                    circleCoords.RemoveAt(circleCoords.Count - 1);
                }

                selectedDot = -1;
                isDragging = false;
            }
            else
            {
                dotLimit = null;
            }

            UpdateDotLabels();
            this.Invalidate();
        }

    }
}
