namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите имя!", "Внимание");
            }
            else
            {
                MessageBox.Show("Привет, " + name + "!", "Приветствие");
                textBox1.Clear();
            }
        }
    }
}
