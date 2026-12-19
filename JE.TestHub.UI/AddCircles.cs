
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
        // Store several dot coordinates
        private List<Point> circleCoords = new List<Point>();

        private int dotSize = 10;

        private int? dotLimit = null;
        private int selectedDot = -1;
        private bool isDragging = false;
        private Point dragOffset;

        public AddCircles()
        {
            InitializeComponent();

            // Set up form
            this.DoubleBuffered = true; // Keep movement smooth
            this.ClientSize = new Size(500, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Mouse controls
            this.MouseDown += AddCircles_MouseDown;
            this.MouseMove += AddCircles_MouseMove;
            this.MouseUp += AddCircles_MouseUp;
            this.Paint += AddCircles_Paint;

            // Keyboard controls
            this.KeyPreview = true;
            this.KeyDown += AddCircles_KeyDown;

            // Textbox events
            txtDotLimit.KeyDown += txtDotLimit_KeyDown;
            txtDotLimit.Leave += txtDotLimit_Leave;

            // Initialize labels and display them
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

            // For every coordinate stored in circleCoords, draw a circle
            for (int i = 0; i < circleCoords.Count; i++)
            {
                // Retrieve coordinates of a point on the list and temporarily assign it to p
                Point p = circleCoords[i];

                // If i is the selected dot, it is red. If not, it is black
                Brush brush = (i == selectedDot) ? Brushes.Red : Brushes.Black;

                // Draw the circle where needed
                e.Graphics.FillEllipse(brush, p.X - dotSize, p.Y - dotSize, dotSize * 2, dotSize * 2);
            }
        }

        private void AddCircles_MouseDown(object? sender, MouseEventArgs e)
        {
            // Do nothing if a mouse button that wasn't the left click was pressed
            if (e.Button != MouseButtons.Left)
                return;

            // Remove focus from textbox
            this.ActiveControl = null;

            // Check if an existing dot was clicked using FindDot method
            selectedDot = FindDot(e.Location);

            // If existing circle was clicked, selected dot has a value
            if (selectedDot >= 0)
            {
                isDragging = true;

                // Remember where inside the dot was clicked
                dragOffset = new Point(e.X - circleCoords[selectedDot].X, e.Y - circleCoords[selectedDot].Y);
            }
            else // The spot the user clicked has no circle - ie, a blank space
            {
                // If there is a number registered to dotLimit, AND circleCoords is equal or greater than its number, "return" here
                // If neither is true, this can
                if (dotLimit.HasValue && circleCoords.Count >= dotLimit.Value)
                {
                    return;
                }

                // Add coordinates to the circleCoords list using location of the mouse
                circleCoords.Add(e.Location);

                // Automatically select new circle that was added
                selectedDot = circleCoords.Count - 1;
            }

            // Run code in UpdateDotLabels, thus updating labels
            UpdateDotLabels();
            this.Invalidate();
        }

        private void AddCircles_MouseMove(object? sender, MouseEventArgs e)
        {
            if (isDragging && selectedDot >= 0)
            {
                // Preserve original position of cursor relative to the circle
                int newX = e.X - dragOffset.X;
                int newY = e.Y - dragOffset.Y;

                // Keep dot inside form
                newX = Math.Max(dotSize, Math.Min(newX, this.ClientSize.Width - dotSize));
                newY = Math.Max(dotSize, Math.Min(newY, this.ClientSize.Height - dotSize));

                circleCoords[selectedDot] = new Point(newX, newY); //
                this.Invalidate();
            }
        }

        private void AddCircles_MouseUp(object? sender, MouseEventArgs e)
        {
            isDragging = false;
        }

        private int FindDot(Point mouse)
        {
            // Check for dot by matching mouse position with dot coordinates in the list

            // This subtracts to work from the last circle and loop backward, prioritizing circles on top
            for (int i = circleCoords.Count - 1; i >= 0; i--)
            {
                // Calculate horizontal and vertical distance between mouse cursor and center of the circle
                double dx = mouse.X - circleCoords[i].X;
                double dy = mouse.Y - circleCoords[i].Y;

                // Calculate actual distance
                double distance = Math.Sqrt(dx * dx + dy * dy);

                // If inside, return the index
                if (distance <= dotSize)
                    return i;
            }

            // Otherwise, return nothing as the user clicked empty space
            return -1;
        }

        private void AddCircles_KeyDown(object? sender, KeyEventArgs e)
        {
            // If delete was clicked and a dot was selected
            if (e.KeyCode == Keys.Delete && selectedDot >= 0)
            {
                // Find dot under mouse cursor and remove it
                circleCoords.RemoveAt(selectedDot);

                // Remove selected dot and tell program nothing is dragging
                selectedDot = -1;
                isDragging = false;

                UpdateDotLabels();
                this.Invalidate();
            }
        }

        private void UpdateDotLabels()
        {
            lblDotCount.Text = $"Dot Count: {circleCoords.Count}";

            // If a limit exists, display it. Otherwise, it's unlimited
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

                // Prevents unneeded keypress behavior
                e.SuppressKeyPress = true;

                // Remove focus from textbox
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
            // Attempt to parse textbox string into integer
            if (int.TryParse(txtDotLimit.Text, out int limit) && limit >= 0)
            {
                dotLimit = limit;

                // If the count of circleCoords on the list exceeds the dotLimit, remove them one by one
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
