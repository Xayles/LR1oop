namespace LR1oop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string s = textBox1.Text;
            int pos = s.IndexOf(" ");
            int count = 0;
            if (pos != -1)
            {
                string part = s.Substring(pos + 1);
                foreach (char c in part)
                {
                    if (c == '*') count++;
                }
            }
            label2.Text = "Кількість * після першого пробілу = " + count;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            label2.Text = "...";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
