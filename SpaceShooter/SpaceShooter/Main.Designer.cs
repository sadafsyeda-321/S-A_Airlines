namespace SpaceShooter
{
    partial class Main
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
            label1 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            frame = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DodgerBlue;
            label1.Location = new Point(358, 67);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Padding = new Padding(15, 5, 25, 10);
            label1.Size = new Size(168, 37);
            label1.TabIndex = 0;
            label1.Text = "Space Shooter";
            // 
            // button1
            // 
            button1.BackColor = Color.Plum;
            button1.Location = new Point(125, 168);
            button1.Name = "button1";
            button1.Size = new Size(175, 40);
            button1.TabIndex = 1;
            button1.Text = "Easy";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Yellow;
            button2.Location = new Point(125, 233);
            button2.Name = "button2";
            button2.Size = new Size(175, 40);
            button2.TabIndex = 2;
            button2.Text = "Medium";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Crimson;
            button3.Location = new Point(125, 294);
            button3.Name = "button3";
            button3.Size = new Size(175, 40);
            button3.TabIndex = 3;
            button3.Text = "Hard";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // frame
            // 
            frame.BackColor = Color.Plum;
            frame.Location = new Point(285, 363);
            frame.Name = "frame";
            frame.Size = new Size(175, 40);
            frame.TabIndex = 4;
            frame.Text = "Frame";
            frame.UseVisualStyleBackColor = false;
            frame.Click += frame_Click;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.background_with_stars;
            ClientSize = new Size(1029, 570);
            Controls.Add(frame);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label1);
            Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "Main";
            Text = "Main";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button frame;
    }
}