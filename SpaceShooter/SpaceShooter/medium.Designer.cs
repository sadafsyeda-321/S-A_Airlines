namespace SpaceShooter
{
    partial class medium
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
            playerShip = new PictureBox();
            playerHealth = new ProgressBar();
            ((System.ComponentModel.ISupportInitialize)playerShip).BeginInit();
            SuspendLayout();
            // 
            // playerShip
            // 
            playerShip.BackColor = Color.Transparent;
            playerShip.Image = Properties.Resources.playerShip1_blue;
            playerShip.Location = new Point(274, 265);
            playerShip.Name = "playerShip";
            playerShip.Size = new Size(99, 75);
            playerShip.SizeMode = PictureBoxSizeMode.StretchImage;
            playerShip.TabIndex = 0;
            playerShip.TabStop = false;
            // 
            // playerHealth
            // 
            playerHealth.Location = new Point(273, 357);
            playerHealth.Name = "playerHealth";
            playerHealth.Size = new Size(100, 10);
            playerHealth.TabIndex = 1;
            playerHealth.Value = 100;
            // 
            // medium
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.background_with_stars;
            ClientSize = new Size(800, 450);
            Controls.Add(playerHealth);
            Controls.Add(playerShip);
            DoubleBuffered = true;
            Name = "medium";
            Text = "medium";
            ((System.ComponentModel.ISupportInitialize)playerShip).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox playerShip;
        private ProgressBar playerHealth;
    }
}