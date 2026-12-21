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
        private List<(int, int)> connections = new List<(int, int)>();
        private int dotSize = 10;
        private int selectedDot = -1;
        private int selectedConnector = -1;
        private int connectionStartDot = -1;
        private int draggedDot = -1;
        private Point dragOffset;
        private bool isSpacePressed;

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
            Graphics g = e.Graphics; //Establish drawing tool

            //Improve graphical quality
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            e.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

            //Connect dogs
            for (int i = 0; i < connections.Count; i++) //For every connection in the list, run a loop
            {
                var connection = connections[i]; //Retrieve Connection

                //Assign circleCoords as a 'point' to determine where the line goes
                //Note that 'Item' is a C# Default, and not user created
                Point a = circleCoords[connection.Item1];
                Point b = circleCoords[connection.Item2];

                //Draw the lines using Pen object
                //using "disposes" the Pen object when its code finishes
                using (Pen pen = new Pen(i == selectedConnector ? Color.Red : Color.Black, 2)) //If connector is selected, it's red. Otherwise, it's black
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
            int clickedDot = FindDot(e.Location); //Use method to check if a dot was clicked- return integer given to dot and assign it to an int

            //If a dot was clicked
            if (clickedDot >= 0)
            {
                connectionStartDot = clickedDot;

                if (ModifierKeys == Keys.Shift && selectedDot >= 0) //Check if shift key held and at least one dot selected
                {
                    AddConnection(selectedDot, clickedDot); //Call method that adds connection, passing selectedDot and clickedDot values

                    //Update selection and interaction states
                    selectedDot = clickedDot;
                    selectedConnector = -1;
                    draggedDot = -1;
                }
                else //If no key held or no dot selected
                {
                    selectedDot = clickedDot; //Select the clicked dot
                    selectedConnector = -1; //Deselect currently selected dot
                    draggedDot = clickedDot; //Mark currently clicked dot as being dragged

                    //Distance between mouse's position and circle center
                    dragOffset = new Point(
                        e.X - circleCoords[clickedDot].X,
                        e.Y - circleCoords[clickedDot].Y);
                }
            }
            else //If no dot clicked, check if a connected line was selected
            {
                int clickedConnection = FindConnection(e.Location); //Trigger method to find connectors, passing mouse coordinates, then assign it to the int

                if (clickedConnection >= 0) //If a connection was clicked
                {
                    selectedDot = -1;
                    connectionStartDot = -1;
                    draggedDot = -1;
                    selectedConnector = clickedConnection; //Assign it to selectedConnector
                }
                else //If nothing clicked
                {
                    // Deselect the visible selection while retaining the connection start dot.
                    selectedDot = -1;
                    selectedConnector = -1;
                    draggedDot = -1;
                }
            }

            Invalidate(); //Redraw form
        }

        private void Connector_MouseDoubleClick(object? sender, MouseEventArgs e)
        {
            //If a button on the mouse was clicked that isn't the left button, do nothing
            if (e.Button != MouseButtons.Left)
                return;

            int clickedConnection = FindConnection(e.Location); //Call method that finds connection, passing the int of that connection

            // Split selected connection
            if (clickedConnection >= 0 && clickedConnection == selectedConnector) //If a connection was clicked, and an already-selected connection was clicked
            {
                var connection = connections[clickedConnection]; //Retrieve connection from the Connection list

                //Assign circleCoords as a 'point' to determine where the line goes
                Point a = circleCoords[connection.Item1];
                Point b = circleCoords[connection.Item2];
                // Calculate midpoint of the connection
                Point midpoint = new Point((a.X + b.X) / 2, (a.Y + b.Y) / 2);

                // Remove original connection
                connections.RemoveAt(clickedConnection);

                // Create new dot using coordinates assigned to midpoint
                circleCoords.Add(midpoint);

                int newDot = circleCoords.Count - 1; //Create int to store index of new dot

                // Connect original endpoints to new dot
                AddConnection(connection.Item1, newDot); //Connect original first dot to new dot
                AddConnection(newDot, connection.Item2); //Connect new dot to original second dot

                selectedConnector = -1;
                selectedDot = isSpacePressed ? -1 : newDot;
                connectionStartDot = newDot;
            }
            else //If a dot was double clicked
            {
                int clickedDot = FindDot(e.Location); //Pass mouse locaion to method

                if (clickedDot >= 0) //If a dot was clicked
                {
                    if (selectedDot >= 0 && selectedDot != clickedDot) //If the dot wasn't the same dot already selected
                    {
                        AddConnection(selectedDot, clickedDot); //Create a connection between selectedDot and clickedDot
                    }

                    //Select clickedDot and deselect connector
                    selectedDot = clickedDot;
                    selectedConnector = -1;
                }
                else if (clickedConnection < 0) //If empty space was clicked
                {
                    circleCoords.Add(e.Location); //Create new dot at mouse's location, add coordinates to the list
                    int newDot = circleCoords.Count - 1; //Retrieve index of newly created dot

                    if (connectionStartDot >= 0) //If another dot already selected
                    {
                        AddConnection(connectionStartDot, newDot); //Create a connection from the old dot to the new dot
                    }

                    //Select new dot, deselect any connection
                    selectedDot = isSpacePressed ? -1 : newDot;
                    connectionStartDot = newDot;
                    selectedConnector = -1;
                }
            }

            draggedDot = -1; //Make sure no dot is being dragged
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
            if (e.KeyCode == Keys.Space) //If user presses spacebar
            {
                //Deselect dots and connector
                isSpacePressed = true;
                selectedDot = -1;
                connectionStartDot = -1;
                selectedConnector = -1;
                e.SuppressKeyPress = true; //Prevent sounds and whatnot

                Invalidate();
            }

            if (e.KeyCode == Keys.Delete) //If user presses delete
            {
                // Delete selected dot
                if (selectedDot >= 0) //If dot was selected
                {
                    circleCoords.RemoveAt(selectedDot); //Remove the dot that was selected from the list

                    connections.RemoveAll(c => c.Item1 == selectedDot || c.Item2 == selectedDot); //Remove all connections in the list that were attached to the deleted dot
                    /*Go through every connection and make a new version of it
                    If the first dot's index is greater than the deleted dot's index, subtract one from it
                    Otherwise, it will be left unchanged
                    Logic applied to second dot */
                    connections = connections.Select(c => (
                        c.Item1 > selectedDot ? c.Item1 - 1 : c.Item1,
                        c.Item2 > selectedDot ? c.Item2 - 1 : c.Item2)).ToList();
                    connectionStartDot = connectionStartDot == selectedDot
                        ? -1
                        : connectionStartDot > selectedDot ? connectionStartDot - 1 : connectionStartDot;
                    selectedDot = -1;
                }

                else if (selectedConnector >= 0) //If no dot was selected, but a connection was
                {
                    connections.RemoveAt(selectedConnector); //Remove that connection from the connections list

                    selectedConnector = -1;
                }

                draggedDot = -1;
                Invalidate();
            }
        }

        private void Connector_KeyUp(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
                isSpacePressed = false;
        }

        private int FindDot(Point mouse) //Receive point of mouse coordinates
        {
            for (int i = circleCoords.Count - 1; i >= 0; i--) //Go through the list of circle coordinates, starting from most recently added
            {
                //Calculate vertical and horizontal distance from mouse to the center of circle
                double dx = mouse.X - circleCoords[i].X;
                double dy = mouse.Y - circleCoords[i].Y;

                //Calculate straight-line distance between mouse and dot center using pythagorean theorem
                double distance = Math.Sqrt(dx * dx + dy * dy);

                //If aligned, return that index
                if (distance <= dotSize)
                    return i;
            }

            return -1; //Return nothing
        }

        private int FindConnection(Point mouse) //Take mouse location
        {
            for (int i = connections.Count - 1; i >= 0; i--) //Loop through every current connection working backwards
            {
                var connection = connections[i]; //Retrieve current connection from the list

                //Retrieve endpoint coordinates
                Point a = circleCoords[connection.Item1];
                Point b = circleCoords[connection.Item2];
                //Calculate horizontal and vertical direction between endpoints
                double dx = b.X - a.X;
                double dy = b.Y - a.Y;

                //Calculate squared length of the line using Pythagorean Theorem
                double lengthSquared = dx * dx + dy * dy;

                //If both endpoints occupy the same coordinates, calculate the projection
                if (lengthSquared == 0)
                    continue;

                //Determine how far along the line the mouse is relative to starting point
                double t = ((mouse.X - a.X) * dx + (mouse.Y - a.Y) * dy) / lengthSquared;

                //Keep t between 0 and 1
                t = Math.Max(0, Math.Min(1, t));

                //Calculate closest point on the connection
                double closestX = a.X + t * dx;
                double closestY = a.Y + t * dy;
                //Calculate distance between mouse and the closest point
                double distanceX = mouse.X - closestX;
                double distanceY = mouse.Y - closestY;

                //Check if the mouse is close enough to the connection
                double distance = Math.Sqrt(distanceX * distanceX + distanceY * distanceY);

                //Clickable Tolerance
                if (distance <= 6) //within six pixels
                    return i;
            }

            return -1;
        }

        private void AddConnection(int a, int b) //Take in parameters from connections
        {
            //Prevent dot from connecting to self
            if (a == b)
                return;

            //Prevent duplicate connections
            bool exists = connections.Any(c => (c.Item1 == a && c.Item2 == b) || (c.Item1 == b && c.Item2 == a));

            //If there are no connections, add one between these two coordianates
            if (!exists)
            {
                connections.Add((a, b));
            }    

        }

    }
}
