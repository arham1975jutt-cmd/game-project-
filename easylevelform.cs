using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace space_shooter_game
{
    public partial class easylevelform : Form
    {
        public easylevelform()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
         
            gameform game = new gameform();
            game.Show();
            this.Hide();
        }
        

        private void button2_Click(object sender, EventArgs e)
        {
            MAINForm f = new MAINForm();
            f.Show();
            this.Close();
        }
    }
}
