using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace JE.TestHub.UI
{
    public partial class Connector : Form
    {
        private List<Point> circleCoords = new List<Point>();
        //List of paired circles
        private List<(int, int)> connections = new List<(int, int)>();
        private int dotSize = 10;
        private int selectedDot = -1;
        private int draggedDot = -1;
        private Point dragOffset;
        public Connector()
        {
            InitializeComponent();

            DoubleBuffered = true;

            //Set up window
            ClientSize = new Size(500, 500);
            StartPosition = FormStartPosition.CenterScreen;

            MouseDown += Connector_MouseDown;
            MouseDoubleClick += Connector_MouseDoubleClick;
            MouseMove += Connector_MouseMove;
            MouseUp += Connector_MouseUp;

            Paint += Connector_Paint;

            KeyPreview = true;
            KeyDown += Connector_KeyDown;
        }

        private void Connector_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            e.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

            //Draw Connecting Lines
            using (Pen pen = new Pen(Color.Black, 2))
            {
                foreach (var connection in connections)
                {
                    Point a = circleCoords[connection.Item1];
                    Point b = circleCoords[connection.Item2];

                    g.DrawLine(pen, a, b);
                }
            }

            //Draw Circles
            for (int i = 0; i < circleCoords.Count; i++)
            {
                Point p = circleCoords[i];

                Brush brush = (i == selectedDot) ? Brushes.Red : Brushes.Black;

                g.FillEllipse(brush, p.X - dotSize, p.Y - dotSize, dotSize * 2, dotSize * 2);
            }
        
        }

        private void Connector_MouseDown(object? sender, MouseEventArgs e)
        {
            int clickedDot = FindDot(e.Location);

            if (clickedDot >= 0)
            {
                selectedDot = clickedDot;
                
                draggedDot = clickedDot;

                dragOffset = new Point(
                    e.X - circleCoords[clickedDot].X,
                    e.Y - circleCoords[clickedDot].Y
                );
            }

            Invalidate();
        }
        
        private void Connector_MouseDoubleClick(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            int clickedDot = FindDot(e.Location);

            if (clickedDot >= 0)
            {
                if (selectedDot >= 0 && selectedDot != clickedDot)
                {
                    AddConnection(selectedDot, clickedDot);
                }

                selectedDot = clickedDot;
            }
            else
            {
                circleCoords.Add(e.Location);

                int newDot = circleCoords.Count - 1;

                if (selectedDot >= 0)
                {
                    AddConnection(selectedDot, newDot);
                }

                selectedDot = newDot;
            }

            draggedDot = -1;
            Invalidate();
        }

        private void Connector_MouseMove(object? sender, MouseEventArgs e)
        {
            if (draggedDot < 0)
                return;

            int newX = e.X - dragOffset.X;
            int newY = e.Y - dragOffset.Y;

            // Keep circle inside form
            newX = Math.Max(dotSize, Math.Min(newX, ClientSize.Width - dotSize));

            newY = Math.Max(dotSize,Math.Min(newY, ClientSize.Height - dotSize));

            circleCoords[draggedDot] = new Point(newX, newY);

            Invalidate();
        }

        private void Connector_MouseUp(object? sender, MouseEventArgs e)
        {
            draggedDot = -1;
        }

        private void Connector_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && selectedDot >= 0)
            {
                circleCoords.RemoveAt(selectedDot);

                // Remove connections involving deleted circle
                connections.RemoveAll(
                    c => c.Item1 == selectedDot ||c.Item2 == selectedDot
                );

                // Adjust remaining connection indices
                connections = connections.Select(c => (c.Item1 > selectedDot ? c.Item1 - 1 : c.Item1,c.Item2 > selectedDot ? c.Item2 - 1 : c.Item2)).ToList();

                selectedDot = -1;
                draggedDot = -1;

                Invalidate();
            }
        }

        private int FindDot(Point mouse)
        {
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

        private void AddConnection(int a, int b)
        {
            if (a == b)
                return;

            //Prevent duplicate connections
            bool exists = connections.Any(c => (c.Item1 == a && c.Item2 == b) || (c.Item1 == b && c.Item2 == a));

            if (!exists)
            {
                connections.Add((a, b));
            }    

        }

    }
}
