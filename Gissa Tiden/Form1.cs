using System.Diagnostics;

namespace Gissa_Tiden
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int sekunder = 1;
        int nya;
        int bästa = 10000;
        private void button1_Click(object sender, EventArgs e)
        {
            button2.Enabled = true;
            button1.Enabled = false;
            Timer.Start();
            label1.Visible = true;

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            sekunder = sekunder + 1;


        }

        private void button2_Click(object sender, EventArgs e)
        {
            button2.Enabled = false;
            Timer.Stop();
            textBox4.Text = sekunder.ToString();
            
            sekunder = sekunder - 10;
            nya = Math.Abs(sekunder);
            richTextBox1.Text = sekunder + Environment.NewLine + richTextBox1.Text;
            textBox2.Text = sekunder.ToString();
            if (nya < bästa)
            {
                bästa = nya;
                textBox1.Text = bästa+" sekunder bort";
            }
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            
            sekunder = 0;
            
            Timer.Stop();
            
            textBox2.Text = "";
            textBox4.Text = "";
            button1.Enabled = true;
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
