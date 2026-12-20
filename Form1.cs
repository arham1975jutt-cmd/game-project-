
using System;
using System.Drawing;
using System.Windows.Forms;

namespace space_shooter_game
{
    public partial class MAINForm : Form
    {
        public MAINForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        { 
            easylevelform f = new easylevelform();
            f.Show();
            this.Hide();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            HARDLEVELFORM f = new HARDLEVELFORM();
            f.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
