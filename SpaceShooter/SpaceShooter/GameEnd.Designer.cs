namespace SpaceShooter
{
    partial class GameEnd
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
            Exit = new TextBox();
            Restart = new TextBox();
            SuspendLayout();
            // 
            // Exit
            // 
            Exit.BackColor = Color.DarkCyan;
            Exit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Exit.ForeColor = SystemColors.InactiveCaptionText;
            Exit.Location = new Point(488, 370);
            Exit.Name = "Exit";
            Exit.Size = new Size(82, 29);
            Exit.TabIndex = 0;
            Exit.Text = "Exit";
            Exit.TextAlign = HorizontalAlignment.Center;
            Exit.Click += Exit_Click;
            Exit.TextChanged += Exit_TextChanged;
            // 
            // Restart
            // 
            Restart.BackColor = Color.DarkCyan;
            Restart.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Restart.ForeColor = SystemColors.InactiveCaptionText;
            Restart.Location = new Point(250, 370);
            Restart.Name = "Restart";
            Restart.Size = new Size(82, 29);
            Restart.TabIndex = 1;
            Restart.Text = "Restart";
            Restart.TextAlign = HorizontalAlignment.Center;
            Restart.Click += Restart_Click;
            Restart.TextChanged += Restart_TextChanged;
            // 
            // GameEnd
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.GameOver;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(823, 450);
            Controls.Add(Restart);
            Controls.Add(Exit);
            DoubleBuffered = true;
            Name = "GameEnd";
            Text = "GameEnd";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Exit;
        private TextBox Restart;
    }
}