using System;
using System.Drawing;
using System.Windows.Forms;
using PracticaArreglos.Models;

namespace PracticaArreglos.Forms
{
    public partial class frmSistemaReservas : Form
    {
        private SistemaReservas sistemaReservas;
        private int filas = 8;
        private int columnas = 10;

        public frmSistemaReservas()
        {
            InitializeComponent();
            sistemaReservas = new SistemaReservas();
            InicializarControles();
        }

        private void InicializarControles()
        {
            // Configurar controles numéricos
            numFilas.Minimum = 3;
            numFilas.Maximum = 20;
            numFilas.Value = filas;
            
            numColumnas.Minimum = 3;
            numColumnas.Maximum = 30;
            numColumnas.Value = columnas;
            
            numFilaReserva.Minimum = 1;
            numFilaReserva.Maximum = filas;
            
            numColumnaReserva.Minimum = 1;
            numColumnaReserva.Maximum = columnas;
            
            numCantidadAsientos.Minimum = 1;
            numCantidadAsientos.Maximum = columnas;
            
            // Configurar DataGridView
            dgvAsientos.AllowUserToAddRows = false;
            dgvAsientos.AllowUserToDeleteRows = false;
            dgvAsientos.ReadOnly = true;
            dgvAsientos.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvAsientos.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvAsientos.Font = new Font("Consolas", 12, FontStyle.Bold);
            
            // Configurar colores
            dgvAsientos.DefaultCellStyle.SelectionBackColor = Color.LightBlue;
            dgvAsientos.DefaultCellStyle.SelectionForeColor = Color.Black;
        }

