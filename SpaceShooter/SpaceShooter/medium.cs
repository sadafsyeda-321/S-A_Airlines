using EZInput;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Numerics;
using System.Text;
using System.Windows.Forms;

namespace SpaceShooter
{
    public partial class medium : Form
    {
        List<PictureBox> playerFires = new List<PictureBox>();
        PictureBox enemyBlack;
        PictureBox enemyBlue;
        Random rand = new Random();
        public medium()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            enemyBlack = createEnemy(SpaceShooter.Properties.Resources.enemyBlack);
            enemyBlue = createEnemy(SpaceShooter.Properties.Resources.enemyBlue);
            this.Controls.Add(enemyBlack);
            this.Controls.Add(enemyBlue);
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (Keyboard.IsKeyPressed(Key.RightArrow))
            {
                playerShip.Left += 10;
            }
            if (Keyboard.IsKeyPressed(Key.LeftArrow))
            {
                playerShip.Left -= 10;
            }
            if (Keyboard.IsKeyPressed(Key.Space))
            {
                Image fireImg = Properties.Resources.laserRed05;
                PictureBox pbfires = createFire(fireImg, playerShip);
                playerFires.Add(pbfires);
                this.Controls.Add(pbfires);
            }
            foreach (PictureBox fire in playerFires)
            {
                fire.Top -= 20;
                if (fire.Bottom < 0)
                {
                    playerFires.Remove(fire);
                    this.Controls.Remove(fire);
                    fire.Dispose();
                    break;
                }
            }
            playerHealth.Left = playerShip.Left;
            playerHealth.Top = playerShip.Bottom + 5;
        }
        private PictureBox createEnemy(Image image)
        {
            PictureBox pbEnemy = new PictureBox();
            int left = rand.Next(30, this.Width);
            int top = rand.Next(5, image.Height + 20);
            pbEnemy.Left = left;
            pbEnemy.Top = top;
            pbEnemy.Width = image.Width;
            pbEnemy.Height = image.Height;
            pbEnemy.BackColor = Color.Transparent;
            pbEnemy.Image = image;
            return pbEnemy;
        }
        private void moveEnemy(PictureBox enemy, ref string enemyDirection)
        {
            if (enemyDirection == "MovingRight")
            {
                enemy.Left = enemy.Left + 10;
            }
            if (enemyDirection == "MovingLeft")
            {
                enemy.Left = enemy.Left - 10;
            }
            if ((enemy.Left + enemy.Width) > this.Width)
            {
                enemyDirection = "MovingLeft";
            }
            if (enemy.Left <= 2)
            {
                enemyDirection = "MovingRight";
            }
        }
        private PictureBox createFire(Image fireImg, PictureBox source)
        {
            PictureBox fire = new PictureBox();
            fire.Image = fireImg;
            fire.Width = fireImg.Width;
            fire.Height = fireImg.Height;
            fire.BackColor = Color.Transparent;
            System.Drawing.Point fireLocation;
            fireLocation = new System.Drawing.Point();
            fireLocation.X = source.Left + (source.Width / 2) - 5;
            fireLocation.Y = source.Top;
            fire.Location = fireLocation;
            return fire;
        }
    }
}
