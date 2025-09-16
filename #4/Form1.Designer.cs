namespace _4
{
    partial class Form1
    {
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
            label2 = new Label();
            label1 = new Label();
            button2 = new Button();
            textBox1 = new TextBox();
            button1 = new Button();
            textBox2 = new TextBox();
            label3 = new Label();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(98, 139);
            label2.Name = "label2";
            label2.Size = new Size(18, 20);
            label2.TabIndex = 14;
            label2.Text = "...";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 139);
            label1.Name = "label1";
            label1.Size = new Size(78, 20);
            label1.TabIndex = 13;
            label1.Text = "Результат:";
            // 
            // button2
            // 
            button2.Location = new Point(14, 251);
            button2.Name = "button2";
            button2.Size = new Size(143, 29);
            button2.TabIndex = 12;
            button2.Text = "Очистити";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(14, 19);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(502, 94);
            textBox1.TabIndex = 11;
            // 
            // button1
            // 
            button1.Location = new Point(373, 251);
            button1.Name = "button1";
            button1.Size = new Size(143, 29);
            button1.TabIndex = 10;
            button1.Text = "Обробити текст";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(50, 178);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(84, 27);
            textBox2.TabIndex = 15;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(14, 181);
            label3.Name = "label3";
            label3.Size = new Size(30, 20);
            label3.TabIndex = 16;
            label3.Text = "k =";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(530, 299);
            Controls.Add(label3);
            Controls.Add(textBox2);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(textBox1);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Варіант 10 №4";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label1;
        private Button button2;
        private TextBox textBox1;
        private Button button1;
        private TextBox textBox2;
        private Label label3;
    }
}
