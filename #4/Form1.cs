namespace _4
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
            int k;
            if (int.TryParse(textBox2.Text, out k))
            {
                string[] words = s.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (words.Length > 0)
                {
                    k = k % words.Length;
                    string[] res = new string[words.Length];
                    for (int i = 0; i < words.Length; i++)
                    {
                        res[i] = words[(i + k) % words.Length];
                    }
                    label2.Text = string.Join(" ", res);
                }
            }
            else
            {
                label2.Text = "¬вед≥ть число k!";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            label2.Text = "...";
        }
    }
}