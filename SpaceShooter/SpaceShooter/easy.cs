using EZInput;
using GameFramework;

namespace SpaceShooter
{
    public partial class easy : Form
    {
        Game game;
        List<PictureBox> playerFires = new List<PictureBox>();
        List<PictureBox> enemyFire = new List<PictureBox>();
        PictureBox enemyBlue;
        int enemyBlueLastTimeFire = 0;
        int enemyBlueTimeToFire = 20;
        bool isBlueLive = true;
        Random rand = new Random();
        public easy()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            enemyBlue = createEnemy(SpaceShooter.Properties.Resources.enemyBlue);
            this.Controls.Add(enemyBlue);
            game = new Game(10,this);
            game.addGameObject(Properties.Resources.enemyLaser01, 40, 10, false);
            game.addGameObject(Properties.Resources.enemyBlue, 120, 10, false);
            game.addGameObject(Properties.Resources.enemyBlack, 250, 10, true);
            //game.addGameObject(Properties.Resources.enemyLaser01, 40, 10, false);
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
                PictureBox pbfires = new PictureBox();
                pbfires.Image = fireImg;
                pbfires.Width = fireImg.Width;
                pbfires.Height = fireImg.Height;
                pbfires.BackColor = Color.Transparent;
                pbfires.Left = playerShip.Left + (playerShip.Width / 2) - 5;
                pbfires.Top = playerShip.Top;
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
                enemyBlueLastTimeFire++;
                enemyBlueTimeToFire++;
                if (enemyBlueLastTimeFire >= enemyBlueTimeToFire)
                {
                    Image fireImg = SpaceShooter.Properties.Resources.enemyLaser01;
                    PictureBox pbFire = createFire(fireImg, enemyBlue);
                    enemyFire.Add(pbFire);
                    this.Controls.Add(pbFire);
                }
            foreach (PictureBox fire in enemyFire)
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
            foreach(PictureBox fire in enemyFire)
            {
                fire.Top += 20;
            }
            foreach (PictureBox fire in enemyFire)
            {
                if (fire.Bounds.IntersectsWith(playerShip.Bounds))
                {
                    if (playerHealth.Value > 0)
                    {
                        playerHealth.Value = playerHealth.Value - 10;
                    }
                }
            }
            foreach(PictureBox fire in playerFires)
            {
                if (fire.Bounds.IntersectsWith(enemyBlue.Bounds))
                {
                    enemyBlue.Hide();
                    isBlueLive = false;
                }
            }
            if (isBlueLive == false)
            {
                timer1.Enabled = false;
                MessageBox.Show("You Won");
                this.Close();
            }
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
        private void Restart()
        {
            this.Controls.Clear();
            playerFires = new List<PictureBox>();
            enemyFire = new List<PictureBox>();
            rand = new Random();
        }
        private void ShowGameEnd(Image img)
        {
            timer1.Enabled = false;
            GameEnd gameOver = new GameEnd(img);
            DialogResult result = gameOver.ShowDialog();
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
            if (result == DialogResult.No)
            {
                Restart(); 
            }
        }
    }
}
