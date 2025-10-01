using System;
using System.Drawing;
using System.Windows.Forms;
using PracticaArreglos.Models;

namespace PracticaArreglos.Forms
{
    public partial class frmBuscaminas : Form
    {
        private Buscaminas buscaminas;
        private char[,] tablero;
        private int filas = 8;
        private int columnas = 8;
        private int numeroMinas = 10;

        public frmBuscaminas()
        {
            InitializeComponent();
            buscaminas = new Buscaminas();
            InicializarControles();
        }

        private void InicializarControles()
        {
            // Configurar controles numéricos
            numFilas.Minimum = 3;
            numFilas.Maximum = 20;
            numFilas.Value = filas;
            
            numColumnas.Minimum = 3;
            numColumnas.Maximum = 20;
            numColumnas.Value = columnas;
            
            numMinas.Minimum = 1;
            numMinas.Maximum = 50;
            numMinas.Value = numeroMinas;
            
            // Configurar DataGridView
            dgvTablero.AllowUserToAddRows = false;
            dgvTablero.AllowUserToDeleteRows = false;
            dgvTablero.ReadOnly = true;
            dgvTablero.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvTablero.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvTablero.Font = new Font("Consolas", 12, FontStyle.Bold);
        }

        private void btnCrearTablero_Click(object sender, EventArgs e)
        {
            try
            {
                filas = (int)numFilas.Value;
                columnas = (int)numColumnas.Value;
                numeroMinas = (int)numMinas.Value;

                // Validar dimensiones
                if (!buscaminas.ValidarDimensiones(filas, columnas))
                {
                    MessageBox.Show("Las dimensiones deben estar entre 3x3 y 20x20", "Error de Validación", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Validar número de minas
                if (!buscaminas.ValidarNumeroMinas(filas, columnas, numeroMinas))
                {
                    MessageBox.Show($"El número de minas debe estar entre 1 y {filas * columnas}", "Error de Validación", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Crear tablero
                tablero = buscaminas.CrearTablero(filas, columnas, numeroMinas);
                MostrarTablero();
                MostrarEstadisticas();
                LimpiarResultados();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear el tablero: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarTablero()
        {
            // Configurar DataGridView
            dgvTablero.Rows.Clear();
            dgvTablero.Columns.Clear();
            
            // Crear columnas
            for (int j = 0; j < columnas; j++)
            {
                dgvTablero.Columns.Add($"Col{j}", j.ToString());
                dgvTablero.Columns[j].Width = 30;
                dgvTablero.Columns[j].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            
            // Crear filas
            for (int i = 0; i < filas; i++)
            {
                dgvTablero.Rows.Add();
                dgvTablero.Rows[i].HeaderCell.Value = i.ToString();
            }
            
            // Llenar con datos del tablero
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    dgvTablero[j, i].Value = tablero[i, j].ToString();
                    
                    // Colorear celdas según su contenido
                    if (tablero[i, j] == '*')
                    {
                        dgvTablero[j, i].Style.BackColor = Color.Red;
                        dgvTablero[j, i].Style.ForeColor = Color.White;
                    }
                    else if (tablero[i, j] == '0')
                    {
                        dgvTablero[j, i].Style.BackColor = Color.LightGray;
                        dgvTablero[j, i].Style.ForeColor = Color.Black;
                    }
                    else
                    {
                        dgvTablero[j, i].Style.BackColor = Color.LightBlue;
                        dgvTablero[j, i].Style.ForeColor = Color.DarkBlue;
                    }
                }
            }
        }

        private void MostrarEstadisticas()
        {
            if (tablero != null)
            {
                string estadisticas = buscaminas.ObtenerEstadisticas(tablero);
                txtEstadisticas.Text = estadisticas;
            }
        }

        private void btnEjemplo_Click(object sender, EventArgs e)
        {
            try
            {
                tablero = buscaminas.CrearTableroEjemplo();
                filas = tablero.GetLength(0);
                columnas = tablero.GetLength(1);
                
                // Actualizar controles numéricos
                numFilas.Value = filas;
                numColumnas.Value = columnas;
                
                // Contar minas en el tablero de ejemplo
                int minasEnTablero = 0;
                for (int i = 0; i < filas; i++)
                {
                    for (int j = 0; j < columnas; j++)
                    {
                        if (tablero[i, j] == '*')
                            minasEnTablero++;
                    }
                }
                numMinas.Value = minasEnTablero;
                
                MostrarTablero();
                MostrarEstadisticas();
                LimpiarResultados();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar ejemplo: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMostrarTablero_Click(object sender, EventArgs e)
        {
            try
            {
                if (tablero == null)
                {
                    MessageBox.Show("Primero debe crear un tablero.", "Advertencia", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string tableroFormateado = buscaminas.FormatearTablero(tablero);
                txtTableroCompleto.Text = tableroFormateado;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al mostrar el tablero: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExplicacion_Click(object sender, EventArgs e)
        {
            string explicacion = "LÓGICA DEL BUSCAMINAS:\r\n" +
                               "====================\r\n\r\n" +
                               "1. MINAS (*): Representan las bombas en el tablero\r\n" +
                               "2. NÚMEROS: Indican cuántas minas hay en las 8 celdas adyacentes\r\n" +
                               "3. CELDAS VACÍAS (0): No tienen minas adyacentes\r\n\r\n" +
                               "CÁLCULO DE NÚMEROS:\r\n" +
                               "Para cada celda que NO es mina, se cuentan las minas en:\r\n" +
                               "- Las 4 direcciones: arriba, abajo, izquierda, derecha\r\n" +
                               "- Las 4 diagonales: superior-izquierda, superior-derecha,\r\n" +
                               "  inferior-izquierda, inferior-derecha\r\n\r\n" +
                               "COLORES:\r\n" +
                               "- Rojo: Minas (*)\r\n" +
                               "- Azul: Números de minas adyacentes\r\n" +
                               "- Gris: Celdas vacías (0)";

            MessageBox.Show(explicacion, "Explicación del Buscaminas", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarResultados();
            dgvTablero.Rows.Clear();
            dgvTablero.Columns.Clear();
            tablero = null;
        }

        private void LimpiarResultados()
        {
            txtTableroCompleto.Clear();
            txtEstadisticas.Clear();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void numFilas_ValueChanged(object sender, EventArgs e)
        {
            // Actualizar máximo de minas cuando cambien las dimensiones
            int maxMinas = (int)numFilas.Value * (int)numColumnas.Value;
            numMinas.Maximum = maxMinas;
            if (numMinas.Value > maxMinas)
                numMinas.Value = maxMinas;
        }

        private void numColumnas_ValueChanged(object sender, EventArgs e)
        {
            // Actualizar máximo de minas cuando cambien las dimensiones
            int maxMinas = (int)numFilas.Value * (int)numColumnas.Value;
            numMinas.Maximum = maxMinas;
            if (numMinas.Value > maxMinas)
                numMinas.Value = maxMinas;
        }
    }
}
