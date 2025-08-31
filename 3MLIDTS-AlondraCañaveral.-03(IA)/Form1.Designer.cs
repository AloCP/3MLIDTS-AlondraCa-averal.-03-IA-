namespace _3MLIDTS_AlondraCañaveral._03_IA_
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtEntrada;
        private System.Windows.Forms.ComboBox cmbEntrada;
        private System.Windows.Forms.CheckBox chkConvertirACelsius;
        private System.Windows.Forms.CheckBox chkConvertirAFahrenheit;
        private System.Windows.Forms.CheckBox chkConvertirAKelvin;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnAcercaDe;
        private System.Windows.Forms.CheckBox chkRedondear;
        private System.Windows.Forms.Label lblTitulo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtEntrada = new System.Windows.Forms.TextBox();
            this.cmbEntrada = new System.Windows.Forms.ComboBox();
            this.chkConvertirACelsius = new System.Windows.Forms.CheckBox();
            this.chkConvertirAFahrenheit = new System.Windows.Forms.CheckBox();
            this.chkConvertirAKelvin = new System.Windows.Forms.CheckBox();
            this.lblResultado = new System.Windows.Forms.Label();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnAcercaDe = new System.Windows.Forms.Button();
            this.chkRedondear = new System.Windows.Forms.CheckBox();
            this.lblTitulo = new System.Windows.Forms.Label();

            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.Text = "Conversor de Temperatura";
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Location = new System.Drawing.Point(60, 10);
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);

            // txtEntrada
            this.txtEntrada.Location = new System.Drawing.Point(30, 40);
            this.txtEntrada.Size = new System.Drawing.Size(200, 20);

            // cmbEntrada
            this.cmbEntrada.Location = new System.Drawing.Point(30, 70);
            this.cmbEntrada.Size = new System.Drawing.Size(200, 21);

            // CheckBoxes para unidades de salida
            this.chkConvertirACelsius.Location = new System.Drawing.Point(30, 100);
            this.chkConvertirACelsius.Text = "Convertir a Celsius";
            this.chkConvertirACelsius.AutoSize = true;

            this.chkConvertirAFahrenheit.Location = new System.Drawing.Point(30, 125);
            this.chkConvertirAFahrenheit.Text = "Convertir a Fahrenheit";
            this.chkConvertirAFahrenheit.AutoSize = true;

            this.chkConvertirAKelvin.Location = new System.Drawing.Point(30, 150);
            this.chkConvertirAKelvin.Text = "Convertir a Kelvin";
            this.chkConvertirAKelvin.AutoSize = true;

            // chkRedondear
            this.chkRedondear.Location = new System.Drawing.Point(30, 175);
            this.chkRedondear.Text = "Redondear a 2 decimales";
            this.chkRedondear.AutoSize = true;

            // lblResultado
            this.lblResultado.Location = new System.Drawing.Point(30, 200);
            this.lblResultado.Size = new System.Drawing.Size(250, 50);
            this.lblResultado.Text = "Resultado:";

            // Botones
            this.btnCalcular.Location = new System.Drawing.Point(30, 260);
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);

            this.btnLimpiar.Location = new System.Drawing.Point(130, 260);
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);

            this.btnAcercaDe.Location = new System.Drawing.Point(30, 300);
            this.btnAcercaDe.Text = "Acerca de";
            this.btnAcercaDe.Click += new System.EventHandler(this.btnAcercaDe_Click);

            this.btnSalir.Location = new System.Drawing.Point(130, 300);
            this.btnSalir.Text = "Salir";
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);

            // Form1
            this.ClientSize = new System.Drawing.Size(280, 350);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.txtEntrada);
            this.Controls.Add(this.cmbEntrada);
            this.Controls.Add(this.chkConvertirACelsius);
            this.Controls.Add(this.chkConvertirAFahrenheit);
            this.Controls.Add(this.chkConvertirAKelvin);
            this.Controls.Add(this.chkRedondear);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnAcercaDe);
            this.Controls.Add(this.btnSalir);
            this.Name = "Form1";
            this.Text = "Conversor de Temperatura";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
