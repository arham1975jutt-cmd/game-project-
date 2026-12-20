using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace space_shooter_game
{
    public partial class hardgameform : Form
    {
        // BULLETS
        List<Rectangle> playerBullets = new List<Rectangle>();
        List<Rectangle> enemyBullets = new List<Rectangle>();
        bool moveLeft = false;
        bool moveRight = false;
        bool spacePressed = false;
        Random random = new Random();
        int score = 0;
        int lives = 6;
        int fireCooldown = 0;
        int enemy1Health = 5;
        int enemy2Health = 4;
        int enemy3Health = 4;
        // SPEED
        int playerSpeed = 16;
        int enemyBulletSpeed = 10;
        int rockSpeed = 8;
        int playerBulletSpeed = 20;
        // ENEMY FIRE
        int enemy1FireCooldown = 5;
        int enemy2FireCooldown = 15;
        int enemy3FireCooldown = 25;
        public hardgameform()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer,
                true
            );
            this.UpdateStyles();
            lblScore.Text = "Score: 0";
            lblLives.Text = "Lives: 6";
            this.KeyDown += Hardgameform_KeyDown;
            this.KeyUp += Hardgameform_KeyUp;
            gametimer.Tick -= GameTimer_Tick;
            gametimer.Tick += GameTimer_Tick;
            gametimer.Interval = 16;
            gametimer.Start();
        }
        // KEY DOWN
        private void Hardgameform_KeyDown(
            object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
                moveLeft = true;
           if (e.KeyCode == Keys.Right)
                moveRight = true;
            if (e.KeyCode == Keys.Space)
                spacePressed = true;
        }
        // KEY UP
        private void Hardgameform_KeyUp(
            object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
                moveLeft = false;
            if (e.KeyCode == Keys.Right)
                moveRight = false;
            if (e.KeyCode == Keys.Space)
                spacePressed = false;
        }
        // DRAW BULLETS
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            foreach (Rectangle bullet in playerBullets)
                e.Graphics.FillRectangle(Brushes.Yellow, bullet);
            foreach (Rectangle bullet in enemyBullets)
                e.Graphics.FillRectangle(Brushes.Red, bullet);
        }
       // MAIN TIMER
        private void GameTimer_Tick(object sender, EventArgs e)
        {
            MovePlayer();
            FirePlayerBullet();
            MovePlayerBullets();
            MoveEnemies();
            MoveRocks();
            FireEnemyBullets();
            MoveEnemyBullets();
            CheckPlayerBulletCollisions();
            CheckPlayerCollision();
            if (lives <= 0)
            {
                GameOver();
                return;
            }
            if (enemy1Health <= 0 && enemy2Health <= 0 && enemy3Health <= 0)
            {
                GameWon();
                return;
            }
            Invalidate();
        }
        // PLAYER MOVEMENT
        private void MovePlayer()
        {
            if (moveLeft && player2.Left > 0)
                player2.Left -= playerSpeed;
            if (moveRight &&
                player2.Right < ClientSize.Width)
                player2.Left += playerSpeed;
        }
        // PLAYER FIRE
        private void FirePlayerBullet()
        {
            if (fireCooldown > 0)
                fireCooldown--;
            if (spacePressed && fireCooldown <= 0)
            {
                Rectangle bullet = new Rectangle(
                    player2.Left + player2.Width / 2 - 4,
                    player2.Top,
                    8,
                    18
                );
                playerBullets.Add(bullet);
                fireCooldown = 5;
            }
        }
        // MOVE PLAYER BULLETS
        private void MovePlayerBullets()
        {
            for (int i = playerBullets.Count - 1; i >= 0; i--)
            {
                Rectangle bullet = playerBullets[i];

                bullet.Y -= playerBulletSpeed;

                if (bullet.Bottom < 0)
                    playerBullets.RemoveAt(i);
                else
                    playerBullets[i] = bullet;
            }
        }
        // RANDOM POSITION
        private void RandomPosition(PictureBox obj)
        {
            obj.Left = random.Next(
                20,
                Math.Max(21, ClientSize.Width - obj.Width)
            );

            obj.Top = -random.Next(100, 400);
        }
        // ENEMY MOVEMENT
        private void MoveEnemies()
        {
            if (enemy1Health > 0 && enemyship1.Visible)
            {
                enemyship1.Top += 8;
                if (enemyship1.Top > ClientSize.Height)
                    RandomPosition(enemyship1);
            }

            if (enemy2Health > 0 && enemyship2.Visible)
            {
                enemyship2.Top += 7;
                if (enemyship2.Top > ClientSize.Height)
                    RandomPosition(enemyship2);
            }

            if (enemy3Health > 0 && enemyship3.Visible)
            {
                enemyship3.Top += 9;
                if (enemyship3.Top > ClientSize.Height)
                    RandomPosition(enemyship3);
            }
        }

        // ROCK MOVEMENT
        private void MoveRocks()
        {
            rock1.Top += rockSpeed;
            rock2.Top += rockSpeed + 5;
            if (rock1.Top > ClientSize.Height)
                RandomPosition(rock1);
            if (rock2.Top > ClientSize.Height)
                RandomPosition(rock2);
        }
        // ENEMY FIRING
        private void FireEnemyBullets()
        {
            if (enemy1Health > 0 && enemyship1.Visible)
            {
                enemy1FireCooldown--;

                if (enemy1FireCooldown <= 0)
                {
                    enemyBullets.Add(new Rectangle(enemyship1.Left + enemyship1.Width / 2 - 4, enemyship1.Bottom, 8, 16));
                    enemy1FireCooldown = 20;
                }
            }
            if (enemy2Health > 0 && enemyship2.Visible)
            {
                enemy2FireCooldown--;
                if (enemy2FireCooldown <= 0)
                {
                    enemyBullets.Add(new Rectangle(enemyship2.Left + enemyship2.Width / 2 - 4, enemyship2.Bottom, 8,
                        16));
                    enemy2FireCooldown = 20;
                }
            }
            if (enemy3Health > 0 && enemyship3.Visible)
            {
                enemy3FireCooldown--;
                if (enemy3FireCooldown <= 0)
                {
                    enemyBullets.Add(new Rectangle( enemyship3.Left + enemyship3.Width / 2 - 4, enemyship3.Bottom,8,16));
                    enemy3FireCooldown = 20;
                }
            }
        }
        // MOVE ENEMY BULLETS
        private void MoveEnemyBullets()
        {
            for (int i = enemyBullets.Count - 1; i >= 0; i--)
            {
                Rectangle bullet = enemyBullets[i];
                bullet.Y += enemyBulletSpeed;
                if (bullet.Top > ClientSize.Height)
                    enemyBullets.RemoveAt(i);
                else
                    enemyBullets[i] = bullet;
            }
        }
        // PLAYER BULLET COLLISIONS
        private void CheckPlayerBulletCollisions()
        {
            for (int i = playerBullets.Count - 1; i >= 0; i--)
            {
                Rectangle bullet = playerBullets[i];
                bool hit = false;
                if (enemy1Health > 0 &&
                    enemyship1.Visible &&
                    bullet.IntersectsWith(enemyship1.Bounds))
                {
                    enemy1Health--;
                    if (enemy1Health <= 0)
                        enemyship1.Visible = false;
                    score += 10;
                    hit = true;
                }
                else if (enemy2Health > 0 &&
                    enemyship2.Visible &&
                    bullet.IntersectsWith(enemyship2.Bounds))
                {
                    enemy2Health--;
                    if (enemy2Health <= 0)
                        enemyship2.Visible = false;
                    score += 10;
                    hit = true;
                }
                else if (enemy3Health > 0 &&
                    enemyship3.Visible &&
                    bullet.IntersectsWith(enemyship3.Bounds))
                {
                    enemy3Health--;
                    if (enemy3Health <= 0)
                        enemyship3.Visible = false;
                    score += 10;
                    hit = true;
                }
                // ROCK 1 HIT
                else if (bullet.IntersectsWith(rock1.Bounds))
                {
                    RandomPosition(rock1);
                    score += 5;
                    hit = true;
                }
                // ROCK 2 HIT
                else if (bullet.IntersectsWith(rock2.Bounds))
                {
                    RandomPosition(rock2);
                    score += 5;
                    hit = true;
                }
                if (hit)
                {
                    playerBullets.RemoveAt(i);
                    lblScore.Text = "Score: " + score;
                }
            }
        }
        // PLAYER COLLISION
        private void CheckPlayerCollision()
        {
            if (player2.Bounds.IntersectsWith(rock1.Bounds))
            {
                RandomPosition(rock1);
                LoseLife();
                return;
            }
            if (player2.Bounds.IntersectsWith(rock2.Bounds))
            {
                RandomPosition(rock2);
                LoseLife();
                return;
            }
            if (enemyship1.Visible &&
                enemy1Health > 0 &&
                player2.Bounds.IntersectsWith(enemyship1.Bounds))
            {
                RandomPosition(enemyship1);
                LoseLife();
                return;
            }
            if (enemyship2.Visible &&
                enemy2Health > 0 &&
                player2.Bounds.IntersectsWith(enemyship2.Bounds))
            {
                RandomPosition(enemyship2);
                LoseLife();
                return;
            }
            if (enemyship3.Visible &&
                enemy3Health > 0 &&
                player2.Bounds.IntersectsWith(enemyship3.Bounds))
            {
                RandomPosition(enemyship3);
                LoseLife();
                return;
            }
            for (int i = enemyBullets.Count - 1; i >= 0; i--)
            {
                if (enemyBullets[i].IntersectsWith(player2.Bounds))
                {
                    enemyBullets.RemoveAt(i);
                    LoseLife();
                    return;
                }
            }
        }
        // LOSE LIFE
        private void LoseLife()
        {
            lives--;
            lblLives.Text = "Lives: " + lives;
        }
        // GAME OVER
        private void GameOver()
        {
            gametimer.Stop();
            playerBullets.Clear();
            enemyBullets.Clear();
            loseform lose = new loseform(score);
            lose.Show();
            this.Hide();
        }
        // GAME WON
        private void GameWon()
        {
            gametimer.Stop();
            playerBullets.Clear();
            enemyBullets.Clear();
            winform win = new winform(score);
            win.Show();
            this.Hide();
        }
        // CLEANUP
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            gametimer.Stop();
            playerBullets.Clear();
            enemyBullets.Clear();
            base.OnFormClosing(e);
        }
    }
}
