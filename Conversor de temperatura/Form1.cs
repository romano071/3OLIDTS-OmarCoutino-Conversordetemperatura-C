using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Conversor_de_temperatura
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        { 
            try
            {
                // Validación: al menos un campo debe tener valor
                if (string.IsNullOrWhiteSpace(tbCelsius.Text) &&
                    string.IsNullOrWhiteSpace(tbFahrenheit.Text) &&
                    string.IsNullOrWhiteSpace(tbKelvin.Text))
                {
                    MessageBox.Show("Ingrese un valor en alguno de los TextBox.", "Advertencia",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Si el usuario ingresó Celsius
                if (!string.IsNullOrWhiteSpace(tbCelsius.Text))
                {
                    float celsius = float.Parse(tbCelsius.Text);
                    tbFahrenheit.Text = ((celsius * 9.0f / 5.0f) + 32).ToString("F2");
                    tbKelvin.Text = (celsius + 273.15f).ToString("F2");
                }
                // Si el usuario ingresó Fahrenheit
                else if (!string.IsNullOrWhiteSpace(tbFahrenheit.Text))
                {
                    float fahrenheit = float.Parse(tbFahrenheit.Text);
                    float celsius = (fahrenheit - 32) * 5.0f / 9.0f;
                    tbCelsius.Text = celsius.ToString("F2");
                    tbKelvin.Text = (celsius + 273.15f).ToString("F2");
                }
                // Si el usuario ingresó Kelvin
                else if (!string.IsNullOrWhiteSpace(tbKelvin.Text))
                {
                    float kelvin = float.Parse(tbKelvin.Text);
                    float celsius = kelvin - 273.15f;
                    tbCelsius.Text = celsius.ToString("F2");
                    tbFahrenheit.Text = ((celsius * 9.0f / 5.0f) + 32).ToString("F2");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Ingrese únicamente valores numéricos.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            tbCelsius.Clear();
            tbFahrenheit.Clear();
            tbKelvin.Clear();
            tbCelsius.Focus();
        }
    }
}
