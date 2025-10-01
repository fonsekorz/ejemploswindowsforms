namespace Ejercicio1
{
    public partial class Form1 : Form
    {
        public int suma1 = 0;
        public int suma2 = 0;
        public int suma3 = 0;

        public Form1()
        {
            InitializeComponent();
            textBox1.Text = "0";
            textBox2.Text = "0";
            textBox3.Text = "0";
            textBox4.Text = "0";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Multi-Contador";
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnMas_Click(object sender, EventArgs e)
        {
            suma1 += 1;
            textBox1.Text = suma1.ToString();
            ActualizarTotal();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            suma1 = 0;
            textBox1.Text = suma1.ToString();
            ActualizarTotal();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            suma2 += 1;
            textBox2.Text = suma2.ToString();
            ActualizarTotal();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            suma2 = 0;
            textBox2.Text = suma2.ToString();
            ActualizarTotal();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            suma3 += 1;
            textBox3.Text = suma3.ToString();
            ActualizarTotal();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            suma3 = 0;
            textBox3.Text = suma3.ToString();
            ActualizarTotal();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            suma1 = suma2 = suma3 = 0;
            textBox1.Text = "0";
            textBox2.Text = "0";
            textBox3.Text = "0";
            ActualizarTotal();
        }

        private void ActualizarTotal()
        {
            int sumaTotal = suma1 + suma2 + suma3;
            textBox4.Text = sumaTotal.ToString();
        }
    }
}
