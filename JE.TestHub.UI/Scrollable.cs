using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

/*
 To-Do:
Add Comments for documentation
 */

namespace JE.TestHub.UI
{
    public partial class Scrollable : Form
    {
        private int gridSize = 40;
        private int offsetX = 0;   // position of the first vertical line
        private int offsetY = 0;   // position of the first horizontal line
        private Point lastOrigin;  // previous screen position of the client area
        private Size lastSize;     // previous client size
        private bool tracking = false;
        private double scrollX = 0;
        private double scrollY = 0;
        private bool isDragging = false;
        private Point lastMousePosition;

        public Scrollable()
        {
            InitializeComponent();

            //Form size and position
            this.ClientSize = new Size(500, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            this.ResizeRedraw = true;
            this.DoubleBuffered = true;

            this.BackColor = Color.White;

            //Keep controls on top right
            txtXCoords.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtYCoords.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEnter.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            txtXCoords.Click += CoordinateTextBox_Click;
            txtYCoords.Click += CoordinateTextBox_Click;

            txtXCoords.KeyDown += CoordinateTextBox_KeyDown;
            txtYCoords.KeyDown += CoordinateTextBox_KeyDown;
        }

        private void CoordinateTextBox_Click(object? sender, EventArgs e)
        {
            if (sender is not TextBox txt)
                return;

            if (txt.SelectionStart < 3)
            {
                txt.SelectionStart = 3;
            }
        }

        private void CoordinateTextBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (sender is not TextBox txt)
                return;

            if (txt.SelectionLength > 0 && txt.SelectionStart < 3)
            {
                txt.SelectionStart = 3;
                txt.SelectionLength = 0;
            }

            if (e.KeyCode == Keys.Back && txt.SelectionStart <= 3)
            {
                e.SuppressKeyPress = true;
            }
        }

        protected override void OnShown(EventArgs e) //Insert own code into the method built into the WinForms 'Form' class
        {
            base.OnShown(e);                         //Call original OnShown from parent 'Form' class
            lastOrigin = PointToScreen(Point.Empty); //Remember where top-left corner of the form's drawable area is on screen
            lastSize = ClientSize;                   //Remember form's current width and height
            tracking = true;                         //Turns on tracking so the program can start detecting changes when the window is resized or moved
        }

        protected override void OnLocationChanged(EventArgs e) //Run when form's screen position changes
        {
            base.OnLocationChanged(e);                         //Call original OnLocationChanged from parent 'Form' class
            UpdateGridOffset();                                //Check whether the form's position/size has changed, adjusting as necessary
        }

        protected override void OnSizeChanged(EventArgs e) //Detect when form dimensions change, update grid accordingly
        {
            base.OnSizeChanged(e);                         //Call original OnSizeChanged from parent 'Form' class
            UpdateGridOffset();                            //Call method that determines if the grid needs to be repositioned
        }

        private void UpdateGridOffset()
        {
            //If tracking is disabled, or window is minimized, stop the method
            if (!tracking || WindowState == FormWindowState.Minimized)
                return;

            //Retrieve current coordinates of top-left corner of the form's drawable area

            Point origin = PointToScreen(Point.Empty);
            /* Point.Empty represents 0, 0 (top-left corner of the client area)
             PointToScreen converts those coordinates to absolute screen coordinates
            Origin stores those coordinates */


            // Compensate only when resizing. When just moving, the grid travels with the window.
            if (ClientSize != lastSize) //If current size is different from previously recorded size
            {
                //Adjust horizontal/vertical alignment
                offsetX = Wrap(offsetX + lastOrigin.X - origin.X);
                offsetY = Wrap(offsetY + lastOrigin.Y - origin.Y);
                Invalidate();
            }

            //Update stored reference values
            lastOrigin = origin;
            lastSize = ClientSize;
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            string xText = txtXCoords.Text.Replace("X:", "").Trim();
            string yText = txtYCoords.Text.Replace("Y:", "").Trim();

            if (double.TryParse(xText, out double x) && double.TryParse(yText, out double y))
            {
                scrollX = x * gridSize;
                scrollY = y * gridSize;

                offsetX = Wrap((int)Math.Round(-scrollX));
                offsetY = Wrap((int)Math.Round(-scrollY));

                UpdateCoordinates();
                Invalidate();
            }
            else 
            { 
                MessageBox.Show("Please enter valid X and Y coordinates."); 
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                lastMousePosition = e.Location;
                Cursor = Cursors.Hand;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (isDragging)
            {
                int deltaX = e.X - lastMousePosition.X;
                int deltaY = e.Y - lastMousePosition.Y;

                scrollX -= deltaX;
                scrollY -= deltaY;

                offsetX = Wrap((int)Math.Round(-scrollX));
                offsetY = Wrap((int)Math.Round(-scrollY));

                lastMousePosition = e.Location;

                UpdateCoordinates();
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            if (e.Button == MouseButtons.Left)
            {
                isDragging = false;
                Cursor = Cursors.Default;
            }
        }

        /* Calculate how much grid position needs to change when window is resized
         Make sure it always stays between 0 and gridSize - 1, maintaining consistency */
        private int Wrap(int value)
        {
            return ((value % gridSize) + gridSize) % gridSize;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            //Call original painting method
            base.OnPaint(e);

            using (Pen gridPen = new Pen(Color.LightGray, 1)) //Create a Pen to determine how grid lines work
            {
                //Draw vertical lines
                for (int x = offsetX; x < ClientSize.Width; x += gridSize) //Start at offsetX and increase x until it reaches form's width
                    e.Graphics.DrawLine(gridPen, x, 0, x, ClientSize.Height); //Draw the line using: gridPen, horizontal position of line, top of form, horizontal position of the line, bottom of client area

                for (int y = offsetY; y < ClientSize.Height; y += gridSize) //Start at offsetX and increase x until it reaches form's height
                    e.Graphics.DrawLine(gridPen, 0, y, ClientSize.Width, y); //Draw the line using: gridPen, vertical position of line, top of form, vertical position of the line, bottom of client area
            }
        }

        private void UpdateCoordinates()
        {
            double x = scrollX / gridSize;
            double y = scrollY / gridSize;

            txtXCoords.Text = $"X: {x:F3}";
            txtYCoords.Text = $"Y: {y:F3}";
        }

        private void Scrollable_Load(object sender, EventArgs e)
        {

        }


    }
}
