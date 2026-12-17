namespace PassByValueDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        
        private void buttonStart_Click(object sender, EventArgs e)
        {
            int inputValue;
            if (int.TryParse(textBoxOriginalValue.Text, out inputValue))
            {
                
                int modifiedValue = modifyValue(inputValue);
                labelModifiedValue.Text = modifiedValue.ToString();
            }
            else
            {
                MessageBox.Show("請輸入一個有效的整數");
            }
        }

        private int modifyValue(int value)
        {
            value *= 10; 
            labelModifyingValue.Text = value.ToString();
            return value;
        }
    }
}
