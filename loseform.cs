
using System;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace space_shooter_game
{
    public partial class loseform : Form
    {
        public loseform(int score)
        {
            InitializeComponent();

            label1.Text = "YOU LOSE!";
            label2.Text = "FINAL SCORE: " + score;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MAINForm main = new MAINForm();
            main.Show();

            this.Close();
        }
    }
}
