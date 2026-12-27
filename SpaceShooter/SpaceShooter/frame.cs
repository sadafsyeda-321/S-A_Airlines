using GameFramework;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SpaceShooter
{
    public partial class frame : Form
    {
        Game game;
        public frame()
        {
            InitializeComponent();
        }

        private void frame_Load(object sender, EventArgs e)
        {
            game = new Game(this);
            //Point boundary = new Point(this.Width, this.Height);
            game.addGameObject(Properties.Resources.enemyLaser01, 40, 10, new HorizontalPatrol(8, new Point(4, 8), "left"));
            game.addGameObject(Properties.Resources.enemyBlue, 120, 10, new HorizontalPatrol(20, new Point(16, 25), "left"));
            game.addGameObject(Properties.Resources.enemyBlack, 50, 60, new VerticalPatrol(8, new Point(20, 15), "right"));
            
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            game.update();
        }
    }
}
