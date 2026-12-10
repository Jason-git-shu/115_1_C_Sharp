using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cards
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void showCardButton_Click(object sender, EventArgs e)
        {
            if (cardListBox.SelectedIndex != -1)
            { 
                showCard(cardListBox.SelectedItem.ToString());
            }
            else
            {
                MessageBox.Show("選一張牌","提示",MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void showCard(string cardName)
        {
            // Hide all picture boxes.
            aceSpadesPictureBox.Visible = false;
            tenHeartsPictureBox.Visible = false;
            kingClubsPictureBox.Visible = false;
            // Show the selected card's picture box.
            switch (cardName)
            {
                case "Ace of Spades":
                    showAceSpades();
                    break;
                case "10 of Hearts":
                    showTenHearts();
                    break;
                case "King of Clubs":
                    showKingClubs();
                    break;
                default:
                    MessageBox.Show("Unknown card: " + cardName);
                    break;
            }
        }

        private void showAceSpades()
        {
            aceSpadesPictureBox.Visible = true;
            tenHeartsPictureBox.Visible = false;
            kingClubsPictureBox.Visible = false;
        }
        private void showTenHearts()
        {
            tenHeartsPictureBox.Visible = true;
            aceSpadesPictureBox.Visible = false;
            kingClubsPictureBox.Visible = false;
        }

        private void showKingClubs()
        {
            kingClubsPictureBox.Visible = true;
            aceSpadesPictureBox.Visible = false;
            tenHeartsPictureBox.Visible = false;
        }



        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }
    }
}
