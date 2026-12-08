namespace JE.TestHub.UI
{
    partial class AddCircles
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
            txtDotLimit = new TextBox();
            lblDotLimit = new Label();
            lblDotCount = new Label();
            btnEnter = new Button();
            SuspendLayout();
            // 
            // txtDotLimit
            // 
            txtDotLimit.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            txtDotLimit.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDotLimit.Location = new Point(12, 12);
            txtDotLimit.Name = "txtDotLimit";
            txtDotLimit.Size = new Size(159, 39);
            txtDotLimit.TabIndex = 0;
            txtDotLimit.TextChanged += txtDotLimit_TextChanged;
            // 
            // lblDotLimit
            // 
            lblDotLimit.AutoSize = true;
            lblDotLimit.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDotLimit.Location = new Point(12, 427);
            lblDotLimit.Name = "lblDotLimit";
            lblDotLimit.Size = new Size(99, 25);
            lblDotLimit.TabIndex = 1;
            lblDotLimit.Text = "Dot Limit:";
            // 
            // lblDotCount
            // 
            lblDotCount.AutoSize = true;
            lblDotCount.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDotCount.Location = new Point(313, 427);
            lblDotCount.Name = "lblDotCount";
            lblDotCount.Size = new Size(115, 25);
            lblDotCount.TabIndex = 1;
            lblDotCount.Text = "Dot Count: ";
            // 
            // btnEnter
            // 
            btnEnter.Location = new Point(50, 57);
            btnEnter.Name = "btnEnter";
            btnEnter.Size = new Size(75, 23);
            btnEnter.TabIndex = 2;
            btnEnter.Text = "Enter";
            btnEnter.UseVisualStyleBackColor = true;
            btnEnter.Click += btnEnter_Click;
            // 
            // AddCircles
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 461);
            Controls.Add(btnEnter);
            Controls.Add(lblDotCount);
            Controls.Add(lblDotLimit);
            Controls.Add(txtDotLimit);
            Name = "AddCircles";
            Text = "AddCircles";
            Load += AddCircles_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtDotLimit;
        private Label lblDotLimit;
        private Label lblDotCount;
        private Button btnEnter;
    }
}