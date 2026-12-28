namespace JE.TestHub.UI
{
    partial class Scrollable
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtXCoords = new TextBox();
            txtYCoords = new TextBox();
            btnEnter = new Button();
            SuspendLayout();
            // 
            // txtXCoords
            // 
            txtXCoords.Location = new Point(372, 12);
            txtXCoords.Name = "txtXCoords";
            txtXCoords.Size = new Size(100, 23);
            txtXCoords.TabIndex = 0;
            // 
            // txtYCoords
            // 
            txtYCoords.Location = new Point(372, 41);
            txtYCoords.Name = "txtYCoords";
            txtYCoords.Size = new Size(100, 23);
            txtYCoords.TabIndex = 1;
            // 
            // btnEnter
            // 
            btnEnter.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEnter.Location = new Point(387, 70);
            btnEnter.Name = "btnEnter";
            btnEnter.Size = new Size(75, 23);
            btnEnter.TabIndex = 2;
            btnEnter.Text = "ENTER";
            btnEnter.UseVisualStyleBackColor = true;
            btnEnter.Click += btnEnter_Click;
            // 
            // Scrollable
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 461);
            Controls.Add(btnEnter);
            Controls.Add(txtYCoords);
            Controls.Add(txtXCoords);
            Name = "Scrollable";
            Text = "Scrollable";
            Load += Scrollable_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtXCoords;
        private TextBox txtYCoords;
        private Button btnEnter;
    }
}