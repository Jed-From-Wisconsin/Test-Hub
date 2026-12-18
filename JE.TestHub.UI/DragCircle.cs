using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace JE.TestHub.UI
{
    public partial class DragCircle : Form
    {

        private int dotSize = 100;
        private Point dotPosition; //Point is a structure given by System.Drawing, and stores X and Y coordinates

        private bool isDragging = false;
        private Point dragOffset;
        public DragCircle()
        {
            InitializeComponent();

            
            this.DoubleBuffered = true; //Remove flickering

            //Set up form
            this.ClientSize = new Size(500, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            //Initialize Circle Position in center
            dotPosition = new Point(
                (this.ClientSize.Width - dotSize) / 2,
                (this.ClientSize.Height - dotSize) / 2
            );

            //Connect mouse events
            this.MouseDown += DragCircle_MouseDown;
            this.MouseMove += DragCircle_MouseMove;
            this.MouseUp += DragCircle_MouseUp;

        }

        private void DragCircle_Load(object? sender, EventArgs e)
        {
        }

        private void DragCircle_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            e.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

            e.Graphics.FillEllipse(Brushes.Black, dotPosition.X, dotPosition.Y, dotSize, dotSize); //Place dot based on X and Y values in Point dotPosition
        }

        private void DragCircle_MouseDown(object? sender, MouseEventArgs e) 
        {
            //Check if mouse was clicked inside the dot
            if (e.Button == MouseButtons.Left)
            {
                //Create an invisible rectangle using circle's boundaries
                Rectangle dotBounds = new Rectangle(
                    dotPosition.X,
                    dotPosition.Y,
                    dotSize,
                    dotSize
                    );

                //Check if user clicked in rectangle
                if (dotBounds.Contains(e.Location))
                {
                    isDragging = true;

                    //Note where user clicked circle
                    dragOffset = new Point(
                        e.X - dotPosition.X,
                        e.Y - dotPosition.Y
                        );
                }
            }
        }

        private void DragCircle_MouseMove(object? sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                //Keep dot consistent with mouse
                int newX = e.X - dragOffset.X;
                int newY = e.Y - dragOffset.Y;

                //Keep dot inside the form
                newX = Math.Max(0, Math.Min(newX, this.ClientSize.Width - dotSize));
                newY = Math.Max(0, Math.Min(newY, this.ClientSize.Height - dotSize));

                //Update dot position
                dotPosition = new Point(newX, newY);

                this.Invalidate();
            }
        }

        private void DragCircle_MouseUp(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = false;
            }
        }
    }
}
