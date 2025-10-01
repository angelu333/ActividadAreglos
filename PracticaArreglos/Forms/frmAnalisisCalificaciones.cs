using System;
using System.Drawing;
using System.Windows.Forms;
using PracticaArreglos.Models;

namespace PracticaArreglos.Forms
{
    public partial class frmAnalisisCalificaciones : Form
    {
        private AnalisisCalificaciones analisis;
        private decimal[,] calificaciones;
        private int alumnos = 5;
        private int parciales = 3;

        public frmAnalisisCalificaciones()
        {
            InitializeComponent();
            analisis = new AnalisisCalificaciones();
            InicializarControles();
        }

        private void InicializarControles()
        {
            // Configurar DataGridView
            dgvCalificaciones.AllowUserToAddRows = false;
            dgvCalificaciones.AllowUserToDeleteRows = false;
            dgvCalificaciones.ReadOnly = false;
            dgvCalificaciones.SelectionMode = DataGridViewSelectionMode.CellSelect;
            
            // Configurar controles numéricos
            numAlumnos.Minimum = 1;
            numAlumnos.Maximum = 20;
            numAlumnos.Value = alumnos;
            
            numParciales.Minimum = 1;
            numParciales.Maximum = 10;
            numParciales.Value = parciales;
        }

        private void btnCrearMatriz_Click(object sender, EventArgs e)
        {
            try
            {
                alumnos = (int)numAlumnos.Value;
                parciales = (int)numParciales.Value;
                
                CrearMatriz();
                LimpiarResultados();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear la matriz: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CrearMatriz()
        {
            calificaciones = new decimal[alumnos, parciales];
            
            // Configurar DataGridView
            dgvCalificaciones.Rows.Clear();
            dgvCalificaciones.Columns.Clear();
            
            // Crear columnas
            for (int j = 0; j < parciales; j++)
            {
                dgvCalificaciones.Columns.Add($"Parcial{j + 1}", $"Parcial {j + 1}");
                dgvCalificaciones.Columns[j].Width = 80;
            }
            
            // Crear filas
            for (int i = 0; i < alumnos; i++)
            {
                dgvCalificaciones.Rows.Add();
                dgvCalificaciones.Rows[i].HeaderCell.Value = $"Alumno {i + 1}";
            }
            
            // Inicializar con valores por defecto
            for (int i = 0; i < alumnos; i++)
            {
                for (int j = 0; j < parciales; j++)
                {
                    dgvCalificaciones[j, i].Value = "0.0";
                }
            }
        }

        private void btnEjemplo_Click(object sender, EventArgs e)
        {
            try
            {
                alumnos = (int)numAlumnos.Value;
                parciales = (int)numParciales.Value;
                
                calificaciones = analisis.CrearMatrizEjemplo(alumnos, parciales);
                LlenarDataGridView();
                LimpiarResultados();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar ejemplo: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LlenarDataGridView()
        {
            for (int i = 0; i < alumnos; i++)
            {
                for (int j = 0; j < parciales; j++)
                {
                    dgvCalificaciones[j, i].Value = calificaciones[i, j].ToString("F1");
                }
            }
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                if (calificaciones == null)
                {
                    MessageBox.Show("Primero debe crear una matriz de calificaciones.", "Advertencia", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Obtener datos del DataGridView
                ObtenerDatosDelDataGridView();
                
                // Validar calificaciones
                if (!ValidarCalificaciones())
                {
                    MessageBox.Show("Todas las calificaciones deben estar entre 0.0 y 10.0", "Error de Validación", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Realizar análisis
                RealizarAnalisis();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al calcular: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ObtenerDatosDelDataGridView()
        {
            calificaciones = new decimal[alumnos, parciales];
            
            for (int i = 0; i < alumnos; i++)
            {
                for (int j = 0; j < parciales; j++)
                {
                    if (dgvCalificaciones[j, i].Value != null)
                    {
                        if (decimal.TryParse(dgvCalificaciones[j, i].Value.ToString(), out decimal valor))
                        {
                            calificaciones[i, j] = valor;
                        }
                        else
                        {
                            calificaciones[i, j] = 0;
                        }
                    }
                }
            }
        }

        private bool ValidarCalificaciones()
        {
            for (int i = 0; i < alumnos; i++)
            {
                for (int j = 0; j < parciales; j++)
                {
                    if (!analisis.EsCalificacionValida(calificaciones[i, j]))
                        return false;
                }
            }
            return true;
        }

        private void RealizarAnalisis()
        {
            // Calcular promedios por alumno
            decimal[] promedios = analisis.CalcularPromedioPorAlumno(calificaciones);
            
            // Mostrar promedios por alumno
            MostrarPromediosPorAlumno(promedios);
            
            // Calcular estadísticas
            decimal promedioMasAlto = analisis.ObtenerPromedioMasAlto(promedios);
            decimal promedioMasBajo = analisis.ObtenerPromedioMasBajo(promedios);
            int reprobados = analisis.ContarReprobados(calificaciones);
            var distribucion = analisis.CalcularDistribucionCalificaciones(promedios);
            
            // Mostrar resultados
            lblPromedioMasAlto.Text = $"Promedio Más Alto: {promedioMasAlto:F2}";
            lblPromedioMasBajo.Text = $"Promedio Más Bajo: {promedioMasBajo:F2}";
            lblReprobados.Text = $"Calificaciones Reprobadas (< 7.0): {reprobados}";
            
            // Mostrar distribución
            MostrarDistribucion(distribucion);
        }

        private void MostrarPromediosPorAlumno(decimal[] promedios)
        {
            txtPromediosPorAlumno.Clear();
            txtPromediosPorAlumno.Text = "PROMEDIOS POR ALUMNO:\r\n";
            txtPromediosPorAlumno.Text += "===================\r\n\r\n";
            
            for (int i = 0; i < promedios.Length; i++)
            {
                txtPromediosPorAlumno.Text += $"Alumno {i + 1}: {promedios[i]:F2}\r\n";
            }
        }

        private void MostrarDistribucion(Dictionary<string, int> distribucion)
        {
            txtDistribucion.Clear();
            txtDistribucion.Text = "DISTRIBUCIÓN DE CALIFICACIONES:\r\n";
            txtDistribucion.Text += "==============================\r\n\r\n";
            
            foreach (var rango in distribucion)
            {
                txtDistribucion.Text += $"{rango.Key}: {rango.Value} alumnos\r\n";
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarResultados();
            if (calificaciones != null)
            {
                for (int i = 0; i < alumnos; i++)
                {
                    for (int j = 0; j < parciales; j++)
                    {
                        dgvCalificaciones[j, i].Value = "0.0";
                    }
                }
            }
        }

        private void LimpiarResultados()
        {
            txtPromediosPorAlumno.Clear();
            txtDistribucion.Clear();
            lblPromedioMasAlto.Text = "Promedio Más Alto: --";
            lblPromedioMasBajo.Text = "Promedio Más Bajo: --";
            lblReprobados.Text = "Calificaciones Reprobadas: --";
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
