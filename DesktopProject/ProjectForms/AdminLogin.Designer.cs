namespace DesktopProject.ProjectForms
{
    partial class AdminLogin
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
            Userlabel = new Label();
            Welcomelabel = new Label();
            usernametextBox = new TextBox();
            Passwordlabel = new Label();
            passwordtextBox = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // Userlabel
            // 
            Userlabel.AutoSize = true;
            Userlabel.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Userlabel.Location = new Point(88, 115);
            Userlabel.Name = "Userlabel";
            Userlabel.Size = new Size(70, 19);
            Userlabel.TabIndex = 2;
            Userlabel.Text = "Username";
            // 
            // Welcomelabel
            // 
            Welcomelabel.AutoSize = true;
            Welcomelabel.BackColor = SystemColors.InactiveCaption;
            Welcomelabel.CausesValidation = false;
            Welcomelabel.ForeColor = SystemColors.HotTrack;
            Welcomelabel.Location = new Point(228, 41);
            Welcomelabel.Name = "Welcomelabel";
            Welcomelabel.Padding = new Padding(0, 10, 0, 10);
            Welcomelabel.Size = new Size(251, 35);
            Welcomelabel.TabIndex = 3;
            Welcomelabel.Text = "Welcome to S & A Airlines Management System";
            Welcomelabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // usernametextBox
            // 
            usernametextBox.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            usernametextBox.Location = new Point(287, 108);
            usernametextBox.Margin = new Padding(3, 0, 3, 0);
            usernametextBox.Name = "usernametextBox";
            usernametextBox.Size = new Size(150, 26);
            usernametextBox.TabIndex = 4;
            // 
            // Passwordlabel
            // 
            Passwordlabel.AutoSize = true;
            Passwordlabel.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Passwordlabel.Location = new Point(88, 168);
            Passwordlabel.Name = "Passwordlabel";
            Passwordlabel.Size = new Size(69, 19);
            Passwordlabel.TabIndex = 5;
            Passwordlabel.Text = "Password";
            // 
            // passwordtextBox
            // 
            passwordtextBox.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            passwordtextBox.Location = new Point(287, 161);
            passwordtextBox.Margin = new Padding(3, 0, 3, 0);
            passwordtextBox.Name = "passwordtextBox";
            passwordtextBox.Size = new Size(150, 26);
            passwordtextBox.TabIndex = 6;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ScrollBar;
            button1.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(287, 242);
            button1.Name = "button1";
            button1.Size = new Size(120, 37);
            button1.TabIndex = 7;
            button1.Text = "Login";
            button1.UseVisualStyleBackColor = false;
            // 
            // AdminLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(passwordtextBox);
            Controls.Add(Passwordlabel);
            Controls.Add(usernametextBox);
            Controls.Add(Welcomelabel);
            Controls.Add(Userlabel);
            Name = "AdminLogin";
            Text = "AdminLogin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Userlabel;
        private Label Welcomelabel;
        private TextBox usernametextBox;
        private Label Passwordlabel;
        private TextBox passwordtextBox;
        private Button button1;
    }
}