        private void btnCrearSala_Click(object sender, EventArgs e)
        {
            try
            {
                filas = (int)numFilas.Value;
                columnas = (int)numColumnas.Value;

                // Validar dimensiones
                if (filas < 3 || filas > 20 || columnas < 3 || columnas > 30)
                {
                    MessageBox.Show("Las dimensiones deben estar entre 3x3 y 20x30", "Error de Validación", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Inicializar sala
                sistemaReservas.InicializarSala(filas, columnas);
                
                // Actualizar controles de reserva
                ActualizarControlesReserva();
                
                // Mostrar sala
                MostrarSala();
                MostrarEstadisticas();
                LimpiarResultados();
                
                MessageBox.Show($"Sala de {filas}x{columnas} creada exitosamente", "Sala Creada", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear la sala: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarControlesReserva()
        {
            numFilaReserva.Maximum = filas;
            numColumnaReserva.Maximum = columnas;
            numCantidadAsientos.Maximum = columnas;
        }

        private void MostrarSala()
        {
            // Configurar DataGridView
            dgvAsientos.Rows.Clear();
            dgvAsientos.Columns.Clear();
            
            // Crear columnas
            for (int j = 0; j < columnas; j++)
            {
                dgvAsientos.Columns.Add($"Col{j}", (j + 1).ToString());
                dgvAsientos.Columns[j].Width = 30;
                dgvAsientos.Columns[j].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            
            // Crear filas
            for (int i = 0; i < filas; i++)
            {
                dgvAsientos.Rows.Add();
                dgvAsientos.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }
            
            // Obtener estado de asientos
            char[,] estadoAsientos = sistemaReservas.ObtenerEstadoAsientos();
            
            // Llenar con datos
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    dgvAsientos[j, i].Value = estadoAsientos[i, j].ToString();
                    
                    // Colorear celdas según el estado
                    if (estadoAsientos[i, j] == 'L')
                    {
                        dgvAsientos[j, i].Style.BackColor = Color.LightGreen;
                        dgvAsientos[j, i].Style.ForeColor = Color.DarkGreen;
                    }
                    else if (estadoAsientos[i, j] == 'O')
                    {
                        dgvAsientos[j, i].Style.BackColor = Color.Red;
                        dgvAsientos[j, i].Style.ForeColor = Color.White;
                    }
                }
            }
        }

        private void MostrarEstadisticas()
        {
            string estadisticas = sistemaReservas.ObtenerEstadisticas();
            txtEstadisticas.Text = estadisticas;
        }

        private void btnEjemplo_Click(object sender, EventArgs e)
        {
            try
            {
                filas = (int)numFilas.Value;
                columnas = (int)numColumnas.Value;
                
                if (sistemaReservas.CrearSalaEjemplo(filas, columnas))
                {
                    ActualizarControlesReserva();
                    MostrarSala();
                    MostrarEstadisticas();
                    LimpiarResultados();
                    
                    MessageBox.Show($"Sala de ejemplo {filas}x{columnas} creada con algunas reservas", "Ejemplo Creado", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Error al crear la sala de ejemplo", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar ejemplo: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReservarAsiento_Click(object sender, EventArgs e)
        {
            try
            {
                int fila = (int)numFilaReserva.Value - 1; // Convertir a 0-indexado
                int columna = (int)numColumnaReserva.Value - 1; // Convertir a 0-indexado

                if (sistemaReservas.ReservarAsiento(fila, columna))
                {
                    MostrarSala();
                    MostrarEstadisticas();
                    txtResultado.Text = $"✓ Asiento {numFilaReserva.Value}-{numColumnaReserva.Value} reservado exitosamente";
                    txtResultado.ForeColor = Color.Green;
                }
                else
                {
                    txtResultado.Text = $"✗ El asiento {numFilaReserva.Value}-{numColumnaReserva.Value} ya está ocupado";
                    txtResultado.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al reservar asiento: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLiberarAsiento_Click(object sender, EventArgs e)
        {
            try
            {
                int fila = (int)numFilaReserva.Value - 1; // Convertir a 0-indexado
                int columna = (int)numColumnaReserva.Value - 1; // Convertir a 0-indexado

                if (sistemaReservas.LiberarAsiento(fila, columna))
                {
                    MostrarSala();
                    MostrarEstadisticas();
                    txtResultado.Text = $"✓ Asiento {numFilaReserva.Value}-{numColumnaReserva.Value} liberado exitosamente";
                    txtResultado.ForeColor = Color.Green;
                }
                else
                {
                    txtResultado.Text = $"✗ El asiento {numFilaReserva.Value}-{numColumnaReserva.Value} ya está libre";
                    txtResultado.ForeColor = Color.Orange;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al liberar asiento: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReservarConsecutivos_Click(object sender, EventArgs e)
        {
            try
            {
                int fila = (int)numFilaReserva.Value - 1; // Convertir a 0-indexado
                int cantidad = (int)numCantidadAsientos.Value;

                int columnaInicial = sistemaReservas.BuscarAsientosConsecutivos(fila, cantidad);
                
                if (columnaInicial >= 0)
                {
                    if (sistemaReservas.ReservarAsientosConsecutivos(fila, columnaInicial, cantidad))
                    {
                        MostrarSala();
                        MostrarEstadisticas();
                        txtResultado.Text = $"✓ {cantidad} asientos consecutivos reservados en fila {numFilaReserva.Value} desde columna {columnaInicial + 1}";
                        txtResultado.ForeColor = Color.Green;
                    }
                    else
                    {
                        txtResultado.Text = $"✗ Error al reservar los asientos consecutivos";
                        txtResultado.ForeColor = Color.Red;
                    }
                }
                else
                {
                    txtResultado.Text = $"✗ No se encontraron {cantidad} asientos consecutivos en la fila {numFilaReserva.Value}";
                    txtResultado.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al reservar asientos consecutivos: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVerificarAsiento_Click(object sender, EventArgs e)
        {
            try
            {
                int fila = (int)numFilaReserva.Value - 1; // Convertir a 0-indexado
                int columna = (int)numColumnaReserva.Value - 1; // Convertir a 0-indexado

                bool estaLibre = sistemaReservas.EstaAsientoLibre(fila, columna);
                
                if (estaLibre)
                {
                    txtResultado.Text = $"✓ El asiento {numFilaReserva.Value}-{numColumnaReserva.Value} está LIBRE";
                    txtResultado.ForeColor = Color.Green;
                }
                else
                {
                    txtResultado.Text = $"✗ El asiento {numFilaReserva.Value}-{numColumnaReserva.Value} está OCUPADO";
                    txtResultado.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al verificar asiento: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMostrarSala_Click(object sender, EventArgs e)
        {
            try
            {
                string salaFormateada = sistemaReservas.FormatearSala();
                txtSalaCompleta.Text = salaFormateada;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al mostrar la sala: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarResultados();
            dgvAsientos.Rows.Clear();
            dgvAsientos.Columns.Clear();
            sistemaReservas = new SistemaReservas();
        }

        private void LimpiarResultados()
        {
            txtResultado.Clear();
            txtSalaCompleta.Clear();
            txtEstadisticas.Clear();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void numFilas_ValueChanged(object sender, EventArgs e)
        {
            // Actualizar controles cuando cambien las dimensiones
            if (sistemaReservas != null)
            {
                filas = (int)numFilas.Value;
                ActualizarControlesReserva();
            }
        }

        private void numColumnas_ValueChanged(object sender, EventArgs e)
        {
            // Actualizar controles cuando cambien las dimensiones
            if (sistemaReservas != null)
            {
                columnas = (int)numColumnas.Value;
                ActualizarControlesReserva();
            }
        }

        private void dgvAsientos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                // Actualizar los controles numéricos con la celda seleccionada
                numFilaReserva.Value = e.RowIndex + 1;
                numColumnaReserva.Value = e.ColumnIndex + 1;
            }
        }
    }
}
