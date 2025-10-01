namespace Ejercicio1_1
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

        private void btnMas1_Click(object sender, EventArgs e)
        {
            suma1 += 1;
            textBox2.Text = suma1.ToString();
            ActualizarTotal();
        }

        private void btnReset1_Click(object sender, EventArgs e)
        {
            suma1 = 0;
            textBox2.Text = suma1.ToString();
            ActualizarTotal();
        }

        private void btnMas2_Click(object sender, EventArgs e)
        {
            suma2 += 1;
            textBox3.Text = suma2.ToString();
            ActualizarTotal();
        }

        private void btnReset2_Click(object sender, EventArgs e)
        {
            suma2 = 0;
            textBox3.Text = suma2.ToString();
            ActualizarTotal();
        }

        private void btnMas3_Click(object sender, EventArgs e)
        {
            suma3 += 1;
            textBox4.Text = suma3.ToString();
            ActualizarTotal();
        }

        private void btnReset3_Click(object sender, EventArgs e)
        {
            suma3 = 0;
            textBox4.Text = suma3.ToString();
            ActualizarTotal();
        }

        private void btnResetTotal_Click(object sender, EventArgs e)
        {
            suma1 = suma2 = suma3 = 0;
            textBox2.Text = "0";
            textBox3.Text = "0";
            textBox4.Text = "0";
            ActualizarTotal();
        }

        private void ActualizarTotal()
        {
            int sumaTotal = suma1 + suma2 + suma3;
            textBox1.Text = sumaTotal.ToString();
        }
    }
}
