namespace DesktopProject
{
    partial class Homepage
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
            panel1 = new Panel();
            button2 = new Button();
            button1 = new Button();
            Welcomelabel = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(Welcomelabel);
            panel1.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panel1.Location = new Point(40, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(483, 305);
            panel1.TabIndex = 0;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ScrollBar;
            button2.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = SystemColors.ControlText;
            button2.Location = new Point(161, 189);
            button2.Name = "button2";
            button2.Size = new Size(120, 37);
            button2.TabIndex = 6;
            button2.Text = "Passenger";
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ScrollBar;
            button1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(161, 134);
            button1.Name = "button1";
            button1.Size = new Size(120, 37);
            button1.TabIndex = 5;
            button1.Text = "Admin";
            button1.UseVisualStyleBackColor = false;
            // 
            // Welcomelabel
            // 
            Welcomelabel.AutoSize = true;
            Welcomelabel.BackColor = SystemColors.InactiveCaption;
            Welcomelabel.CausesValidation = false;
            Welcomelabel.ForeColor = SystemColors.HotTrack;
            Welcomelabel.Location = new Point(27, 26);
            Welcomelabel.Name = "Welcomelabel";
            Welcomelabel.Padding = new Padding(0, 10, 0, 10);
            Welcomelabel.Size = new Size(418, 44);
            Welcomelabel.TabIndex = 0;
            Welcomelabel.Text = "Welcome to S & A Airlines Management System";
            Welcomelabel.TextAlign = ContentAlignment.MiddleCenter;
            Welcomelabel.Click += Welcomelabel_Click;
            // 
            // Homepage
            // 
            ClientSize = new Size(550, 319);
            Controls.Add(panel1);
            Name = "Homepage";
            Load += Homepage_Load_1;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);

        }

        private Panel panel1;
        private Label Welcomelabel;
        private Button button2;
        private Button button1;
    }
}
    #endregion