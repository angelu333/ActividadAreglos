using System;
using System.Drawing;
using System.Windows.Forms;
using PracticaArreglos.Models;

namespace PracticaArreglos.Forms
{
    public partial class frmCuadradoMagico : Form
    {
        private CuadradoMagico cuadradoMagico;
        private TextBox[,] txtMatriz;
        private int tamaño = 3; // Por defecto 3x3

        public frmCuadradoMagico()
        {
            InitializeComponent();
            cuadradoMagico = new CuadradoMagico();
            CrearMatrizTextBoxes();
        }

        private void CrearMatrizTextBoxes()
        {
            // Limpiar controles existentes
            if (txtMatriz != null)
            {
                for (int i = 0; i < txtMatriz.GetLength(0); i++)
                {
                    for (int j = 0; j < txtMatriz.GetLength(1); j++)
                    {
                        if (txtMatriz[i, j] != null)
                            pnlMatriz.Controls.Remove(txtMatriz[i, j]);
                    }
                }
            }

            txtMatriz = new TextBox[tamaño, tamaño];
            int tamañoCelda = 50;
            int espaciado = 5;

            for (int i = 0; i < tamaño; i++)
            {
                for (int j = 0; j < tamaño; j++)
                {
                    txtMatriz[i, j] = new TextBox
                    {
                        Width = tamañoCelda,
                        Height = tamañoCelda,
                        Location = new Point(j * (tamañoCelda + espaciado), i * (tamañoCelda + espaciado)),
                        Font = new Font("Arial", 12F, FontStyle.Bold),
                        TextAlign = HorizontalAlignment.Center,
                        Name = $"txtMatriz_{i}_{j}"
                    };
                    pnlMatriz.Controls.Add(txtMatriz[i, j]);
                }
            }

            // Ajustar tamaño del panel
            pnlMatriz.Size = new Size(
                tamaño * (tamañoCelda + espaciado),
                tamaño * (tamañoCelda + espaciado)
            );
        }

