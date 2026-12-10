using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Coin_Toss
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Load += Form1_Load;
        }

        private void tossButton_Click(object sender, EventArgs e)
        {
            int sideUP_1 = 0;
            int sideUP_2 = 0;
            Random rand = new Random();
            sideUP_1 = rand.Next(2);
            sideUP_2 = rand.Next(2);
            if (sideUP_1 == 0)
            {
                headsPictureBox.Visible = true;
                tailsPictureBox.Visible = false;
            }
            else
            {
                headsPictureBox.Visible = false;
                tailsPictureBox.Visible = true;
            }
            if (sideUP_2 == 0)
            {
                pictureBox1.Visible = true;
                pictureBox2.Visible = false;
            }
            else
            {
                pictureBox1.Visible = false;
                pictureBox2.Visible = true;
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            headsPictureBox.Visible = false;
            tailsPictureBox.Visible = false;
            pictureBox1.Visible = false;
            pictureBox2.Visible = false;
        }
    }
}
