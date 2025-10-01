namespace Ejercicio_1
{
    public partial class Form1 : Form
    {
        public int suma = 0;
        public Form1()
        {
            InitializeComponent();
            this.Text = "Ejercicios 0";
            this.StartPosition = FormStartPosition.CenterScreen;
            btnContinuar.Enabled = chkAcepto.Checked;
            ActualizarEstado();
            rbtnES.Checked = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("¡Hola!");
        }

        private void btnSumar_Click(object sender, EventArgs e)
        {
            suma += 1;
            this.Text = $"Clicks: {suma.ToString()}";
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            suma = 0;
            this.Text = $"Clicks: {suma.ToString()}";
        }

        private void btnContinuar_Click(object sender, EventArgs e)
        {

        }

        private void chkAcepto_CheckedChanged(object sender, EventArgs e)
        {
            btnContinuar.Enabled = chkAcepto.Checked;
        }

        private void rbtnClaro_CheckedChanged(object sender, EventArgs e)
        {
            this.BackColor = Color.White;
            this.ForeColor = Color.Black;
        }

        private void rbtnOscuro_CheckedChanged(object sender, EventArgs e)
        {
            this.BackColor = Color.Black;
            this.ForeColor = Color.White;
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            if (rbtnFacil.Checked)
            {
                MessageBox.Show("Has seleccionado el modo facil");
            }
            else if (rbtnMedio.Checked)
            {
                MessageBox.Show("Has seleccionado el modo medio");
            }
            else if (rbtnDificil.Checked)
            {
                MessageBox.Show("Has seleccionado el modo dificil");
            }
            else
                MessageBox.Show("No hay ningun radio button seleccionado");
        }

        private void btnResumen_Click(object sender, EventArgs e)
        {
            if (chkMusica.Checked || chkDeportes.Checked || chkLectura.Checked)
            {
                string aficiones = "Tus aficiones son: ";
                if (chkMusica.Checked)
                {
                    aficiones += "Musica ";
                }
                if (chkDeportes.Checked)
                {
                    aficiones += "Deportes ";
                }
                if (chkLectura.Checked)
                {
                    aficiones += "Lectura ";
                }
                MessageBox.Show(aficiones);
            }
            else
            {
                MessageBox.Show("No has seleccionado ninguna aficion");
            }
        }

        private void ActualizarEstado()
        {
            bool hayOpcion = rbtnOpcionA.Checked || rbtnOpcionB.Checked;
            btnContinuar2.Enabled = chkAcepto2.Checked && hayOpcion;
        }

        private void rbtnOpcionA_CheckedChanged(object sender, EventArgs e)
        {
            ActualizarEstado();
        }

        private void rbtnOpcionB_CheckedChanged(object sender, EventArgs e)
        {
            ActualizarEstado();
        }

        private void chkAcepto2_CheckedChanged(object sender, EventArgs e)
        {
            ActualizarEstado();
        }

        private void btnAlternar_Click(object sender, EventArgs e)
        {
            chkNotificaciones.Checked = !chkNotificaciones.Checked;
            MessageBox.Show($"Notificaciones {(chkNotificaciones.Checked ? "activadas" : "desactivadas")}");
        }
        private void AplicarIdioma()
        {
            if (rbtnES.Checked)
            {
                btnAceptar.Text = "Aceptar";
                btnCancelar.Text = "Cancelar";
            }
            else if (rbtnEN.Checked)
            {
                btnAceptar.Text = "Accept";
                btnCancelar.Text = "Cancel";
            }
            else if (rbtnFR.Checked)
            {
                btnAceptar.Text = "Accepter";
                btnCancelar.Text = "Annuler";
            }
        }

        private void rbtnES_CheckedChanged(object sender, EventArgs e)
        {
            AplicarIdioma();
        }

        private void rbtnEN_CheckedChanged(object sender, EventArgs e)
        {
            AplicarIdioma();
        }

        private void rbtnFR_CheckedChanged(object sender, EventArgs e)
        {
            AplicarIdioma();
        }

        private void btnResultado_Click(object sender, EventArgs e)
        {
            int suma = 0;

            if (rbtnQ1.Checked || rbtnQ2.Checked || rbtnQ3.Checked)
            {
                if (rbtnQ1.Checked) suma += 1;
                if (rbtnQ2.Checked) suma += 1;
                if (rbtnQ3.Checked) suma += 1;
                MessageBox.Show($"Has acertado {suma} preguntas.");
            }
            else { MessageBox.Show("Por favor, responde a todas las preguntas."); return; }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
