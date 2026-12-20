
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace space_shooter_game
{
    public partial class gameform : Form
    {
        List<Rectangle> playerBullets = new List<Rectangle>();

        int lives = 4;
        int score = 0;

        bool spacePressed = false;
        int fireCooldown = 0;

        Random random = new Random();

        int enemy1Health = 2;
        int enemy2Health = 2;
        int enemy3Health = 2;

        int playerSpeed = 10;
        int enemySpeed = 3;
        int enemyBulletSpeed = 4;
        int playerBulletSpeed = 9;
        public gameform()
        {
            InitializeComponent();

            this.KeyPreview = true;
            this.DoubleBuffered = true;
            lblLives.Text = "Lives: " + lives;
            lblScore.Text = "Score: " + score;
            this.KeyDown += gameform_KeyDown;
            this.KeyUp += gameform_KeyUp;
            gameTimer.Interval = 16;
        }
        private void gameform_Load(object sender, EventArgs e)
        {
            gameTimer.Start();
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            foreach (Rectangle bullet in playerBullets)
            {
                e.Graphics.FillRectangle(Brushes.Yellow, bullet);
            }
        }
        private void RandomPosition(PictureBox enemy)
        {
            enemy.Left = random.Next(
                0,
                Math.Max(1, this.ClientSize.Width - enemy.Width)
            );

            enemy.Top = -random.Next(100, 400);
        }
        private void MoveEnemies()
        {
            if (enemyship.Visible)
            {
                enemyship.Top += enemySpeed;

                if (enemyship.Top > this.ClientSize.Height)
                    RandomPosition(enemyship);
            }

            if (enemyship2.Visible)
            {
                enemyship2.Top += enemySpeed;

                if (enemyship2.Top > this.ClientSize.Height)
                    RandomPosition(enemyship2);
            }

            if (enemyship3.Visible)
            {
                enemyship3.Top += enemySpeed;

                if (enemyship3.Top > this.ClientSize.Height)
                    RandomPosition(enemyship3);
            }
        }
        private void MoveEnemyBullets()
        {
            if (!enemyship.Visible)
            {
                enemyBullet.Visible = false;
            }
            else if (!enemyBullet.Visible)
            {
                enemyBullet.Left =
                    enemyship.Left + enemyship.Width / 2 - 4;

                enemyBullet.Top = enemyship.Bottom;
                enemyBullet.Visible = true;
            }
            else
            {
                enemyBullet.Top += enemyBulletSpeed;

                if (enemyBullet.Top > this.ClientSize.Height)
                    enemyBullet.Visible = false;
            }

            if (!enemyship3.Visible)
            {
                enemyBullet3.Visible = false;
            }
            else if (!enemyBullet3.Visible)
            {
                enemyBullet3.Left =
                    enemyship3.Left + enemyship3.Width / 2 - 4;

                enemyBullet3.Top = enemyship3.Bottom;
                enemyBullet3.Visible = true;
            }
            else
            {
                enemyBullet3.Top += enemyBulletSpeed;

                if (enemyBullet3.Top > this.ClientSize.Height)
                    enemyBullet3.Visible = false;
            }
        }
        private void FirePlayerBullet()
        {
            if (fireCooldown > 0)
                fireCooldown--;

            if (spacePressed && fireCooldown <= 0)
            {
                Rectangle bullet = new Rectangle(
                    playership.Left + playership.Width / 2 - 4,
                    playership.Top,
                    8,
                    18
                );

                playerBullets.Add(bullet);

                fireCooldown = 8;
            }
        }
        private void MovePlayerBullets()
        {
            for (int i = playerBullets.Count - 1; i >= 0; i--)
            {
                Rectangle bullet = playerBullets[i];

                bullet.Y -= playerBulletSpeed;

                if (bullet.Bottom < 0)
                {
                    playerBullets.RemoveAt(i);
                }
                else
                {
                    playerBullets[i] = bullet;
                }
            }
        }
        private void CheckPlayerBulletCollisions()
        {
            for (int i = playerBullets.Count - 1; i >= 0; i--)
            {
                Rectangle bullet = playerBullets[i];

                bool hit = false;

                if (enemyship.Visible &&
                    bullet.IntersectsWith(enemyship.Bounds))
                {
                    enemy1Health--;
                    hit = true;

                    if (enemy1Health <= 0)
                    {
                        enemyship.Visible = false;
                        enemyBullet.Visible = false;
                    }
                }
                else if (enemyship2.Visible &&
                    bullet.IntersectsWith(enemyship2.Bounds))
                {
                    enemy2Health--;
                    hit = true;

                    if (enemy2Health <= 0)
                    {
                        enemyship2.Visible = false;
                    }
                }
                else if (enemyship3.Visible &&
                    bullet.IntersectsWith(enemyship3.Bounds))
                {
                    enemy3Health--;
                    hit = true;

                    if (enemy3Health <= 0)
                    {
                        enemyship3.Visible = false;
                        enemyBullet3.Visible = false;
                    }
                }
                if (hit)
                {
                    score += 10;
                    lblScore.Text = "Score: " + score;

                    playerBullets.RemoveAt(i);
                }
            }
        }
        private void CheckPlayerCollision()
        {
            if (enemyBullet.Visible &&
                enemyBullet.Bounds.IntersectsWith(playership.Bounds))
            {
                lives--;
                enemyBullet.Visible = false;
            }
            if (enemyBullet3.Visible &&
                enemyBullet3.Bounds.IntersectsWith(playership.Bounds))
            {
                lives--;
                enemyBullet3.Visible = false;
            }
            lblLives.Text = "Lives: " + lives;
        }
        // GAME WON
        private void GameWon()
        {
            gameTimer.Stop();
            playerBullets.Clear();
            winform win = new winform(score);
            win.Show();
            this.Hide();
        }
        // GAME OVER
        private void GameOver()
        {
            gameTimer.Stop();
            playership.Visible = false;
            playerBullets.Clear();
            loseform lose = new loseform(score);
            lose.Show();
            this.Hide();
        }
        private void gameTimer_Tick(object sender, EventArgs e)
        {
            MoveEnemies();
            MoveEnemyBullets();
            FirePlayerBullet();
            MovePlayerBullets();
            CheckPlayerBulletCollisions();
            CheckPlayerCollision();
            if (enemy1Health <= 0 &&
                enemy2Health <= 0 &&
                enemy3Health <= 0)
            {
                GameWon();
                return;
            }
            if (lives <= 0)
            {
                GameOver();
                return;
            }
            this.Invalidate();
        }
        private void gameform_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left &&
                playership.Left > 0)
            {
                playership.Left -= playerSpeed;
            }
            if (e.KeyCode == Keys.Right &&
                playership.Right < this.ClientSize.Width)
            {
                playership.Left += playerSpeed;
            }
            if (e.KeyCode == Keys.Space)
                spacePressed = true;
        }
        private void gameform_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
                spacePressed = false;
        }
        private void playership_Click(object sender, EventArgs e)
        {
        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            gameTimer.Stop();
            playerBullets.Clear();
            base.OnFormClosing(e);
        }
    }
}
