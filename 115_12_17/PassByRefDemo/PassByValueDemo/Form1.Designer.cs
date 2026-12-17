namespace PassByValueDemo
{
    partial class Form1
    {
        private System.Windows.Forms.Label labelOriginalValue;
        private System.Windows.Forms.TextBox textBoxOriginalValue;
        private System.Windows.Forms.Label labelModifiedValueTitle;
        private System.Windows.Forms.Label labelModifiedValue;
        private System.Windows.Forms.Label labelModifyingValueTitle;
        private System.Windows.Forms.Label labelModifyingValue;
        private System.Windows.Forms.Button buttonStart;

        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelOriginalValue = new Label();
            textBoxOriginalValue = new TextBox();
            labelModifiedValueTitle = new Label();
            labelModifiedValue = new Label();
            labelModifyingValueTitle = new Label();
            labelModifyingValue = new Label();
            buttonStart = new Button();
            SuspendLayout();
            // 
            // labelOriginalValue
            // 
            labelOriginalValue.AutoSize = true;
            labelOriginalValue.Location = new Point(80, 70);
            labelOriginalValue.Name = "labelOriginalValue";
            labelOriginalValue.Size = new Size(100, 23);
            labelOriginalValue.TabIndex = 0;
            labelOriginalValue.Text = "原本的值：";
            // 
            // textBoxOriginalValue
            // 
            textBoxOriginalValue.Location = new Point(190, 66);
            textBoxOriginalValue.Name = "textBoxOriginalValue";
            textBoxOriginalValue.Size = new Size(300, 30);
            textBoxOriginalValue.TabIndex = 1;
            // 
            // labelModifiedValueTitle
            // 
            labelModifiedValueTitle.AutoSize = true;
            labelModifiedValueTitle.Location = new Point(44, 125);
            labelModifiedValueTitle.Name = "labelModifiedValueTitle";
            labelModifiedValueTitle.Size = new Size(136, 23);
            labelModifiedValueTitle.TabIndex = 2;
            labelModifiedValueTitle.Text = "修改過後的值：";
            // 
            // labelModifiedValue
            // 
            labelModifiedValue.BorderStyle = BorderStyle.FixedSingle;
            labelModifiedValue.Location = new Point(190, 121);
            labelModifiedValue.Name = "labelModifiedValue";
            labelModifiedValue.Size = new Size(300, 27);
            labelModifiedValue.TabIndex = 3;
            labelModifiedValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // labelModifyingValueTitle
            // 
            labelModifyingValueTitle.AutoSize = true;
            labelModifyingValueTitle.Location = new Point(62, 180);
            labelModifyingValueTitle.Name = "labelModifyingValueTitle";
            labelModifyingValueTitle.Size = new Size(118, 23);
            labelModifyingValueTitle.TabIndex = 4;
            labelModifyingValueTitle.Text = "修改中的值：";
            // 
            // labelModifyingValue
            // 
            labelModifyingValue.BorderStyle = BorderStyle.FixedSingle;
            labelModifyingValue.Location = new Point(190, 176);
            labelModifyingValue.Name = "labelModifyingValue";
            labelModifyingValue.Size = new Size(300, 27);
            labelModifyingValue.TabIndex = 5;
            labelModifyingValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // buttonStart
            // 
            buttonStart.Location = new Point(190, 235);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(100, 35);
            buttonStart.TabIndex = 6;
            buttonStart.Text = "開始";
            buttonStart.UseVisualStyleBackColor = true;
            buttonStart.Click += buttonStart_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 330);
            Controls.Add(buttonStart);
            Controls.Add(labelModifyingValue);
            Controls.Add(labelModifyingValueTitle);
            Controls.Add(labelModifiedValue);
            Controls.Add(labelModifiedValueTitle);
            Controls.Add(textBoxOriginalValue);
            Controls.Add(labelOriginalValue);
            Name = "Form1";
            Text = "傳值示範";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
