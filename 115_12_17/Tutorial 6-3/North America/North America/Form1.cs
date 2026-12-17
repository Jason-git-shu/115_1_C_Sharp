using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace North_America
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // GetFileName 方法會取得使用者選擇的檔案名稱，
        // 並將名稱指定給傳入的參數。

        // GetCountries 方法接受檔案名稱作為參數，
        // 開啟指定檔案並將內容顯示在 countriesListBox 控制項中。
        

        private void getCountriesButton_Click(object sender, EventArgs e)
        {
            string fileName;
            GetFileName(out fileName);

            GetCountries(fileName);
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單。
            this.Close();
        }

        private void GetFileName(out string fileName)
        {
            // 顯示開啟檔案對話方塊。
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                // 取得使用者選擇的檔案名稱。
                fileName = openFile.FileName;
            }
            else
            {
                // 如果使用者取消選擇，將檔案名稱設為空字串。
                fileName = string.Empty;
            }
        }

        private void GetCountries(string fileName)
        {
            try 
            {
                string countryName;
                StreamReader inputFile = File.OpenText(fileName);
                countriesListBox.Items.Clear();
                while (!inputFile.EndOfStream)
                {
                    countryName = inputFile.ReadLine();
                    countriesListBox.Items.Add(countryName);
                }
                inputFile.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"發生錯誤: {ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}