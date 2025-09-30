using System;
using System.Drawing;
using System.Windows.Forms;
using PracticaArreglos.Models;

namespace PracticaArreglos.Forms
{
    public partial class frmAnalisisVentas : Form
    {
        private AnalisisVentas analisisVentas;
        private int[,] matrizVentas;

        public frmAnalisisVentas()
        {
            InitializeComponent();
            analisisVentas = new AnalisisVentas();
            matrizVentas = analisisVentas.ObtenerMatrizVentas();
        }

        private void btnAnalizar_Click(object sender, EventArgs e)
        {
            try
            {
                // Realizar análisis
                var menorVenta = analisisVentas.EncontrarMenorVenta(matrizVentas);
                var mayorVenta = analisisVentas.EncontrarMayorVenta(matrizVentas);
                int ventaTotal = analisisVentas.CalcularVentaTotal(matrizVentas);
                int[] ventasPorDia = analisisVentas.CalcularVentasPorDia(matrizVentas);

                // Mostrar resultados
                MostrarResultados(menorVenta, mayorVenta, ventaTotal, ventasPorDia);

                lblResultado.Text = "Análisis de ventas completado exitosamente";
                lblResultado.ForeColor = Color.DarkGreen;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al analizar las ventas: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarResultados((int valor, int mes, int dia) menorVenta, 
                                     (int valor, int mes, int dia) mayorVenta, 
                                     int ventaTotal, int[] ventasPorDia)
        {
            // Limpiar panel de resultados
            pnlResultados.Controls.Clear();
            
            int yPosition = 10;
            int labelWidth = 200;
            int valueWidth = 300;

            // Menor venta
            Label lblMenor = new Label
            {
                Text = "Menor venta:",
                Font = new Font("Arial", 11F, FontStyle.Bold),
                Location = new Point(10, yPosition),
                Size = new Size(labelWidth, 20),
                ForeColor = Color.DarkRed
            };
            pnlResultados.Controls.Add(lblMenor);

            string menorTexto = $"{menorVenta.valor} ({analisisVentas.ObtenerNombreMes(menorVenta.mes)}, {analisisVentas.ObtenerNombreDia(menorVenta.dia)})";
            Label lblMenorValor = new Label
            {
                Text = menorTexto,
                Font = new Font("Arial", 11F),
                Location = new Point(labelWidth + 20, yPosition),
                Size = new Size(valueWidth, 20),
                ForeColor = Color.DarkRed
            };
            pnlResultados.Controls.Add(lblMenorValor);
            yPosition += 25;

            // Mayor venta
            Label lblMayor = new Label
            {
                Text = "Mayor venta:",
                Font = new Font("Arial", 11F, FontStyle.Bold),
                Location = new Point(10, yPosition),
                Size = new Size(labelWidth, 20),
                ForeColor = Color.DarkGreen
            };
            pnlResultados.Controls.Add(lblMayor);

            string mayorTexto = $"{mayorVenta.valor} ({analisisVentas.ObtenerNombreMes(mayorVenta.mes)}, {analisisVentas.ObtenerNombreDia(mayorVenta.dia)})";
            Label lblMayorValor = new Label
            {
                Text = mayorTexto,
                Font = new Font("Arial", 11F),
                Location = new Point(labelWidth + 20, yPosition),
                Size = new Size(valueWidth, 20),
                ForeColor = Color.DarkGreen
            };
            pnlResultados.Controls.Add(lblMayorValor);
            yPosition += 25;

            // Venta total
            Label lblTotal = new Label
            {
                Text = "Venta total del año:",
                Font = new Font("Arial", 11F, FontStyle.Bold),
                Location = new Point(10, yPosition),
                Size = new Size(labelWidth, 20),
                ForeColor = Color.DarkBlue
            };
            pnlResultados.Controls.Add(lblTotal);

            Label lblTotalValor = new Label
            {
                Text = ventaTotal.ToString("N0"),
                Font = new Font("Arial", 11F, FontStyle.Bold),
                Location = new Point(labelWidth + 20, yPosition),
                Size = new Size(valueWidth, 20),
                ForeColor = Color.DarkBlue
            };
            pnlResultados.Controls.Add(lblTotalValor);
            yPosition += 35;

            // Título ventas por día
            Label lblTituloDias = new Label
            {
                Text = "Ventas por día de la semana:",
                Font = new Font("Arial", 11F, FontStyle.Bold),
                Location = new Point(10, yPosition),
                Size = new Size(labelWidth + valueWidth, 20),
                ForeColor = Color.DarkBlue
            };
            pnlResultados.Controls.Add(lblTituloDias);
            yPosition += 25;

            // Ventas por día
            string[] dias = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" };
            for (int i = 0; i < 7; i++)
            {
                Label lblDia = new Label
                {
                    Text = $"{dias[i]}:",
                    Font = new Font("Arial", 10F),
                    Location = new Point(20, yPosition),
                    Size = new Size(80, 20),
                    ForeColor = Color.Black
                };
                pnlResultados.Controls.Add(lblDia);

                Label lblVentaDia = new Label
                {
                    Text = ventasPorDia[i].ToString("N0"),
                    Font = new Font("Arial", 10F, FontStyle.Bold),
                    Location = new Point(110, yPosition),
                    Size = new Size(100, 20),
                    ForeColor = Color.DarkGreen,
                    BackColor = Color.LightYellow,
                    TextAlign = ContentAlignment.MiddleRight,
                    BorderStyle = BorderStyle.FixedSingle
                };
                pnlResultados.Controls.Add(lblVentaDia);
                yPosition += 22;
            }
        }

        private void MostrarMatriz()
        {
            // Limpiar panel de matriz
            pnlMatriz.Controls.Clear();
            
            int tamañoCelda = 35;
            int espaciado = 3;
            int startX = 50; // Espacio para etiquetas de días
            int startY = 25; // Espacio para etiquetas de meses

            // Etiquetas de días
            string[] dias = { "L", "M", "X", "J", "V", "S", "D" };
            for (int j = 0; j < 7; j++)
            {
                Label lblDia = new Label
                {
                    Text = dias[j],
                    Font = new Font("Arial", 9F, FontStyle.Bold),
                    Location = new Point(startX + j * (tamañoCelda + espaciado), 5),
                    Size = new Size(tamañoCelda, 20),
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.DarkBlue
                };
                pnlMatriz.Controls.Add(lblDia);
            }

            // Etiquetas de meses
            string[] meses = { "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" };
            for (int i = 0; i < 12; i++)
            {
                Label lblMes = new Label
                {
                    Text = meses[i],
                    Font = new Font("Arial", 9F, FontStyle.Bold),
                    Location = new Point(5, startY + i * (tamañoCelda + espaciado)),
                    Size = new Size(40, tamañoCelda),
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.DarkBlue
                };
                pnlMatriz.Controls.Add(lblMes);
            }

            // Celdas de la matriz
            for (int i = 0; i < 12; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    Label lblCelda = new Label
                    {
                        Text = matrizVentas[i, j].ToString(),
                        Font = new Font("Arial", 8F, FontStyle.Bold),
                        Location = new Point(startX + j * (tamañoCelda + espaciado), startY + i * (tamañoCelda + espaciado)),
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
                startX + 7 * (tamañoCelda + espaciado),
                startY + 12 * (tamañoCelda + espaciado)
            );
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            pnlMatriz.Controls.Clear();
            pnlResultados.Controls.Clear();
            lblResultado.Text = "Resultado: ";
            lblResultado.ForeColor = Color.Black;
        }

        private void btnEjemplo_Click(object sender, EventArgs e)
        {
            MostrarMatriz();
            btnAnalizar_Click(sender, e);
            
            MessageBox.Show("Se ha cargado la matriz de ventas de ejemplo.\n\n" +
                           "La matriz contiene datos de ventas para 12 meses\n" +
                           "y 7 días de la semana.", 
                           "Ejemplo cargado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}