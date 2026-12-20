using System.ComponentModel;


namespace space_shooter_game
{
    partial class hardgameform
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.player2 = new System.Windows.Forms.PictureBox();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblLives = new System.Windows.Forms.Label();
            this.enemyship1 = new System.Windows.Forms.PictureBox();
            this.enemyship2 = new System.Windows.Forms.PictureBox();
            this.enemyship3 = new System.Windows.Forms.PictureBox();
            this.rock1 = new System.Windows.Forms.PictureBox();
            this.rock2 = new System.Windows.Forms.PictureBox();
            this.gametimer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.player2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enemyship1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enemyship2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enemyship3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rock1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rock2)).BeginInit();
            this.SuspendLayout();
            // 
            // player2
            // 
            this.player2.BackColor = System.Drawing.Color.Transparent;
            this.player2.Image = global::space_shooter_game.Properties.Resources.playerShip2_orange;
            this.player2.Location = new System.Drawing.Point(396, 433);
            this.player2.Name = "player2";
            this.player2.Size = new System.Drawing.Size(100, 65);
            this.player2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.player2.TabIndex = 0;
            this.player2.TabStop = false;
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.BackColor = System.Drawing.Color.Aqua;
            this.lblScore.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblScore.Location = new System.Drawing.Point(781, 520);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(89, 24);
            this.lblScore.TabIndex = 2;
            this.lblScore.Text = "Score: 0";
            // 
            // lblLives
            // 
            this.lblLives.AutoSize = true;
            this.lblLives.BackColor = System.Drawing.Color.Aqua;
            this.lblLives.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblLives.Location = new System.Drawing.Point(12, 520);
            this.lblLives.Name = "lblLives";
            this.lblLives.Size = new System.Drawing.Size(84, 24);
            this.lblLives.TabIndex = 3;
            this.lblLives.Text = "Lives: 3";
            // 
            // enemyship1
            // 
            this.enemyship1.BackColor = System.Drawing.Color.Transparent;
            this.enemyship1.Image = global::space_shooter_game.Properties.Resources.enemyGreen5;
            this.enemyship1.Location = new System.Drawing.Point(197, 413);
            this.enemyship1.Name = "enemyship1";
            this.enemyship1.Size = new System.Drawing.Size(55, 55);
            this.enemyship1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.enemyship1.TabIndex = 5;
            this.enemyship1.TabStop = false;
            // 
            // enemyship2
            // 
            this.enemyship2.BackColor = System.Drawing.Color.Transparent;
            this.enemyship2.Image = global::space_shooter_game.Properties.Resources.enemyBlack4;
            this.enemyship2.Location = new System.Drawing.Point(720, 360);
            this.enemyship2.Name = "enemyship2";
            this.enemyship2.Size = new System.Drawing.Size(55, 55);
            this.enemyship2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.enemyship2.TabIndex = 6;
            this.enemyship2.TabStop = false;
            // 
            // enemyship3
            // 
            this.enemyship3.BackColor = System.Drawing.Color.Transparent;
            this.enemyship3.Image = global::space_shooter_game.Properties.Resources.enemyGreen5;
            this.enemyship3.Location = new System.Drawing.Point(720, 31);
            this.enemyship3.Name = "enemyship3";
            this.enemyship3.Size = new System.Drawing.Size(55, 55);
            this.enemyship3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.enemyship3.TabIndex = 7;
            this.enemyship3.TabStop = false;
            // 
            // rock1
            // 
            this.rock1.BackColor = System.Drawing.Color.Transparent;
            this.rock1.Image = global::space_shooter_game.Properties.Resources.meteorBrown_big2;
            this.rock1.Location = new System.Drawing.Point(142, 12);
            this.rock1.Name = "rock1";
            this.rock1.Size = new System.Drawing.Size(55, 55);
            this.rock1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.rock1.TabIndex = 8;
            this.rock1.TabStop = false;
            // 
            // rock2
            // 
            this.rock2.BackColor = System.Drawing.Color.Transparent;
            this.rock2.Image = global::space_shooter_game.Properties.Resources.meteorGrey_big1;
            this.rock2.Location = new System.Drawing.Point(608, 486);
            this.rock2.Name = "rock2";
            this.rock2.Size = new System.Drawing.Size(55, 55);
            this.rock2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.rock2.TabIndex = 9;
            this.rock2.TabStop = false;
            // 
            // gametimer
            // 
            this.gametimer.Enabled = true;
            this.gametimer.Tick += new System.EventHandler(this.GameTimer_Tick);
            // 
            // hardgameform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::space_shooter_game.Properties.Resources.background_with_stars;
            this.ClientSize = new System.Drawing.Size(882, 553);
            this.Controls.Add(this.rock2);
            this.Controls.Add(this.rock1);
            this.Controls.Add(this.enemyship3);
            this.Controls.Add(this.enemyship2);
            this.Controls.Add(this.enemyship1);
            this.Controls.Add(this.lblLives);
            this.Controls.Add(this.lblScore);
            this.Controls.Add(this.player2);
            this.Name = "hardgameform";
            this.Text = "hardgameform";
            ((System.ComponentModel.ISupportInitialize)(this.player2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enemyship1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enemyship2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enemyship3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rock1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rock2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox player2;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblLives;
        private System.Windows.Forms.PictureBox enemyship1;
        private System.Windows.Forms.PictureBox enemyship2;
        private System.Windows.Forms.PictureBox enemyship3;
        private System.Windows.Forms.PictureBox rock1;
        private System.Windows.Forms.PictureBox rock2;
        private System.Windows.Forms.Timer gametimer;
    }
}
