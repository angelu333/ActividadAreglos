using System;
using System.Drawing;
using System.Windows.Forms;
using PracticaArreglos.Models;

namespace PracticaArreglos.Forms
{
    public partial class frmOperacionesMatrices : Form
    {
        private OperacionesMatrices operacionesMatrices;
        private TextBox[,] txtMatriz1;
        private TextBox[,] txtMatriz2;
        private Label[,] lblResultado;
        private int filas = 2; // Por defecto 2x2
        private int columnas = 2;

        public frmOperacionesMatrices()
        {
            InitializeComponent();
            operacionesMatrices = new OperacionesMatrices();
            CrearMatricesVisuales();
        }

        private void btnSumar_Click(object sender, EventArgs e)
        {
            RealizarOperacion("suma");
        }

        private void btnRestar_Click(object sender, EventArgs e)
        {
            RealizarOperacion("resta");
        }

        private void btnMultiplicar_Click(object sender, EventArgs e)
        {
            RealizarOperacion("multiplicacion");
        }

        private void btnDividir_Click(object sender, EventArgs e)
        {
            RealizarOperacion("division");
        }

        private void CrearMatricesVisuales()
        {
            // Limpiar controles existentes
            LimpiarMatricesVisuales();

            // Crear matrices de TextBoxes
            txtMatriz1 = new TextBox[filas, columnas];
            txtMatriz2 = new TextBox[filas, columnas];
            lblResultado = new Label[filas, columnas];

            int tamañoCelda = 60;
            int espaciado = 5;

            // Crear Matriz 1
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    txtMatriz1[i, j] = new TextBox
                    {
                        Width = tamañoCelda,
                        Height = tamañoCelda,
                        Location = new Point(j * (tamañoCelda + espaciado), i * (tamañoCelda + espaciado)),
                        Font = new Font("Arial", 12F, FontStyle.Bold),
                        TextAlign = HorizontalAlignment.Center,
                        Name = $"txtMatriz1_{i}_{j}",
                        Text = "0"
                    };
                    pnlMatriz1.Controls.Add(txtMatriz1[i, j]);
                }
            }

