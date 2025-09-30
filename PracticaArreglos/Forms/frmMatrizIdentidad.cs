using System;
using System.Drawing;
using System.Windows.Forms;
using PracticaArreglos.Models;

namespace PracticaArreglos.Forms
{
    public partial class frmMatrizIdentidad : Form
    {
        private MatrizIdentidad matrizIdentidad;

        public frmMatrizIdentidad()
        {
            InitializeComponent();
            matrizIdentidad = new MatrizIdentidad();
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar entrada
                if (string.IsNullOrWhiteSpace(txtTamaño.Text))
                {
                    MessageBox.Show("Por favor, ingrese el tamaño de la matriz.", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!matrizIdentidad.EsNumeroValido(txtTamaño.Text))
                {
                    MessageBox.Show("Introducir sólo números positivos.", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int tamaño = int.Parse(txtTamaño.Text);
                
                if (tamaño > 15)
                {
                    MessageBox.Show("El tamaño máximo permitido es 15 para una mejor visualización.", "Advertencia", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Generar matriz identidad
                int[,] matriz = matrizIdentidad.GenerarMatrizIdentidad(tamaño);
                
                // Mostrar resultado
                MostrarMatriz(matriz);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar la matriz: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarMatriz(int[,] matriz)
        {
            // Limpiar panel de resultados
            pnlMatriz.Controls.Clear();
            
            int filas = matriz.GetLength(0);
            int columnas = matriz.GetLength(1);
            int tamañoCelda = 40;
            int espaciado = 5;

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    Label lblCelda = new Label
                    {
                        Text = matriz[i, j].ToString(),
                        Font = new Font("Arial", 12F, FontStyle.Bold),
                        Location = new Point(j * (tamañoCelda + espaciado), i * (tamañoCelda + espaciado)),
                        Size = new Size(tamañoCelda, tamañoCelda),
                        TextAlign = ContentAlignment.MiddleCenter,
                        BorderStyle = BorderStyle.FixedSingle,
                        BackColor = matriz[i, j] == 1 ? Color.LightGreen : Color.White,
                        ForeColor = Color.Black
                    };
                    
                    pnlMatriz.Controls.Add(lblCelda);
                }
            }

            // Ajustar tamaño del panel
            pnlMatriz.Size = new Size(
                columnas * (tamañoCelda + espaciado),
                filas * (tamañoCelda + espaciado)
            );

            lblResultado.Text = $"Matriz Identidad {filas}x{columnas} generada exitosamente";
            lblResultado.ForeColor = Color.DarkGreen;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtTamaño.Clear();
            pnlMatriz.Controls.Clear();
            lblResultado.Text = "Resultado: ";
            lblResultado.ForeColor = Color.Black;
            txtTamaño.Focus();
        }

        private void btnEjemplo_Click(object sender, EventArgs e)
        {
            int[,] ejemplo = matrizIdentidad.ObtenerEjemplo();
            txtTamaño.Text = "3";
            MostrarMatriz(ejemplo);
            
            MessageBox.Show("Se ha cargado el ejemplo de matriz identidad 3x3.\n\n" +
                           "La diagonal principal contiene 1's y las demás posiciones 0's.", 
                           "Ejemplo cargado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}