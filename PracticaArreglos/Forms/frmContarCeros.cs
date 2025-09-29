using System;
using System.Drawing;
using System.Windows.Forms;
using PracticaArreglos.Models;

namespace PracticaArreglos.Forms
{
    public partial class frmContarCeros : Form
    {
        private ArregloOperaciones arregloOps;

        public frmContarCeros()
        {
            InitializeComponent();
            arregloOps = new ArregloOperaciones();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar entrada
                if (string.IsNullOrWhiteSpace(txtNumeros.Text))
                {
                    MessageBox.Show("Por favor, ingrese los números del arreglo.", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Procesar entrada - separar por líneas o comas
                string[] lineas = txtNumeros.Text.Split(new char[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                
                // Si no hay saltos de línea, intentar separar por comas
                if (lineas.Length == 1)
                {
                    lineas = txtNumeros.Text.Split(new char[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
                }

                // Validar cada número
                for (int i = 0; i < lineas.Length; i++)
                {
                    lineas[i] = lineas[i].Trim();
                    if (!arregloOps.EsNumeroValido(lineas[i]))
                    {
                        MessageBox.Show($"El valor '{lineas[i]}' no es un número válido (solo se permiten dígitos).", 
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // Contar ceros por renglón
                int[] conteosCeros = arregloOps.ContarCerosPorRenglon(lineas);
                
                // Mostrar resultados
                MostrarResultados(lineas, conteosCeros);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al procesar los datos: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarResultados(string[] arreglo, int[] conteosCeros)
        {
            // Limpiar panel de resultados
            pnlResultados.Controls.Clear();
            
            int yPosition = 10;
            
            for (int i = 0; i < arreglo.Length; i++)
            {
                // Crear label para cada renglón
                Label lblRenglon = new Label
                {
                    Text = $"Renglón {i + 1}:",
                    Font = new Font("Arial", 11F, FontStyle.Bold),
                    Location = new Point(10, yPosition),
                    Size = new Size(80, 25),
                    ForeColor = Color.DarkBlue
                };
                
                Label lblNumero = new Label
                {
                    Text = arreglo[i],
                    Font = new Font("Courier New", 11F, FontStyle.Bold),
                    Location = new Point(100, yPosition),
                    Size = new Size(80, 25),
                    ForeColor = Color.Black,
                    BackColor = Color.LightYellow,
                    TextAlign = ContentAlignment.MiddleCenter,
                    BorderStyle = BorderStyle.FixedSingle
                };
                
                Label lblFlecha = new Label
                {
                    Text = "→",
                    Font = new Font("Arial", 14F, FontStyle.Bold),
                    Location = new Point(190, yPosition),
                    Size = new Size(30, 25),
                    ForeColor = Color.DarkGreen,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                
                string ceroTexto = conteosCeros[i] == 1 ? "cero" : "ceros";
                Label lblConteo = new Label
                {
                    Text = $"{conteosCeros[i]} {ceroTexto}",
                    Font = new Font("Arial", 11F, FontStyle.Bold),
                    Location = new Point(230, yPosition),
                    Size = new Size(100, 25),
                    ForeColor = conteosCeros[i] > 0 ? Color.DarkGreen : Color.Gray,
                    TextAlign = ContentAlignment.MiddleLeft
                };
                
                pnlResultados.Controls.Add(lblRenglon);
                pnlResultados.Controls.Add(lblNumero);
                pnlResultados.Controls.Add(lblFlecha);
                pnlResultados.Controls.Add(lblConteo);
                
                yPosition += 30;
            }

            int totalCeros = arregloOps.ObtenerTotalCeros(conteosCeros);
            lblTotalCeros.Text = $"TOTAL DE CEROS EN EL ARREGLO: {totalCeros}";
            lblTotalCeros.ForeColor = totalCeros > 0 ? Color.DarkGreen : Color.Gray;
            
            // Mostrar arreglo procesado
            txtArregloMostrado.Text = string.Join(", ", arreglo);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNumeros.Clear();
            txtArregloMostrado.Clear();
            pnlResultados.Controls.Clear();
            lblTotalCeros.Text = "Total de ceros: 0";
            lblTotalCeros.ForeColor = Color.Gray;
            txtNumeros.Focus();
        }

        private void btnEjemplo_Click(object sender, EventArgs e)
        {
            string[] ejemplo = arregloOps.ObtenerEjemplo();
            txtNumeros.Text = string.Join("\n", ejemplo);
            
            MessageBox.Show("Se ha cargado el ejemplo del ejercicio:\n" +
                           "02576, 00038, 29634, 15614, 09250\n\n" +
                           "Presiona 'Calcular' para ver el conteo de ceros.", 
                           "Ejemplo cargado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}