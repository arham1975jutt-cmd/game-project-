
using System;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace space_shooter_game
{
    public partial class winform : Form
    {
        public winform(int score)
        {
            InitializeComponent();

            label1.Text = "GAME WON!\nFINAL SCORE: " + score;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MAINForm main = new MAINForm();
            main.Show();

            this.Close();
        }
    }
}
