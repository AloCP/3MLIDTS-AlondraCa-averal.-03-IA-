using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLIDTS_AlondraCañaveral._03_IA_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            cmbEntrada.Items.AddRange(new string[]
            {
                "Celsius",
                "Fahrenheit",
                "Kelvin"
            });

            cmbEntrada.SelectedIndex = 0;
            chkRedondear.Checked = true;

            txtEntrada.KeyPress += ValidarEntradaNumerica;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEntrada.Text))
            {
                MessageBox.Show("Por favor, ingrese un valor numérico.");
                return;
            }

            if (!float.TryParse(txtEntrada.Text.Replace(",", "."), out float valor))
            {
                MessageBox.Show("Entrada inválida. Ingrese un número válido.");
                return;
            }

            string entrada = cmbEntrada.SelectedItem.ToString();
            string resultado = "";

            bool redondear = chkRedondear.Checked;

            switch (entrada)
            {
                case "Celsius":
                    if (chkConvertirAFahrenheit.Checked)
                        resultado += $"Fahrenheit: {(redondear ? Math.Round((valor * 9 / 5) + 32, 2) : (valor * 9 / 5) + 32)} °F\n";

                    if (chkConvertirAKelvin.Checked)
                        resultado += $"Kelvin: {(redondear ? Math.Round((valor + 273.15), 2) : (valor + 273.15))} K\n";
                    break;

                case "Fahrenheit":
                    if (chkConvertirACelsius.Checked)
                        resultado += $"Celsius: {(redondear ? Math.Round((valor - 32) * 5 / 9, 2) : (valor - 32) * 5 / 9)} °C\n";

                    if (chkConvertirAKelvin.Checked)
                        resultado += $"Kelvin: {(redondear ? Math.Round((valor - 32) * 5 / 9 + 273.15, 2) : (valor - 32) * 5 / 9 + 273.15)} K\n";
                    break;

                case "Kelvin":
                    if (chkConvertirACelsius.Checked)
                        resultado += $"Celsius: {(redondear ? Math.Round((valor - 273.15), 2) : (valor - 273.15))} °C\n";

                    if (chkConvertirAFahrenheit.Checked)
                        resultado += $"Fahrenheit: {(redondear ? Math.Round((valor - 273.15) * 9 / 5 + 32, 2) : (valor - 273.15) * 9 / 5 + 32)} °F\n";
                    break;
            }

            if (string.IsNullOrEmpty(resultado))
            {
                MessageBox.Show("Seleccione al menos una unidad a la que convertir.");
                return;
            }

            lblResultado.Text = "Resultado:\n" + resultado;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtEntrada.Clear();
            lblResultado.Text = "Resultado:";
            chkConvertirACelsius.Checked = false;
            chkConvertirAFahrenheit.Checked = false;
            chkConvertirAKelvin.Checked = false;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnAcercaDe_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Conversor de Temperatura v2\nDesarrollado por [Tu Nombre]\n2025", "Acerca de", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ValidarEntradaNumerica(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '.' && e.KeyChar != ',')
            {
                e.Handled = true;
            }
        }
    }
}
