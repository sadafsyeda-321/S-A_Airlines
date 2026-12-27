using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SpaceShooter
{
    public partial class GameEnd : Form
    {
        public GameEnd(Image background)
        {
            InitializeComponent();
            this.BackgroundImage = background;
        }
        private void Exit_TextChanged(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Yes;
        }

        private void Restart_TextChanged(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.No;
        }

        private void Restart_Click(object sender, EventArgs e)
        {

        }

        private void Exit_Click(object sender, EventArgs e)
        {

        }
    }
}
