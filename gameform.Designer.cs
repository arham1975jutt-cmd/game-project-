namespace space_shooter_game
{
    partial class gameform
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
            this.components = new System.ComponentModel.Container();
            this.playership = new System.Windows.Forms.PictureBox();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblLives = new System.Windows.Forms.Label();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.enemyship = new System.Windows.Forms.PictureBox();
            this.enemyBullet = new System.Windows.Forms.PictureBox();
            this.enemyship2 = new System.Windows.Forms.PictureBox();
            this.enemyship3 = new System.Windows.Forms.PictureBox();
            this.enemyBullet3 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.playership)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enemyship)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enemyBullet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enemyship2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enemyship3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enemyBullet3)).BeginInit();
            this.SuspendLayout();
            // 
            // playership
            // 
            this.playership.BackColor = System.Drawing.Color.Transparent;
            this.playership.Image = global::space_shooter_game.Properties.Resources.playerShip1_blue;
            this.playership.Location = new System.Drawing.Point(366, 450);
            this.playership.Name = "playership";
            this.playership.Size = new System.Drawing.Size(110, 65);
            this.playership.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.playership.TabIndex = 0;
            this.playership.TabStop = false;
            this.playership.Click += new System.EventHandler(this.playership_Click);
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.BackColor = System.Drawing.Color.Aqua;
            this.lblScore.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScore.Location = new System.Drawing.Point(781, 520);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(89, 24);
            this.lblScore.TabIndex = 1;
            this.lblScore.Text = "Score: 0";
            // 
            // lblLives
            // 
            this.lblLives.AutoSize = true;
            this.lblLives.BackColor = System.Drawing.Color.Aqua;
            this.lblLives.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLives.Location = new System.Drawing.Point(1, 520);
            this.lblLives.Name = "lblLives";
            this.lblLives.Size = new System.Drawing.Size(84, 24);
            this.lblLives.TabIndex = 2;
            this.lblLives.Text = "Lives: 3";
            // 
            // gameTimer
            // 
            this.gameTimer.Interval = 20;
            this.gameTimer.Tick += new System.EventHandler(this.gameTimer_Tick);
            // 
            // enemyship
            // 
            this.enemyship.BackColor = System.Drawing.Color.Transparent;
            this.enemyship.Image = global::space_shooter_game.Properties.Resources.enemyBlack1;
            this.enemyship.Location = new System.Drawing.Point(435, 27);
            this.enemyship.Name = "enemyship";
            this.enemyship.Size = new System.Drawing.Size(55, 55);
            this.enemyship.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.enemyship.TabIndex = 3;
            this.enemyship.TabStop = false;
            // 
            // enemyBullet
            // 
            this.enemyBullet.BackColor = System.Drawing.Color.Red;
            this.enemyBullet.Location = new System.Drawing.Point(420, 157);
            this.enemyBullet.Name = "enemyBullet";
            this.enemyBullet.Size = new System.Drawing.Size(8, 18);
            this.enemyBullet.TabIndex = 4;
            this.enemyBullet.TabStop = false;
            this.enemyBullet.Visible = false;
            // 
            // enemyship2
            // 
            this.enemyship2.BackColor = System.Drawing.Color.Transparent;
            this.enemyship2.Image = global::space_shooter_game.Properties.Resources.meteorBrown_big3;
            this.enemyship2.Location = new System.Drawing.Point(649, 296);
            this.enemyship2.Name = "enemyship2";
            this.enemyship2.Size = new System.Drawing.Size(55, 55);
            this.enemyship2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.enemyship2.TabIndex = 6;
            this.enemyship2.TabStop = false;
            this.enemyship2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // enemyship3
            // 
            this.enemyship3.BackColor = System.Drawing.Color.Transparent;
            this.enemyship3.Image = global::space_shooter_game.Properties.Resources.enemyGreen2;
            this.enemyship3.Location = new System.Drawing.Point(171, 460);
            this.enemyship3.Name = "enemyship3";
            this.enemyship3.Size = new System.Drawing.Size(55, 55);
            this.enemyship3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.enemyship3.TabIndex = 7;
            this.enemyship3.TabStop = false;
            // 
            // enemyBullet3
            // 
            this.enemyBullet3.BackColor = System.Drawing.Color.Red;
            this.enemyBullet3.Location = new System.Drawing.Point(194, 333);
            this.enemyBullet3.Name = "enemyBullet3";
            this.enemyBullet3.Size = new System.Drawing.Size(8, 18);
            this.enemyBullet3.TabIndex = 9;
            this.enemyBullet3.TabStop = false;
            this.enemyBullet3.Visible = false;
            // 
            // gameform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::space_shooter_game.Properties.Resources.Background_2_Stars;
            this.ClientSize = new System.Drawing.Size(882, 553);
            this.Controls.Add(this.enemyBullet3);
            this.Controls.Add(this.enemyship3);
            this.Controls.Add(this.enemyship2);
            this.Controls.Add(this.enemyBullet);
            this.Controls.Add(this.enemyship);
            this.Controls.Add(this.lblLives);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.playership);
            this.Name = "gameform";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "gameform";
            this.Load += new System.EventHandler(this.gameform_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.gameform_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.playership)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enemyship)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enemyBullet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enemyship2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enemyship3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enemyBullet3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox playership;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblLives;
        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.PictureBox enemyship;
        private System.Windows.Forms.PictureBox enemyBullet;
        private System.Windows.Forms.PictureBox enemyship2;
        private System.Windows.Forms.PictureBox enemyship3;
        private System.Windows.Forms.PictureBox enemyBullet3;
    }
}