namespace SpaceShooter
{
    partial class easy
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
            components = new System.ComponentModel.Container();
            playerShip = new PictureBox();
            timer1 = new System.Windows.Forms.Timer(components);
            playerHealth = new ProgressBar();
            ((System.ComponentModel.ISupportInitialize)playerShip).BeginInit();
            SuspendLayout();
            // 
            // playerShip
            // 
            playerShip.BackColor = Color.Transparent;
            playerShip.Image = Properties.Resources.playerShip1_blue;
            playerShip.Location = new Point(352, 189);
            playerShip.Name = "playerShip";
            playerShip.Size = new Size(99, 75);
            playerShip.SizeMode = PictureBoxSizeMode.StretchImage;
            playerShip.TabIndex = 0;
            playerShip.TabStop = false;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 500;
            timer1.Tick += timer1_Tick;
            // 
            // playerHealth
            // 
            playerHealth.Location = new Point(351, 270);
            playerHealth.Name = "playerHealth";
            playerHealth.Size = new Size(100, 10);
            playerHealth.TabIndex = 1;
            playerHealth.Value = 100;
            // 
            // easy
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Background_2_Stars;
            ClientSize = new Size(858, 450);
            Controls.Add(playerHealth);
            Controls.Add(playerShip);
            DoubleBuffered = true;
            Name = "easy";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)playerShip).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox playerShip;
        private System.Windows.Forms.Timer timer1;
        private ProgressBar playerHealth;
    }
}
