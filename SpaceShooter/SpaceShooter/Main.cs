using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SpaceShooter
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            easy f2 = new easy();
            f2.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            medium f3 = new medium();
            f3.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            hard f4 = new hard();
            f4.Show();
            this.Hide();
        }

        private void frame_Click(object sender, EventArgs e)
        {
            frame f5 = new frame();
            f5.Show();
            this.Hide();
        }
    }
}
