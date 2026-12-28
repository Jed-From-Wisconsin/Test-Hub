namespace JE.TestHub.UI
{
    partial class TestHub
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnDrawCircle = new Button();
            btnToggleCircle = new Button();
            btnMoveCircle = new Button();
            btnDragCircle = new Button();
            btnConnectorTest = new Button();
            btnAddCircles = new Button();
            btnGrid = new Button();
            btnScrollable = new Button();
            SuspendLayout();
            // 
            // btnDrawCircle
            // 
            btnDrawCircle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDrawCircle.Location = new Point(12, 12);
            btnDrawCircle.Name = "btnDrawCircle";
            btnDrawCircle.Size = new Size(171, 75);
            btnDrawCircle.TabIndex = 0;
            btnDrawCircle.Text = "Basic Circle";
            btnDrawCircle.UseVisualStyleBackColor = true;
            btnDrawCircle.Click += btnDrawCircle_Click;
            // 
            // btnToggleCircle
            // 
            btnToggleCircle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnToggleCircle.Location = new Point(189, 12);
            btnToggleCircle.Name = "btnToggleCircle";
            btnToggleCircle.Size = new Size(171, 75);
            btnToggleCircle.TabIndex = 0;
            btnToggleCircle.Text = "Toggle Circle";
            btnToggleCircle.UseVisualStyleBackColor = true;
            btnToggleCircle.Click += btnToggleCircle_Click;
            // 
            // btnMoveCircle
            // 
            btnMoveCircle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMoveCircle.Location = new Point(366, 12);
            btnMoveCircle.Name = "btnMoveCircle";
            btnMoveCircle.Size = new Size(171, 75);
            btnMoveCircle.TabIndex = 0;
            btnMoveCircle.Text = "Move Circle";
            btnMoveCircle.UseVisualStyleBackColor = true;
            btnMoveCircle.Click += btnMoveCircle_Click;
            // 
            // btnDragCircle
            // 
            btnDragCircle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDragCircle.Location = new Point(543, 12);
            btnDragCircle.Name = "btnDragCircle";
            btnDragCircle.Size = new Size(171, 75);
            btnDragCircle.TabIndex = 0;
            btnDragCircle.Text = "Drag Circle";
            btnDragCircle.UseVisualStyleBackColor = true;
            btnDragCircle.Click += btnDragCircle_Click;
            // 
            // btnConnectorTest
            // 
            btnConnectorTest.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConnectorTest.Location = new Point(12, 93);
            btnConnectorTest.Name = "btnConnectorTest";
            btnConnectorTest.Size = new Size(171, 75);
            btnConnectorTest.TabIndex = 0;
            btnConnectorTest.Text = "Connector";
            btnConnectorTest.UseVisualStyleBackColor = true;
            btnConnectorTest.Click += btnConnect_Click;
            // 
            // btnAddCircles
            // 
            btnAddCircles.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddCircles.Location = new Point(718, 12);
            btnAddCircles.Name = "btnAddCircles";
            btnAddCircles.Size = new Size(171, 75);
            btnAddCircles.TabIndex = 0;
            btnAddCircles.Text = "Add Circles";
            btnAddCircles.UseVisualStyleBackColor = true;
            btnAddCircles.Click += btnAddCircle_Click;
            // 
            // btnGrid
            // 
            btnGrid.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGrid.Location = new Point(189, 93);
            btnGrid.Name = "btnGrid";
            btnGrid.Size = new Size(171, 75);
            btnGrid.TabIndex = 0;
            btnGrid.Text = "Grid";
            btnGrid.UseVisualStyleBackColor = true;
            btnGrid.Click += btnGrid_Click;
            // 
            // btnScrollable
            // 
            btnScrollable.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnScrollable.Location = new Point(366, 93);
            btnScrollable.Name = "btnScrollable";
            btnScrollable.Size = new Size(171, 75);
            btnScrollable.TabIndex = 0;
            btnScrollable.Text = "Scrollable";
            btnScrollable.UseVisualStyleBackColor = true;
            btnScrollable.Click += btnScrollable_Click;
            // 
            // TestHub
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(901, 450);
            Controls.Add(btnScrollable);
            Controls.Add(btnGrid);
            Controls.Add(btnConnectorTest);
            Controls.Add(btnAddCircles);
            Controls.Add(btnDragCircle);
            Controls.Add(btnMoveCircle);
            Controls.Add(btnToggleCircle);
            Controls.Add(btnDrawCircle);
            Name = "TestHub";
            Text = "TestHub";
            Load += TestHub_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnDrawCircle;
        private Button btnToggleCircle;
        private Button btnMoveCircle;
        private Button btnDragCircle;
        private Button btnConnectorTest;
        private Button btnAddCircles;
        private Button btnGrid;
        private Button btnScrollable;
    }
}
