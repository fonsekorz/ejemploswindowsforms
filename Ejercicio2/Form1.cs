namespace Ejercicio2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "PizzaDAM";
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnPedido_Click(object sender, EventArgs e)
        {
            if (!rbtnFamiliar.Checked && !rbtnMediana.Checked && !rbtnPequeña.Checked)
            {
                MessageBox.Show("Por favor, seleccione un tamaño de pizza.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!chkPepperoni.Checked && !chkChampiñones.Checked && !chkCebolla.Checked && !chkPimientos.Checked)
            {
                MessageBox.Show("Por favor, seleccione al menos un ingrediente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!rbtnFina.Checked && !rbtnGruesa.Checked)
            {
                MessageBox.Show("Por favor, seleccione un tipo de masa.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!rbtnLocal.Checked && !rbtnRecoger.Checked)
            {
                MessageBox.Show("Por favor, seleccione un tipo de pedido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string tamaño = rbtnFamiliar.Checked ? "familiar" : rbtnMediana.Checked ? "mediana" : "pequeña";
            string masa = rbtnFina.Checked ? "fina" : "gruesa";
            string pedido = rbtnLocal.Checked ? "local" : "recoger";

            List<string> ingredientes = new List<string>();
            if (chkPepperoni.Checked) ingredientes.Add("Pepperoni");
            if (chkChampiñones.Checked) ingredientes.Add("Champiñones");
            if (chkCebolla.Checked) ingredientes.Add("Cebolla");
            if (chkPimientos.Checked) ingredientes.Add("Pimientos");
            if(chkAnchoas.Checked) ingredientes.Add("Anchoas");
            if (chkPiña.Checked) ingredientes.Add("Piña");

            string mensaje =
              $"Tamaño: {tamaño}{Environment.NewLine}" +
              $"Masa: {masa}{Environment.NewLine}" +
              $"Ingredientes: {string.Join(", ", ingredientes)}{Environment.NewLine}" +
              $"Tipo de pedido: {pedido}";
            textBox1.Text = mensaje;
        }
    }
}
