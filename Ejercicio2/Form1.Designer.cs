namespace Ejercicio2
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
            groupBox1 = new GroupBox();
            rbtnFamiliar = new RadioButton();
            rbtnMediana = new RadioButton();
            rbtnPequeña = new RadioButton();
            groupBox2 = new GroupBox();
            rbtnGruesa = new RadioButton();
            rbtnFina = new RadioButton();
            groupBox3 = new GroupBox();
            chkPimientos = new CheckBox();
            chkPiña = new CheckBox();
            chkCebolla = new CheckBox();
            chkAnchoas = new CheckBox();
            chkChampiñones = new CheckBox();
            chkPepperoni = new CheckBox();
            rbtnLocal = new RadioButton();
            rbtnRecoger = new RadioButton();
            btnPedido = new Button();
            textBox1 = new TextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbtnFamiliar);
            groupBox1.Controls.Add(rbtnMediana);
            groupBox1.Controls.Add(rbtnPequeña);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(92, 110);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tamaño";
            // 
            // rbtnFamiliar
            // 
            rbtnFamiliar.AutoSize = true;
            rbtnFamiliar.Location = new Point(6, 72);
            rbtnFamiliar.Name = "rbtnFamiliar";
            rbtnFamiliar.Size = new Size(65, 19);
            rbtnFamiliar.TabIndex = 2;
            rbtnFamiliar.TabStop = true;
            rbtnFamiliar.Text = "familiar";
            rbtnFamiliar.UseVisualStyleBackColor = true;
            // 
            // rbtnMediana
            // 
            rbtnMediana.AutoSize = true;
            rbtnMediana.Location = new Point(6, 47);
            rbtnMediana.Name = "rbtnMediana";
            rbtnMediana.Size = new Size(71, 19);
            rbtnMediana.TabIndex = 1;
            rbtnMediana.TabStop = true;
            rbtnMediana.Text = "mediana";
            rbtnMediana.UseVisualStyleBackColor = true;
            // 
            // rbtnPequeña
            // 
            rbtnPequeña.AutoSize = true;
            rbtnPequeña.Location = new Point(6, 22);
            rbtnPequeña.Name = "rbtnPequeña";
            rbtnPequeña.Size = new Size(71, 19);
            rbtnPequeña.TabIndex = 0;
            rbtnPequeña.TabStop = true;
            rbtnPequeña.Text = "pequeña";
            rbtnPequeña.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(rbtnGruesa);
            groupBox2.Controls.Add(rbtnFina);
            groupBox2.Location = new Point(12, 128);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(92, 82);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Masa";
            // 
            // rbtnGruesa
            // 
            rbtnGruesa.AutoSize = true;
            rbtnGruesa.Location = new Point(6, 47);
            rbtnGruesa.Name = "rbtnGruesa";
            rbtnGruesa.Size = new Size(60, 19);
            rbtnGruesa.TabIndex = 1;
            rbtnGruesa.TabStop = true;
            rbtnGruesa.Text = "gruesa";
            rbtnGruesa.UseVisualStyleBackColor = true;
            // 
            // rbtnFina
            // 
            rbtnFina.AutoSize = true;
            rbtnFina.Location = new Point(6, 22);
            rbtnFina.Name = "rbtnFina";
            rbtnFina.Size = new Size(45, 19);
            rbtnFina.TabIndex = 0;
            rbtnFina.TabStop = true;
            rbtnFina.Text = "fina";
            rbtnFina.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(chkPimientos);
            groupBox3.Controls.Add(chkPiña);
            groupBox3.Controls.Add(chkCebolla);
            groupBox3.Controls.Add(chkAnchoas);
            groupBox3.Controls.Add(chkChampiñones);
            groupBox3.Controls.Add(chkPepperoni);
            groupBox3.Location = new Point(122, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(295, 110);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Ingredientes";
            // 
            // chkPimientos
            // 
            chkPimientos.AutoSize = true;
            chkPimientos.Location = new Point(196, 61);
            chkPimientos.Name = "chkPimientos";
            chkPimientos.Size = new Size(79, 19);
            chkPimientos.TabIndex = 5;
            chkPimientos.Text = "pimientos";
            chkPimientos.UseVisualStyleBackColor = true;
            // 
            // chkPiña
            // 
            chkPiña.AutoSize = true;
            chkPiña.Location = new Point(92, 61);
            chkPiña.Name = "chkPiña";
            chkPiña.Size = new Size(49, 19);
            chkPiña.TabIndex = 4;
            chkPiña.Text = "piña";
            chkPiña.UseVisualStyleBackColor = true;
            // 
            // chkCebolla
            // 
            chkCebolla.AutoSize = true;
            chkCebolla.Location = new Point(6, 61);
            chkCebolla.Name = "chkCebolla";
            chkCebolla.Size = new Size(64, 19);
            chkCebolla.TabIndex = 3;
            chkCebolla.Text = "cebolla";
            chkCebolla.UseVisualStyleBackColor = true;
            // 
            // chkAnchoas
            // 
            chkAnchoas.AutoSize = true;
            chkAnchoas.Location = new Point(196, 36);
            chkAnchoas.Name = "chkAnchoas";
            chkAnchoas.Size = new Size(70, 19);
            chkAnchoas.TabIndex = 2;
            chkAnchoas.Text = "anchoas";
            chkAnchoas.UseVisualStyleBackColor = true;
            // 
            // chkChampiñones
            // 
            chkChampiñones.AutoSize = true;
            chkChampiñones.Location = new Point(92, 36);
            chkChampiñones.Name = "chkChampiñones";
            chkChampiñones.Size = new Size(98, 19);
            chkChampiñones.TabIndex = 1;
            chkChampiñones.Text = "champiñones";
            chkChampiñones.UseVisualStyleBackColor = true;
            // 
            // chkPepperoni
            // 
            chkPepperoni.AutoSize = true;
            chkPepperoni.Location = new Point(6, 36);
            chkPepperoni.Name = "chkPepperoni";
            chkPepperoni.Size = new Size(80, 19);
            chkPepperoni.TabIndex = 0;
            chkPepperoni.Text = "pepperoni";
            chkPepperoni.UseVisualStyleBackColor = true;
            // 
            // rbtnLocal
            // 
            rbtnLocal.AutoSize = true;
            rbtnLocal.Location = new Point(128, 150);
            rbtnLocal.Name = "rbtnLocal";
            rbtnLocal.Size = new Size(50, 19);
            rbtnLocal.TabIndex = 3;
            rbtnLocal.TabStop = true;
            rbtnLocal.Text = "local";
            rbtnLocal.UseVisualStyleBackColor = true;
            // 
            // rbtnRecoger
            // 
            rbtnRecoger.AutoSize = true;
            rbtnRecoger.Location = new Point(128, 175);
            rbtnRecoger.Name = "rbtnRecoger";
            rbtnRecoger.Size = new Size(65, 19);
            rbtnRecoger.TabIndex = 4;
            rbtnRecoger.TabStop = true;
            rbtnRecoger.Text = "recoger";
            rbtnRecoger.UseVisualStyleBackColor = true;
            // 
            // btnPedido
            // 
            btnPedido.BackColor = SystemColors.ActiveCaption;
            btnPedido.Location = new Point(214, 150);
            btnPedido.Name = "btnPedido";
            btnPedido.Size = new Size(203, 44);
            btnPedido.TabIndex = 5;
            btnPedido.Text = "REALIZAR PEDIDO";
            btnPedido.UseVisualStyleBackColor = false;
            btnPedido.Click += btnPedido_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 216);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(405, 151);
            textBox1.TabIndex = 6;
            textBox1.Text = "Pedido";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(431, 385);
            Controls.Add(textBox1);
            Controls.Add(btnPedido);
            Controls.Add(rbtnRecoger);
            Controls.Add(rbtnLocal);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private RadioButton rbtnFamiliar;
        private RadioButton rbtnMediana;
        private RadioButton rbtnPequeña;
        private GroupBox groupBox2;
        private RadioButton rbtnGruesa;
        private RadioButton rbtnFina;
        private GroupBox groupBox3;
        private CheckBox chkAnchoas;
        private CheckBox chkChampiñones;
        private CheckBox chkPepperoni;
        private CheckBox chkCebolla;
        private CheckBox chkPimientos;
        private CheckBox chkPiña;
        private RadioButton rbtnLocal;
        private RadioButton rbtnRecoger;
        private Button btnPedido;
        private TextBox textBox1;
    }
}
