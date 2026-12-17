using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cups_To_Ounces
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // CupsToOunces 方法接受杯數，並回傳相等的液量盎司數。
     

        private void convertButton_Click(object sender, EventArgs e)
        {
            double cups; // 儲存杯數。
            if (double.TryParse(cupsTextBox.Text, out cups))
            {
                double ounces = CupsToOunces(cups);
                ouncesLabel.Text = ounces.ToString("F2") + " 盎司";
            }
            else
            {
                MessageBox.Show("請輸入有效的數字。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private double CupsToOunces(double cups)
        {
            return cups * 8; // 1 杯 = 8 盎司
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉視窗。
            this.Close();
        }
    }
}
