using System.Drawing.Text;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "Mi primer formulario";
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox1.Text = "Pepe";
            textBox2.Text = "Juan";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Cambia el texto de label2 al contenido de textBox1
            label1.Text = textBox1.Text;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Muestra un MessageBox con el texto "Hola, " seguido del contenido de textBox1
            MessageBox.Show("Hola, " + textBox2.Text);
        }
        private void button3_Click(object sender, EventArgs e)
        {
            // Cierra el formulario
            this.Close();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                textBox1.Text = "Moto";
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                textBox1.Text = "Coche";
            }
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked)
            {
                textBox1.Text = "Camion";
            }
        }
    }
}
