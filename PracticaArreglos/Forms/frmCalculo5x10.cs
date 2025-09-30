using System;
using System.Drawing;
using System.Windows.Forms;
using PracticaArreglos.Models;

namespace PracticaArreglos.Forms
{
    public partial class frmCalculo5x10 : Form
    {
        private Calculo5x10 calculo5x10;
        private int[,] matrizActual;

        public frmCalculo5x10()
        {
            InitializeComponent();
            calculo5x10 = new Calculo5x10();
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar entrada de rango
                if (string.IsNullOrWhiteSpace(txtMinimo.Text) || string.IsNullOrWhiteSpace(txtMaximo.Text))
                {
                    MessageBox.Show("Por favor, ingrese los valores mínimo y máximo.", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!calculo5x10.EsNumeroValido(txtMinimo.Text) || !calculo5x10.EsNumeroValido(txtMaximo.Text))
                {
                    MessageBox.Show("Introducir sólo números.", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int minimo = int.Parse(txtMinimo.Text);
                int maximo = int.Parse(txtMaximo.Text);

                if (minimo >= maximo)
                {
                    MessageBox.Show("El valor mínimo debe ser menor que el máximo.", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Generar matriz aleatoria
                matrizActual = calculo5x10.LlenarMatrizAleatoria(minimo, maximo);
                
                // Mostrar resultados
                MostrarResultados();

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar la matriz: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarResultados()
        {
            if (matrizActual == null) return;

            // Calcular sumas y promedios
            int[] sumasFilas = calculo5x10.CalcularSumasFilas(matrizActual);
            double[] promediosFilas = calculo5x10.CalcularPromediosFilas(matrizActual);
            int[] sumasColumnas = calculo5x10.CalcularSumasColumnas(matrizActual);
            double[] promediosColumnas = calculo5x10.CalcularPromediosColumnas(matrizActual);

            // Mostrar matriz
            MostrarMatriz();

            // Mostrar arreglos de resultados
            MostrarArreglos(sumasFilas, promediosFilas, sumasColumnas, promediosColumnas);

            lblResultado.Text = "Matriz 5x10 generada y cálculos realizados exitosamente";
            lblResultado.ForeColor = Color.DarkGreen;
        }

        private void MostrarMatriz()
        {
            // Limpiar panel de matriz
            pnlMatriz.Controls.Clear();
            
            int tamañoCelda = 35;
            int espaciado = 3;

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    Label lblCelda = new Label
                    {
                        Text = matrizActual[i, j].ToString(),
                        Font = new Font("Arial", 9F, FontStyle.Bold),
                        Location = new Point(j * (tamañoCelda + espaciado), i * (tamañoCelda + espaciado)),
                        Size = new Size(tamañoCelda, tamañoCelda),
                        TextAlign = ContentAlignment.MiddleCenter,
                        BorderStyle = BorderStyle.FixedSingle,
                        BackColor = Color.LightYellow,
                        ForeColor = Color.Black
                    };
                    
                    pnlMatriz.Controls.Add(lblCelda);
                }
            }

            // Ajustar tamaño del panel
            pnlMatriz.Size = new Size(
                10 * (tamañoCelda + espaciado),
                5 * (tamañoCelda + espaciado)
            );
        }

        private void MostrarArreglos(int[] sumasFilas, double[] promediosFilas, 
                                   int[] sumasColumnas, double[] promediosColumnas)
        {
            // Limpiar panel de arreglos
            pnlArreglos.Controls.Clear();
            
            int yPosition = 10;
            int labelWidth = 200;
            int valueWidth = 400;

            // Arreglo A - Sumas de filas
            Label lblA = new Label
            {
                Text = "Arreglo A (Sumas de filas):",
                Font = new Font("Arial", 10F, FontStyle.Bold),
                Location = new Point(10, yPosition),
                Size = new Size(labelWidth, 20),
                ForeColor = Color.DarkBlue
            };
            pnlArreglos.Controls.Add(lblA);

            Label lblValoresA = new Label
            {
                Text = calculo5x10.ArregloAString(sumasFilas, ""),
                Font = new Font("Courier New", 9F),
                Location = new Point(labelWidth + 20, yPosition),
                Size = new Size(valueWidth, 20),
                ForeColor = Color.Black
            };
            pnlArreglos.Controls.Add(lblValoresA);
            yPosition += 25;

            // Arreglo B - Promedios de filas
            Label lblB = new Label
            {
                Text = "Arreglo B (Promedios de filas):",
                Font = new Font("Arial", 10F, FontStyle.Bold),
                Location = new Point(10, yPosition),
                Size = new Size(labelWidth, 20),
                ForeColor = Color.DarkBlue
            };
            pnlArreglos.Controls.Add(lblB);

            Label lblValoresB = new Label
            {
                Text = calculo5x10.ArregloAString(promediosFilas, ""),
                Font = new Font("Courier New", 9F),
                Location = new Point(labelWidth + 20, yPosition),
                Size = new Size(valueWidth, 20),
                ForeColor = Color.Black
            };
            pnlArreglos.Controls.Add(lblValoresB);
            yPosition += 25;

            // Arreglo C - Sumas de columnas
            Label lblC = new Label
            {
                Text = "Arreglo C (Sumas de columnas):",
                Font = new Font("Arial", 10F, FontStyle.Bold),
                Location = new Point(10, yPosition),
                Size = new Size(labelWidth, 20),
                ForeColor = Color.DarkBlue
            };
            pnlArreglos.Controls.Add(lblC);

            Label lblValoresC = new Label
            {
                Text = calculo5x10.ArregloAString(sumasColumnas, ""),
                Font = new Font("Courier New", 9F),
                Location = new Point(labelWidth + 20, yPosition),
                Size = new Size(valueWidth, 20),
                ForeColor = Color.Black
            };
            pnlArreglos.Controls.Add(lblValoresC);
            yPosition += 25;

            // Arreglo D - Promedios de columnas
            Label lblD = new Label
            {
                Text = "Arreglo D (Promedios de columnas):",
                Font = new Font("Arial", 10F, FontStyle.Bold),
                Location = new Point(10, yPosition),
                Size = new Size(labelWidth, 20),
                ForeColor = Color.DarkBlue
            };
            pnlArreglos.Controls.Add(lblD);

            Label lblValoresD = new Label
            {
                Text = calculo5x10.ArregloAString(promediosColumnas, ""),
                Font = new Font("Courier New", 9F),
                Location = new Point(labelWidth + 20, yPosition),
                Size = new Size(valueWidth, 20),
                ForeColor = Color.Black
            };
            pnlArreglos.Controls.Add(lblValoresD);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtMinimo.Clear();
            txtMaximo.Clear();
            pnlMatriz.Controls.Clear();
            pnlArreglos.Controls.Clear();
            lblResultado.Text = "Resultado: ";
            lblResultado.ForeColor = Color.Black;
            matrizActual = null;
            txtMinimo.Focus();
        }

        private void btnEjemplo_Click(object sender, EventArgs e)
        {
            matrizActual = calculo5x10.ObtenerEjemplo();
            txtMinimo.Text = "1";
            txtMaximo.Text = "100";
            MostrarResultados();
            
            MessageBox.Show("Se ha cargado el ejemplo de matriz 5x10.\n\n" +
                           "La matriz contiene números de ejemplo y se han calculado\n" +
                           "las sumas y promedios por filas y columnas.", 
                           "Ejemplo cargado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}