            // Crear Matriz 2
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    txtMatriz2[i, j] = new TextBox
                    {
                        Width = tamañoCelda,
                        Height = tamañoCelda,
                        Location = new Point(j * (tamañoCelda + espaciado), i * (tamañoCelda + espaciado)),
                        Font = new Font("Arial", 12F, FontStyle.Bold),
                        TextAlign = HorizontalAlignment.Center,
                        Name = $"txtMatriz2_{i}_{j}",
                        Text = "0"
                    };
                    pnlMatriz2.Controls.Add(txtMatriz2[i, j]);
                }
            }

            // Crear matriz de resultado (Labels)
            int resultFilas = filas;
            int resultColumnas = columnas;
            
            for (int i = 0; i < resultFilas; i++)
            {
                for (int j = 0; j < resultColumnas; j++)
                {
                    lblResultado[i, j] = new Label
                    {
                        Width = tamañoCelda,
                        Height = tamañoCelda,
                        Location = new Point(j * (tamañoCelda + espaciado), i * (tamañoCelda + espaciado)),
                        Font = new Font("Arial", 12F, FontStyle.Bold),
                        TextAlign = ContentAlignment.MiddleCenter,
                        BorderStyle = BorderStyle.FixedSingle,
                        BackColor = Color.LightYellow,
                        ForeColor = Color.DarkGreen,
                        Name = $"lblResultado_{i}_{j}",
                        Text = "0"
                    };
                    pnlResultado.Controls.Add(lblResultado[i, j]);
                }
            }

            // Ajustar tamaños de paneles
            int panelWidth = columnas * (tamañoCelda + espaciado);
            int panelHeight = filas * (tamañoCelda + espaciado);
            
            pnlMatriz1.Size = new Size(panelWidth, panelHeight);
            pnlMatriz2.Size = new Size(panelWidth, panelHeight);
            pnlResultado.Size = new Size(panelWidth, panelHeight);
        }

        private void LimpiarMatricesVisuales()
        {
            pnlMatriz1.Controls.Clear();
            pnlMatriz2.Controls.Clear();
            pnlResultado.Controls.Clear();
        }

        private string FormatearNumero(decimal numero)
        {
            // Si es un número entero, no mostrar decimales
            if (numero == Math.Floor(numero))
            {
                return numero.ToString("F0");
            }
            // Si tiene decimales, mostrar máximo 2
            else
            {
                return numero.ToString("F2").TrimEnd('0').TrimEnd('.');
            }
        }

        private decimal[,] ObtenerMatrizDeTextBoxes(TextBox[,] matriz)
        {
            decimal[,] resultado = new decimal[filas, columnas];
            
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    if (string.IsNullOrWhiteSpace(matriz[i, j].Text))
                    {
                        throw new ArgumentException($"La celda [{i+1},{j+1}] está vacía.");
                    }
                    
                    if (!decimal.TryParse(matriz[i, j].Text, out resultado[i, j]))
                    {
                        throw new ArgumentException($"El valor en la celda [{i+1},{j+1}] no es un número válido.");
                    }
                }
            }
            
            return resultado;
        }

        private void MostrarResultadoEnMatriz(decimal[,] resultado)
        {
            int resultFilas = resultado.GetLength(0);
            int resultColumnas = resultado.GetLength(1);
            
            // Si las dimensiones del resultado son diferentes, recrear la matriz de resultado
            if (resultFilas != filas || resultColumnas != columnas)
            {
                pnlResultado.Controls.Clear();
                
                int tamañoCelda = 60;
                int espaciado = 5;
                
                for (int i = 0; i < resultFilas; i++)
                {
                    for (int j = 0; j < resultColumnas; j++)
                    {
                        Label lbl = new Label
                        {
                            Width = tamañoCelda,
                            Height = tamañoCelda,
                            Location = new Point(j * (tamañoCelda + espaciado), i * (tamañoCelda + espaciado)),
                            Font = new Font("Arial", 12F, FontStyle.Bold),
                            TextAlign = ContentAlignment.MiddleCenter,
                            BorderStyle = BorderStyle.FixedSingle,
                            BackColor = Color.LightYellow,
                            ForeColor = Color.DarkGreen,
                            Text = FormatearNumero(resultado[i, j])
                        };
                        pnlResultado.Controls.Add(lbl);
                    }
                }
                
                pnlResultado.Size = new Size(
                    resultColumnas * (tamañoCelda + espaciado),
                    resultFilas * (tamañoCelda + espaciado)
                );
            }
            else
            {
                // Actualizar valores existentes
                for (int i = 0; i < resultFilas; i++)
                {
                    for (int j = 0; j < resultColumnas; j++)
                    {
                        lblResultado[i, j].Text = FormatearNumero(resultado[i, j]);
                    }
                }
            }
        }

        private void RealizarOperacion(string tipoOperacion)
        {
            try
            {
                // Obtener matrices de los TextBoxes
                decimal[,] matriz1 = ObtenerMatrizDeTextBoxes(txtMatriz1);
                decimal[,] matriz2 = ObtenerMatrizDeTextBoxes(txtMatriz2);

                decimal[,] resultado = null;
                string operacionTexto = "";

                // Realizar la operación correspondiente
                switch (tipoOperacion)
                {
                    case "suma":
                        resultado = operacionesMatrices.SumarMatrices(matriz1, matriz2);
                        operacionTexto = "Suma";
                        break;
                    case "resta":
                        resultado = operacionesMatrices.RestarMatrices(matriz1, matriz2);
                        operacionTexto = "Resta";
                        break;
                    case "multiplicacion":
                        resultado = operacionesMatrices.MultiplicarMatrices(matriz1, matriz2);
                        operacionTexto = "Multiplicación";
                        break;
                    case "division":
                        resultado = operacionesMatrices.DividirMatrices(matriz1, matriz2);
                        operacionTexto = "División";
                        break;
                }

                // Mostrar resultado
                MostrarResultadoEnMatriz(resultado);
                lblOperacionRealizada.Text = $"Operación realizada: {operacionTexto}";

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al realizar la operación: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbTamaño_SelectedIndexChanged(object sender, EventArgs e)
        {
            string[] dimensiones = cmbTamaño.SelectedItem.ToString().Split('x');
            if (dimensiones.Length == 2 && 
                int.TryParse(dimensiones[0], out int nuevasFilas) && 
                int.TryParse(dimensiones[1], out int nuevasColumnas))
            {
                filas = nuevasFilas;
                columnas = nuevasColumnas;
                CrearMatricesVisuales();
                LimpiarResultados();
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Limpiar todas las matrices
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    txtMatriz1[i, j].Text = "0";
                    txtMatriz2[i, j].Text = "0";
                    lblResultado[i, j].Text = "0";
                }
            }
            
            LimpiarResultados();
            txtMatriz1[0, 0].Focus();
        }

        private void LimpiarResultados()
        {
            lblOperacionRealizada.Text = "Operación realizada: ";
            lblOperacionRealizada.ForeColor = Color.Black;
        }

        private void btnEjemplo_Click(object sender, EventArgs e)
        {
            if (filas == 2 && columnas == 2)
            {
                // Ejemplo de matrices 2x2
                decimal[,] ejemplo1 = { {1, 2}, {3, 4} };
                decimal[,] ejemplo2 = { {5, 6}, {7, 8} };
                
                for (int i = 0; i < 2; i++)
                {
                    for (int j = 0; j < 2; j++)
                    {
                        txtMatriz1[i, j].Text = ejemplo1[i, j].ToString();
                        txtMatriz2[i, j].Text = ejemplo2[i, j].ToString();
                    }
                }
                
                MessageBox.Show("Se han cargado matrices de ejemplo 2x2.\n\n" +
                               "Matriz 1: [1,2; 3,4]\n" +
                               "Matriz 2: [5,6; 7,8]\n\n" +
                               "Ahora puedes probar las operaciones.", 
                               "Ejemplo cargado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("El ejemplo solo está disponible para matrices 2x2.\n" +
                               "Cambia el tamaño a 2x2 para usar el ejemplo.", 
                               "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}