        private void cmbTamaño_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.TryParse(cmbTamaño.SelectedItem.ToString(), out int nuevoTamaño))
            {
                tamaño = nuevoTamaño;
                CrearMatrizTextBoxes();
                LimpiarResultados();
            }
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            try
            {
                decimal[,] matriz = ObtenerMatrizDeTextBoxes();
                
                bool esMagico = cuadradoMagico.EsCuadradoMagico(matriz);
                
                if (esMagico)
                {
                    decimal constanteMagica = cuadradoMagico.CalcularSumaFila(matriz, 0);
                    lblResultado.Text = $"¡SÍ es un cuadrado mágico! Constante mágica: {constanteMagica}";
                    lblResultado.ForeColor = Color.DarkGreen;
                }
                else
                {
                    lblResultado.Text = "NO es un cuadrado mágico";
                    lblResultado.ForeColor = Color.DarkRed;
                }

                MostrarSumas(matriz);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private decimal[,] ObtenerMatrizDeTextBoxes()
        {
            decimal[,] matriz = new decimal[tamaño, tamaño];
            
            for (int i = 0; i < tamaño; i++)
            {
                for (int j = 0; j < tamaño; j++)
                {
                    if (string.IsNullOrWhiteSpace(txtMatriz[i, j].Text))
                    {
                        throw new ArgumentException($"La celda [{i+1},{j+1}] está vacía.");
                    }
                    
                    if (!decimal.TryParse(txtMatriz[i, j].Text, out matriz[i, j]))
                    {
                        throw new ArgumentException($"El valor en la celda [{i+1},{j+1}] no es un número válido.");
                    }
                }
            }
            
            return matriz;
        }

        private void MostrarSumas(decimal[,] matriz)
        {
            // Limpiar panel de sumas
            pnlSumas.Controls.Clear();
            
            int yPosition = 10;
            
            // Título FILAS
            Label lblFilasTitle = new Label
            {
                Text = "FILAS:",
                Font = new Font("Arial", 11F, FontStyle.Bold),
                Location = new Point(10, yPosition),
                Size = new Size(80, 20),
                ForeColor = Color.DarkBlue
            };
            pnlSumas.Controls.Add(lblFilasTitle);
            yPosition += 25;
            
            // Sumas de filas
            for (int i = 0; i < tamaño; i++)
            {
                decimal suma = cuadradoMagico.CalcularSumaFila(matriz, i);
                
                Label lblFila = new Label
                {
                    Text = $"Fila {i + 1}:",
                    Font = new Font("Arial", 10F),
                    Location = new Point(20, yPosition),
                    Size = new Size(60, 20),
                    ForeColor = Color.Black
                };
                
                Label lblSumaFila = new Label
                {
                    Text = suma.ToString(),
                    Font = new Font("Arial", 10F, FontStyle.Bold),
                    Location = new Point(90, yPosition),
                    Size = new Size(50, 20),
                    ForeColor = Color.DarkGreen,
                    BackColor = Color.LightYellow,
                    TextAlign = ContentAlignment.MiddleCenter,
                    BorderStyle = BorderStyle.FixedSingle
                };
                
                pnlSumas.Controls.Add(lblFila);
                pnlSumas.Controls.Add(lblSumaFila);
                yPosition += 25;
            }
            
            yPosition += 10;
            
            // Título COLUMNAS
            Label lblColumnasTitle = new Label
            {
                Text = "COLUMNAS:",
                Font = new Font("Arial", 11F, FontStyle.Bold),
                Location = new Point(10, yPosition),
                Size = new Size(100, 20),
                ForeColor = Color.DarkBlue
            };
            pnlSumas.Controls.Add(lblColumnasTitle);
            yPosition += 25;
            
            // Sumas de columnas
            for (int j = 0; j < tamaño; j++)
            {
                decimal suma = cuadradoMagico.CalcularSumaColumna(matriz, j);
                
                Label lblColumna = new Label
                {
                    Text = $"Col {j + 1}:",
                    Font = new Font("Arial", 10F),
                    Location = new Point(20, yPosition),
                    Size = new Size(60, 20),
                    ForeColor = Color.Black
                };
                
                Label lblSumaColumna = new Label
                {
                    Text = suma.ToString(),
                    Font = new Font("Arial", 10F, FontStyle.Bold),
                    Location = new Point(90, yPosition),
                    Size = new Size(50, 20),
                    ForeColor = Color.DarkGreen,
                    BackColor = Color.LightYellow,
                    TextAlign = ContentAlignment.MiddleCenter,
                    BorderStyle = BorderStyle.FixedSingle
                };
                
                pnlSumas.Controls.Add(lblColumna);
                pnlSumas.Controls.Add(lblSumaColumna);
                yPosition += 25;
            }
            
            yPosition += 10;
            
            // Título DIAGONALES
            Label lblDiagonalesTitle = new Label
            {
                Text = "DIAGONALES:",
                Font = new Font("Arial", 11F, FontStyle.Bold),
                Location = new Point(10, yPosition),
                Size = new Size(120, 20),
                ForeColor = Color.DarkBlue
            };
            pnlSumas.Controls.Add(lblDiagonalesTitle);
            yPosition += 25;
            
            // Diagonal principal
            decimal sumaPrincipal = cuadradoMagico.CalcularSumaDiagonalPrincipal(matriz);
            Label lblPrincipal = new Label
            {
                Text = "Principal:",
                Font = new Font("Arial", 10F),
                Location = new Point(20, yPosition),
                Size = new Size(60, 20),
                ForeColor = Color.Black
            };
            
            Label lblSumaPrincipal = new Label
            {
                Text = sumaPrincipal.ToString(),
                Font = new Font("Arial", 10F, FontStyle.Bold),
                Location = new Point(90, yPosition),
                Size = new Size(50, 20),
                ForeColor = Color.DarkGreen,
                BackColor = Color.LightYellow,
                TextAlign = ContentAlignment.MiddleCenter,
                BorderStyle = BorderStyle.FixedSingle
            };
            
            pnlSumas.Controls.Add(lblPrincipal);
            pnlSumas.Controls.Add(lblSumaPrincipal);
            yPosition += 25;
            
            // Diagonal secundaria
            decimal sumaSecundaria = cuadradoMagico.CalcularSumaDiagonalSecundaria(matriz);
            Label lblSecundaria = new Label
            {
                Text = "Secundaria:",
                Font = new Font("Arial", 10F),
                Location = new Point(20, yPosition),
                Size = new Size(70, 20),
                ForeColor = Color.Black
            };
            
            Label lblSumaSecundaria = new Label
            {
                Text = sumaSecundaria.ToString(),
                Font = new Font("Arial", 10F, FontStyle.Bold),
                Location = new Point(100, yPosition),
                Size = new Size(50, 20),
                ForeColor = Color.DarkGreen,
                BackColor = Color.LightYellow,
                TextAlign = ContentAlignment.MiddleCenter,
                BorderStyle = BorderStyle.FixedSingle
            };
            
            pnlSumas.Controls.Add(lblSecundaria);
            pnlSumas.Controls.Add(lblSumaSecundaria);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < tamaño; i++)
            {
                for (int j = 0; j < tamaño; j++)
                {
                    txtMatriz[i, j].Clear();
                }
            }
            LimpiarResultados();
        }

        private void LimpiarResultados()
        {
            lblResultado.Text = "Resultado: ";
            lblResultado.ForeColor = Color.Black;
            pnlSumas.Controls.Clear();
        }

        private void btnEjemplo_Click(object sender, EventArgs e)
        {
            if (tamaño == 3)
            {
                // Ejemplo de cuadrado mágico 3x3
                decimal[,] ejemplo = { {2, 7, 6}, {9, 5, 1}, {4, 3, 8} };
                
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        txtMatriz[i, j].Text = ejemplo[i, j].ToString();
                    }
                }
            }
            else
            {
                MessageBox.Show("El ejemplo solo está disponible para matrices 3x3", "Información", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}