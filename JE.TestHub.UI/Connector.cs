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

        private List<(int, int)> connections = new List<(int, int)>();   //List of paired circles
        private int dotSize = 10;
        private int selectedDot = -1;
        private int selectedConnector = -1;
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
            KeyUp += Connector_KeyUp;
        }

        private void Connector_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            e.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

            //Draw Connecting Lines
            for (int i = 0; i < connections.Count; i++)
            {
                var connection = connections[i];

                Point a = circleCoords[connection.Item1];
                Point b = circleCoords[connection.Item2];

                using (Pen pen = new Pen(
                    i == selectedConnector ? Color.Red : Color.Black, 2))
                {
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
                if (ModifierKeys == Keys.Shift && selectedDot >= 0)
                {
                    AddConnection(selectedDot, clickedDot);

                    selectedDot = clickedDot;
                    selectedConnector = -1;
                    draggedDot = -1;
                }
                else
                {
                    selectedDot = clickedDot;
                    selectedConnector = -1;

                    draggedDot = clickedDot;

                    dragOffset = new Point(
                        e.X - circleCoords[clickedDot].X,
                        e.Y - circleCoords[clickedDot].Y
                    );
                }
            }
            else
            {
                int clickedConnection = FindConnection(e.Location);

                if (clickedConnection >= 0)
                {
                    selectedDot = -1;
                    draggedDot = -1;
                    selectedConnector = clickedConnection;
                }
                else
                {
                    selectedConnector = -1;
                    draggedDot = -1;
                }
            }

            Invalidate();
        }
        private void Connector_MouseDoubleClick(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            int clickedConnection = FindConnection(e.Location);

            // Split selected connection
            if (clickedConnection >= 0 &&
                clickedConnection == selectedConnector)
            {
                var connection = connections[clickedConnection];

                Point a = circleCoords[connection.Item1];
                Point b = circleCoords[connection.Item2];

                // Calculate midpoint
                Point midpoint = new Point(
                    (a.X + b.X) / 2,
                    (a.Y + b.Y) / 2
                );

                // Remove original connection
                connections.RemoveAt(clickedConnection);

                // Create new dot
                circleCoords.Add(midpoint);

                int newDot = circleCoords.Count - 1;

                // Connect original endpoints to new dot
                AddConnection(connection.Item1, newDot);
                AddConnection(newDot, connection.Item2);

                selectedConnector = -1;
                selectedDot = newDot;
            }
            else
            {
                int clickedDot = FindDot(e.Location);

                if (clickedDot >= 0)
                {
                    if (selectedDot >= 0 && selectedDot != clickedDot)
                    {
                        AddConnection(selectedDot, clickedDot);
                    }

                    selectedDot = clickedDot;
                    selectedConnector = -1;
                }
                else if (clickedConnection < 0)
                {
                    circleCoords.Add(e.Location);

                    int newDot = circleCoords.Count - 1;

                    if (selectedDot >= 0)
                    {
                        AddConnection(selectedDot, newDot);
                    }

                    selectedDot = newDot;
                    selectedConnector = -1;
                }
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

            newY = Math.Max(dotSize, Math.Min(newY, ClientSize.Height - dotSize));

            circleCoords[draggedDot] = new Point(newX, newY);

            Invalidate();
        }

        private void Connector_MouseUp(object? sender, MouseEventArgs e)
        {
            draggedDot = -1;
        }

        private void Connector_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                selectedDot = -1;
                selectedConnector = -1;
                e.SuppressKeyPress = true;

                Invalidate();
            }

            if (e.KeyCode == Keys.Delete)
            {
                // Delete selected dot
                if (selectedDot >= 0)
                {
                    circleCoords.RemoveAt(selectedDot);

                    connections.RemoveAll(
                        c => c.Item1 == selectedDot || c.Item2 == selectedDot
                    );

                    connections = connections.Select(c => (
                        c.Item1 > selectedDot ? c.Item1 - 1 : c.Item1,
                        c.Item2 > selectedDot ? c.Item2 - 1 : c.Item2
                    )).ToList();

                    selectedDot = -1;
                }

                // Delete selected connection
                else if (selectedConnector >= 0)
                {
                    connections.RemoveAt(selectedConnector);

                    selectedConnector = -1;
                }

                draggedDot = -1;
                Invalidate();
            }
        }

        private void Connector_KeyUp(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.ControlKey)
            {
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

        private int FindConnection(Point mouse)
        {
            for (int i = connections.Count - 1; i >= 0; i--)
            {
                var connection = connections[i];

                Point a = circleCoords[connection.Item1];
                Point b = circleCoords[connection.Item2];

                double dx = b.X - a.X;
                double dy = b.Y - a.Y;

                double lengthSquared = dx * dx + dy * dy;

                if (lengthSquared == 0)
                    continue;

                double t = ((mouse.X - a.X) * dx +
                            (mouse.Y - a.Y) * dy) / lengthSquared;

                t = Math.Max(0, Math.Min(1, t));

                double closestX = a.X + t * dx;
                double closestY = a.Y + t * dy;

                double distanceX = mouse.X - closestX;
                double distanceY = mouse.Y - closestY;

                double distance = Math.Sqrt(
                    distanceX * distanceX + distanceY * distanceY);

                //Clickable Tolerance
                if (distance <= 6)
                    return i;
            }

            return -1;
        }

        private void Connector_Load(object sender, EventArgs e)
        {

        }
    }
}
